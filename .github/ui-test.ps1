<#
  Автоматическая проверка трёх WPF-программ на Windows через UI Automation.
  Запускает готовые exe, нажимает кнопки, вводит данные, сверяет результат
  и сохраняет скриншоты каждого экрана в папку OutDir.
#>
param(
    [string]$Root = "out",
    [string]$OutDir = "screenshots",
    [string[]]$Tests = @("Test-Shop", "Test-Cinema", "Test-Builder", "Test-Roguelike", "Test-Salon")
)

Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes, System.Drawing, System.Windows.Forms
Add-Type @"
using System;
using System.Runtime.InteropServices;
public static class Win32 {
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr w, IntPtr l);
    [DllImport("user32.dll")] public static extern int GetDlgCtrlID(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int cmd);
    [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
}
public static class Dlg {
    delegate bool EnumProc(IntPtr h, IntPtr l);
    [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc cb, IntPtr l);
    [DllImport("user32.dll")] static extern bool EnumChildWindows(IntPtr parent, EnumProc cb, IntPtr l);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, System.Text.StringBuilder sb, int n);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, System.Text.StringBuilder sb, int n);
    static string Cls(IntPtr h) { var sb = new System.Text.StringBuilder(256); GetClassName(h, sb, 256); return sb.ToString(); }
    static string Txt(IntPtr h) { var sb = new System.Text.StringBuilder(4096); GetWindowText(h, sb, 4096); return sb.ToString(); }
    // Видимое окно сообщения (#32770) указанного процесса
    public static IntPtr Find(int pid) {
        IntPtr found = IntPtr.Zero;
        EnumWindows((h, l) => {
            uint p; GetWindowThreadProcessId(h, out p);
            if (p == pid && IsWindowVisible(h) && Cls(h) == "#32770") { found = h; return false; }
            return true;
        }, IntPtr.Zero);
        return found;
    }
    public static string Title(IntPtr dlg) { return Txt(dlg); }
    // Текст сообщения и подписи кнопок
    public static string Text(IntPtr dlg) {
        var parts = new System.Collections.Generic.List<string>();
        EnumChildWindows(dlg, (h, l) => { if (Cls(h) == "Static") { var t = Txt(h); if (t.Length > 0) parts.Add(t); } return true; }, IntPtr.Zero);
        return string.Join(" ", parts).Replace("\r", " ").Replace("\n", " ");
    }
}
"@

$AE  = [System.Windows.Automation.AutomationElement]
$TS  = [System.Windows.Automation.TreeScope]
$CT  = [System.Windows.Automation.ControlType]
$ErrorActionPreference = "Stop"
New-Item -ItemType Directory -Force -Path $OutDir | Out-Null
$script:Results = New-Object System.Collections.Generic.List[string]
$script:Failed = 0
$script:ShotNo = 0

function Log($text) { Write-Host $text; $script:Results.Add($text) }
function Check([bool]$ok, [string]$what) {
    if ($ok) { Log "  [OK]   $what" } else { Log "  [FAIL] $what"; $script:Failed++ }
}
function Digits([string]$s) { if ($null -eq $s) { return "" }; return ($s -replace '[^\d]', '') }

function CondName($n) { New-Object System.Windows.Automation.PropertyCondition($AE::NameProperty, $n) }
function CondId($id) { New-Object System.Windows.Automation.PropertyCondition($AE::AutomationIdProperty, $id) }
function CondType($t) { New-Object System.Windows.Automation.PropertyCondition($AE::ControlTypeProperty, $t) }
function CondAnd($a, $b) { New-Object System.Windows.Automation.AndCondition($a, $b) }

function Find($root, $cond, [int]$timeout = 20) {
    $sw = [Diagnostics.Stopwatch]::StartNew()
    do {
        try { $e = $root.FindFirst($TS::Descendants, $cond); if ($e) { return $e } } catch {}
        Start-Sleep -Milliseconds 300
    } while ($sw.Elapsed.TotalSeconds -lt $timeout)
    return $null
}
function FindAll($root, $cond) { return @($root.FindAll($TS::Descendants, $cond)) }
function FindByName($root, [string]$name, [int]$timeout = 20) { Find $root (CondName $name) $timeout }
# Поле ввода (TextBox/PasswordBox) по AutomationProperties.Name — не путать с подписью-TextBlock
function FindEdit($root, [string]$name, [int]$timeout = 20) { Find $root (CondAnd (CondName $name) (CondType $CT::Edit)) $timeout }
function FindSlider($root, [string]$name, [int]$timeout = 20) { Find $root (CondAnd (CondName $name) (CondType $CT::Slider)) $timeout }
function FindButton($root, [string]$name, [int]$timeout = 20) { Find $root (CondAnd (CondName $name) (CondType $CT::Button)) $timeout }
function Must($el, [string]$what) { if (-not $el) { throw "Не найден элемент: $what" }; return $el }

function Click($el) {
    $p = $el.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern)
    $p.Invoke(); Start-Sleep -Milliseconds 700
}
function SelectItem($el) {
    $p = $el.GetCurrentPattern([System.Windows.Automation.SelectionItemPattern]::Pattern)
    $p.Select(); Start-Sleep -Milliseconds 600
}
function Toggle($el) {
    $p = $el.GetCurrentPattern([System.Windows.Automation.TogglePattern]::Pattern)
    $p.Toggle(); Start-Sleep -Milliseconds 400
}
function SetText($el, [string]$text) {
    $p = $el.GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern)
    $p.SetValue($text); Start-Sleep -Milliseconds 400
}
function SetRange($el, [double]$value) {
    $p = $el.GetCurrentPattern([System.Windows.Automation.RangeValuePattern]::Pattern)
    $p.SetValue($value); Start-Sleep -Milliseconds 400
}
function TextExists($root, [string]$text) { return [bool]($root.FindFirst($TS::Descendants, (CondName $text))) }
function AllTexts($root) { return FindAll $root (CondType $CT::Text) | ForEach-Object { $_.Current.Name } }

$script:FrontHwnd = [IntPtr]::Zero
function Shot([string]$name) {
    if ($script:FrontHwnd -ne [IntPtr]::Zero) { [Win32]::SetForegroundWindow($script:FrontHwnd) | Out-Null }
    Start-Sleep -Milliseconds 700
    $script:ShotNo++
    $b = [System.Windows.Forms.Screen]::PrimaryScreen.Bounds
    $bmp = New-Object System.Drawing.Bitmap $b.Width, $b.Height
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.CopyFromScreen($b.Location, [System.Drawing.Point]::Empty, $b.Size)
    $file = Join-Path $OutDir ("{0:00}-{1}.png" -f $script:ShotNo, $name)
    $bmp.Save($file, [System.Drawing.Imaging.ImageFormat]::Png)
    $g.Dispose(); $bmp.Dispose()
    Log "  [shot] $file"
}

# Окно сообщения (MessageBox) процесса: возвращает элемент или $null
# Окно сообщения (MessageBox) процесса: hwnd или $null
function FindDialog($proc, [int]$timeout = 10) {
    $sw = [Diagnostics.Stopwatch]::StartNew()
    while ($sw.Elapsed.TotalSeconds -lt $timeout) {
        $h = [Dlg]::Find($proc.Id)
        if ($h -ne [IntPtr]::Zero) { Start-Sleep -Milliseconds 400; return $h }
        Start-Sleep -Milliseconds 300
    }
    return $null
}
function DialogText($dlg) { return ("«" + [Dlg]::Title($dlg) + "» " + [Dlg]::Text($dlg)) }

# Нажимает кнопку окна сообщения: WM_COMMAND с кодом кнопки (IDOK=1, IDCANCEL=2, IDYES=6, IDNO=7).
function AnswerDialog($dlg, [string[]]$buttons) {
    $ids = @()
    foreach ($b in $buttons) {
        switch ($b) { "OK" { $ids += 1, 2 } "ОК" { $ids += 1, 2 } "Yes" { $ids += 6 } "Да" { $ids += 6 } "No" { $ids += 7 } "Нет" { $ids += 7 } }
    }
    foreach ($id in ($ids | Select-Object -Unique)) {
        [Win32]::PostMessage($dlg, 0x0111, [IntPtr]$id, [IntPtr]::Zero) | Out-Null
        for ($i = 0; $i -lt 12; $i++) {
            Start-Sleep -Milliseconds 250
            if (-not [Win32]::IsWindow($dlg)) { Start-Sleep -Milliseconds 700; return $true }
        }
    }
    [Win32]::SetForegroundWindow($dlg) | Out-Null
    [System.Windows.Forms.SendKeys]::SendWait("{ENTER}")
    Start-Sleep -Seconds 1
    $closed = -not [Win32]::IsWindow($dlg)
    if (-not $closed) { Log "  [warn] окно сообщения не закрылось ($($buttons -join '/'))" }
    return $closed
}

# Свернуть консоль агента GitHub, чтобы она не перекрывала окна программ
function HideAgentConsole {
    foreach ($w in $AE::RootElement.FindAll($TS::Children, [System.Windows.Automation.Condition]::TrueCondition)) {
        try {
            if ($w.Current.Name -like "*hosted-compute-agent*" -or $w.Current.Name -like "*HostedComputeAgent*") {
                [Win32]::ShowWindow([IntPtr]$w.Current.NativeWindowHandle, 6) | Out-Null   # SW_MINIMIZE
            }
        } catch {}
    }
}

function StartApp([string]$exe, [string]$titlePart, [int]$timeout = 150) {
    $proc = Start-Process -FilePath $exe -WorkingDirectory (Split-Path $exe) -PassThru
    $sw = [Diagnostics.Stopwatch]::StartNew()
    $info = $null
    $shotDone = $false
    while ($sw.Elapsed.TotalSeconds -lt $timeout) {
        if ($proc.HasExited) { throw "Процесс завершился с кодом $($proc.ExitCode)" }
        # Информационное окно о встроенной БД (если SQL Server не найден)
        $dlg = FindDialog $proc 1
        if ($dlg) {
            $info = DialogText $dlg
            if (-not $shotDone) { [Win32]::SetForegroundWindow($dlg) | Out-Null; Shot "startup-dialog"; $shotDone = $true }
            AnswerDialog $dlg @("OK", "ОК") | Out-Null
        }
        $proc.Refresh()
        if ($proc.MainWindowHandle -ne [IntPtr]::Zero -and $proc.MainWindowTitle -like "*$titlePart*") {
            $win = $AE::FromHandle($proc.MainWindowHandle)
            try {
                $wp = $win.GetCurrentPattern([System.Windows.Automation.WindowPattern]::Pattern)
                $wp.SetWindowVisualState([System.Windows.Automation.WindowVisualState]::Maximized)
            } catch {}
            $script:FrontHwnd = $proc.MainWindowHandle
            [Win32]::SetForegroundWindow($proc.MainWindowHandle) | Out-Null
            Start-Sleep -Seconds 2
            Log ("  запуск за {0:N1} с, заголовок: {1}" -f $sw.Elapsed.TotalSeconds, $proc.MainWindowTitle)
            if ($info) { Log "  сообщение при запуске: $info" }
            return @{ Proc = $proc; Win = $win; Info = $info; Seconds = $sw.Elapsed.TotalSeconds }
        }
        Start-Sleep -Milliseconds 500
    }
    throw "Главное окно не появилось за $timeout с"
}

function StopApp($app) {
    if ($app -and -not $app.Proc.HasExited) {
        $app.Proc.CloseMainWindow() | Out-Null
        Start-Sleep -Seconds 2
        $d = FindDialog $app.Proc 2
        if ($d) { AnswerDialog $d @("Yes", "Да", "OK") | Out-Null }
        if (-not $app.Proc.WaitForExit(8000)) { $app.Proc.Kill() }
    }
}

function SqlScalar([string]$db, [string]$sql) {
    $cn = New-Object System.Data.SqlClient.SqlConnection("Server=(localdb)\MSSQLLocalDB;Database=$db;Integrated Security=True;Connect Timeout=30")
    $cn.Open()
    try { $cmd = $cn.CreateCommand(); $cmd.CommandText = $sql; return $cmd.ExecuteScalar() } finally { $cn.Close() }
}


function Buttons($w, [string]$name) { @(FindAll $w (CondAnd (CondName $name) (CondType $CT::Button))) }
function Edits($w) { @(FindAll $w (CondType $CT::Edit)) }
function OkDialog($app, [string]$expect, [string]$what) {
    $dlg = FindDialog $app.Proc 10
    $text = if ($dlg) { DialogText $dlg } else { "" }
    Check ($dlg -and $text -like "*$expect*") "$what (сообщение: $text)"
    if ($dlg) { AnswerDialog $dlg @("OK") | Out-Null }
}

# =====================================================================
#  ПР №9 — простой магазин
# =====================================================================
function Test-Shop {
    Log ""; Log "=== ПР9: Магазин (простой) ==="
    $app = StartApp (Join-Path $Root "shop\Shop.exe") "Интернет-магазин"
    $w = $app.Win
    try {
        Must (FindButton $w "Добавить в корзину" 60) "товары" | Out-Null
        $add = Buttons $w "Добавить в корзину"
        Check ($add.Count -eq 6) "Страница товаров: 6 товаров с кнопкой (найдено $($add.Count))"
        Check (@(FindAll $w (CondType $CT::Image)).Count -ge 6) "У товаров есть картинки"
        Shot "shop-products"

        Click $add[0]; OkDialog $app "добавлен" "Наушники добавлены"
        Click $add[0]; OkDialog $app "добавлен" "Наушники ещё раз"
        Click $add[5]; OkDialog $app "добавлен" "Клавиатура добавлена"

        Click (FindButton $w "Корзина")
        Must (FindByName $w "Корзина" 10) "корзина" | Out-Null
        Start-Sleep -Seconds 1
        Check (TextExists $w "Итого: 7970 руб.") "Корзина: итого 2990×2 + 1990 = 7970"
        Check (@(FindAll $w (CondType $CT::DataItem)).Count -eq 2) "Корзина: 2 строки в таблице"
        Shot "shop-cart"

        $rows = @(FindAll $w (CondType $CT::DataItem))
        SelectItem $rows[1]
        Click (FindButton $w "Удалить выбранный")
        Check (TextExists $w "Итого: 5980 руб.") "Удаление из корзины: итого 5980"

        Click (FindButton $w "Оформить заказ")
        Must (FindButton $w "Заказать" 10) "оформление" | Out-Null
        Check (TextExists $w "Общая цена: 5980 руб.") "Оформление: общая цена 5980"
        Click (FindButton $w "Заказать"); OkDialog $app "Заполните все поля" "Пустые поля не принимаются"
        SetText (Must (Find $w (CondId "FullNameBox")) "ФИО") "Иванов Иван Иванович"
        SetText (Must (Find $w (CondId "EmailBox")) "Почта") "ivan@mail.ru"
        SetText (Must (Find $w (CondId "AddressBox")) "Адрес") "г. Москва, ул. Ленина, 1"
        Shot "shop-order"
        Click (FindButton $w "Заказать"); OkDialog $app "оформлен" "Заказ оформлен"
        Check ((Buttons $w "Добавить в корзину").Count -eq 6) "После заказа — возврат к товарам"

        Check ((SqlScalar "ShopDb" "SELECT COUNT(*) FROM Products") -eq 6) "БД: 6 товаров"
        Check ([int](SqlScalar "ShopDb" "SELECT TOP 1 Total FROM Orders ORDER BY Id DESC") -eq 5980) "БД: заказ на 5980 сохранён"
        Check ((SqlScalar "ShopDb" "SELECT COUNT(*) FROM OrderItems") -eq 1) "БД: товары заказа сохранены"
        Check ((SqlScalar "ShopDb" "SELECT COUNT(*) FROM CartItems") -eq 0) "БД: корзина очищена"
    }
    finally { StopApp $app }
}

# =====================================================================
#  ПР №10 — простой кинотеатр
# =====================================================================
function MovieTitles($w) {
    $titles = @("Звёздный рубеж", "Тайна старого маяка", "Кот в большом городе", "Северный ветер", "Код доступа", "Драконья долина")
    @(AllTexts $w | Where-Object { $titles -contains $_ })
}

function Test-Cinema {
    Log ""; Log "=== ПР10: Кинотеатр (простой) ==="
    $app = StartApp (Join-Path $Root "cinema\Cinema.exe") "Кинотеатр"
    $w = $app.Win
    try {
        Must (FindButton $w "Подробнее" 60) "фильмы" | Out-Null
        Check ((Buttons $w "Подробнее").Count -eq 6) "Главная: 6 фильмов сеткой"
        Check (TextExists $w "Рейтинг: 8.4") "Видно рейтинг"
        Check ([bool](AllTexts $w | Where-Object { $_ -like 'С *.*.20*' })) "Видно дату начала показа"
        Check (TextExists $w "Возраст: 12+") "Видно возрастной рейтинг"
        $t = @(MovieTitles $w)
        Check ($t[0] -eq "Драконья долина") "Сортировка по названию: первый «$($t[0])»"
        Shot "cinema-main"

        $search = Must (Find $w (CondId "SearchBox")) "поиск"
        Log "  поле поиска: $($search.Current.ClassName) / $($search.Current.AutomationId)"
        SetText $search "ветер"; Start-Sleep -Seconds 1
        Check ((Buttons $w "Подробнее").Count -eq 1 -and @(MovieTitles $w)[0] -eq "Северный ветер") "Поиск «ветер» (найдено фильмов: $((Buttons $w 'Подробнее').Count), текст поля: $($search.GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern).Current.Value))"
        try { SetText $search "" } catch { Log "  [info] очистка поиска: $($_.Exception.Message)" }
        Start-Sleep -Seconds 1

        # Сортировка: фокус на списке и стрелка вниз — выбирается «По рейтингу»
        $combo = Must (Find $w (CondId "SortBox")) "сортировка"
        $combo.SetFocus(); Start-Sleep -Milliseconds 500
        [System.Windows.Forms.SendKeys]::SendWait("{DOWN}"); Start-Sleep -Seconds 1
        $t = @(MovieTitles $w)
        Check ($t[0] -eq "Драконья долина" -and $t[1] -eq "Звёздный рубеж") "Сортировка по рейтингу: $($t[0]), $($t[1])"
        Shot "cinema-sort-rating"

        SetText $search "Звёздный"; Start-Sleep -Seconds 1
        Click (FindButton $w "Подробнее")
        Must (FindButton $w "Выбрать" 10) "страница фильма" | Out-Null
        Check (TextExists $w "Жанры: Фантастика, Приключения") "Фильм: жанры"
        Check (TextExists $w "Рейтинг: 8.4") "Фильм: рейтинг"
        Check ([bool](AllTexts $w | Where-Object { $_ -like "рейтинг зала *" })) "Сеансы: зал с рейтингом"
        Check ((Buttons $w "Выбрать").Count -gt 0) "Сеансы: список ($((Buttons $w 'Выбрать').Count))"
        Shot "cinema-movie"
        Click @(Buttons $w "Выбрать")[0]
        OkDialog $app "войдите" "Без входа выбрать сеанс нельзя"
        Check ([bool](FindButton $w "Войти" 10)) "Открылась страница входа"

        Click (FindButton $w "Регистрация")
        Must (FindButton $w "Зарегистрироваться" 10) "регистрация" | Out-Null
        SetText (Find $w (CondId "LoginBox")) "ivan"
        SetText (Find $w (CondId "NameBox")) "Иван"
        SetText (Find $w (CondId "EmailBox")) "ivan@mail.ru"
        SetText (Find $w (CondId "PasswordBox")) "1234"
        Shot "cinema-register"
        Click (FindButton $w "Зарегистрироваться"); OkDialog $app "успешно" "Регистрация"
        Check (TextExists $w "Вы вошли как: ivan" ) "После регистрации пользователь вошёл"

        SetText (Find $w (CondId "SearchBox")) "Звёздный"; Start-Sleep -Seconds 1
        Click (FindButton $w "Подробнее")
        Click (Must @(Buttons $w "Выбрать")[0] "сеанс")
        $cb = Must (FindByName $w "Скрыть занятые места" 10) "схема зала"
        $seats = @(FindAll $w (CondType $CT::Button) | Where-Object { $_.Current.Name -match '^\d+-\d+$' })
        $free = @($seats | Where-Object { $_.Current.IsEnabled })
        Check ($seats.Count -gt 0 -and $free.Count -lt $seats.Count) "Все места зала: $($seats.Count), свободных $($free.Count)"
        Shot "cinema-hall"
        Toggle $cb; Shot "cinema-hall-hidden"; Toggle $cb
        Click $free[0]
        $seatName = $free[0].Current.Name
        Check ([bool](AllTexts $w | Where-Object { $_ -like "Выбрано: ряд *" })) "Выбрано место $seatName"
        Click (FindButton $w "Оформить билет")
        Must (FindButton $w "Подтвердить" 10) "оформление билета" | Out-Null
        $texts = AllTexts $w
        foreach ($p in @("Фильм: Звёздный рубеж", "Зал: *", "Дата: *", "Время: *", "Место: ряд *", "Цена: *")) {
            Check ([bool]($texts | Where-Object { $_ -like $p })) "Оформление: «$p»"
        }
        Shot "cinema-ticket"
        Click (FindButton $w "Подтвердить"); OkDialog $app "оформлен" "Билет оформлен"
        Check ([bool](FindButton $w "Подробнее" 10)) "После подтверждения — главная страница"

        Click (FindButton $w "Личная страница")
        Must (FindByName $w "Мои билеты:" 10) "личная страница" | Out-Null
        Check (TextExists $w "Логин: ivan") "Личная страница: логин"
        Check (TextExists $w "Почта: ivan@mail.ru") "Личная страница: почта"
        Check (@(FindAll $w (CondType $CT::DataItem)).Count -eq 1) "Личная страница: 1 билет"
        Shot "cinema-profile"

        Click (FindButton $w "Выход")
        Click (Must (FindButton $w "Вход" 10) "кнопка Вход")
        SetText (Find $w (CondId "LoginBox")) "ivan"
        SetText (Find $w (CondId "PasswordBox")) "0000"
        Click (FindButton $w "Войти"); OkDialog $app "Неверный" "Неверный пароль отклонён"
        SetText (Find $w (CondId "PasswordBox")) "1234"
        Click (FindButton $w "Войти")
        Check ([bool](FindByName $w "Вы вошли как: ivan" 10)) "Вход по логину и паролю"

        Check ((SqlScalar "CinemaDb" "SELECT COUNT(*) FROM Tickets t JOIN Users u ON u.Id = t.UserId WHERE u.Login = 'ivan'") -eq 1) "БД: билет пользователя сохранён"
        Check ((SqlScalar "CinemaDb" "SELECT LEN(Password) FROM Users WHERE Login = 'ivan'") -eq 64) "БД: пароль хранится хэшем"
    }
    finally { StopApp $app }
}

# =====================================================================
#  ПР №11 — «Собери сам»
# =====================================================================
function ListTexts($w, [string]$id) {
    $list = Find $w (CondId $id)
    @(FindAll $list (CondType $CT::ListItem) | ForEach-Object { $_.Current.Name })
}
function ChoosePart($w, [string]$search) {
    Click (Must (FindButton $w "Добавить комплектующее" 10) "Добавить комплектующее")
    $box = Must (Find $w (CondId "SearchBox") 10) "поиск"
    SetText $box $search; Start-Sleep -Milliseconds 800
    $buttons = @(Buttons $w "Выбрать")
    if ($buttons.Count -ne 1) { Log "  [warn] по «$search» найдено $($buttons.Count)" }
    Click $buttons[0]
    Must (FindButton $w "Сохранить сборку" 10) "страница сборки" | Out-Null
}
function Test-Builder {
    Log ""; Log "=== ПР11: Собери сам ==="
    $app = StartApp (Join-Path $Root "builder\BuilderPC.exe") "Собери сам"
    $w = $app.Win
    try {
        Must (FindButton $w "Сохранить сборку" 30) "страница сборки" | Out-Null
        Check ((Find $w (CondId "TotalText")).Current.Name -eq "0 руб.") "Пустая сборка: цена 0 руб."
        Check ((ListTexts $w "ProblemsList") -contains "Не выбрано: процессор") "Пустая сборка: «Не выбрано: процессор»"

        # Страница выбора: поиск и фильтры
        Click (FindButton $w "Добавить комплектующее")
        Must (Find $w (CondId "SearchBox") 10) "страница выбора" | Out-Null
        Start-Sleep -Seconds 2
        Check ((Buttons $w "Выбрать").Count -ge 8) "Страница выбора: список комплектующих загружен (видно строк: $((Buttons $w Выбрать).Count))"
        Start-Sleep -Seconds 4   # картинки загружаются из интернета
        Shot "builder-select"
        SetText (Find $w (CondId "SearchBox")) "ryzen"; Start-Sleep -Milliseconds 800
        Check ((Buttons $w "Выбрать").Count -eq 2) "Поиск «ryzen»: 2 процессора"
        SetText (Find $w (CondId "SearchBox")) ""; Start-Sleep -Milliseconds 800
        $m = Find $w (CondId "ManufacturerBox"); $m.SetFocus(); Start-Sleep -Milliseconds 300
        $before = (Buttons $w "Выбрать").Count
        [System.Windows.Forms.SendKeys]::SendWait("{DOWN}"); Start-Sleep -Milliseconds 800
        $after = (Buttons $w "Выбрать").Count
        Check ($after -gt 0 -and $after -lt $before) "Фильтр по производителю: $after из $before"
        Shot "builder-filter"
        [System.Windows.Forms.SendKeys]::SendWait("{HOME}"); Start-Sleep -Milliseconds 500
        $t = Find $w (CondId "TypeBox"); $t.SetFocus(); Start-Sleep -Milliseconds 300
        [System.Windows.Forms.SendKeys]::SendWait("{DOWN}"); Start-Sleep -Milliseconds 800
        Check ((Buttons $w "Выбрать").Count -eq 3) "Фильтр по типу «Процессор»: 3"
        Click (FindButton $w "Назад к сборке")

        # Несовместимая сборка
        foreach ($p in @("i5-14600K", "B650", "Fury", "CH160", "4090", "GX-750", "AK400", "990 PRO")) { ChoosePart $w $p }
        $problems = ListTexts $w "ProblemsList"
        Log ("  проблемы: " + ($problems -join " | "))
        Check ([bool]($problems | Where-Object { $_ -like "Сокет процессора*" })) "Совместимость: сокет процессора и платы"
        Check ([bool]($problems | Where-Object { $_ -like "*не помещается*" })) "Совместимость: форм-фактор платы и корпуса"
        Check ([bool]($problems | Where-Object { $_ -like "*поддерживает DDR5, а выбрана память DDR4*" })) "Совместимость: тип памяти"
        Check ([bool]($problems | Where-Object { $_ -like "Блок питания 750 Вт слабый*" })) "Совместимость: мощность блока питания"
        Check ([bool](AllTexts $w | Where-Object { $_ -like "Сокет LGA1700*" })) "Характеристики видны в сборке"
        Shot "builder-incompatible"
        SetText (Find $w (CondId "NameBox")) "Тест"; SetText (Find $w (CondId "AuthorBox")) "Автотест"
        Click (FindButton $w "Сохранить сборку"); OkDialog $app "нельзя сохранить" "Несовместимую сборку сохранить нельзя"

        # Заменяем на совместимые
        foreach ($p in @("7600", "Vengeance", "H5 Flow", "7800 XT")) { ChoosePart $w $p }
        Check ((ListTexts $w "ProblemsList") -contains "Все комплектующие совместимы") "После замены: все совместимо"
        Check ((Find $w (CondId "TotalText")).Current.Name -eq "239493 руб.") "Цена сборки 239493 руб. ($((Find $w (CondId 'TotalText')).Current.Name))"
        Check (@(FindAll (Find $w (CondId "PartsGrid")) (CondType $CT::DataItem)).Count -eq 8) "В сборке 8 комплектующих"
        Shot "builder-compatible"
        SetText (Find $w (CondId "NameBox")) "Игровой ПК"; SetText (Find $w (CondId "AuthorBox")) "Иван"
        Click (FindButton $w "Сохранить сборку"); OkDialog $app "сохранена" "Сборка сохранена"

        # Сохранённые сборки
        Click (FindButton $w "Сохранённые сборки")
        $grid = Must (Find $w (CondId "AssembliesGrid") 10) "список сборок"
        Start-Sleep -Seconds 1
        $rows = @(FindAll $grid (CondType $CT::DataItem))
        Check ($rows.Count -eq 6) "Сохранённые сборки: 6 (5 из скрипта + новая)"
        SelectItem $rows[$rows.Count - 1]; Start-Sleep -Seconds 1
        Check (@(FindAll (Find $w (CondId "PartsGrid")) (CondType $CT::DataItem)).Count -eq 8) "Состав сборки: 8 комплектующих"
        Check ((Find $w (CondId "TotalText")).Current.Name -eq "Цена сборки: 239493 руб.") "Цена сохранённой сборки"
        Shot "builder-saved"

        Check ((SqlScalar "BuilderPC" "SELECT COUNT(*) FROM [assembly`$]") -eq 6) "БД: 6 сборок"
        Check ((SqlScalar "BuilderPC" "SELECT COUNT(*) FROM [partassembly`$] pa JOIN [assembly`$] a ON a.id = pa.assemblyid WHERE a.name = N'Игровой ПК' AND a.author = N'Иван'") -eq 8) "БД: 8 комплектующих новой сборки"
    }
    finally { StopApp $app }
}

# =====================================================================
#  ПР №12 — Roguelike
# =====================================================================
function Test-Roguelike {
    Log ""; Log "=== ПР12: Подземелье C# ==="
    $app = StartApp (Join-Path $Root "rogue\Roguelike.exe") "Подземелье"
    $w = $app.Win
    try {
        $start = Must (FindButton $w "Начать игру" 15) "меню"
        Check (TextExists $w "Подземелье C#") "Меню: название игры"
        Shot "rogue-menu"
        Click $start
        Must (FindButton $w "Атака" 10) "страница игры" | Out-Null
        Check ((Find $w (CondId "FloorText")).Current.Name -eq "Этаж: 1") "Игра началась с этажа 1"
        Check ([bool](Find $w (CondId "HpBar"))) "Есть полоска здоровья"
        Check ([bool](Find $w (CondId "WeaponText")) -and [bool](Find $w (CondId "ArmorText"))) "Видно оружие и доспех"

        $shotBattle = $false; $shotChest = $false; $shotBoss = $false; $maxFloor = 1; $actions = 0; $took = 0; $defends = 0
        while ($actions -lt 400) {
            $actions++
            if ($app.Proc.HasExited) { throw "Программа закрылась (код $($app.Proc.ExitCode))" }
            if (FindButton $w "Начать заново" 1) { break }
            $floorEl = Find $w (CondId "FloorText") 2
            if (-not $floorEl) { Start-Sleep -Milliseconds 300; continue }
            $floor = [int]($floorEl.Current.Name -replace '\D', '')
            if ($floor -gt $maxFloor) { $maxFloor = $floor }
            $attack = FindButton $w "Атака" 1
            $take = FindButton $w "Взять" 1
            if ($attack -and $attack.Current.IsEnabled) {
                if (-not $shotBattle) { Shot "rogue-battle"; $shotBattle = $true }
                if (-not $shotBoss -and $floor % 10 -eq 0) { Shot "rogue-boss"; $shotBoss = $true }
                if ($actions % 4 -eq 0) { Click (FindButton $w "Защита"); $defends++ } else { Click $attack }
            }
            elseif ($take) {
                if (-not $shotChest) { Shot "rogue-chest"; $shotChest = $true }
                Click $take; $took++
            }
            else {
                $next = FindButton $w "Дальше" 1
                if ($next -and $next.Current.IsEnabled) { Click $next }
            }
        }
        Log "  ходов: $actions, максимальный этаж: $maxFloor, взято предметов: $took, защит: $defends"
        Check ($maxFloor -ge 2) "Этажи сменяются (дошли до $maxFloor)"
        Check ($shotBattle) "Был бой с врагами"

        $restart = FindButton $w "Начать заново" 15
        Check ([bool]$restart) "Герой погиб → страница окончания игры"
        Check (TextExists $w "Вы погибли") "Сообщение «Вы погибли»"
        Shot "rogue-gameover"
        Click $restart
        Check ((Find $w (CondId "FloorText") 10).Current.Name -eq "Этаж: 1") "«Начать заново» — новая игра с этажа 1"
        Check (@(FindAll (Find $w (CondId "LogList")) (CondType $CT::ListItem)).Count -ge 2) "Журнал событий заполняется"
        Shot "rogue-restart"
    }
    finally { StopApp $app }
}

function FindWindow($app, [string]$title, [int]$timeout = 10) {
    $c = CondAnd (New-Object System.Windows.Automation.PropertyCondition($AE::ProcessIdProperty, $app.Proc.Id)) (CondName $title)
    $sw = [Diagnostics.Stopwatch]::StartNew()
    do {
        $e = $AE::RootElement.FindFirst($TS::Children, $c)
        if ($e) { Start-Sleep -Milliseconds 500; return $e }
        Start-Sleep -Milliseconds 300
    } while ($sw.Elapsed.TotalSeconds -lt $timeout)
    return $null
}
function YesDialog($app, [string]$expect, [string]$what) {
    $dlg = FindDialog $app.Proc 10
    $text = if ($dlg) { DialogText $dlg } else { "" }
    Check ($dlg -and $text -like "*$expect*") "$what (вопрос: $text)"
    if ($dlg) { AnswerDialog $dlg @("Yes") | Out-Null }
}
function Rows($el) { @(FindAll $el (CondType $CT::DataItem)) }
function GridRows($w, [string]$id) { Rows (Find $w (CondId $id) 10) }
function ComboDown($w, [string]$id, [int]$times = 1) {
    $cb = Must (Find $w (CondId $id) 10) $id
    $cb.SetFocus(); Start-Sleep -Milliseconds 300
    for ($i = 0; $i -lt $times; $i++) { [System.Windows.Forms.SendKeys]::SendWait("{DOWN}"); Start-Sleep -Milliseconds 300 }
    Start-Sleep -Milliseconds 600
}
function SalonLogin($app, $w, [string]$login, [string]$password) {
    $logout = FindButton $w "Выход" 1
    if ($logout) { Click $logout; Start-Sleep -Seconds 1 }
    Click (Must (FindButton $w "Вход" 10) "Вход")
    SetText (Must (Find $w (CondId "LoginBox") 10) "логин") $login
    SetText (Must (Find $w (CondId "PasswordBox") 10) "пароль") $password
    Click (FindButton $w "Войти")
    Start-Sleep -Seconds 1
}
function SalonSql([string]$sql) { SqlScalar "BeautySalonDb" $sql }

function Test-Salon {
    Log ""; Log "=== ПР13: Космическая ложа ==="
    $app = StartApp (Join-Path $Root "salon\BeautySalon.exe") "Космическая ложа"
    $w = $app.Win
    try {
        Must (Find $w (CondId "ServicesList") 60) "главная страница" | Out-Null
        $services = @(FindAll (Find $w (CondId "ServicesList")) (CondType $CT::ListItem))
        Check ($services.Count -eq 6) "Главная: 6 типов услуг ($($services.Count))"
        $masters = @(FindAll (Find $w (CondId "MastersList")) (CondType $CT::ListItem))
        Check ($masters.Count -eq 3) "Главная: 3 мастера ($($masters.Count))"
        Check ((FindButton $w "Назад" 2) -ne $null) "Есть кнопка «Назад»"
        Check ((FindButton $w "Вход" 2) -ne $null -and (FindButton $w "Товары" 2) -ne $null) "Есть кнопки «Вход» и «Товары»"
        Check ($null -eq (FindButton $w "Аккаунт" 1)) "Без входа кнопки «Аккаунт» нет"
        Shot "salon-main"

        SelectItem (Must (Find $w (CondAnd (CondName "Маникюр") (CondType $CT::ListItem))) "услуга Маникюр")
        Start-Sleep -Seconds 1
        $masters = @(FindAll (Find $w (CondId "MastersList")) (CondType $CT::ListItem))
        Check ($masters.Count -eq 2) "Фильтр по услуге «Маникюр»: 2 мастера ($($masters.Count))"
        SelectItem (Must (Find $w (CondAnd (CondName "Мария Лунина") (CondType $CT::ListItem))) "мастер")
        Click (FindButton $w "Показать записи")
        $sign = @(Buttons $w "Записаться")
        Check ($sign.Count -gt 10) "Страница записей: свободное время мастера ($($sign.Count))"
        Check ([bool](Find $w (CondId "DatePick") 5)) "Есть выбор даты"
        Shot "salon-records"
        Click $sign[0]
        OkDialog $app "войдите" "Без входа записаться нельзя"
        Check ([bool](Find $w (CondId "LoginBox") 10)) "Открылась страница входа"

        SetText (Find $w (CondId "LoginBox")) "client"
        SetText (Find $w (CondId "PasswordBox")) "wrong"
        Click (FindButton $w "Войти"); OkDialog $app "Неверный" "Неверный пароль отклонён"
        SetText (Find $w (CondId "PasswordBox")) "client123"
        Click (FindButton $w "Войти")
        Start-Sleep -Seconds 1
        Check (TextExists $w "Ольга Иванова (Клиент)") "Вход клиентом"
        Check ((FindButton $w "Аккаунт" 5) -ne $null) "После входа появилась кнопка «Аккаунт»"

        SelectItem (Must (Find $w (CondAnd (CondName "Маникюр") (CondType $CT::ListItem))) "услуга")
        Start-Sleep -Seconds 1
        SelectItem (Must (Find $w (CondAnd (CondName "Мария Лунина") (CondType $CT::ListItem))) "мастер")
        Click (FindButton $w "Показать записи")
        $sign = @(Buttons $w "Записаться")
        Click $sign[0]
        Must (Find $w (CondId "CommentBox") 10) "страница записи" | Out-Null
        SetText (Find $w (CondId "CommentBox")) "Первый раз у вас"
        Shot "salon-appointment"
        Click (FindButton $w "Записаться")
        YesDialog $app "точно" "Подтверждение записи"
        OkDialog $app "записаны" "Запись оформлена"
        Check ((SalonSql "SELECT COUNT(*) FROM Appointments a JOIN Users u ON u.Id = a.ClientId WHERE u.Login = 'client' AND a.Status = N'Записан'") -eq 3) "БД: у клиента 3 активные записи"
        Check ((SalonSql "SELECT COUNT(*) FROM Appointments WHERE Comment = N'Первый раз у вас'") -eq 1) "БД: комментарий сохранён"

        Click (FindButton $w "Аккаунт")
        Must (Find $w (CondId "AppointmentsGrid") 10) "аккаунт" | Out-Null
        Start-Sleep -Seconds 1
        Check ((GridRows $w "AppointmentsGrid").Count -eq 4) "Аккаунт: 4 записи в истории ($((GridRows $w 'AppointmentsGrid').Count))"
        Check (TextExists $w "Выполнена") "Аккаунт: есть выполненная запись"
        Shot "salon-account"

        Click (FindButton $w "Товары")
        Must (Find $w (CondId "SearchBox") 10) "товары" | Out-Null
        Start-Sleep -Seconds 1
        Check ((Buttons $w "В корзину").Count -eq 12) "Товары: 12 карточек ($((Buttons $w 'В корзину').Count))"
        Shot "salon-products"
        $search = Find $w (CondId "SearchBox")
        SetText $search "помада"; Start-Sleep -Milliseconds 800
        Check ((Buttons $w "В корзину").Count -eq 2) "Поиск «помада»: 2 товара"
        SetText $search "крем для лица"; Start-Sleep -Milliseconds 800
        Check ((Buttons $w "В корзину").Count -eq 1) "Поиск «крем для лица»: 1 товар"
        Click (FindButton $w "Подробнее")
        $pw = FindWindow $app "Информация о товаре"
        Check ([bool]$pw) "Товар открылся в новом окне"
        if ($pw) {
            Check (TextExists $pw "Цена: 1161 руб.") "В окне товара цена со скидкой 10%"
            Shot "salon-product-window"
            Click (FindButton $pw "Закрыть")
        }
        Click (FindButton $w "В корзину"); OkDialog $app "добавлен" "Товар добавлен в корзину"
        Click (FindButton $w "В корзину"); OkDialog $app "добавлен" "Товар добавлен ещё раз"
        SetText $search ""; Start-Sleep -Milliseconds 800
        ComboDown $w "SortBox" 1
        Check ((Buttons $w "В корзину").Count -eq 12) "Сортировка по оценке не теряет товары"

        Click (FindButton $w "Корзина")
        Must (Find $w (CondId "CartList") 10) "корзина" | Out-Null
        Start-Sleep -Seconds 1
        Check (TextExists $w "Итого: 2322 руб.") "Корзина: 2 × 1161 = 2322"
        Click (FindButton $w "+"); Start-Sleep -Milliseconds 500
        Check (TextExists $w "Итого: 3483 руб.") "Кнопка «+»: 3483"
        Click (FindButton $w "-"); Start-Sleep -Milliseconds 500
        Check (TextExists $w "Итого: 2322 руб.") "Кнопка «-»: 2322"
        Shot "salon-cart"
        Click (FindButton $w "Оформить заказ")
        $ow = FindWindow $app "Оформление заказа"
        Check ([bool]$ow) "Заказ оформляется в новом окне"
        if ($ow) {
            Shot "salon-order-window"
            Click (FindButton $ow "Заказать")
            OkDialog $app "оформлен" "Заказ оформлен"
        }
        Start-Sleep -Seconds 1
        Check ((SalonSql "SELECT COUNT(*) FROM Orders") -eq 1) "БД: заказ сохранён"
        Check ([int](SalonSql "SELECT Total FROM Orders") -eq 2322) "БД: сумма заказа 2322"
        Check ((SalonSql "SELECT COUNT(*) FROM CartItems") -eq 0) "БД: корзина очищена"
        Check ((SalonSql "SELECT COUNT(*) FROM Orders WHERE DeliveryDate <= DATEADD(day, 7, CAST(GETDATE() AS date))") -eq 1) "БД: день получения не позже чем через 7 дней"

        SalonLogin $app $w "master1" "master123"
        Check (TextExists $w "Анна Королёва (Мастер)") "Вход мастером"
        Check ($null -eq (FindButton $w "Аккаунт" 1)) "У мастера нет страницы клиента"
        Click (FindButton $w "Страница мастера")
        Must (Find $w (CondId "AppointmentsGrid") 10) "страница мастера" | Out-Null
        Start-Sleep -Seconds 1
        Check ((GridRows $w "AppointmentsGrid").Count -eq 2) "Мастер видит свои записи: 2"
        Shot "salon-master"
        Click (FindButton $w "Сохранить услуги"); OkDialog $app "сохранён" "Список услуг мастера сохранён"
        Check ((SalonSql "SELECT COUNT(*) FROM MasterServices ms JOIN Users u ON u.Id = ms.MasterId WHERE u.Login = 'master1'") -eq 3) "БД: у мастера 3 услуги"
        $details = @(Buttons $w "Подробнее")
        Click $details[$details.Count - 1]
        Must (FindButton $w "Завершить запись" 10) "подробности записи" | Out-Null
        Check (TextExists $w "Клиент: Ольга Иванова") "Подробности: ФИО клиента"
        Check (TextExists $w "Телефон: 89991112233") "Подробности: телефон клиента"
        Check (TextExists $w "Услуга: Стрижка") "Подробности: услуга"
        Shot "salon-record"
        Click (FindButton $w "Завершить запись"); OkDialog $app "завершена" "Запись завершена"
        Check ((SalonSql "SELECT COUNT(*) FROM Appointments WHERE Status = N'Выполнена'") -eq 2) "БД: две выполненные записи"

        SalonLogin $app $w "manager" "manager123"
        Check (TextExists $w "Светлана Менеджерова (Менеджер)") "Вход менеджером"
        Click (FindButton $w "Страница менеджера")
        $frame = Must (Find $w (CondId "ListFrame") 10) "список менеджера"
        Must (Find $w (CondId "AppointmentsGrid") 10) "записи менеджера" | Out-Null
        Start-Sleep -Seconds 1
        $rows = GridRows $w "AppointmentsGrid"
        Check ($rows.Count -eq 3) "Менеджер: 3 активные записи ($($rows.Count))"
        Shot "salon-manager-appointments"
        SelectItem $rows[0]
        Click (FindButton $frame "Отменить запись")
        YesDialog $app "Отменить" "Подтверждение отмены"
        Start-Sleep -Seconds 1
        Check ((SalonSql "SELECT COUNT(*) FROM Appointments WHERE Status = N'Отменена'") -eq 1) "БД: запись отменена"
        $rows = GridRows $w "AppointmentsGrid"
        Check ($rows.Count -eq 2) "После отмены осталось 2 записи"
        SelectItem $rows[0]
        Click (FindButton $frame "Перенести запись")
        $mw = FindWindow $app "Перенести запись"
        Check ([bool]$mw) "Перенос записи в новом окне"
        if ($mw) {
            $slots = @(FindAll $mw (CondType $CT::ListItem))
            SelectItem $slots[0]
            Click (FindButton $mw "Перенести")
            OkDialog $app "перенесена" "Запись перенесена"
        }
        Check ((SalonSql "SELECT COUNT(*) FROM Appointments WHERE Status = N'Записан'") -eq 2) "БД: активных записей по-прежнему 2"

        ComboDown $w "StatusBox" -1
        $cb = Find $w (CondId "StatusBox"); $cb.SetFocus(); [System.Windows.Forms.SendKeys]::SendWait("{UP}"); Start-Sleep -Seconds 1
        $rows = GridRows $w "AppointmentsGrid"
        Check ($rows.Count -gt 50) "Фильтр «Свободна»: свободное время ($($rows.Count))"
        SelectItem $rows[0]
        Click (FindButton $frame "Записать клиента")
        $bw = FindWindow $app "Записать клиента"
        Check ([bool]$bw) "Запись клиента в новом окне"
        if ($bw) {
            SetText (Find $bw (CondId "SearchBox")) "Иван"; Start-Sleep -Milliseconds 800
            $clients = @(FindAll $bw (CondType $CT::ListItem))
            Check ($clients.Count -eq 1) "Поиск клиента по ФИО «Иван»: найден 1"
            SelectItem $clients[0]
            Shot "salon-book-client"
            Click (FindButton $bw "Записать")
            OkDialog $app "записан" "Клиент записан"
        }
        Check ((SalonSql "SELECT COUNT(*) FROM Appointments WHERE Status = N'Записан'") -eq 3) "БД: снова 3 активные записи"

        Click (FindButton $frame "Заказы")
        Must (Find $w (CondId "OrdersGrid") 10) "заказы" | Out-Null
        Start-Sleep -Seconds 1
        $orders = GridRows $w "OrdersGrid"
        Check ($orders.Count -eq 1) "Менеджер видит заказ клиента"
        Shot "salon-manager-orders"
        SelectItem $orders[0]
        Click (FindButton $frame "Заказ выдан")
        Start-Sleep -Seconds 1
        Check ((SalonSql "SELECT COUNT(*) FROM Orders WHERE Status = N'Выдан'") -eq 1) "БД: заказ выдан"

        Click (FindButton $frame "Товары")
        Must (Find $w (CondId "ProductsGrid") 10) "товары менеджера" | Out-Null
        Start-Sleep -Seconds 1
        $products = GridRows $w "ProductsGrid"
        Check ($products.Count -eq 12) "Менеджер: 12 товаров в списке"
        Shot "salon-manager-products"
        SelectItem $products[0]
        Click (FindButton $frame "Заморозить / разморозить"); Start-Sleep -Seconds 1
        Check ((SalonSql "SELECT COUNT(*) FROM Products WHERE IsFrozen = 1") -eq 1) "БД: товар заморожен"
        SelectItem (GridRows $w "ProductsGrid")[0]
        Click (FindButton $frame "Заморозить / разморозить"); Start-Sleep -Seconds 1
        Check ((SalonSql "SELECT COUNT(*) FROM Products WHERE IsFrozen = 1") -eq 0) "БД: товар разморожен"
        SelectItem (GridRows $w "ProductsGrid")[0]
        Click (FindButton $frame "Скидка")
        $iw = FindWindow $app "Ввод"
        Check ([bool]$iw) "Скидка вводится в окне"
        if ($iw) { SetText (Find $iw (CondId "InputBox")) "50"; Click (FindButton $iw "Сохранить") }
        Start-Sleep -Seconds 1
        Check ((SalonSql "SELECT COUNT(*) FROM Products WHERE Discount = 50") -eq 1) "БД: скидка 50% установлена"
        Click (FindButton $frame "Добавить")
        $pe = FindWindow $app "Новый товар"
        Check ([bool]$pe) "Новый товар добавляется в окне"
        if ($pe) {
            SetText (Find $pe (CondId "NameBox")) "Тестовая помада"
            SetText (Find $pe (CondId "PriceBox")) "500"
            Shot "salon-product-edit"
            Click (FindButton $pe "Сохранить")
        }
        Start-Sleep -Seconds 1
        Check ((SalonSql "SELECT COUNT(*) FROM Products") -eq 13) "БД: добавлен 13-й товар"
        Check ((GridRows $w "ProductsGrid").Count -eq 13) "В списке 13 товаров"

        Click (FindButton $frame "Производители")
        Must (Find $w (CondId "ManufacturersGrid") 10) "производители" | Out-Null
        Click (FindButton $frame "Добавить")
        $iw = FindWindow $app "Ввод"
        if ($iw) { SetText (Find $iw (CondId "InputBox")) "Тест Бренд"; Click (FindButton $iw "Сохранить") }
        Start-Sleep -Seconds 1
        Check ((SalonSql "SELECT COUNT(*) FROM Manufacturers") -eq 5) "БД: добавлен производитель"

        Click (FindButton $frame "Типы товаров")
        Must (Find $w (CondId "TypesGrid") 10) "типы" | Out-Null
        Click (FindButton $frame "Добавить")
        $iw = FindWindow $app "Ввод"
        if ($iw) { SetText (Find $iw (CondId "InputBox")) "Тест Тип"; Click (FindButton $iw "Сохранить") }
        Start-Sleep -Seconds 1
        Check ((SalonSql "SELECT COUNT(*) FROM ProductTypes") -eq 5) "БД: добавлен тип товара"

        Click (FindButton $frame "Услуги")
        Must (Find $w (CondId "ServicesGrid") 10) "услуги" | Out-Null
        Click (FindButton $frame "Добавить")
        $iw = FindWindow $app "Ввод"
        if ($iw) { SetText (Find $iw (CondId "InputBox")) "Тест Услуга"; Click (FindButton $iw "Сохранить") }
        $iw = FindWindow $app "Ввод"
        if ($iw) { SetText (Find $iw (CondId "InputBox")) "1000"; Click (FindButton $iw "Сохранить") }
        Start-Sleep -Seconds 1
        Check ((SalonSql "SELECT COUNT(*) FROM ServiceTypes WHERE Name = N'Тест Услуга' AND Price = 1000") -eq 1) "БД: добавлена услуга"
        Shot "salon-manager-services"

        Click (FindButton $w "Выход")
        Click (FindButton $w "Регистрация")
        SetText (Must (Find $w (CondId "FullNameBox") 10) "ФИО") "Тест Регистрация"
        SetText (Find $w (CondId "PhoneBox")) "89990009900"
        SetText (Find $w (CondId "LoginBox")) "reg1"
        SetText (Find $w (CondId "PasswordBox")) "1234"
        Shot "salon-register"
        Click (FindButton $w "Зарегистрироваться"); OkDialog $app "успешно" "Регистрация"
        Start-Sleep -Seconds 1
        Check ((SalonSql "SELECT COUNT(*) FROM Users u JOIN Roles r ON r.Id = u.RoleId WHERE u.Login = 'reg1' AND r.Name = N'Клиент'") -eq 1) "БД: зарегистрирован клиент"

        SalonLogin $app $w "admin" "admin123"
        Check (TextExists $w "Администратор Системы (Администратор)") "Вход администратором"
        Click (FindButton $w "Страница админа")
        Must (Find $w (CondId "UsersGrid") 10) "страница админа" | Out-Null
        Start-Sleep -Seconds 1
        Check ((GridRows $w "UsersGrid").Count -eq 8) "Админ видит 8 пользователей"
        Shot "salon-admin"
        Click (FindButton $w "Добавить")
        $uw = FindWindow $app "Новый пользователь"
        Check ([bool]$uw) "Новый пользователь добавляется в окне"
        if ($uw) {
            SetText (Find $uw (CondId "LoginBox")) "newmaster"
            SetText (Find $uw (CondId "PasswordBox")) "1234"
            SetText (Find $uw (CondId "FullNameBox")) "Новый Мастер"
            SetText (Find $uw (CondId "PhoneBox")) "89990001122"
            Click (FindButton $uw "Сохранить")
        }
        Start-Sleep -Seconds 1
        Check ((SalonSql "SELECT COUNT(*) FROM Users") -eq 9) "БД: 9 пользователей"
        $rows = GridRows $w "UsersGrid"
        SelectItem $rows[$rows.Count - 1]
        Click (FindButton $w "Изменить (в том числе роль)")
        $uw = FindWindow $app "Пользователь"
        if ($uw) {
            ComboDown $uw "RoleBox" 1
            Click (FindButton $uw "Сохранить")
        }
        Start-Sleep -Seconds 1
        Check ((SalonSql "SELECT COUNT(*) FROM Users u JOIN Roles r ON r.Id = u.RoleId WHERE u.Login = 'newmaster' AND r.Name = N'Мастер'") -eq 1) "БД: роль пользователя изменена на «Мастер»"
        $rows = GridRows $w "UsersGrid"
        SelectItem $rows[$rows.Count - 1]
        Click (FindButton $w "Заморозить / разморозить"); Start-Sleep -Seconds 1
        Check ((SalonSql "SELECT COUNT(*) FROM Users WHERE IsFrozen = 1") -eq 1) "БД: пользователь заморожен"
        Shot "salon-admin-users"

        SalonLogin $app $w "newmaster" "1234"
        OkDialog $app "заморожен" "Замороженный пользователь не может войти"
        SalonLogin $app $w "admin" "admin123"
        Click (FindButton $w "Страница админа")
        Must (Find $w (CondId "UsersGrid") 10) "страница админа" | Out-Null
        Start-Sleep -Seconds 1
        $rows = GridRows $w "UsersGrid"
        SelectItem $rows[$rows.Count - 1]
        Click (FindButton $w "Удалить")
        YesDialog $app "Удалить" "Подтверждение удаления"
        Start-Sleep -Seconds 1
        Check ((SalonSql "SELECT COUNT(*) FROM Users") -eq 8) "БД: пользователь удалён"
    }
    finally { StopApp $app }
}

HideAgentConsole
foreach ($test in $Tests) {
    try { & $test }
    catch {
        Log "  [FAIL] $test прерван: $($_.Exception.Message)"
        $script:Failed++
        try { Shot "$test-error" } catch {}
    }
}

Log ""
Log ("ИТОГ: ошибок {0}" -f $script:Failed)
$script:Results | Out-File -FilePath (Join-Path $OutDir "results.txt") -Encoding utf8
if ($script:Failed -gt 0) { exit 1 }

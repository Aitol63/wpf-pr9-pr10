using System.Collections.ObjectModel;

namespace Roguelike.Logic
{
    // Журнал событий игры
    public class GameLog
    {
        // ObservableCollection сама сообщает окну, что добавилась запись
        public ObservableCollection<string> Messages { get; private set; }

        public GameLog()
        {
            Messages = new ObservableCollection<string>();
        }

        public void Add(string message)
        {
            Messages.Add(message);
        }
    }
}

namespace BuilderPC.Models
{
    public partial class Basepart
    {
        public string TypeName
        {
            get { return Parttype.RussianName; }
        }

        public string ManufacturerName
        {
            get { return Manufacturer.Name; }
        }

        public string ImageUrl
        {
            get
            {
                if (Image.EndsWith(".webp"))
                    return Image.Substring(0, Image.Length - 5);
                return Image;
            }
        }

        public string PriceText
        {
            get { return Price.ToString("0") + " руб."; }
        }

        public string Characteristics
        {
            get
            {
                if (Cpu != null)
                {
                    return "Сокет " + Cpu.Socket.Name + ", ядер: " + Cpu.Numberofcores +
                           ", частота " + Cpu.Basecorefrequency + "–" + Cpu.Maxcorefrequency + " ГГц" +
                           ", кэш L3 " + Cpu.Cachel3 + " МБ, TDP " + Cpu.Thermalpower + " Вт";
                }
                if (Gpu != null)
                {
                    string text = "Видеопамять " + Gpu.Videomemory + " ГБ, шина " + Gpu.Memorybus + " бит, частота " + Gpu.Chipfrequency + " МГц";
                    if (Gpu.Recommendpower != null)
                        text += ", нужен блок питания от " + Gpu.Recommendpower + " Вт";
                    return text;
                }
                if (Ram != null)
                {
                    return Ram.Memorytype.Name + ", " + Ram.Capacity + " ГБ (" + Ram.Count + " шт.), " +
                           Ram.Ghz + " МГц, тайминги " + Ram.Timings;
                }
                if (Motherboard != null)
                {
                    return "Сокет " + Motherboard.Socket.Name + ", " + Motherboard.Formfactor.Name +
                           ", память " + Motherboard.Memorytype.Name + ", слотов памяти: " + Motherboard.Memoryslots +
                           ", SATA: " + Motherboard.Sataports + ", USB: " + Motherboard.Usbports;
                }
                if (Case != null)
                {
                    var boards = Case.Boardformfactorcases.Select(b => b.Formfactor.Name);
                    return Case.Size.Name + ", платы: " + string.Join(", ", boards) + ", вентиляторов: " + Case.Fans;
                }
                if (Powersupply != null)
                {
                    return "Мощность " + Powersupply.Power + " Вт, " + Powersupply.Certification.Name;
                }
                if (Processorcooler != null)
                {
                    var sockets = Processorcooler.Socketprocessorcoolers.Select(s => s.Socket.Name);
                    return "Сокеты: " + string.Join(", ", sockets) + ", тепловых трубок: " + Processorcooler.Heatpipes +
                           ", шум " + Processorcooler.Noiselevel + " дБ";
                }
                if (Storagedevice != null)
                {
                    return Storagedevice.Storagedevicetype.Name + ", " + Storagedevice.Capacity + " ГБ, " +
                           Storagedevice.Storagedeviceinterface.Name;
                }
                return "";
            }
        }
    }
}

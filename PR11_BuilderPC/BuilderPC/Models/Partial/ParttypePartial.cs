namespace BuilderPC.Models
{
    // Дополнение к классу Parttype, который создал Entity Framework.
    // Лежит в отдельном файле, поэтому при обновлении классов из базы не пропадёт.
    public partial class Parttype
    {
        // Название типа на русском
        public string RussianName
        {
            get
            {
                if (Name == "CPU") return "Процессор";
                if (Name == "GPU") return "Видеокарта";
                if (Name == "RAM") return "Оперативная память";
                if (Name == "Motherboard") return "Материнская плата";
                if (Name == "Case") return "Корпус";
                if (Name == "PowerSupply") return "Блок питания";
                if (Name == "ProcessorCooler") return "Кулер процессора";
                if (Name == "StorageDevice") return "Накопитель";
                return Name;
            }
        }
    }
}

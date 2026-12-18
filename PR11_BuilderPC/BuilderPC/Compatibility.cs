using BuilderPC.Models;

namespace BuilderPC
{
    public static class Compatibility
    {
        public static List<string> Check(List<Basepart> parts)
        {
            var problems = new List<string>();

            Cpu cpu = null;
            Motherboard board = null;
            Ram ram = null;
            Case pcCase = null;
            Powersupply power = null;
            Processorcooler cooler = null;
            Gpu gpu = null;

            foreach (var part in parts)
            {
                if (part.Cpu != null) cpu = part.Cpu;
                if (part.Motherboard != null) board = part.Motherboard;
                if (part.Ram != null) ram = part.Ram;
                if (part.Case != null) pcCase = part.Case;
                if (part.Powersupply != null) power = part.Powersupply;
                if (part.Processorcooler != null) cooler = part.Processorcooler;
                if (part.Gpu != null) gpu = part.Gpu;
            }

            if (cpu != null && board != null && cpu.Socketid != board.Socketid)
            {
                problems.Add("Сокет процессора (" + cpu.Socket.Name + ") не подходит к материнской плате (" + board.Socket.Name + ")");
            }

            if (cpu != null && cooler != null && !cooler.Socketprocessorcoolers.Any(s => s.Socketid == cpu.Socketid))
            {
                problems.Add("Кулер не поддерживает сокет процессора (" + cpu.Socket.Name + ")");
            }

            if (board != null && cooler != null && !cooler.Socketprocessorcoolers.Any(s => s.Socketid == board.Socketid))
            {
                problems.Add("Кулер не поддерживает сокет материнской платы (" + board.Socket.Name + ")");
            }

            if (board != null && pcCase != null && !pcCase.Boardformfactorcases.Any(b => b.Formfactorid == board.Formfactorid))
            {
                problems.Add("Материнская плата " + board.Formfactor.Name + " не помещается в этот корпус");
            }

            if (board != null && ram != null && board.Memorytypeid != ram.Memorytypeid)
            {
                problems.Add("Материнская плата поддерживает " + board.Memorytype.Name + ", а выбрана память " + ram.Memorytype.Name);
            }

            if (power != null && gpu != null && gpu.Recommendpower != null && power.Power < gpu.Recommendpower)
            {
                problems.Add("Блок питания " + power.Power + " Вт слабый: видеокарте нужно от " + gpu.Recommendpower + " Вт");
            }

            return problems;
        }

        public static List<string> Missing(List<Basepart> parts)
        {
            var missing = new List<string>();
            string[] types = { "CPU", "Motherboard", "RAM", "GPU", "ProcessorCooler", "PowerSupply", "Case", "StorageDevice" };
            string[] names = { "процессор", "материнская плата", "оперативная память", "видеокарта", "кулер процессора", "блок питания", "корпус", "накопитель" };

            for (int i = 0; i < types.Length; i++)
            {
                if (!parts.Any(p => p.Parttype.Name == types[i]))
                {
                    missing.Add("Не выбрано: " + names[i]);
                }
            }
            return missing;
        }
    }
}

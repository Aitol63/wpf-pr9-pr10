using Microsoft.EntityFrameworkCore;

namespace BuilderPC.Models
{
    public partial class BuilderPcContext
    {
        public IQueryable<Basepart> PartsWithDetails()
        {
            return Baseparts
                .Include(p => p.Manufacturer)
                .Include(p => p.Parttype)
                .Include(p => p.Cpu).ThenInclude(c => c.Socket)
                .Include(p => p.Gpu)
                .Include(p => p.Ram).ThenInclude(r => r.Memorytype)
                .Include(p => p.Motherboard).ThenInclude(m => m.Socket)
                .Include(p => p.Motherboard).ThenInclude(m => m.Formfactor)
                .Include(p => p.Motherboard).ThenInclude(m => m.Memorytype)
                .Include(p => p.Case).ThenInclude(c => c.Size)
                .Include(p => p.Case).ThenInclude(c => c.Boardformfactorcases).ThenInclude(b => b.Formfactor)
                .Include(p => p.Powersupply).ThenInclude(s => s.Certification)
                .Include(p => p.Processorcooler).ThenInclude(c => c.Socketprocessorcoolers).ThenInclude(s => s.Socket)
                .Include(p => p.Storagedevice).ThenInclude(s => s.Storagedevicetype)
                .Include(p => p.Storagedevice).ThenInclude(s => s.Storagedeviceinterface);
        }
    }
}

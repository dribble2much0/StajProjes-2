using Core.Entities;
using Entities.Enums;

namespace Entities.Concrete
{
    public class Machine : BaseEntity
    {
        public string Name { get; set; }
        public MachineType MachineType { get; set; }
    }
}
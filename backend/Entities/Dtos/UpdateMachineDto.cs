using Entities.Enums;

namespace Entities.Dtos
{
    public class UpdateMachineDto
    {
        public string Name { get; set; }
        public MachineType MachineType { get; set; }
    }
}

using Core.Entities;
using Entities.Enums;

namespace Entities.Concrete
{
    public class QualityControl : BaseEntity
    {
        public Section Section { get; set; }
        public int OrderId { get; set; }
        public int WashingMachineId { get; set; }
        public int DryingMachineId { get; set; }
        public int SqueezingMachineId { get; set; }
        public int MachinistUserId { get; set; }
        public int SectionManagerUserId { get; set; }
        public int TotalProductCount { get; set; }
        public string TarpaulinNumber { get; set; }
        public Shift Shift { get; set; }

        // These are filled when the control is finished
        public int? DurationSeconds { get; set; }
        public string Evaluation { get; set; }
        public FinishType? FinishType { get; set; }
        public ControlResult? Result { get; set; }
    }
}
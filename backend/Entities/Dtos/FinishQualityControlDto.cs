using Entities.Enums;

namespace Entities.Dtos
{
    public class FinishQualityControlDto
    {
        public FinishType FinishType { get; set; }
        public string Evaluation { get; set; }
        public int DurationSeconds { get; set; }
    }
}

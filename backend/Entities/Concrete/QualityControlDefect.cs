using Core.Entities;

namespace Entities.Concrete
{
    /// <summary>
    /// Every record is one product (trousers)
    /// </summary>
    public class QualityControlDefect : BaseEntity
    {
        public int QualityControlId { get; set; }
        public int DefectDefinitionId { get; set; }
        public bool IsDefect { get; set; }
    }
}
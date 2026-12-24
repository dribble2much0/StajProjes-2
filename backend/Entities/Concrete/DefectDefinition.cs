using Core.Entities;
using Entities.Enums;

namespace Entities.Concrete
{
    public class DefectDefinition : BaseEntity
    {
        public string Name { get; set; }
        public bool IsDefect { get; set; }
        public int OrderIndex { get; set; }
        public Section Section { get; set; }
        public string ColorCode { get; set; }
    }
}
using Core.Entities;

namespace Entities.Concrete
{
    public class Order : BaseEntity
    {
        public string OrderNumber { get; set; }
        public string ModelName { get; set; }
        public string FabricType { get; set; }
    }
}
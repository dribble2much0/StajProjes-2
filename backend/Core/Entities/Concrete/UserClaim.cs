namespace Core.Entities.Concrete
{
    public class UserClaim : BaseEntity
    {
        public int UserId { get; set; }
        public int ClaimId { get; set; }
    }
}
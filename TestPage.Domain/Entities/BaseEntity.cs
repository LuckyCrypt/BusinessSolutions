
namespace TestPage.Domain.Entities
{
    public abstract class BaseEntity<TPrimaryKey>
    {
        public TPrimaryKey Id { get; set; }
    }
    public abstract class BaseEntity : BaseEntity<int>
    {

    }
}

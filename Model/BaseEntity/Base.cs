namespace FinalExam.Model.BaseEntity
{
    public abstract  class Base
    {
        public int Id { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

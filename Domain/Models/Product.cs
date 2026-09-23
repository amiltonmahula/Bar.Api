public class Product : EntityBase
{
    public string Name { get; set; }

    public int CategoryId { get; set; }
    
    public Category Category { get; set; }

}
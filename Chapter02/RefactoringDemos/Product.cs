namespace RefactoringDemos;

public class Product : IProduct
{
    public Product(string? description)
    {
        Description = description;
    }

    public string? Description { get; set; }
    
    public void Process(string name, bool valid)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Value cannot be null or whitespace.", nameof(name));
    }
    
}
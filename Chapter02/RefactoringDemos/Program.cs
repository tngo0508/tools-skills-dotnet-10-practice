namespace RefactoringDemos;

class Program
{
    static void Main(string[] args)
    {
      Product product = new(description: "Seafood");
      WriteLine(product.Description);
    }
    
}
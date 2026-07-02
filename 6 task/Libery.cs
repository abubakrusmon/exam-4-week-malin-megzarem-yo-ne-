public class Libery : ILibery
{

    public List<Book> books = new List<Book>();

    public void Addbook(Book book)
    {
        books.Add(book);
    }

    public void Deletebook(Book book)
    {
        books.Remove(book);
    }

    public void Displaybook()
    {
        foreach(var a in books)
        {
            System.Console.WriteLine($"Id: {a.Id} , Title: {a.Title} , Author: {a.Author}");
        }
    }

    public void SearchByAuthor(string Author)
    {
        foreach(var a in books)
        {
            if(a.Author == Author)
            {
              System.Console.WriteLine(a.Title);  
            }
        }
    }

    public void SearchByTitle(string title)
    {
        foreach(var a in books)
        {
            if(a.Title == title)    
            {
                System.Console.WriteLine(a.Title);
            }
        }
    }

    public void Updatebook(int Id , string Author , string Title)
    {
        foreach(var a in books)
        {
            if(a.Id == Id)
            {
                a.Author = Author;
                a.title = Title;
            }
        }
    }
}
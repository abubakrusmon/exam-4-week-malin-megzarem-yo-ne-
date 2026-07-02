using System.Data.SqlTypes;

public interface ILibery 
{
    void Addbook(Book book);
    void Displaybook();
    void Updatebook(int Id , string Author , string Title);
    void Deletebook(Book book);
    void SearchByTitle(string Title);
    string SearchByAuthor(string Author);
}
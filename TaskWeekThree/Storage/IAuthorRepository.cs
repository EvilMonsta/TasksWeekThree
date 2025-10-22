using TaskLabThree.Models;

namespace TaskLabThree.Storage;

public interface IAuthorRepository
{
    IEnumerable<Author> GetAll();
    Author? GetById(int id);
    Author Add(Author author);
    bool Update(Author author);
    bool Delete(int id);
}
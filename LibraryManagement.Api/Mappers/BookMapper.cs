using LibraryManagement.Api.DTOs;
using LibraryManagement.Api.Models;

namespace LibraryManagement.Api.Mappers
{
    public static class BookMapper
    {
        public static BooksDto ToDto(Books book)
        {
            return new BooksDto
            {
                BookId = book.BookId,
                Title = book.Title,
                Author = book.Author,
                Category = book.Category,
                CopiesAvailable = book.CopiesAvailable
            };
        }

        public static Books ToEntity(CreateBookRequest request)
        {
            return new Books
            {
                Title = request.Title,
                Author = request.Author,
                ISBN = request.ISBN,
                PublishedYear = request.PublishedYear,
                Category = request.Category,
                CopiesAvailable = request.CopiesAvailable
            };
        }

        public static Books ToEntity(BooksDto dto)
        {
            return new Books
            {
                BookId = dto.BookId,
                Title = dto.Title,
                Author = dto.Author,
                Category = dto.Category,
                CopiesAvailable = dto.CopiesAvailable
            };
        }
    }
}

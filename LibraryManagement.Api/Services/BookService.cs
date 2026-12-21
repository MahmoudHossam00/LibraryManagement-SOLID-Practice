using Azure.Core;
using LibraryManagement.Api.DTOs;
using LibraryManagement.Api.Mappers;
using LibraryManagement.Api.Models;
using LibraryManagement.Api.Repositories.Interfaces;
using LibraryManagement.Api.Services.Interfaces;

namespace LibraryManagement.Api.Services;

//Doesnt violate SRP

// All dependencies are added through interfaces through the constructor with is constructor injection and we are using the 
// service collection for dependency inversion container, the dependency injection is satisfied through constructor

public class BookService : IBookService 
{
    private readonly IBookRepository _bookRepository;

    public BookService(IBookRepository bookRepository) 
    {
        _bookRepository = bookRepository;
    }


    public async Task<IEnumerable<BooksDto>> GetAllAsync() 
    {
        var books = await _bookRepository.GetAllAsync();
        //return books.Select(b => new BooksDto {
        //    BookId = b.BookId,
        //    Title = b.Title,
        //    Author = b.Author,
        //    Category = b.Category,
        //    CopiesAvailable = b.CopiesAvailable
        //});
        
        //We will seperate the mapping to a new single responsibility class mapper
        return books.Select(b=>BookMapper.ToDto(b));
    }

    public async Task<BooksDto?> GetByIdAsync(int id) 
    {
        var book = await _bookRepository.GetByIdAsync(id);
        if (book == null) return null;

        //return new BooksDto {
        //    BookId = book.BookId,
        //    Title = book.Title,
        //    Author = book.Author,
        //    Category = book.Category,
        //    CopiesAvailable = book.CopiesAvailable
        //};

        //We will seperate the mapping to a new single responsibility class mapper

        return BookMapper.ToDto(book);
    }

    public async Task<int> AddAsync(CreateBookRequest request) 
    {
        //var book = new Books {
        //    Title = request.Title,
        //    Author = request.Author,
        //    ISBN = request.ISBN,
        //    PublishedYear = request.PublishedYear,
        //    Category = request.Category,
        //    CopiesAvailable = request.CopiesAvailable
        //};

        //We will seperate the mapping to a new single responsibility class mapper


        var book = BookMapper.ToEntity(request);

        return await _bookRepository.AddAsync(book);
    }

    public async Task<int> UpdateAsync(BooksDto bookDto) 
    {
        //var book = new Books 
        //{
        //    BookId = bookDto.BookId,
        //    Title = bookDto.Title,
        //    Author = bookDto.Author,
        //    Category = bookDto.Category,
        //    CopiesAvailable = bookDto.CopiesAvailable
        //};

        //We will seperate the mapping to a new single responsibility class mapper

        var book = BookMapper.ToEntity(bookDto);



        return await _bookRepository.UpdateAsync(book);
    }

    public async Task<int> DeleteAsync(int id) 
    {
        return await _bookRepository.DeleteAsync(id);
    }
}

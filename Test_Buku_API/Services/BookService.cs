using System;

using Test_Buku_API.Models;
using Test_Buku_API.Repostories;

namespace Test_Buku_API.Services
{
	public class BookService
	{
		private readonly BookRepositories _repositories;

		public BookService()
		{
			_repositories = BookRepositories.GetInstance();
		}

		public List<Book> getAllBooks()
		{
			return _repositories.getAll();
		}

		public Book? getBookById(Guid bookId)
		{
			if (bookId == Guid.Empty)
			{
				throw new ArgumentException("Book id tidak boleh kosong");
			}

			return _repositories.getById(bookId);
		}

		public void createBook(CreateBookDTO createBookDTO)
		{
			if (createBookDTO == null)
			{
				throw new ArgumentException("From body create tidak boleh kosong");

			}

            _repositories.create(createBookDTO);
		}

		public void updateBook(Guid bookId, UpdateBookDTO updateBookDTO)
		{
            if (bookId == Guid.Empty)
            {
                throw new ArgumentException("Book id tidak boleh kosong");
            }

            if (updateBookDTO == null)
			{
				throw new ArgumentException("From body update tidak boleh kosong");
			}

			_repositories.update(bookId, updateBookDTO);
		}

		public void deleteBook(Guid bookId)
		{
            if (bookId == Guid.Empty)
            {
                throw new ArgumentException("Book id tidak boleh kosong");
            }

			_repositories.delete(bookId);
        }
	}
}


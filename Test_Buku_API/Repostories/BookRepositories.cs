using System.Text.Json;

using Test_Buku_API.Models;


namespace Test_Buku_API.Repostories
{
	public class BookRepositories
	{
		private static BookRepositories? instance;
		private readonly List<Book> _bookLists = new List<Book>();

		private readonly string _filePath = "Storage/books.json";

		public static BookRepositories GetInstance()
		{
			if (instance == null)
			{
				instance = new BookRepositories();
			}

			return instance;
		}

		private List<Book> readFile()
		{
			try
			{
				if (!File.Exists(_filePath)) return new List<Book>();

				var json = File.ReadAllText(_filePath);

				return JsonSerializer.Deserialize<List<Book>>(json) ?? new List<Book>();	
			}catch
			{
				throw new Exception("Tidak bisa membaca data buku");
			}
		}

		private void saveToFile()
		{
			try
			{
				var json = JsonSerializer.Serialize(_bookLists, new JsonSerializerOptions
				{
					WriteIndented = true,
				});

				File.WriteAllText(_filePath, json);
			}catch
			{
				throw new Exception("Tidak bisa membuat data buku");
			}
		}

		public List<Book> getAll()
		{
			return readFile();
		}

		public Book? getById(Guid id)
		{
            return readFile().FirstOrDefault(b => b.id == id);
		}

		public void create(CreateBookDTO createBookDTO)
		{
			var book = new Book
			{
				id = Guid.NewGuid(),
				judul = createBookDTO.judul,
				penulis = createBookDTO.penulis,
				tahunTerbit = createBookDTO.tahunTerbit,
				tersedia = createBookDTO.tersedia
			};

			_bookLists.Add(book);
			saveToFile(); 
		}

		public void update(Guid bookId, UpdateBookDTO updateBookDTO)
		{
			var book = getById(bookId);

			if (book == null)
			{
				throw new Exception("Buku tidak ditemukan!");
			}

			book.judul = updateBookDTO.judul;
			book.penulis = updateBookDTO.penulis;
			book.tahunTerbit = updateBookDTO.tahunTerbit;
			book.tersedia = updateBookDTO.tersedia;

			saveToFile();
		}

		public bool delete (Guid bookId)
		{
			var book = getById(bookId);

			if (book != null)
			{
                _bookLists.Remove(book);
                saveToFile();

				return true;
            }

			return false;
		}
	}
}


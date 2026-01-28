namespace Test_Buku_API.Models
{
	public class Book
	{
		public Guid id { get; set; }

		public String? judul { get; set; }

		public String? penulis { get; set; }

		public int? tahunTerbit { get; set; }

		public bool? tersedia { get; set; }
	}

	public class CreateBookDTO
	{
        public String? judul { get; set; }

        public String? penulis { get; set; }

        public int? tahunTerbit { get; set; }

        public bool? tersedia { get; set; }
	}

	public class UpdateBookDTO
	{
        public String? judul { get; set; }

        public String? penulis { get; set; }

        public int? tahunTerbit { get; set; }

        public bool? tersedia { get; set; }
	}
}


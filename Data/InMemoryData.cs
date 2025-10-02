using dotnet_mvc_expense_tracker.Models;

namespace dotnet_mvc_expense_tracker.Data
{
    public class InMemoryData
    {
        public List<Kategori> Kategoris { get; set; }

        public InMemoryData()
        {
            // Dummy data awal
            Kategoris = new List<Kategori>
            {
                new Kategori { Id = 1, Tipe = "Income", Nama = "Gaji", Deskripsi = "Gaji bulanan", Status = "Active" },
                new Kategori { Id = 2, Tipe = "Expense", Nama = "Makan", Deskripsi = "Biaya makan", Status = "Active" }
            };
        }
    }
}

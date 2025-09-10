using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace FiFoApi.Models
{
    // Fix: Define the class, not just a constructor
    public class FifoDbContext : DbContext
    {
        // Fix: Proper constructor definition
        public FifoDbContext(DbContextOptions<FifoDbContext> options) : base(options)
        {
        }

        // Fix: Mark property as nullable to satisfy CS8618
        public DbSet<TransactionDto>? Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TransactionDto>().HasData(
                new TransactionDto { Id = 1, Date = new DateTime(2021, 1, 1), Product = "Apple", TxnType = TxnType.Buy, Quantity = 439, PricePerUnit = 28 },
                new TransactionDto { Id = 2, Date = new DateTime(2021, 1, 24), Product = "Apple", TxnType = TxnType.Sell, Quantity = 255, PricePerUnit = 36 },
                new TransactionDto { Id = 3, Date = new DateTime(2021, 2, 5), Product = "Apple", TxnType = TxnType.Buy, Quantity = 26, PricePerUnit = 42 },
                new TransactionDto { Id = 4, Date = new DateTime(2021, 2, 16), Product = "Orange", TxnType = TxnType.Buy, Quantity = 356, PricePerUnit = 13 },
                new TransactionDto { Id = 5, Date = new DateTime(2021, 3, 6), Product = "Papaya", TxnType = TxnType.Buy, Quantity = 75, PricePerUnit = 225 },
                new TransactionDto { Id = 6, Date = new DateTime(2021, 3, 8), Product = "Mango", TxnType = TxnType.Buy, Quantity = 690, PricePerUnit = 47 },
                new TransactionDto { Id = 7, Date = new DateTime(2021, 6, 5), Product = "Apple", TxnType = TxnType.Sell, Quantity = 200, PricePerUnit = 22 },
                new TransactionDto { Id = 8, Date = new DateTime(2021, 8, 27), Product = "Papaya", TxnType = TxnType.Sell, Quantity = 45, PricePerUnit = 227 },
                new TransactionDto { Id = 9, Date = new DateTime(2021, 9, 3), Product = "Orange", TxnType = TxnType.Sell, Quantity = 256, PricePerUnit = 9 },
                new TransactionDto { Id = 10, Date = new DateTime(2021, 9, 15), Product = "Mango", TxnType = TxnType.Sell, Quantity = 540, PricePerUnit = 46.5m },
                new TransactionDto { Id = 11, Date = new DateTime(2021, 10, 4), Product = "Orange", TxnType = TxnType.Sell, Quantity = 50, PricePerUnit = 18 }
            );
        }
    }
}

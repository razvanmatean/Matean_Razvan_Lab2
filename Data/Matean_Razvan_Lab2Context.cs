using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Matean_Razvan_Lab2.Models;

namespace Matean_Razvan_Lab2.Data
{
    public class Matean_Razvan_Lab2Context : DbContext
    {
        public Matean_Razvan_Lab2Context (DbContextOptions<Matean_Razvan_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Matean_Razvan_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Publisher> Publishers { get; set; } = default!;
        public DbSet<Author> Authors { get; set; } = default!;
    }
}

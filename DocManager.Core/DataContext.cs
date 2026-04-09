using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocManager.Core.Dtos;
using Microsoft.EntityFrameworkCore;

namespace DocManager.Core
{
    public class DataContext:DbContext
    {
        public DbSet<AssemblyDrawingDto> AssemblyDrawing { get; set; }
        public DbSet<DetailDrawingDto> DetailDrawing { get; set; }
        public DbSet<SpecificationDto> Specification { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "Server=Localhost;Port=5432;User Id=postgres;Password=postgres;Database=1_ZACHET;";
            optionsBuilder.UseNpgsql(connectionString);
        }
    }
}

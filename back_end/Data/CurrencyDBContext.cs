using Microsoft.EntityFrameworkCore; 
using back_end.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System;
using System.ComponentModel.DataAnnotations;
using back_end.Entities;

namespace back_end.Data
{
    public class CurrencyDBContext(DbContextOptions<CurrencyDBContext> options) : DbContext(options)
    {
        public DbSet<CurrencyEntity> Currencies { get; set; }
        public DbSet<ConversionEntity> Conversions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CurrencyDBContext).Assembly);
        }
    }
}
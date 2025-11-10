using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TareasBlazor.Models;

namespace TareasBlazor.Data
{
    public class TareasBlazorContext : DbContext
    {
        public TareasBlazorContext (DbContextOptions<TareasBlazorContext> options)
            : base(options)
        {
        }

        public DbSet<TareasBlazor.Models.Tareas> Tareas { get; set; } = default!;
        public DbSet<TipoTarea> TiposTarea { get; set; } = default!;

    }
}

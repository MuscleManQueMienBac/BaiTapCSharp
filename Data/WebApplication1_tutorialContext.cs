using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebApplication1_tutorial.Models;

namespace WebApplication1_tutorial.Data
{
    public class WebApplication1_tutorialContext : DbContext
    {
        public WebApplication1_tutorialContext (DbContextOptions<WebApplication1_tutorialContext> options)
            : base(options)
        {
        }

        public DbSet<WebApplication1_tutorial.Models.Product> Product { get; set; } = default!;
    }
}

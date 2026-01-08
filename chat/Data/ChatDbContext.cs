using Microsoft.EntityFrameworkCore;
using chat.Models;

namespace chat.Data  
{
    public class ChatDbContext : DbContext
    {
        public ChatDbContext(DbContextOptions<ChatDbContext> options)
            : base(options)
        {
        }

        public DbSet<ChatUser> Users { get; set; }
        public DbSet<ChatMessage> Messages { get; set; }
    }
}


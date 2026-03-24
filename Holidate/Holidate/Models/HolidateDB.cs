
using Holidate.Models;
using System.Data.Entity;

public class HolidateDB:DbContext
{
    public HolidateDB():base("HolidateDB")
    {

    }
    public DbSet<Hotel> Hotels { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<BookingDraft> BookingDrafts { get; set; }

}
namespace Holidate.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddHotelRelationToDraft : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.BookingDrafts", "HotelId");
            AddForeignKey("dbo.BookingDrafts", "HotelId", "dbo.Hotels", "HotelId", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.BookingDrafts", "HotelId", "dbo.Hotels");
            DropIndex("dbo.BookingDrafts", new[] { "HotelId" });
        }
    }
}

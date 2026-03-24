namespace Holidate.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddBookingDraft : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.BookingDrafts",
                c => new
                    {
                        BookingDraftId = c.Int(nullable: false, identity: true),
                        HotelId = c.Int(nullable: false),
                        RoomType = c.String(),
                        CheckIn = c.DateTime(),
                        CheckOut = c.DateTime(),
                        Nights = c.Int(nullable: false),
                        Adults = c.Int(nullable: false),
                        Children = c.Int(nullable: false),
                        PricePerNight = c.Decimal(nullable: false, precision: 18, scale: 2),
                        RoomMultiplier = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalPrice = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CreatedAt = c.DateTime(nullable: false),
                        UserId = c.Int(),
                    })
                .PrimaryKey(t => t.BookingDraftId);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.BookingDrafts");
        }
    }
}

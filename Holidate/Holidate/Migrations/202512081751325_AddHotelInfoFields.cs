namespace Holidate.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddHotelInfoFields : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Hotels", "AccommodationType", c => c.String());
            AddColumn("dbo.Hotels", "AccommodationNotes", c => c.String());
            AddColumn("dbo.Hotels", "GeneralInfo", c => c.String());
            AddColumn("dbo.Hotels", "LocationInfo", c => c.String());
            AddColumn("dbo.Hotels", "Facilities", c => c.String());
            AddColumn("dbo.Hotels", "FreeActivities", c => c.String());
            AddColumn("dbo.Hotels", "PaidActivities", c => c.String());
            AddColumn("dbo.Hotels", "OtherNotes", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Hotels", "OtherNotes");
            DropColumn("dbo.Hotels", "PaidActivities");
            DropColumn("dbo.Hotels", "FreeActivities");
            DropColumn("dbo.Hotels", "Facilities");
            DropColumn("dbo.Hotels", "LocationInfo");
            DropColumn("dbo.Hotels", "GeneralInfo");
            DropColumn("dbo.Hotels", "AccommodationNotes");
            DropColumn("dbo.Hotels", "AccommodationType");
        }
    }
}

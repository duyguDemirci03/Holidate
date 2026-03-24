namespace Holidate.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddRoomTypesToHotel : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Hotels", "HasStandart", c => c.Boolean(nullable: false));
            AddColumn("dbo.Hotels", "HasFamily", c => c.Boolean(nullable: false));
            AddColumn("dbo.Hotels", "HasDeluxe", c => c.Boolean(nullable: false));
            AddColumn("dbo.Hotels", "HasSuite", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Hotels", "HasSuite");
            DropColumn("dbo.Hotels", "HasDeluxe");
            DropColumn("dbo.Hotels", "HasFamily");
            DropColumn("dbo.Hotels", "HasStandart");
        }
    }
}

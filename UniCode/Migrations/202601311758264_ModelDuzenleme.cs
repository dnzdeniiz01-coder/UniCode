namespace UniCode.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ModelDuzenleme : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Messages", "SenderEmail", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Messages", "SenderEmail");
        }
    }
}

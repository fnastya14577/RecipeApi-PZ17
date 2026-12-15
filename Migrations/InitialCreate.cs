using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using RecipeApi.Data;
namespace RecipeApi.Migrations;
[DbContext(typeof(AppDbContext))]
[Migration("20261215000000_InitialCreate")]
public class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder m)
    {
        m.CreateTable("Categories", t => new { Id=t.Column<int>(nullable:false).Annotation("Sqlite:Autoincrement",true), Name=t.Column<string>(nullable:false) }, constraints:t=>t.PrimaryKey("PK_Categories",x=>x.Id));
        m.CreateTable("Recipes", t => new { Id=t.Column<int>(nullable:false).Annotation("Sqlite:Autoincrement",true), Name=t.Column<string>(nullable:false), CategoryId=t.Column<int>(nullable:false) }, constraints:t=>{t.PrimaryKey("PK_Recipes",x=>x.Id);t.ForeignKey("FK_Recipes_Categories_CategoryId",x=>x.CategoryId,"Categories","Id",onDelete:ReferentialAction.Cascade);});
        m.CreateTable("Ingredients", t => new { Id=t.Column<int>(nullable:false).Annotation("Sqlite:Autoincrement",true), Name=t.Column<string>(nullable:false), RecipeId=t.Column<int>(nullable:false) }, constraints:t=>{t.PrimaryKey("PK_Ingredients",x=>x.Id);t.ForeignKey("FK_Ingredients_Recipes_RecipeId",x=>x.RecipeId,"Recipes","Id",onDelete:ReferentialAction.Cascade);});
        m.CreateIndex("IX_Recipes_CategoryId","Recipes","CategoryId");
        m.CreateIndex("IX_Ingredients_RecipeId","Ingredients","RecipeId");
        string[] categories=["Супы","Салаты","Завтраки","Десерты","Гарниры"];
        string[] recipes=["Тыквенный суп","Овощной салат","Овсяная каша","Яблочный пирог","Рис отварной"];
        string[] ingredients=["Тыква","Огурец","Овсяные хлопья","Яблоко","Рис"];
        for(int i=0;i<5;i++) {
            m.InsertData("Categories",new[]{"Id","Name"},new object[]{i+1,categories[i]});
            m.InsertData("Recipes",new[]{"Id","Name","CategoryId"},new object[]{i+1,recipes[i],i+1});
            m.InsertData("Ingredients",new[]{"Id","Name","RecipeId"},new object[]{i+1,ingredients[i],i+1});
        }
    }
    protected override void Down(MigrationBuilder m) {m.DropTable("Ingredients");m.DropTable("Recipes");m.DropTable("Categories");}
    protected override void BuildTargetModel(ModelBuilder b) => InitialModel.Build(b);
}

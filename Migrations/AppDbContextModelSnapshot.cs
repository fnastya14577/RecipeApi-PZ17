using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using RecipeApi.Data;
namespace RecipeApi.Migrations;
[DbContext(typeof(AppDbContext))]
public class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder b) => InitialModel.Build(b);
}
internal static class InitialModel
{
    internal static void Build(ModelBuilder b)
    {
        b.HasAnnotation("ProductVersion","8.0.11");
        string[] tables=["Categories","Recipes","Ingredients"];
        string[] types=["Category","Recipe","Ingredient"];
        string[][] names=[["Супы","Салаты","Завтраки","Десерты","Гарниры"],["Тыквенный суп","Овощной салат","Овсяная каша","Яблочный пирог","Рис отварной"],["Тыква","Огурец","Овсяные хлопья","Яблоко","Рис"]];
        for(int j=0;j<3;j++) {
            var e=b.Entity("RecipeApi.Models."+types[j]);
            e.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            e.Property<string>("Name").IsRequired().HasColumnType("TEXT");
            e.HasKey("Id"); e.ToTable(tables[j]);
            string fk=j==1?"CategoryId":"RecipeId";
            if(j>0){e.Property<int>(fk).HasColumnType("INTEGER");e.HasIndex(fk);}
            for(int i=0;i<5;i++) {
                var seed=new Dictionary<string,object>{{"Id",i+1},{"Name",names[j][i]}};
                if(j>0)seed[fk]=i+1;
                e.HasData(seed);
            }
        }
        b.Entity("RecipeApi.Models.Recipe").HasOne("RecipeApi.Models.Category","Category").WithMany().HasForeignKey("CategoryId").OnDelete(DeleteBehavior.Cascade).IsRequired();
        b.Entity("RecipeApi.Models.Ingredient").HasOne("RecipeApi.Models.Recipe","Recipe").WithMany().HasForeignKey("RecipeId").OnDelete(DeleteBehavior.Cascade).IsRequired();
    }
}

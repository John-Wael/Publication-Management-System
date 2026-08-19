using BAPublications.Models;

namespace BAPublications.Data
{
   
    public static class DbSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            if (context.Categories.Any())
            {
                return;
            }

            context.Categories.AddRange(
                new Category { Name = "Journal", Description = "Peer reviewed periodical journals." },
                new Category { Name = "Book", Description = "Full length published books." },
                new Category { Name = "Research Paper", Description = "Individual research papers and preprints." },
                new Category { Name = "Magazine", Description = "Magazines and periodicals." },
                new Category { Name = "Thesis", Description = "Academic theses and dissertations." }
            );

            context.SaveChanges();
        }
    }
}

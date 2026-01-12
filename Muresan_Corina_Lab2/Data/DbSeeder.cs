using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Muresan_Corina_Lab2.Data;
using Muresan_Corina_Lab2.Models;

namespace Muresan_Corina_Lab2.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAllAsync(Muresan_Corina_Lab2Context db)
        {
            // 0) Aplică migrările pentru DB-ul de "Lab2Context"
            await db.Database.MigrateAsync();

            // 1) PUBLISHER (safe)
            var publisher = await db.Publisher.FirstOrDefaultAsync(p => p.PublisherName == "Test Publisher");
            if (publisher == null)
            {
                publisher = new Publisher { PublisherName = "Test Publisher" };
                db.Publisher.Add(publisher);
                await db.SaveChangesAsync();
            }

            // 2) AUTHORS (safe)
            var author1 = await db.Author.FirstOrDefaultAsync(a => a.FirstName == "Ioan" && a.LastName == "Slavici");
            if (author1 == null)
            {
                author1 = new Author { FirstName = "Ioan", LastName = "Slavici" };
                db.Author.Add(author1);
                await db.SaveChangesAsync();
            }

            var author2 = await db.Author.FirstOrDefaultAsync(a => a.FirstName == "Ana" && a.LastName == "Pop");
            if (author2 == null)
            {
                author2 = new Author { FirstName = "Ana", LastName = "Pop" };
                db.Author.Add(author2);
                await db.SaveChangesAsync();
            }

            // 3) CATEGORIES (safe) -> 3 variabile diferite
            var fiction = await db.Category.FirstOrDefaultAsync(c => c.CategoryName == "Fiction");
            if (fiction == null)
            {
                fiction = new Category { CategoryName = "Fiction" };
                db.Category.Add(fiction);
                await db.SaveChangesAsync();
            }

            var horror = await db.Category.FirstOrDefaultAsync(c => c.CategoryName == "Horror");
            if (horror == null)
            {
                horror = new Category { CategoryName = "Horror" };
                db.Category.Add(horror);
                await db.SaveChangesAsync();
            }

            var psychology = await db.Category.FirstOrDefaultAsync(c => c.CategoryName == "Psychology");
            if (psychology == null)
            {
                psychology = new Category { CategoryName = "Psychology" };
                db.Category.Add(psychology);
                await db.SaveChangesAsync();
            }

            // 4) MEMBERS
            if (!await db.Member.AnyAsync())
            {
                db.Member.AddRange(
                    new Member
                    {
                        FirstName = "Diana",
                        LastName = "Popescu",
                        Adress = "Str. Iuliu Maniu ...",
                        Email = "diana.popescu...",
                        Phone = "0752465768"
                    },
                    new Member
                    {
                        FirstName = "Mara",
                        LastName = "Iova",
                        Adress = "Str. Napoca Nr.9",
                        Email = "mara.iova@yah...",
                        Phone = "0752345678"
                    }
                );
                await db.SaveChangesAsync();
            }

            var member1 = await db.Member.FirstOrDefaultAsync(m => m.FirstName == "Diana" && m.LastName == "Popescu");
            if (member1 == null)
            {
                // fallback (în caz că s-a șters tabela manual)
                member1 = new Member
                {
                    FirstName = "Diana",
                    LastName = "Popescu",
                    Adress = "Str. Iuliu Maniu ...",
                    Email = "diana.popescu...",
                    Phone = "0752465768"
                };
                db.Member.Add(member1);
                await db.SaveChangesAsync();
            }

            // 5) BOOKS
            var book1 = await db.Book.FirstOrDefaultAsync(b => b.Title == "Moara cu Noroc");
            if (book1 == null)
            {
                book1 = new Book
                {
                    Title = "Moara cu Noroc",
                    Price = 50m,
                    PublishingDate = new DateTime(1881, 11, 11),
                    PublisherID = publisher.ID,
                    AuthorID = author1.ID
                };
                db.Book.Add(book1);
                await db.SaveChangesAsync();
            }

            var book2 = await db.Book.FirstOrDefaultAsync(b => b.Title == "Destinul");
            if (book2 == null)
            {
                book2 = new Book
                {
                    Title = "Destinul",
                    Price = 100m,
                    PublishingDate = new DateTime(2023, 10, 20),
                    PublisherID = publisher.ID,
                    AuthorID = author2.ID
                };
                db.Book.Add(book2);
                await db.SaveChangesAsync();
            }

            // 6) BOOKCATEGORY (legături)
            // IMPORTANT: în DbContext trebuie să ai: public DbSet<BookCategory> BookCategory { get; set; }
            if (!await db.BookCategory.AnyAsync(bc => bc.BookID == book1.ID && bc.CategoryID == fiction.ID))
            {
                db.BookCategory.Add(new BookCategory { BookID = book1.ID, CategoryID = fiction.ID });
                await db.SaveChangesAsync();
            }

            if (!await db.BookCategory.AnyAsync(bc => bc.BookID == book2.ID && bc.CategoryID == horror.ID))
            {
                db.BookCategory.Add(new BookCategory { BookID = book2.ID, CategoryID = horror.ID });
                await db.SaveChangesAsync();
            }

            // 7) BORROWING
            if (!await db.Borrowing.AnyAsync(b => b.MemberID == member1.ID && b.BookID == book1.ID))
            {
                db.Borrowing.Add(new Borrowing
                {
                    MemberID = member1.ID,
                    BookID = book1.ID,
                    ReturnDate = new DateTime(2026, 2, 1, 12, 0, 0)
                });

                await db.SaveChangesAsync();
            }
        }
    }
}

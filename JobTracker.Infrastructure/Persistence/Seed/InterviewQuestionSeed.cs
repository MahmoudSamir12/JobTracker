using JobTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Infrastructure.Persistence.Seed
{
    public static class InterviewQuestionSeed
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            // Only seed if the table is completely empty
            if (await context.InterviewQuestions.AnyAsync())
                return;

            var questions = new List<InterviewQuestion>
        {
            // ── C# ──────────────────────────────────────────────────────
            new() { Category="C#", Difficulty="Easy", IsBuiltIn=true,
                Question="What is the difference between value types and reference types in C#?",
                Answer="Value types (int, struct, bool, enum) store data directly on the stack and are copied on assignment. Reference types (class, interface, delegate, string) store a reference to heap memory. When you assign a reference type, both variables point to the same object." },

            new() { Category="C#", Difficulty="Medium", IsBuiltIn=true,
                Question="What is the difference between abstract class and interface in C#?",
                Answer="An abstract class can have implementation, fields, constructors, and access modifiers. A class can only inherit one abstract class. An interface defines a contract with no implementation (before C# 8) and a class can implement multiple interfaces. Use abstract class for shared base behavior, interface for capability contracts." },

            new() { Category="C#", Difficulty="Medium", IsBuiltIn=true,
                Question="What are delegates and how do they differ from events?",
                Answer="A delegate is a type-safe function pointer that holds a reference to a method. An event is a delegate with restricted access — outside classes can only subscribe (+=) or unsubscribe (-=), not invoke directly. Events protect the invocation list from external manipulation." },

            new() { Category="C#", Difficulty="Hard", IsBuiltIn=true,
                Question="Explain async/await and how it works under the hood.",
                Answer="async/await is syntactic sugar over the Task-based Asynchronous Pattern. When you await a Task, the compiler generates a state machine that suspends execution and returns control to the caller without blocking a thread. When the awaited operation completes, the state machine resumes from where it left off, typically on the same synchronization context." },

            new() { Category="C#", Difficulty="Medium", IsBuiltIn=true,
                Question="What is the difference between IEnumerable and IQueryable?",
                Answer="IEnumerable executes queries in memory (LINQ to Objects) — data is loaded first, then filtered. IQueryable translates queries into the data source's query language (e.g. SQL) and executes them at the source — only matching data is loaded. Always use IQueryable when querying databases to avoid loading all records." },

            new() { Category="C#", Difficulty="Easy", IsBuiltIn=true,
                Question="What is the difference between == and .Equals() in C#?",
                Answer="For value types both check value equality. For reference types, == by default checks reference equality (same object in memory) unless overridden, while .Equals() is intended for value equality and can be overridden. String overrides both to compare content." },

            new() { Category="C#", Difficulty="Medium", IsBuiltIn=true,
                Question="What are generics and why are they useful?",
                Answer="Generics allow you to write type-safe code that works with any data type without boxing/unboxing. They improve performance, code reuse, and type safety. Example: List<T> works with any type instead of needing a separate list for each type." },

            new() { Category="C#", Difficulty="Hard", IsBuiltIn=true,
                Question="What is the difference between Task.Run and async/await?",
                Answer="Task.Run offloads work to a thread pool thread — used for CPU-bound work to free the UI thread. async/await is for I/O-bound operations and does not necessarily use a thread pool thread. Mixing both is correct: await Task.Run(() => HeavyCpuWork()) in a UI or web context." },

            new() { Category="C#", Difficulty="Medium", IsBuiltIn=true,
                Question="What is the using statement and IDisposable?",
                Answer="The using statement ensures Dispose() is called on an object when it goes out of scope, even if an exception occurs. Objects implement IDisposable when they hold unmanaged resources (file handles, DB connections). The compiler transforms using into a try/finally block." },

            new() { Category="C#", Difficulty="Hard", IsBuiltIn=true,
                Question="What is the difference between string and StringBuilder?",
                Answer="string is immutable — every modification creates a new string object on the heap. StringBuilder is mutable and modifies the buffer in-place. Use StringBuilder when concatenating strings in a loop or building large strings dynamically." },

            // ── OOP ──────────────────────────────────────────────────────
            new() { Category="OOP", Difficulty="Easy", IsBuiltIn=true,
                Question="What are the four pillars of OOP?",
                Answer="Encapsulation (hiding internal state), Abstraction (showing only essential features), Inheritance (a class inheriting behavior from a parent), Polymorphism (objects of different types behaving differently through a common interface)." },

            new() { Category="OOP", Difficulty="Medium", IsBuiltIn=true,
                Question="What is the Liskov Substitution Principle?",
                Answer="Objects of a subclass should be replaceable with objects of the superclass without breaking the application. If class B inherits from A, you should be able to use B wherever A is used without changing the correctness of the program." },

            new() { Category="OOP", Difficulty="Medium", IsBuiltIn=true,
                Question="What is the difference between composition and inheritance?",
                Answer="Inheritance is an is-a relationship. Composition is a has-a relationship. Composition is generally preferred because it is more flexible, avoids deep inheritance hierarchies, and allows changing behavior at runtime by swapping components." },

            new() { Category="OOP", Difficulty="Easy", IsBuiltIn=true,
                Question="What is polymorphism and what are its types?",
                Answer="Polymorphism means one interface, multiple behaviors. Compile-time polymorphism (method overloading) is resolved at compile time. Runtime polymorphism (method overriding with virtual/override) is resolved at runtime based on the actual object type." },

            new() { Category="OOP", Difficulty="Medium", IsBuiltIn=true,
                Question="What is encapsulation and why is it important?",
                Answer="Encapsulation bundles data and methods into a single unit with controlled access via access modifiers. It protects internal state from invalid modification, reduces coupling, and allows internal implementation to change without affecting external code." },

            // ── .NET ────────────────────────────────────────────────────
            new() { Category=".NET", Difficulty="Easy", IsBuiltIn=true,
                Question="What is the CLR and what does it do?",
                Answer="The Common Language Runtime is the execution engine of .NET. It provides memory management (garbage collection), JIT compilation, exception handling, security, and thread management. All .NET languages compile to IL which the CLR executes." },

            new() { Category=".NET", Difficulty="Medium", IsBuiltIn=true,
                Question="What is the difference between .NET Framework, .NET Core, and .NET 5+?",
                Answer=".NET Framework is Windows-only legacy. .NET Core is cross-platform and open source. .NET 5+ unified both — cross-platform, open source, and the current path forward. .NET 8 is the current LTS version." },

            new() { Category=".NET", Difficulty="Medium", IsBuiltIn=true,
                Question="What is dependency injection and why is it important?",
                Answer="Dependency Injection provides dependencies to a class rather than having it create them. It decouples classes, makes code testable, and follows the Dependency Inversion Principle. ASP.NET Core has a built-in DI container registered in Program.cs." },

            new() { Category=".NET", Difficulty="Hard", IsBuiltIn=true,
                Question="What is the difference between Scoped, Singleton, and Transient lifetimes in DI?",
                Answer="Transient: new instance every request — stateless services. Scoped: one instance per HTTP request — best for DbContext. Singleton: one instance for the entire app lifetime — stateless shared services like caching." },

            new() { Category=".NET", Difficulty="Medium", IsBuiltIn=true,
                Question="What is middleware in ASP.NET Core?",
                Answer="Middleware is software assembled into a pipeline to handle HTTP requests and responses. Each component can process the request, pass it to the next component, and process the response on the way back. Order matters in Program.cs." },

            // ── EF Core ─────────────────────────────────────────────────
            new() { Category="EF Core", Difficulty="Easy", IsBuiltIn=true,
                Question="What is the difference between code-first and database-first in EF Core?",
                Answer="Code-first: you write C# classes and EF Core generates the database via migrations. Database-first: you have an existing database and scaffold C# classes from it. Code-first is the recommended approach for new projects." },

            new() { Category="EF Core", Difficulty="Medium", IsBuiltIn=true,
                Question="What is the difference between eager loading, lazy loading, and explicit loading?",
                Answer="Eager loading loads related data in the same query using Include() — one round trip. Lazy loading loads related data automatically when accessed — can cause N+1 problems. Explicit loading manually loads related data later — you control when." },

            new() { Category="EF Core", Difficulty="Hard", IsBuiltIn=true,
                Question="What is the N+1 query problem and how do you solve it?",
                Answer="N+1 occurs when you load N records then make 1 additional query per record for related data. Solution: use Include() for eager loading to load everything in one JOIN query, or use projection with Select() to load only what you need." },

            new() { Category="EF Core", Difficulty="Medium", IsBuiltIn=true,
                Question="What is AsNoTracking and when should you use it?",
                Answer="AsNoTracking() tells EF Core not to track returned entities in the ChangeTracker. This improves performance for read-only queries. Use it for all read operations where you do not intend to update the entities." },

            new() { Category="EF Core", Difficulty="Hard", IsBuiltIn=true,
                Question="What are EF Core migrations and how do they work?",
                Answer="Migrations are code-generated files representing incremental changes to your database schema. Each has Up() (apply) and Down() (revert). EF Core tracks applied migrations in __EFMigrationsHistory. Add-Migration creates the file, Update-Database applies it." },

            // ── LINQ ────────────────────────────────────────────────────
            new() { Category="LINQ", Difficulty="Easy", IsBuiltIn=true,
                Question="What is the difference between Where and First/FirstOrDefault?",
                Answer="Where returns all matching elements. First returns the first match or throws if none found. FirstOrDefault returns the first match or the default value if no match. Prefer FirstOrDefault when the element may not exist." },

            new() { Category="LINQ", Difficulty="Medium", IsBuiltIn=true,
                Question="What is deferred execution in LINQ?",
                Answer="LINQ queries are not executed when defined — they execute when iterated (foreach, ToList(), Count()). This allows queries to be built incrementally. Immediate execution methods like ToList() trigger execution right away." },

            new() { Category="LINQ", Difficulty="Medium", IsBuiltIn=true,
                Question="What is the difference between Select and SelectMany?",
                Answer="Select projects each element to a new form — one-to-one. SelectMany flattens nested collections — one-to-many. Example: orders.SelectMany(o => o.Items) gives a flat list of all items across all orders." },

            new() { Category="LINQ", Difficulty="Hard", IsBuiltIn=true,
                Question="What is the difference between GroupBy in LINQ and GROUP BY in SQL?",
                Answer="SQL GROUP BY aggregates at the database. LINQ GroupBy returns IGrouping objects in memory. When using EF Core, GroupBy translates to SQL. In LINQ to Objects it groups in memory after loading all data." },

            // ── ASP.NET Core ─────────────────────────────────────────────
            new() { Category="ASP.NET Core", Difficulty="Easy", IsBuiltIn=true,
                Question="What is the MVC pattern and what is each component responsible for?",
                Answer="Model: data and business logic. View: renders the UI. Controller: handles HTTP requests, calls services, and returns a View or redirect. The controller orchestrates the request lifecycle without containing business logic itself." },

            new() { Category="ASP.NET Core", Difficulty="Medium", IsBuiltIn=true,
                Question="What is the difference between TempData, ViewBag, and ViewData?",
                Answer="ViewData and ViewBag pass data from controller to view for the current request only. TempData persists for one additional request — useful for Post-Redirect-Get pattern like showing success messages after form submission." },

            new() { Category="ASP.NET Core", Difficulty="Medium", IsBuiltIn=true,
                Question="What is model binding in ASP.NET Core MVC?",
                Answer="Model binding automatically maps HTTP request data (form fields, route values, query strings) to action method parameters or model objects. Data annotations and FluentValidation then validate the bound model." },

            new() { Category="ASP.NET Core", Difficulty="Hard", IsBuiltIn=true,
                Question="What is the difference between authentication and authorization?",
                Answer="Authentication verifies who you are (login). Authorization determines what you can do (permissions). UseAuthentication() must come before UseAuthorization() in the pipeline. Identity handles authentication; policies and roles handle authorization." },

            // ── SQL ──────────────────────────────────────────────────────
            new() { Category="SQL", Difficulty="Easy", IsBuiltIn=true,
                Question="What is the difference between INNER JOIN, LEFT JOIN, and RIGHT JOIN?",
                Answer="INNER JOIN returns only rows with a match in both tables. LEFT JOIN returns all rows from the left table plus matching rows from the right (NULLs where no match). RIGHT JOIN is the mirror of LEFT JOIN." },

            new() { Category="SQL", Difficulty="Medium", IsBuiltIn=true,
                Question="What is the difference between WHERE and HAVING?",
                Answer="WHERE filters rows before grouping and cannot use aggregate functions. HAVING filters after grouping and can use aggregates like COUNT() and SUM(). WHERE is evaluated first, then GROUP BY, then HAVING." },

            new() { Category="SQL", Difficulty="Medium", IsBuiltIn=true,
                Question="What is an index and how does it improve performance?",
                Answer="An index is a data structure that allows SQL Server to find rows without scanning the entire table. A clustered index determines physical data order. Non-clustered indexes are separate structures. Over-indexing slows INSERT/UPDATE/DELETE." },

            // ── Design Patterns ──────────────────────────────────────────
            new() { Category="Design Patterns", Difficulty="Medium", IsBuiltIn=true,
                Question="What is the Repository pattern and why is it used?",
                Answer="The Repository pattern abstracts data access behind an interface, decoupling business logic from the data source. It centralizes query logic, makes code testable, and allows switching data sources without changing business code." },

            new() { Category="Design Patterns", Difficulty="Medium", IsBuiltIn=true,
                Question="What is the Unit of Work pattern?",
                Answer="Unit of Work maintains a list of objects affected by a business transaction and coordinates writing changes atomically. In EF Core, DbContext IS the Unit of Work — SaveChanges() commits all tracked changes in one transaction." },

            new() { Category="Design Patterns", Difficulty="Easy", IsBuiltIn=true,
                Question="What is the Singleton pattern and when should you avoid it?",
                Answer="Singleton ensures only one instance exists throughout the application. Avoid it when it holds mutable state shared across requests (thread safety issues), makes testing difficult, or creates hidden dependencies." },

            // ── Clean Architecture ────────────────────────────────────────
            new() { Category="Clean Architecture", Difficulty="Medium", IsBuiltIn=true,
                Question="What is Clean Architecture and what problem does it solve?",
                Answer="Clean Architecture organizes code into layers (Domain, Application, Infrastructure, Presentation) where dependencies only point inward. The Domain knows nothing about databases or frameworks, making core logic independent, testable, and maintainable." },

            new() { Category="Clean Architecture", Difficulty="Medium", IsBuiltIn=true,
                Question="What is the Dependency Inversion Principle in Clean Architecture?",
                Answer="High-level modules should not depend on low-level modules — both should depend on abstractions. The Application layer defines interfaces, the Infrastructure layer implements them. Application never imports from Infrastructure." },

            new() { Category="Clean Architecture", Difficulty="Hard", IsBuiltIn=true,
                Question="What is the difference between a DTO and a ViewModel?",
                Answer="A DTO carries data between layers with no behavior. A ViewModel is shaped specifically for a View — may combine multiple DTOs, include SelectLists for dropdowns. ViewModels live in the Web layer, DTOs in the Application layer." },

            // ── General ──────────────────────────────────────────────────
            new() { Category="General", Difficulty="Easy", IsBuiltIn=true,
                Question="What is the difference between GET and POST HTTP methods?",
                Answer="GET retrieves data, is idempotent, can be cached, parameters are in the URL. POST submits data, is not idempotent, sends data in the request body. Forms use POST to prevent data from appearing in browser history." },

            new() { Category="General", Difficulty="Medium", IsBuiltIn=true,
                Question="What is REST and what are its main constraints?",
                Answer="REST is an architectural style for distributed systems. Key constraints: stateless, uniform interface, client-server separation, cacheable responses, layered system. RESTful APIs use HTTP verbs (GET/POST/PUT/DELETE) for CRUD operations." },

            new() { Category="General", Difficulty="Hard", IsBuiltIn=true,
                Question="What is CI/CD and why is it important?",
                Answer="CI automatically builds and tests code on every push. CD automatically deploys passing builds. Together they reduce the feedback loop, increase deployment frequency, and lower the risk of each release." }
        };

            await context.InterviewQuestions.AddRangeAsync(questions);
            await context.SaveChangesAsync();
        }
    }
}

using task1;

Book book1 = new Book("Clean Code", "Robert Martin", 2014);
Book book2 = new Book("The C Programming Language", "Kernighan & Ritchie", 1988);

Console.WriteLine(book1.GetInfo());
Console.WriteLine("Недавно опубликована: " + book1.IsPublishedRecently());

Console.WriteLine(book2.GetInfo());
Console.WriteLine("Недавно опубликована: " + book2.IsPublishedRecently());
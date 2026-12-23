using CSharpPracticum.Tasks.Level3;

namespace CSharpPracticum.Tests;

public class LibraryTests
{
    [Fact]
    public void BorrowBook_AvailableBook_AssignsToReaderAndMarksUnavailable()
    {
        var library = new Library();
        var reader = new Reader("Иван");
        var book = new Book("C# 12", "Э. Троелсен");

        library.BorrowBook(reader, book);

        Assert.False(book.IsAvailable);
        Assert.Single(reader.BorrowedBooks);
        Assert.Contains(book, reader.BorrowedBooks);
    }

    [Fact]
    public void ReturnBook_BorrowedBook_MakesBookAvailableAndRemovesFromReader()
    {
        var library = new Library();
        var reader = new Reader("Иван");
        var book = new Book("C# 12", "Э. Троелсен");
        library.BorrowBook(reader, book);

        library.ReturnBook(reader, book);

        Assert.True(book.IsAvailable);
        Assert.Empty(reader.BorrowedBooks);
    }

    [Fact]
    public void BorrowBook_AlreadyBorrowedBook_ThrowsInvalidOperationException()
    {
        var library = new Library();
        var reader1 = new Reader("Иван");
        var reader2 = new Reader("Пётр");
        var book = new Book("Чистый код", "Р. Мартин");
        library.BorrowBook(reader1, book);

        Assert.Throws<InvalidOperationException>(() => library.BorrowBook(reader2, book));
    }

    [Fact]
    public void BorrowBook_MoreThanThreeBooks_ThrowsInvalidOperationException()
    {
        var library = new Library();
        var reader = new Reader("Иван");
        library.BorrowBook(reader, new Book("Книга 1", "Автор"));
        library.BorrowBook(reader, new Book("Книга 2", "Автор"));
        library.BorrowBook(reader, new Book("Книга 3", "Автор"));
        var fourthBook = new Book("Книга 4", "Автор");

        Assert.Throws<InvalidOperationException>(() => library.BorrowBook(reader, fourthBook));
    }

    [Fact]
    public void ReturnBook_BookNotBorrowedByReader_ThrowsInvalidOperationException()
    {
        var library = new Library();
        var reader = new Reader("Иван");
        var book = new Book("Чужая книга", "Автор");

        Assert.Throws<InvalidOperationException>(() => library.ReturnBook(reader, book));
    }

    [Fact]
    public void BorrowBook_AfterReturningOneOfThree_AllowsBorrowingAgain()
    {
        var library = new Library();
        var reader = new Reader("Иван");
        var b1 = new Book("Книга 1", "Автор");
        var b2 = new Book("Книга 2", "Автор");
        var b3 = new Book("Книга 3", "Автор");
        var b4 = new Book("Книга 4", "Автор");

        library.BorrowBook(reader, b1);
        library.BorrowBook(reader, b2);
        library.BorrowBook(reader, b3);
        library.ReturnBook(reader, b1);
        library.BorrowBook(reader, b4);

        Assert.Equal(3, reader.BorrowedBooks.Count);
        Assert.Contains(b4, reader.BorrowedBooks);
    }
}

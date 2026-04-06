namespace Task2;

public class PhotoBookTest : PhotoBook
{
    public void Test()
    {
        PhotoBook book1 = new PhotoBook(16);
        Console.WriteLine(book1.GetNumberPages());

        PhotoBook book2 = new PhotoBook(24);
        Console.WriteLine(book2.GetNumberPages());

        BigPhotoBook book3 = new BigPhotoBook(64);
        Console.WriteLine(book3.GetNumberPages());
    }
}

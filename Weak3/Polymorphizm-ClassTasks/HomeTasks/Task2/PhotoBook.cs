namespace Task2;

public class PhotoBook
{
    private int numPages { get; set; }

    public PhotoBook(){}

    public PhotoBook( int numpages )
    {
        numPages = numpages;
    }

    public int GetNumberPages()
    {
        return numPages;
    }
}

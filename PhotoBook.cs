using System;

namespace lesson_14_hometask;

public class PhotoBook
{
    public int NumPage { get; set; }
    public PhotoBook(){NumPage = 16;}
    public PhotoBook(int page)
    {
        NumPage = page;
    }
    public int GetNumOfPage()
    {
        return NumPage;
    }
}

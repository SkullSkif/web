namespace lab1tests;

public class UnitTest1
{
    [Fact]
    public void Test1()
    {
        Valera obj = new Valera();
        bool result = Valera.GoToWork();
        Assert.True(result);
    }
}
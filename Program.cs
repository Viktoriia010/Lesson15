namespace Lesson15;

internal interface IButton
{
    void Render();
}

internal interface ITextbox
{
    void Render();
}

internal interface IUIFactory
{
    IButton CreateButton();
    ITextbox CreateTextbox();
}

class DarkButton : IButton
{
    public void Render()
    {
        Console.WriteLine("Dark button created");
    }
}

class LightButton : IButton
{
    public void Render()
    {
        Console.WriteLine("Light button created");
    }
}

class DarkTextbox : ITextbox
{
    public void Render()
    {
        Console.WriteLine("Dark textbox created");
    }
}

class LightTextbox : ITextbox
{
    public void Render()
    {
        Console.WriteLine("Light textbox created");
    }
}

internal class LightUIFactory : IUIFactory
{
    public IButton CreateButton()
    {
        return new LightButton();
    }

    public ITextbox CreateTextbox()
    {
        return new LightTextbox();
    }
}

internal class DarkUIFactory : IUIFactory
{
    public IButton CreateButton()
    {
        return new DarkButton();
    }

    public ITextbox CreateTextbox()
    {
        return new DarkTextbox();
    }
}

internal class Program
{
    static void Main(string[] args)
    {
        //IUIFactory factory = new DarkUIFactory();
        IUIFactory factory = new LightUIFactory();

        IButton button = factory.CreateButton();
        ITextbox textBox = factory.CreateTextbox();

        button.Render();
        textBox.Render();
    }
}

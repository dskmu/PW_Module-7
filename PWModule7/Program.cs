public interface ICommand
{
    void Execute();
    void Undo();
}
public class Light
{
    public void On()
    {
        Console.WriteLine("Light on");
    }
    public void Off()
    {
        Console.WriteLine("Light off");
    }
}
public class TV
{
    public void On()
    {
        Console.WriteLine("TV on");
    }
    public void Off()
    {
        Console.WriteLine("TV off");
    }
}

public class Door
{
    public void Open()
    {
        Console.WriteLine("Door open");
    }
    public void Close()
    {
        Console.WriteLine("Door close");
    }
}

public class LightOnCommand : ICommand
{
    private Light _light;
    public LightOnCommand(Light light)
    {
        _light = light;
    }
    public void Execute()
    {
        _light.On();
    }
    public void Undo()
    {
        _light.Off();
    }
}

public class  LightOffCommand : ICommand
{
    private Light _light;
    public LightOffCommand(Light light)
    {
        _light = light;
    }
    public void Execute()
    {
        _light.Off();
    }
    public void Undo()
    {
        _light.On();
    }

}

public class TVOnCommand : ICommand
{
    private TV _tv;
    public TVOnCommand(TV tv)
    {
        _tv = tv;
    }
    public void Execute()
    {
        _tv.On();
    }
    public void Undo()
    {
        _tv.Off();
    }
}

public class TVOffCommand : ICommand
{
    private TV _tv;
    public TVOffCommand(TV tv)
    {
        _tv = tv;
    }
    public void Execute()
    {
        _tv.Off();
    }
    public void Undo()
    {
        _tv.On();
    }
}

public class DoorOpenCommand : ICommand
{
    private Door _door;
    public DoorOpenCommand(Door door)
    {
        _door = door;
    }
    public void Execute()
    {
        _door.Open();
    }
    public void Undo()
    {
        _door.Close();
    }
}

public class DoorCloseCommand : ICommand
{
    private Door _door;
    public DoorCloseCommand(Door door)
    {
        _door = door;
    }
    public void Execute()
    {
        _door.Close();
    }
    public void Undo()
    {
        _door.Open();
    }
}

public class MarcoCommand : ICommand
{
    private List<ICommand> _commands;
    public MarcoCommand(List<ICommand> commands)
    {
        _commands = commands;
    }
    public void Execute()
    {
        foreach (var command in _commands)
        {
            command.Execute();
        }
    }
    public void Undo()
    {
        for (int i = _commands.Count - 1; i >= 0; i--)
        {
            _commands[i].Undo();
        }
    }
}


public class RemoteControl
{
    private ICommand _command;

    private Stack<ICommand> history = new Stack<ICommand>();
    private Stack<ICommand> redoStack = new Stack<ICommand>();

    public void SetCommand(ICommand command)
    {
        _command = command;
    }

    public void PressButton()
    {
        if (_command == null)
        {
            Console.WriteLine("No command set");
            return;
        }

        _command.Execute();
        history.Push(_command);
        redoStack.Clear();
    }

    public void UndoButton()
    {
        if (history.Count == 0)
        {
            Console.WriteLine("No commands to undo");
            return;
        }

        var command = history.Pop();
        command.Undo();
        redoStack.Push(command);
    }

    public void RedoButton()
    {
        if (redoStack.Count == 0)
        {
            Console.WriteLine("No commands to redo");
            return;
        }

        var command = redoStack.Pop();
        command.Execute();
        history.Push(command);
    }
}

//class Program
//{
//    static void Main(string[] args)
//    {

//        RemoteControl remote = new RemoteControl();

//            Light livingRoomLight = new Light();
//            TV tv = new TV();
//            Door door = new Door();

//            ICommand lightOn = new LightOnCommand(livingRoomLight);
//            ICommand lightOff = new LightOffCommand(livingRoomLight);
//            ICommand tvOn = new TVOnCommand(tv);
//            ICommand tvOff = new TVOffCommand(tv);
//            ICommand doorOpen = new DoorOpenCommand(door);
//            ICommand doorClose = new DoorCloseCommand(door);

//            remote.SetCommand(lightOn);
//            remote.PressButton();

//            remote.SetCommand(tvOn);
//            remote.PressButton();

//            remote.SetCommand(doorOpen);
//            remote.PressButton();

//            remote.UndoButton();
//            remote.UndoButton();
//            remote.UndoButton();
//    }
//}

// паттерн шаблонный метод

public abstract class ReportGenerator
{
    public void GenerateReport()
    {
        FetchData();
        FormatData();
        GenerateHeader();
        GenerateBody();

        if (CustomerWantsSave())
            SaveReport();

        Log("Report generated");
    }

    protected void FetchData() => Console.WriteLine("Fetching data");
    protected abstract void FormatData();
    protected abstract void GenerateHeader();
    protected abstract void GenerateBody();

    protected virtual bool CustomerWantsSave()
    {
        while (true)
        {
            Console.WriteLine("Save report? (y/n)");
            string input = Console.ReadLine()?.ToLower();

            if (input == "y") return true;
            if (input == "n") return false;

            Console.WriteLine("Invalid input");
        }
    }

    protected virtual void SaveReport()
    {
        Console.WriteLine("Saving report");
    }

    protected void Log(string message)
    {
        Console.WriteLine($"[LOG] {message}");
    }
}

public class PdfReport : ReportGenerator
{
    protected override void FormatData()
    {
        Console.WriteLine("Formatting data for PDF");
    }

    protected override void GenerateHeader()
    {
        Console.WriteLine("PDF Header");
    }

    protected override void GenerateBody()
    {
        Console.WriteLine("PDF Content");
    }
}
public class ExcelReport : ReportGenerator
{
    protected override void FormatData()
    {
        Console.WriteLine("Formatting Excel tables");
    }

    protected override void GenerateHeader()
    {
        Console.WriteLine("Excel Header");
    }

    protected override void GenerateBody()
    {
        Console.WriteLine("Excel Rows");
    }

    protected override void SaveReport()
    {
        Console.WriteLine("Saving Excel file (.xlsx)");
    }
}

public class HTMLReport : ReportGenerator
{
    protected override void FormatData()
    {
        Console.WriteLine("Formatting HTML data");
    }
    protected override void GenerateHeader()
    {
        Console.WriteLine("<html><head><title>Report</title></head><body><h1>HTML Report</h1>");
    }
    protected override void GenerateBody()
    {
        Console.WriteLine("<p>HTML Content</p></body></html>");
    }
}

public class CsvReport : ReportGenerator
{
    protected override void FormatData()
    {
        Console.WriteLine("Formatting CSV data");
    }
    protected override void GenerateHeader()
    {
        Console.WriteLine("CSV Header: Name, Age, City");
    }
    protected override void GenerateBody()
    {
        Console.WriteLine("CSV Row: John, 30, New York");
        Console.WriteLine("CSV Row: Jane, 25, London");
    }
}

//class Program
//{
//    static void Main(string[] args)
//    {
//        ReportGenerator report = new PdfReport();
//        report.GenerateReport();
//        Console.WriteLine();
//        report = new ExcelReport();
//        report.GenerateReport();
//        Console.WriteLine();
//        report = new HTMLReport();
//        report.GenerateReport();
//        Console.WriteLine();
//        report = new CsvReport();
//        report.GenerateReport();
//    }
//}

// паттерн медиатор

public interface IMediator
{
    void SendMessage(string channel, string message, IUser sender);
    void JoinChannel(string channel, IUser user);
    void LeaveChannel(string channel, IUser user);
    void SendPrivateMessage(string message, IUser sender, IUser recipient);
}
public interface IUser
{
    string Name { get; }
    void ReceiveMessage(string channel, string message, IUser sender);
}

public class ChannelMediator : IMediator
{
    private Dictionary<string, List<IUser>> _channels = new Dictionary<string, List<IUser>>();
    public void SendMessage(string channel, string message, IUser sender)
    {
        if (_channels.ContainsKey(channel))
        {
            foreach (var user in _channels[channel])
            {
                if (user != sender)
                {
                    user.ReceiveMessage(channel, message, sender);
                }
            }
        }
        else
        {
            Console.WriteLine($"Channel {channel} does not exist");
        }
    }
    public void JoinChannel(string channel, IUser user)
    {
        if (!_channels.ContainsKey(channel))
        {
            _channels[channel] = new List<IUser>();
        }
        _channels[channel].Add(user);
        Console.WriteLine($"{user.Name} joined channel {channel}");
    }
    public void LeaveChannel(string channel, IUser user)
    {
        if (_channels.ContainsKey(channel))
        {
            _channels[channel].Remove(user);
        }
        Console.WriteLine($"{user.Name} left channel {channel}");
    }

    public void SendPrivateMessage(string message, IUser sender, IUser recipient)
    {
        recipient.ReceiveMessage("Private", message, sender);
    }


}

public class User : IUser
{
    public string Name { get; private set; }
    private IMediator _mediator;
    public User(string name, IMediator mediator)
    {
        Name = name;
        _mediator = mediator;
    }
    public void SendMessage(string channel, string message)
    {
        _mediator.SendMessage(channel, message, this);
    }
    public void ReceiveMessage(string channel, string message, IUser sender)
    {
        Console.WriteLine($"{Name} received message in {channel} from {sender.Name}: {message}");
    }

    public void JoinChannel(string channel)
    {
        _mediator.JoinChannel(channel, this);
    }
    public void LeaveChannel(string channel) {
        _mediator.LeaveChannel(channel, this);
    }
    public void SendPrivateMessage(string message, IUser recipient)
    {
        _mediator.SendPrivateMessage(message, this, recipient);
    }


}

class Program
{
    static void Main(string[] args)
    {
        IMediator mediator = new ChannelMediator();

        IUser alice = new User("Alice", mediator);
        IUser bob = new User("Bob", mediator);
        IUser charlie = new User("Charlie", mediator);

        mediator.JoinChannel("General", alice);
        mediator.JoinChannel("General", bob);
        mediator.JoinChannel("General", charlie);

        mediator.SendMessage("General", "Hello everyone!", alice);
        mediator.SendMessage("General", "Hi Alice!", bob);
        mediator.SendMessage("General", "Hey Alice and Bob!", charlie);

        mediator.SendPrivateMessage("can we talk?", alice, bob);
    }
}
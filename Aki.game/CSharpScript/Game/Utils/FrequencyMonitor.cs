namespace CSharpScript.Game.Utils;

public class FrequencyMonitor
{
	private readonly (string, object?)[] Params;

	private readonly Queue<double> ExecuteTimes = new Queue<double>(4);

	private readonly int Time;

	private readonly int Count;

	private readonly string Msg;

	public FrequencyMonitor(int time, int count, string msg, params (string, object?)[] parameters)
	{
		Time = time;
		Count = count;
		Msg = msg;
		Params = parameters;
	}

	public void Execute()
	{
	}
}

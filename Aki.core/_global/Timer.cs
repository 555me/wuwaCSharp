using System;

public class Timer
{
	public double Now;

	public double Next;

	private int Count;

	public EState State;

	public readonly int Id;

	private TTimerAction? Action;

	public double Interval;

	private readonly int Loop;

	public float Dilation;

	public TimerHandle? Handle;

	private Stat? Stat;

	public readonly string? Reason;

	public Timer(int id, TTimerAction? action, double interval, int loop, float dilation, TimerHandle? handle, Stat? stat, string? reason)
	{
		Id = id;
		Action = action;
		Interval = interval;
		Loop = loop;
		Dilation = dilation;
		Handle = handle;
		Stat = stat;
		Reason = reason;
		Next = Now + Interval / (double)Dilation;
	}

	public bool Do()
	{
		double next = Next;
		float delta = (float)(next - Now);
		_ = Stat;
		Now = next;
		Next = next + Interval / (double)Dilation;
		Count++;
		try
		{
			Handle = null;
			Action(delta);
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("id", Id);
			buffer[1] = ("reason", Reason);
			buffer[2] = ("error", ex.Message);
			instance.ErrorWithStack((ELogModule)22, (ELogAuthor)1, "定时器执行异常", ex, buffer);
		}
		if (Loop != 0)
		{
			return Count < Loop;
		}
		return true;
	}

	public Timer Copy()
	{
		Handle = null;
		return new Timer(Id, Action, Interval, Loop, Dilation, null, Stat, Reason)
		{
			Now = Now,
			Next = Next,
			Count = Count,
			State = State
		};
	}

	public void Clear()
	{
		Action = null;
		Handle = null;
		Stat = null;
	}

	public static int Compare(Timer a, Timer b)
	{
		return a.Next.CompareTo(b.Next);
	}
}

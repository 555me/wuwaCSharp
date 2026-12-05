using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

public class LogProfiler
{
	private List<LogProfiler>? _Children;

	private readonly string _Name;

	private string _Describe;

	private int _Level;

	private long _Timestamp;

	private int _Count;

	private readonly bool _IsDynamic;

	public long Time;

	public LogProfiler(string name, bool isDynamic = false)
	{
		_Children = null;
		_Name = name;
		_Level = 0;
		_Timestamp = -1L;
		Time = 0L;
		_Count = 0;
		_IsDynamic = isDynamic;
		_Describe = string.Empty;
	}

	public static LogProfiler Create(string name)
	{
		return new LogProfiler(name);
	}

	public void SetDescribe(string describe)
	{
		_Describe = describe;
	}

	public LogProfiler CreateChild(string name, bool isDynamic = false)
	{
		if (_Children == null)
		{
			_Children = new List<LogProfiler>();
		}
		LogProfiler logProfiler = new LogProfiler(name, isDynamic)
		{
			_Level = _Level + 1
		};
		_Children.Add(logProfiler);
		return logProfiler;
	}

	public void Reset()
	{
		_Timestamp = -1L;
		Time = 0L;
		_Count = 0;
		if (_Children == null)
		{
			return;
		}
		for (int num = _Children.Count - 1; num >= 0; num--)
		{
			if (_Children[num]._IsDynamic)
			{
				_Children[num].Reset();
				_Children.RemoveAt(num);
			}
		}
		foreach (LogProfiler child in _Children)
		{
			child.Reset();
		}
	}

	public void Start()
	{
		if (_Timestamp != -1)
		{
			Log.Instance.Error((ELogModule)6, (ELogAuthor)3, "[LogProfiler.Start] error, repeat start, name: ", ("name", (object)_Name));
		}
		_Timestamp = Stopwatch.GetTimestamp();
	}

	public void Restart()
	{
		Reset();
		Start();
	}

	public void Stop()
	{
		if (_Timestamp == -1)
		{
			Log.Instance.Error((ELogModule)6, (ELogAuthor)3, "[LogProfiler.Stop] error, repeat stop, name: ", ("name", (object)_Name));
		}
		Time += Stopwatch.GetTimestamp() - _Timestamp;
		_Count++;
		_Timestamp = -1L;
	}

	private void Format(StringBuilder sb)
	{
		sb.AppendLine();
		for (int i = 0; i < _Level; i++)
		{
			sb.Append((i < _Level - 1) ? "|  " : "  ");
		}
		sb.Append(_Name);
		if (_Count <= 0)
		{
			return;
		}
		sb.Append(" [");
		sb.Append("_Count");
		sb.Append(": ");
		sb.Append(_Count);
		sb.Append(", ");
		sb.Append("Time");
		sb.Append(": ");
		long ticks = Stopwatch.GetElapsedTime(0L, Time).Ticks;
		if (ticks < 100000)
		{
			sb.Append(ticks);
			sb.Append(" tick");
		}
		else if (ticks < 10000000)
		{
			StringBuilder stringBuilder = sb;
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(0, 1, stringBuilder);
			handler.AppendFormatted((float)ticks / 10000f, "F2");
			stringBuilder2.Append(ref handler);
			sb.Append(" ms");
		}
		else if (ticks < 600000000)
		{
			StringBuilder stringBuilder = sb;
			StringBuilder stringBuilder3 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(0, 1, stringBuilder);
			handler.AppendFormatted((float)ticks / 10000000f, "F2");
			stringBuilder3.Append(ref handler);
			sb.Append(" s");
		}
		else
		{
			StringBuilder stringBuilder = sb;
			StringBuilder stringBuilder4 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(0, 1, stringBuilder);
			handler.AppendFormatted((float)ticks / 600000000f, "F2");
			stringBuilder4.Append(ref handler);
			sb.Append(" m");
		}
		if (_Count > 1)
		{
			sb.Append(", Average: ");
			float num = (float)ticks / (float)_Count;
			if (num < 100000f)
			{
				StringBuilder stringBuilder = sb;
				StringBuilder stringBuilder5 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(0, 1, stringBuilder);
				handler.AppendFormatted(num, "F2");
				stringBuilder5.Append(ref handler);
				sb.Append(" tick");
			}
			else if (num < 10000000f)
			{
				StringBuilder stringBuilder = sb;
				StringBuilder stringBuilder6 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(0, 1, stringBuilder);
				handler.AppendFormatted(num / 10000f, "F2");
				stringBuilder6.Append(ref handler);
				sb.Append(" ms");
			}
			else if (num < 600000000f)
			{
				StringBuilder stringBuilder = sb;
				StringBuilder stringBuilder7 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(0, 1, stringBuilder);
				handler.AppendFormatted(num / 10000000f, "F2");
				stringBuilder7.Append(ref handler);
				sb.Append(" s");
			}
			else
			{
				StringBuilder stringBuilder = sb;
				StringBuilder stringBuilder8 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(0, 1, stringBuilder);
				handler.AppendFormatted(num / 600000000f, "F2");
				stringBuilder8.Append(ref handler);
				sb.Append(" m");
			}
		}
		sb.Append("]");
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		System.Collections.Generic.Stack<LogProfiler> stack = new System.Collections.Generic.Stack<LogProfiler>();
		stack.Push(this);
		LogProfiler result;
		while (stack.TryPop(out result))
		{
			result.Format(stringBuilder);
			List<LogProfiler> children = result._Children;
			if (children != null)
			{
				for (int num = children.Count - 1; num >= 0; num--)
				{
					stack.Push(children[num]);
				}
			}
		}
		return stringBuilder.ToString();
	}
}

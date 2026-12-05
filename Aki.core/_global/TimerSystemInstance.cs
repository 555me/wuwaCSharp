using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;
using Cysharp.Threading.Tasks;

public class TimerSystemInstance
{
	public const int MIN_TIME = 20;

	public const int MAX_TIME = 180000;

	public const int MAX_LOOP = 10;

	public const int FOREVER = 0;

	public double Now;

	public Dictionary<int, Timer> Timers = new Dictionary<int, Timer>();

	public PriorityQueue<Timer> Queue = new PriorityQueue<Timer>(Timer.Compare);

	public Stat? Stat = global::Stat.Create("TimerSystem.Tick");

	public Dictionary<MethodInfo, Stat> StatWeakMap = new Dictionary<MethodInfo, Stat>();

	private readonly ConcurrentQueue<(TimerHandle handle, string? reason)> PendingRemoveQueue = new ConcurrentQueue<(TimerHandle, string)>();

	private readonly FinalizationRegistry<Timer, TimerHandle> Registry = new FinalizationRegistry<Timer, TimerHandle>();

	private readonly Action<TimerHandle?, string?>? DisposeHandle_FinalizerThread = (TimerHandle? param, string? newReason) =>
	{
		param?.PendingRemove_FinalizerThread(newReason);
	};

	public void Tick(double delta)
	{
		double num = (Now += delta);
		PriorityQueue<Timer> queue = Queue;
		while (!queue.Empty)
		{
			Timer top = queue.Top;
			if (top == null || top.Next > num)
			{
				break;
			}
			queue.Pop();
			if (top.State == EState.Normal)
			{
				if (top.Do())
				{
					queue.Push(top);
				}
				else
				{
					DoRemove(top);
				}
			}
		}
		while (!PendingRemoveQueue.IsEmpty)
		{
			if (PendingRemoveQueue.TryDequeue(out (TimerHandle, string) result))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("timer", result.Item1?.Id);
				buffer[1] = ("reason", result.Item2);
				instance.Error((ELogModule)22, (ELogAuthor)3, "移除TimerHandle已经被GC的定时器", buffer);
				Remove(result.Item1);
			}
		}
	}

	public bool Has(TimerHandle? handle)
	{
		if (handle != null)
		{
			return Timers.ContainsKey(handle.Id);
		}
		return false;
	}

	public TimerHandle? Loop(TTimerAction action, float interval, int loop, float dilation = 1f, Stat? stat = null, string? reason = null, bool needCheckMaxInterval = true)
	{
		if (!CheckInterval(interval, reason, needCheckMaxInterval) || !CheckLoop(loop) || !CheckDilation(dilation))
		{
			return null;
		}
		return DoAdd(action, interval, loop, dilation, stat, reason);
	}

	public TimerHandle? Forever(TTimerAction action, float interval, float dilation = 1f, Stat? stat = null, string? reason = null, bool needCheckMaxInterval = true)
	{
		if (!CheckInterval(interval, reason, needCheckMaxInterval) || !CheckDilation(dilation))
		{
			return null;
		}
		return DoAdd(action, interval, 0, dilation, stat, reason);
	}

	public TimerHandle? Delay(TTimerAction action, float interval, Stat? stat = null, string? reason = null, bool needCheckMaxInterval = true, float dilation = 1f)
	{
		if (!CheckInterval(interval, reason, needCheckMaxInterval) || !CheckDilation(dilation))
		{
			return null;
		}
		return DoAdd(action, interval, 1, dilation, stat, reason);
	}

	public TimerHandle? EmitOnTime(TTimerAction action, double emitTimeStamp, Stat? stat = null, string? reason = null, bool needCheckMaxInterval = true, float dilation = 1f)
	{
		double interval = emitTimeStamp - Now;
		if (!CheckInterval(interval, reason, needCheckMaxInterval) || !CheckDilation(dilation))
		{
			return null;
		}
		return DoAdd(action, interval, 1, dilation, stat, reason);
	}

	public TimerHandle? Next(TTimerAction action, Stat? stat = null, string? reason = null)
	{
		return DoAdd(action, 1.0, 1, 1f, stat, reason);
	}

	public void PendingRemove_FinalizerThread(TimerHandle handle, string? reason)
	{
		PendingRemoveQueue.Enqueue((handle, reason));
	}

	public bool Remove(TimerHandle? handle)
	{
		if (handle != null)
		{
			Timer timer = Get(handle);
			if (timer != null)
			{
				return DoRemove(timer);
			}
			return false;
		}
		return true;
	}

	public bool IsPause(TimerHandle handle)
	{
		Timer timer = Get(handle);
		if (timer != null)
		{
			return timer.State == EState.Pause;
		}
		return false;
	}

	public bool Pause(TimerHandle handle, string? reason = null)
	{
		Timer timer = Get(handle);
		if (timer == null)
		{
			return false;
		}
		if (timer.State != EState.Normal)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("id", handle.Id);
			buffer[1] = ("state", timer.State);
			instance.Error((ELogModule)22, (ELogAuthor)1, "计时器已废弃或暂停", buffer);
			return false;
		}
		Timer timer2 = timer.Copy();
		timer.State = EState.Trash;
		timer2.Next = (float)(timer2.Next - Now);
		timer2.State = EState.Pause;
		Registry.Unregister(timer);
		Timers[handle.Id] = timer2;
		Registry.Register(timer2, handle, reason, DisposeHandle_FinalizerThread);
		return true;
	}

	public bool Resume(TimerHandle handle)
	{
		Timer timer = Get(handle);
		if (timer == null)
		{
			return false;
		}
		if (timer.State != EState.Pause)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("id", handle.Id);
			buffer[1] = ("state", timer.State);
			instance.Error((ELogModule)22, (ELogAuthor)1, "计时器已废弃或非暂停", buffer);
			return false;
		}
		timer.Next = (float)(timer.Next + Now);
		timer.State = EState.Normal;
		Queue.Push(timer);
		return true;
	}

	public bool ChangeInterval(TimerHandle handle, float interval, string? reason, bool needCheckMaxInterval = true)
	{
		if (!CheckInterval(interval, reason, needCheckMaxInterval))
		{
			return false;
		}
		Timer timer = Get(handle);
		if (timer == null)
		{
			return false;
		}
		if (timer.State == EState.Trash)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("id", handle.Id);
			buffer[1] = ("interval", interval);
			instance.Error((ELogModule)22, (ELogAuthor)1, "计时器已废弃", buffer);
		}
		if (Math.Abs(timer.Interval - (double)interval) < 0.0010000000474974513)
		{
			return true;
		}
		double now = Now;
		if (timer.State == EState.Pause)
		{
			double num = timer.Next + (double)interval - timer.Interval;
			timer.Next = ((num < 0.0) ? 0.0 : num);
			timer.Interval = interval;
			return true;
		}
		Timer timer2 = timer.Copy();
		timer.State = EState.Trash;
		double num2 = timer2.Next + (double)interval - timer2.Interval;
		timer2.Next = ((num2 < now) ? now : num2);
		timer2.Interval = interval;
		Registry.Unregister(timer);
		Timers[handle.Id] = timer2;
		Queue.Push(timer2);
		Registry.Register(timer2, handle, reason, DisposeHandle_FinalizerThread);
		return true;
	}

	public bool ChangeDilation(TimerHandle handle, float dilation, string? reason = null)
	{
		if (!CheckDilation(dilation))
		{
			return false;
		}
		Timer timer = Get(handle);
		if (timer == null)
		{
			return false;
		}
		if (timer.State == EState.Trash)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("id", handle.Id);
			buffer[1] = ("dilation", dilation);
			instance.Error((ELogModule)22, (ELogAuthor)1, "计时器已废弃", buffer);
		}
		if (Math.Abs(timer.Dilation - dilation) < 0.001f)
		{
			return true;
		}
		double now = Now;
		if (timer.State == EState.Pause)
		{
			timer.Next = timer.Next * (double)timer.Dilation / (double)dilation;
			timer.Dilation = dilation;
			return true;
		}
		Timer timer2 = timer.Copy();
		timer.State = EState.Trash;
		timer2.Next = now + (timer2.Next - now) * (double)timer2.Dilation / (double)dilation;
		timer2.Dilation = dilation;
		Registry.Unregister(timer);
		Timers[handle.Id] = timer2;
		Queue.Push(timer2);
		Registry.Register(timer2, handle, reason, DisposeHandle_FinalizerThread);
		return true;
	}

	public float GetNextRemainTime(TimerHandle handle)
	{
		Timer timer = Get(handle);
		if (timer == null)
		{
			return -1f;
		}
		if (timer.State != EState.Normal)
		{
			return -1f;
		}
		return (float)(timer.Next - Now);
	}

	public UniTask Wait(float delay, Stat? stat = null)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		UniTaskCompletionSource tcs = new UniTaskCompletionSource();
		Delay((float _) =>
		{
			tcs.TrySetResult();
		}, delay, stat);
		return tcs.Task;
	}

	public void Clear()
	{
		foreach (KeyValuePair<int, Timer> timer in Timers)
		{
			Timer value = timer.Value;
			Registry.Unregister(value);
			value.State = EState.Trash;
			value.Clear();
		}
		Timers.Clear();
		Queue.Clear();
	}

	private Timer? Get(TimerHandle handle)
	{
		if (handle == null)
		{
			Log.Instance.Error((ELogModule)22, (ELogAuthor)1, "计时器句柄为空", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return DoGet(handle.Id);
	}

	private Timer? DoGet(int id)
	{
		if (id <= 0)
		{
			Log.Instance.Error((ELogModule)22, (ELogAuthor)1, "计时器句柄非法", ("id", (object)id));
			return null;
		}
		if (!Timers.TryGetValue(id, out Timer value))
		{
			Log.Instance.Error((ELogModule)22, (ELogAuthor)1, "计时器句柄不存在", ("id", (object)id));
			return null;
		}
		return value;
	}

	private TimerHandle? DoAdd(TTimerAction action, double interval, int loop, float dilation, Stat? stat, string? reason)
	{
		if (action == null)
		{
			Log.Instance.Error((ELogModule)22, (ELogAuthor)1, "定时器处理方法不存在", ("handle", (object)action));
			return null;
		}
		Stat value = null;
		if (stat == null && !StatWeakMap.TryGetValue(action.Method, out value))
		{
			value = global::Stat.CreateWithStack("TimerAction", 2);
			StatWeakMap.Add(action.Method, value);
		}
		double now = Now;
		TimerHandle timerHandle = new TimerHandle(this);
		Timer timer = new Timer(timerHandle.Id, action, interval, loop, dilation, timerHandle, stat ?? value, reason);
		timer.Now = now;
		timer.Next = now + interval / (double)dilation;
		Timers[timerHandle.Id] = timer;
		Queue.Push(timer);
		Registry.Register(timer, timerHandle, reason, DisposeHandle_FinalizerThread);
		return timerHandle;
	}

	private bool DoRemove(Timer timer)
	{
		Registry.Unregister(timer);
		timer.State = EState.Trash;
		timer.Clear();
		Timers.Remove(timer.Id);
		return true;
	}

	private static bool CheckInterval(double interval, string? reason = null, bool needCheckMaxInterval = true)
	{
		if (interval < 20.0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("MIN_TIME", 20);
			buffer[1] = ("MAX_TIME", 180000);
			buffer[2] = ("interval", interval);
			instance.Error((ELogModule)22, (ELogAuthor)1, "计时器间隔必须在合理范围内，请检查定时器间隔参数", buffer);
			return false;
		}
		if (needCheckMaxInterval && interval > 180000.0)
		{
			if (reason != null)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
				buffer2[0] = ("MIN_TIME", 20);
				buffer2[1] = ("MAX_TIME", 180000);
				buffer2[2] = ("interval", interval);
				buffer2[3] = ("reason", reason);
				instance2.Info((ELogModule)22, (ELogAuthor)1, "计时器间隔较长，此处显式打印辅助定位问题", buffer2);
			}
			else
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
				buffer3[0] = ("MIN_TIME", 20);
				buffer3[1] = ("MAX_TIME", 180000);
				buffer3[2] = ("interval", interval);
				instance3.Error((ELogModule)22, (ELogAuthor)1, "计时器间隔必须在合理范围内，请联系 CC 确认时间是否合理", buffer3);
			}
			return true;
		}
		return true;
	}

	private static bool CheckLoop(int loop)
	{
		if (loop <= 1 || loop > 10)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("MAX_LOOP", 10);
			buffer[1] = ("loop", loop);
			instance.Error((ELogModule)22, (ELogAuthor)1, "计时器次数必须在合理范围内，请检查定时器循环次数参数", buffer);
			return false;
		}
		return true;
	}

	private static bool CheckDilation(float dilation)
	{
		if (dilation <= 0f)
		{
			Log.Instance.Error((ELogModule)22, (ELogAuthor)1, "计时器时间缩放不能小于等于 0 ，请检查定时器时间缩放参数", ("dilation", (object)dilation));
			return false;
		}
		return true;
	}
}

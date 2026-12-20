using System;
using CSharpScript.Core.Framework;

public abstract class ControllerBase
{
	protected IControllerManagerBase Manager;

	protected Stat PerformanceState;

	private bool IsClear;

	private bool DefaultTickSetting = true;

	private bool CanTickInternal = true;

	protected int TickIntervalInFight = 1;

	protected int TickInterval = 1;

	private int CurrentTickInterval;

	private float CurrentTickDeltaTime;

	protected virtual bool IsTickEvenPausedInternal => false;

	public bool IsTickEvenPaused => IsTickEvenPausedInternal;

	private bool CanTick
	{
		get
		{
			return CanTickInternal;
		}
		set
		{
			if (CanTickInternal != value)
			{
				CanTickInternal = value;
				DefaultTickSetting = false;
				CurrentTickInterval = 0;
				CurrentTickDeltaTime = 0f;
			}
		}
	}

	public void SetControllerManager(IControllerManagerBase manager)
	{
		Manager = manager;
	}

	public virtual bool Init()
	{
		return OnInit();
	}

	public virtual bool Clear()
	{
		IsClear = true;
		return OnClear();
	}

	protected void PauseTick()
	{
		CanTick = false;
	}

	protected void ResumeTick()
	{
		CanTick = true;
	}

	protected void InitTickOptimize(int tickInterval = 1, int tickIntervalInFight = 1)
	{
		TickInterval = tickInterval;
		TickIntervalInFight = tickIntervalInFight;
		DefaultTickSetting = false;
	}

	public bool CheckTick(bool inFight, float deltaTime)
	{
		if (DefaultTickSetting)
		{
			return true;
		}
		if (!CanTick)
		{
			return false;
		}
		if (inFight)
		{
			if (TickIntervalInFight < 0)
			{
				return false;
			}
			CurrentTickInterval++;
			CurrentTickDeltaTime += deltaTime;
			if (TickIntervalInFight > CurrentTickInterval)
			{
				return false;
			}
		}
		else
		{
			if (TickInterval < 0)
			{
				return false;
			}
			CurrentTickInterval++;
			CurrentTickDeltaTime += deltaTime;
			if (TickInterval > CurrentTickInterval)
			{
				return false;
			}
		}
		CurrentTickInterval = 0;
		return true;
	}

	public void Tick(float delta)
	{
		if (IsClear)
		{
			return;
		}
		float delta2 = delta;
		if (CurrentTickDeltaTime != 0f)
		{
			delta2 = CurrentTickDeltaTime;
			CurrentTickDeltaTime = 0f;
		}
		try
		{
			OnTick(delta2);
		}
		catch (Exception ex)
		{
			if (ex != null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("name", GetType().Name);
				buffer[1] = ("error", ex.Message);
				instance.ErrorWithStack((ELogModule)148, (ELogAuthor)3, "Tick方法执行异常", ex, buffer);
			}
			else
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("name", GetType().Name);
				buffer2[1] = ("error", ex.ToString());
				instance2.Error((ELogModule)148, (ELogAuthor)3, "Tick方法执行异常", buffer2);
			}
		}
	}

	public void AfterTick(float delta)
	{
		if (!IsClear)
		{
			OnAfterTick(delta);
		}
	}

	public (string, CustomPromise<bool>)? Preload()
	{
		return OnPreload();
	}

	public bool LeaveLevel()
	{
		return OnLeaveLevel();
	}

	public bool ChangeMode()
	{
		return OnChangeMode();
	}

	public void SetPerformanceStateObject(string name, string desc = "", string group = "")
	{
		PerformanceState = Stat.CreateNoFlameGraph(name, desc, group);
	}

	public Stat GetPerformanceStateObject()
	{
		return OnGetPerformanceStateObject();
	}

	protected virtual bool OnInit()
	{
		return true;
	}

	protected virtual void OnTick(float delta)
	{
	}

	protected virtual void OnAfterTick(float delta)
	{
	}

	protected virtual bool OnClear()
	{
		return true;
	}

	protected virtual (string, CustomPromise<bool>)? OnPreload()
	{
		return null;
	}

	protected virtual bool OnLeaveLevel()
	{
		return true;
	}

	protected virtual Stat OnGetPerformanceStateObject()
	{
		return PerformanceState;
	}

	protected virtual bool OnChangeMode()
	{
		return true;
	}
}

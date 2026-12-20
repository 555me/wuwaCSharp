using System;
using System.Collections.Generic;

public class ControllerRegister
{
	private static List<ControllerBase> Controllers = new List<ControllerBase>(1);

	private static List<ControllerBase> TickControllers = new List<ControllerBase>(0);

	public static bool CreateInstance()
	{
		Controllers.Clear();
		TickControllers.Clear();
		if (!ModelAndControllerTest.ControllerTest.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ModelAndControllerTest.ControllerTest 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ModelAndControllerTest.ControllerTest.Instance);
		return true;
	}

	public static bool RegisterTick()
	{
		for (int i = 0; i < TickControllers.Count; i++)
		{
			ControllerBase val = TickControllers[i];
			if (val == null)
			{
				Log.Instance.Error((ELogModule)17, (ELogAuthor)64, "TickController 注册控制器Tick失败", default(ReadOnlySpan<(string, object)>));
				return false;
			}
		}
		if (!Stat.Enable)
		{
			return true;
		}
		for (int j = 0; j < TickControllers.Count; j++)
		{
			ControllerBase val2 = TickControllers[j];
			val2.SetPerformanceStateObject(((object)val2).GetType().Name, "", "");
		}
		return true;
	}

	public static bool Init()
	{
		for (int i = 0; i < Controllers.Count; i++)
		{
			ControllerBase val = Controllers[i];
			if (!val.Init())
			{
				Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 控制器初始化失败", default(ReadOnlySpan<(string, object)>));
				return false;
			}
		}
		return true;
	}

	public static bool Clear()
	{
		bool result = true;
		for (int i = 0; i < Controllers.Count; i++)
		{
			ControllerBase val = Controllers[i];
			try
			{
				if (!val.Clear())
				{
					Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 控制器清理失败", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
			}
			catch (Exception ex)
			{
				Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 控制器清理失败", new ReadOnlySpan<(string, object)>(("ex:", (object)ex.ToString())));
				result = false;
			}
		}
		return result;
	}

	public static bool LeaveLevel()
	{
		bool result = true;
		for (int i = 0; i < Controllers.Count; i++)
		{
			ControllerBase val = Controllers[i];
			try
			{
				if (!val.LeaveLevel())
				{
					Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 控制器退出关卡失败", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
			}
			catch (Exception ex)
			{
				Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 控制器退出关卡失败", new ReadOnlySpan<(string, object)>(("ex:", (object)ex.ToString())));
				result = false;
			}
		}
		return result;
	}

	public static bool ChangeMode()
	{
		bool result = true;
		for (int i = 0; i < Controllers.Count; i++)
		{
			ControllerBase val = Controllers[i];
			try
			{
				if (!val.ChangeMode())
				{
					Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 控制器退出模式失败", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
			}
			catch (Exception ex)
			{
				Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 控制器退出模式失败", new ReadOnlySpan<(string, object)>(("ex:", (object)ex.ToString())));
				result = false;
			}
		}
		return result;
	}

	public static List<(string, CustomPromise<bool>)> Preload()
	{
		List<(string, CustomPromise<bool>)> list = new List<(string, CustomPromise<bool>)>(Controllers.Count);
		(string, CustomPromise<bool>)? tuple = null;
		for (int i = 0; i < Controllers.Count; i++)
		{
			tuple = Controllers[i].Preload();
			if (tuple.HasValue)
			{
				list.Add(tuple.Value);
			}
		}
		return list;
	}

	public static void Tick(float delta, bool isInFight)
	{
		foreach (ControllerBase tickController in TickControllers)
		{
			if (tickController.CheckTick(isInFight, delta) && (!TickSystem.Instance.IsPaused || tickController.IsTickEvenPaused))
			{
				Stat performanceStateObject = tickController.GetPerformanceStateObject();
				if (performanceStateObject != null)
				{
					performanceStateObject.Start();
				}
				tickController.Tick(delta);
				if (performanceStateObject != null)
				{
					performanceStateObject.Stop();
				}
			}
		}
	}

	public static void ClearTick()
	{
		TickControllers.Clear();
	}
}

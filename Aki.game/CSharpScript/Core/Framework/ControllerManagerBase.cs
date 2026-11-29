using System;
using System.Collections.Generic;

namespace CSharpScript.Core.Framework;

[StaticVariableRuleIgnore]
public abstract class ControllerManagerBase : IControllerManagerBase
{
	protected bool IsInFight;

	public bool CreateInstance()
	{
		try
		{
			bool flag = ControllerRegister.CreateInstance();
			bool flag2 = ControllerRegister.RegisterTick();
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("success", flag);
			buffer[1] = ("registerTickSuccess", flag2);
			instance.Info((ELogModule)17, (ELogAuthor)64, "控制器创建单例流程完成", (ReadOnlySpan<(string, object)>)buffer);
			return flag & flag2;
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "控制器创建单例流程失败，请往上查看具体出错模块日志解决问题", new ReadOnlySpan<(string, object)>(("ex:", (object)ex.ToString())));
		}
		return false;
	}

	public virtual bool Init()
	{
		try
		{
			bool flag = ControllerRegister.Init();
			Log.Instance.Info((ELogModule)17, (ELogAuthor)64, "控制器初始化流程完成", new ReadOnlySpan<(string, object)>(("success", (object)flag)));
			return flag;
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)17, (ELogAuthor)64, "控制器初始化流程失败，请往上查看具体出错模块日志解决问题", new ReadOnlySpan<(string, object)>(("ex:", (object)ex.ToString())));
		}
		return false;
	}

	public void Tick(float delta)
	{
		ControllerRegister.Tick(delta, IsInFight);
	}

	public virtual bool Clear()
	{
		try
		{
			bool flag = ControllerRegister.Clear();
			Log.Instance.Info((ELogModule)17, (ELogAuthor)64, "控制器初始化流程完成", new ReadOnlySpan<(string, object)>(("success", (object)flag)));
			if (!flag)
			{
				return false;
			}
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)17, (ELogAuthor)64, "控制器清理执行异常，请往上查看具体出错模块日志解决问题", new ReadOnlySpan<(string, object)>(("ex:", (object)ex.ToString())));
			return false;
		}
		if (!OnClear())
		{
			Log.Instance.Error((ELogModule)17, (ELogAuthor)1, "控制器系统清理失败，请往上查看具体出错模块日志解决问题", default(ReadOnlySpan<(string, object)>));
		}
		ControllerRegister.ClearTick();
		return true;
	}

	public List<(string, CustomPromise<bool>)> Preload()
	{
		return ControllerRegister.Preload();
	}

	public void LeaveLevel()
	{
		try
		{
			bool flag = ControllerRegister.LeaveLevel();
			Log.Instance.Info((ELogModule)17, (ELogAuthor)64, "控制器退出关卡流程完成", new ReadOnlySpan<(string, object)>(("success", (object)flag)));
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)17, (ELogAuthor)64, "控制器退出关卡执行异常，请往上查看具体出错模块日志解决问题", new ReadOnlySpan<(string, object)>(("ex:", (object)ex.ToString())));
		}
		if (!OnLeaveLevel())
		{
			Log.Instance.Error((ELogModule)17, (ELogAuthor)1, "控制器退出关卡失败，请往上查看具体出错模块日志解决问题", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void ChangeMode()
	{
		try
		{
			bool flag = ControllerRegister.ChangeMode();
			Log.Instance.Info((ELogModule)17, (ELogAuthor)64, "控制器退出模式流程完成", new ReadOnlySpan<(string, object)>(("success", (object)flag)));
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)17, (ELogAuthor)64, "控制器退出模式执行异常，请往上查看具体出错模块日志解决问题", new ReadOnlySpan<(string, object)>(("ex:", (object)ex.ToString())));
		}
		if (!OnChangeMode())
		{
			Log.Instance.Error((ELogModule)17, (ELogAuthor)3, "控制器退出模式失败，请往上查看具体出错模块日志解决问题", default(ReadOnlySpan<(string, object)>));
		}
	}

	protected bool OnClear()
	{
		return true;
	}

	protected bool OnLeaveLevel()
	{
		return true;
	}

	protected bool OnChangeMode()
	{
		return true;
	}
}

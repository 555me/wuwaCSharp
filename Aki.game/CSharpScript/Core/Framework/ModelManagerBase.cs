using System;

namespace CSharpScript.Core.Framework;

[StaticVariableRuleIgnore]
public abstract class ModelManagerBase : IModelManagerBase
{
	public bool CreateInstance()
	{
		try
		{
			bool flag = ModelRegister.CreateInstance();
			Log.Instance.Info((ELogModule)17, (ELogAuthor)64, "Model创建单例流程完成", new ReadOnlySpan<(string, object)>(("success", (object)flag)));
			return flag;
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "Model创建单例流程失败，请往上查看具体出错模块日志解决问题", new ReadOnlySpan<(string, object)>(("ex:", (object)ex.ToString())));
		}
		return false;
	}

	public bool Init()
	{
		try
		{
			bool flag = ModelRegister.Init();
			Log.Instance.Info((ELogModule)17, (ELogAuthor)64, "Model初始化完成", new ReadOnlySpan<(string, object)>(("success", (object)flag)));
			return flag;
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)17, (ELogAuthor)64, "Model初始化流程失败，请往上查看具体出错模块日志解决问题", new ReadOnlySpan<(string, object)>(("ex:", (object)ex.ToString())));
		}
		return false;
	}

	public bool Clear()
	{
		try
		{
			bool flag = ModelRegister.Clear();
			Log.Instance.Info((ELogModule)17, (ELogAuthor)64, "Model清理完成", new ReadOnlySpan<(string, object)>(("success", (object)flag)));
			return flag;
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)17, (ELogAuthor)64, "Model清理流程失败，请往上查看具体出错模块日志解决问题", new ReadOnlySpan<(string, object)>(("ex:", (object)ex.ToString())));
		}
		return false;
	}

	public bool LeaveLevel()
	{
		try
		{
			bool flag = ModelRegister.LeaveLevel();
			Log.Instance.Info((ELogModule)17, (ELogAuthor)64, "模块系统退出关卡失败，请往上查看具体出错模块日志解决问题", new ReadOnlySpan<(string, object)>(("success", (object)flag)));
			if (!flag)
			{
				return false;
			}
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)17, (ELogAuthor)64, "模块系统退出关卡失败，请往上查看具体出错模块日志解决问题", new ReadOnlySpan<(string, object)>(("ex:", (object)ex.ToString())));
			return false;
		}
		if (!OnLeaveLevel())
		{
			Log.Instance.Error((ELogModule)17, (ELogAuthor)1, "模块系统退出关卡失败，请往上查看具体出错模块日志解决问题", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return true;
	}

	public bool ChangeMode()
	{
		try
		{
			bool flag = ModelRegister.ChangeMode();
			Log.Instance.Info((ELogModule)17, (ELogAuthor)3, "模块系统退出模式失败，请往上查看具体出错模块日志解决问题", new ReadOnlySpan<(string, object)>(("success", (object)flag)));
			if (!flag)
			{
				return false;
			}
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)17, (ELogAuthor)3, "模块系统退出模式失败，请往上查看具体出错模块日志解决问题", new ReadOnlySpan<(string, object)>(("ex:", (object)ex.ToString())));
			return false;
		}
		if (!OnChangeMode())
		{
			Log.Instance.Error((ELogModule)17, (ELogAuthor)3, "模块系统退出模式失败，请往上查看具体出错模块日志解决问题", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return true;
	}

	protected virtual bool OnInit()
	{
		return true;
	}

	protected virtual bool OnClear()
	{
		return true;
	}

	protected virtual bool OnLeaveLevel()
	{
		return true;
	}

	protected virtual bool OnChangeMode()
	{
		return true;
	}
}

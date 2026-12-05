using System;

namespace CSharpScript.Core.Framework;

[StaticVariableRuleIgnore]
public abstract class ConfigManagerBase : IConfigManagerBase
{
	public bool CreateInstance()
	{
		try
		{
			bool flag = ConfigRegister.CreateInstance();
			Log.Instance.Info((ELogModule)13, (ELogAuthor)64, "配置创建单例流程完成", new ReadOnlySpan<(string, object)>(("success:", (object)flag)));
			return flag;
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "控制器创建单例流程失败，请往上查看具体出错模块日志解决问题", new ReadOnlySpan<(string, object)>(("ex:", (object)ex.ToString())));
		}
		return false;
	}

	public bool Init()
	{
		try
		{
			bool flag = ConfigRegister.Init();
			Log.Instance.Info((ELogModule)13, (ELogAuthor)64, "配置初始化流程结束", new ReadOnlySpan<(string, object)>(("success:", (object)flag)));
			return flag;
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "配置初始化失败，请往上查看具体出错模块日志解决问题", new ReadOnlySpan<(string, object)>(("ex:", (object)ex.ToString())));
		}
		return false;
	}

	public bool Clear()
	{
		try
		{
			bool flag = ConfigRegister.Clear();
			Log.Instance.Info((ELogModule)13, (ELogAuthor)64, "配置清理失败流程结束", new ReadOnlySpan<(string, object)>(("success:", (object)flag)));
			return flag;
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "配置清理失败，请往上查看具体出错模块日志解决问题", new ReadOnlySpan<(string, object)>(("ex:", (object)ex.ToString())));
		}
		return true;
	}

	protected bool OnInit()
	{
		return true;
	}

	protected bool OnClear()
	{
		return true;
	}
}

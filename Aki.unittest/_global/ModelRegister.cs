using System;
using System.Collections.Generic;

public class ModelRegister
{
	private static List<ModelBase> Models = new List<ModelBase>(1);

	public static bool CreateInstance()
	{
		Models.Clear();
		if (!ModelAndControllerTest.ModelTest.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ModelAndControllerTest.ModelTest 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ModelAndControllerTest.ModelTest.Instance);
		return true;
	}

	public static bool Init()
	{
		for (int i = 0; i < Models.Count; i++)
		{
			ModelBase val = Models[i];
			if (!val.Init())
			{
				Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 模块初始化失败", default(ReadOnlySpan<(string, object)>));
				return false;
			}
		}
		return true;
	}

	public static bool Clear()
	{
		bool result = true;
		for (int i = 0; i < Models.Count; i++)
		{
			ModelBase val = Models[i];
			try
			{
				if (!val.Clear())
				{
					Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 模块清理失败", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
			}
			catch (Exception ex)
			{
				Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 模块清理失败", new ReadOnlySpan<(string, object)>(("ex:", (object)ex.ToString())));
				result = false;
			}
		}
		return result;
	}

	public static bool LeaveLevel()
	{
		bool result = true;
		for (int i = 0; i < Models.Count; i++)
		{
			ModelBase val = Models[i];
			try
			{
				if (!val.LeaveLevel())
				{
					Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 模块系统退出关卡失败", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
			}
			catch (Exception ex)
			{
				Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 模块系统退出关卡失败", new ReadOnlySpan<(string, object)>(("ex:", (object)ex.ToString())));
				result = false;
			}
		}
		return result;
	}

	public static bool ChangeMode()
	{
		bool result = true;
		for (int i = 0; i < Models.Count; i++)
		{
			ModelBase val = Models[i];
			try
			{
				if (!val.ChangeMode())
				{
					Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 模块系统退出模式失败", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
			}
			catch (Exception ex)
			{
				Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 模块系统退出模式失败", new ReadOnlySpan<(string, object)>(("ex:", (object)ex.ToString())));
				result = false;
			}
		}
		return result;
	}
}

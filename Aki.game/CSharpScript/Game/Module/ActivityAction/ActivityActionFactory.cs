using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.ActivityAction;

public class ActivityActionFactory : Singleton
{
	private readonly Dictionary<EActivityActionType, Func<ActivityActionBase>> Creators = new Dictionary<EActivityActionType, Func<ActivityActionBase>>();

	[StaticVariableRuleIgnore]
	private static readonly IReadOnlyDictionary<string, string> EmptyParams;

	private static ActivityActionFactory? _instance;

	public static ActivityActionFactory Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new ActivityActionFactory();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Register(EActivityActionType type, Func<ActivityActionBase> creator)
	{
		if (creator != null)
		{
			if (Creators.ContainsKey(type))
			{
				Log.Instance.Warn((ELogModule)199, (ELogAuthor)79, "ActivityActionFactory 重复注册 ActionType，后者覆盖前者", new ReadOnlySpan<(string, object)>(("Type", (object)type)));
			}
			Creators[type] = creator;
		}
	}

	public bool IsRegistered(EActivityActionType type)
	{
		return Creators.ContainsKey(type);
	}

	public ActivityActionBase? Create(EActivityActionType type, IReadOnlyDictionary<string, string>? parameters = null)
	{
		if (!Creators.TryGetValue(type, out Func<ActivityActionBase> value))
		{
			Log.Instance.Error((ELogModule)199, (ELogAuthor)79, "ActivityActionFactory 未注册的 ActionType", new ReadOnlySpan<(string, object)>(("Type", (object)type)));
			return null;
		}
		ActivityActionBase activityActionBase = value();
		if (activityActionBase == null)
		{
			Log.Instance.Error((ELogModule)199, (ELogAuthor)79, "ActivityActionFactory 创建委托返回 null", new ReadOnlySpan<(string, object)>(("Type", (object)type)));
			return null;
		}
		activityActionBase.ParseParams(parameters ?? EmptyParams);
		return activityActionBase;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		ActivityActionFactory? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static ActivityActionFactory()
	{
		EmptyParams = new Dictionary<string, string>();
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

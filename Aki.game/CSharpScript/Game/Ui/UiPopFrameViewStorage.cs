using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Ui;

public class UiPopFrameViewStorage : Singleton
{
	private readonly Dictionary<int, UiPopFrameViewInfo> UiBehaviourPopMap = new Dictionary<int, UiPopFrameViewInfo>();

	private static UiPopFrameViewStorage? _instance;

	public static UiPopFrameViewStorage Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new UiPopFrameViewStorage();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void RegisterUiBehaviourPop(int type, UiPopFrameViewInfo info)
	{
		UiBehaviourPopMap[type] = info;
	}

	public UiPopFrameViewInfo? GetUiBehaviourPopInfo(int type)
	{
		if (!UiBehaviourPopMap.TryGetValue(type, out UiPopFrameViewInfo value))
		{
			return null;
		}
		return value;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		UiPopFrameViewStorage? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static UiPopFrameViewStorage()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

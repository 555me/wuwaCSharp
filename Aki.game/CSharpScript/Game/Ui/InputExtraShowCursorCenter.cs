using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Ui;

public class InputExtraShowCursorCenter : Singleton
{
	private readonly Dictionary<string, IExtraShowCursor> ExtraShowCursorDataMap = new Dictionary<string, IExtraShowCursor>();

	private static InputExtraShowCursorCenter? _instance;

	public static InputExtraShowCursorCenter Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new InputExtraShowCursorCenter();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void RegisterExtraRefreshData(string tag, IExtraShowCursor data)
	{
		ExtraShowCursorDataMap[tag] = data;
		EventSystem.Instance.Emit(EEventName.RefreshCursor);
		Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "注册额外的显示鼠标数据", new ReadOnlySpan<(string, object)>(("Tag", (object)tag)));
	}

	public void UnRegisterExtraRefreshData(string tag)
	{
		ExtraShowCursorDataMap.Remove(tag);
		Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "注销额外的显示鼠标数据", new ReadOnlySpan<(string, object)>(("Tag", (object)tag)));
	}

	public bool CheckShowCursorData()
	{
		foreach (IExtraShowCursor value in ExtraShowCursorDataMap.Values)
		{
			if (value.IsShowCursor())
			{
				return true;
			}
		}
		return false;
	}

	public bool HasExtraShowCursorData()
	{
		return ExtraShowCursorDataMap.Count > 0;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		InputExtraShowCursorCenter? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static InputExtraShowCursorCenter()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

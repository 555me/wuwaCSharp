using System;
using System.Collections.Generic;
using UnrealEngine;

public class LguiSpriteManager : Singleton
{
	private readonly Dictionary<int, LguiSpriteDataLoader> LoaderMap = new Dictionary<int, LguiSpriteDataLoader>();

	private int LastHandleId;

	private static LguiSpriteManager? _instance;

	public static LguiSpriteManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LguiSpriteManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public int LoadAsync(string path, Action<ULGUISpriteData_BaseObject?> onFinish, int priority, string memoryTag = "js_undefined")
	{
		int handleId = ++LastHandleId;
		LguiSpriteDataLoader lguiSpriteDataLoader = LguiSpriteDataLoader.Load(path, (LguiSpriteDataLoader finishedLoader) =>
		{
			LoaderMap.Remove(handleId);
			try
			{
				onFinish(finishedLoader.SpriteData);
			}
			finally
			{
				finishedLoader.Release();
			}
		}, priority, memoryTag);
		if (!lguiSpriteDataLoader.IsFinished)
		{
			LoaderMap[handleId] = lguiSpriteDataLoader;
		}
		return handleId;
	}

	public void CancelAsyncLoad(int handleId)
	{
		if (LoaderMap.Remove(handleId, out LguiSpriteDataLoader value))
		{
			value.Release();
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		LguiSpriteManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static LguiSpriteManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

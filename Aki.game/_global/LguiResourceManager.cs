using System;
using System.Collections.Generic;
using UnrealEngine;

public class LguiResourceManager : Singleton
{
	private readonly Dictionary<int, string> LguiResourceLoadMap = new Dictionary<int, string>();

	public readonly int InvalidId = -1;

	private static LguiResourceManager? _instance;

	public static LguiResourceManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LguiResourceManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public int LoadPrefabByResourceId(string resourceId, UUIItem? parent = null, Action<AActor?, string, ELguiLoadResultType>? callback = null, string memoryTag = "js_undefined")
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		return LoadPrefab(resourcePath, parent, callback, memoryTag);
	}

	public int LoadPrefab(string path, UUIItem? parent = null, Action<AActor?, string, ELguiLoadResultType>? callback = null, string memoryTag = "js_undefined")
	{
		string realMemoryTag = LguiUtil.Instance.GetRootActorMemoryTag(parent, memoryTag);
		bool isCompleted = false;
		int handleId = InvalidId;
		handleId = ResourceSystem.Instance.LoadAsync<UPrefabAsset>(path, (Action<UPrefabAsset, string>)((UPrefabAsset? result, string loadedPath) =>
		{
			isCompleted = true;
			if (handleId != InvalidId)
			{
				LguiResourceLoadMap.Remove(handleId);
			}
			if (result == null)
			{
				Log.Instance.Error((ELogModule)165, (ELogAuthor)10, "资源加载失败,资源不存在", new ReadOnlySpan<(string, object)>(("path", (object)path)));
				callback?.Invoke(null, path, ELguiLoadResultType.Fail);
			}
			else if (GlobalData.World == null)
			{
				Log.Instance.Error((ELogModule)165, (ELogAuthor)10, "资源加载失败,Game.World为空", new ReadOnlySpan<(string, object)>(("path", (object)path)));
				callback?.Invoke(null, path, ELguiLoadResultType.Fail);
			}
			else
			{
				AActor val = ULGUIBPLibrary.LoadPrefabWithAsset((UObject)(object)GlobalData.World, result, (USceneComponent)(object)parent);
				LguiUtil.SetRootActorMemoryTag(val, realMemoryTag);
				if (callback != null)
				{
					callback(val, path, ELguiLoadResultType.Success);
				}
			}
		}), 100, realMemoryTag);
		if (!isCompleted && handleId != InvalidId)
		{
			LguiResourceLoadMap[handleId] = path;
		}
		return handleId;
	}

	public void CancelLoadPrefab(int handleId)
	{
		if (InvalidId != handleId && LguiResourceLoadMap.TryGetValue(handleId, out string _))
		{
			LguiResourceLoadMap.Remove(handleId);
			ResourceSystem.Instance.CancelAsyncLoad(handleId);
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		LguiResourceManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static LguiResourceManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

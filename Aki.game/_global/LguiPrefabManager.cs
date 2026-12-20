using System;
using System.Collections.Generic;
using UnrealEngine;

public class LguiPrefabManager : Singleton
{
	public const int InvalidId = -1;

	private readonly Dictionary<int, LguiPrefabLoader> LoaderMap = new Dictionary<int, LguiPrefabLoader>();

	private readonly Dictionary<int, LguiPrefabBatchLoader> BatchLoaderMap = new Dictionary<int, LguiPrefabBatchLoader>();

	private int HandleId;

	private static LguiPrefabManager? _instance;

	public static LguiPrefabManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LguiPrefabManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public int LoadPrefabByResourceIdAsync(string resourceId, UUIItem? parent = null, Action<AActor?, string, ELguiLoadResultType>? callback = null, string memoryTag = "js_undefined", EResourceLoadPriority priority = (EResourceLoadPriority)100)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		return LoadPrefabAsync(resourcePath, parent, callback, memoryTag, priority);
	}

	public int LoadPrefabAsync(string path, UUIItem? parent = null, Action<AActor?, string, ELguiLoadResultType>? callback = null, string memoryTag = "js_undefined", EResourceLoadPriority priority = (EResourceLoadPriority)100, UWorld? world = null)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		string rootActorMemoryTag = LguiUtil.Instance.GetRootActorMemoryTag(parent, memoryTag);
		bool hasParent = parent != null;
		int handleId = ++HandleId;
		LguiPrefabLoader lguiPrefabLoader = new LguiPrefabLoader(path, priority, rootActorMemoryTag, (LguiPrefabLoader finishedLoader) =>
		{
			OnPrefabLoadFinish(handleId, finishedLoader, parent, hasParent, world, rootActorMemoryTag, callback);
		});
		LoaderMap[handleId] = lguiPrefabLoader;
		lguiPrefabLoader.Start();
		return handleId;
	}

	public int LoadPrefabsAsync(IReadOnlyList<string> paths, UUIItem? parent, Action<AActor?[]> callback, string memoryTag = "js_undefined", EResourceLoadPriority priority = (EResourceLoadPriority)100)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (paths.Count == 0)
		{
			callback(Array.Empty<AActor>());
			return -1;
		}
		string rootActorMemoryTag = LguiUtil.Instance.GetRootActorMemoryTag(parent, memoryTag);
		bool hasParent = parent != null;
		int handleId = ++HandleId;
		LguiPrefabBatchLoader lguiPrefabBatchLoader = new LguiPrefabBatchLoader(paths, priority, rootActorMemoryTag, (LguiPrefabBatchLoader finishedLoader) =>
		{
			OnBatchLoadFinish(handleId, finishedLoader, paths, parent, hasParent, rootActorMemoryTag, callback);
		});
		BatchLoaderMap[handleId] = lguiPrefabBatchLoader;
		lguiPrefabBatchLoader.Start();
		return handleId;
	}

	public AActor? Instantiate(UPrefabAsset? prefab, UUIItem? parent, string memoryTag = "js_undefined")
	{
		string rootActorMemoryTag = LguiUtil.Instance.GetRootActorMemoryTag(parent, memoryTag);
		return InstantiateInternal(prefab, parent, rootActorMemoryTag, null);
	}

	public void CancelAsyncLoad(int handleId)
	{
		LguiPrefabBatchLoader value2;
		if (LoaderMap.Remove(handleId, out LguiPrefabLoader value))
		{
			value.Release();
		}
		else if (BatchLoaderMap.Remove(handleId, out value2))
		{
			value2.Release();
		}
	}

	private void OnPrefabLoadFinish(int handleId, LguiPrefabLoader loader, UUIItem? parent, bool hasParent, UWorld? world, string rootActorMemoryTag, Action<AActor?, string, ELguiLoadResultType>? callback)
	{
		LoaderMap.Remove(handleId);
		try
		{
			AActor val = null;
			if (loader.Prefab != null && CanInstantiate(parent, hasParent, world, loader.Path))
			{
				val = InstantiateInternal(loader.Prefab, parent, rootActorMemoryTag, world);
			}
			callback?.Invoke(val, loader.Path, (val == null) ? ELguiLoadResultType.Fail : ELguiLoadResultType.Success);
		}
		finally
		{
			loader.Release();
		}
	}

	private void OnBatchLoadFinish(int handleId, LguiPrefabBatchLoader batchLoader, IReadOnlyList<string> paths, UUIItem? parent, bool hasParent, string rootActorMemoryTag, Action<AActor?[]> callback)
	{
		BatchLoaderMap.Remove(handleId);
		AActor[] array = new AActor[batchLoader.Count];
		try
		{
			if (CanInstantiate(parent, hasParent, null, null))
			{
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = InstantiateInternal(batchLoader.GetPrefab(i), parent, rootActorMemoryTag, null);
				}
			}
			else
			{
				Log.Instance.Warn((ELogModule)168, (ELogAuthor)44, "批量加载预制体回来后父节点或World已失效", new ReadOnlySpan<(string, object)>(("paths", (object)string.Join(",", paths))));
			}
			callback(array);
		}
		finally
		{
			batchLoader.Release();
		}
	}

	private static bool CanInstantiate(UUIItem? parent, bool hasParent, UWorld? world, string? logPath)
	{
		if ((world ?? GlobalData.World) == null)
		{
			if (logPath != null)
			{
				Log.Instance.Error((ELogModule)168, (ELogAuthor)44, "资源加载失败,Game.World为空", new ReadOnlySpan<(string, object)>(("path", (object)logPath)));
			}
			return false;
		}
		if (hasParent && !((UnrealObject)parent).IsValid())
		{
			if (logPath != null)
			{
				Log.Instance.Warn((ELogModule)168, (ELogAuthor)44, "加载预制体回来后父节点已销毁", new ReadOnlySpan<(string, object)>(("path", (object)logPath)));
			}
			return false;
		}
		return true;
	}

	private static AActor? InstantiateInternal(UPrefabAsset? prefab, UUIItem? parent, string rootActorMemoryTag, UWorld? world)
	{
		if (world == null)
		{
			world = GlobalData.World;
		}
		if (prefab == null || world == null)
		{
			return null;
		}
		AActor val = ULGUIBPLibrary.LoadPrefabWithAsset((UObject)(object)world, prefab, (USceneComponent)(object)parent);
		LguiUtil.SetRootActorMemoryTag(val, rootActorMemoryTag);
		return val;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		LguiPrefabManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static LguiPrefabManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

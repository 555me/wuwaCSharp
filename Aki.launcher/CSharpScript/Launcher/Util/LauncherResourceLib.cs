using System;
using System.Collections.Generic;
using CSharpScript.Typing;
using UnrealEngine;
using UnrealEngine.Interface;

namespace CSharpScript.Launcher.Util;

public class LauncherResourceLib : Singleton
{
	private int GlobalId;

	private UKuroResourceManager? ResourceManager;

	private Dictionary<int, Action>? CallbackMap;

	private bool IsInit;

	private bool IsOpenMemoryTag = true;

	private readonly Dictionary<string, FName> CacheNameMap = new Dictionary<string, FName>();

	private static LauncherResourceLib? _instance;

	public static LauncherResourceLib Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LauncherResourceLib();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public FName GetDynamicFName(string key)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (!CacheNameMap.TryGetValue(key, out var value))
		{
			value = new FName(key);
			CacheNameMap[key] = value;
		}
		return value;
	}

	public void Initialize()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		if (!IsInit)
		{
			IsInit = true;
			IsOpenMemoryTag = !KuroApplication.IsBuildShipping();
			CallbackMap = new Dictionary<int, Action>();
			ResourceManager = new UKuroResourceManager();
			ResourceManager.LoadResourceDelegate.Bind((Action<int>)OnLoadComplete);
		}
	}

	public T? Load<T>(string path, int priority = 0, string memoryTag = "js_call_launch") where T : UObject, IUnrealUObject
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		T result = default;
		if (ResourceManager == null || !((UnrealObject)ResourceManager).IsValid())
		{
			LauncherLog.Instance.Error("LauncherResourceLib尚未初始化，就使用了Load接口！", default(ReadOnlySpan<(string, object)>));
			return result;
		}
		if (!CheckPath(path))
		{
			return result;
		}
		int num = GlobalId++;
		int num2;
		if (IsOpenMemoryTag)
		{
			FName dynamicFName = GetDynamicFName(memoryTag);
			num2 = ResourceManager.LoadAsyncWithIdAndTag(path, num, priority, dynamicFName);
		}
		else
		{
			num2 = ResourceManager.LoadAsyncWithId(path, num, priority);
		}
		if (num2 == -1)
		{
			LauncherLog.Instance.Error("LauncherResourceLib.Load()传入的handleId重复！", ("handleId", (object)num));
			return result;
		}
		UClassStackOnlyPtr val = ((IUnrealUObject)T/*cast due to constrained. prefix*/).StaticClass();
		if (!val.IsValid())
		{
			LauncherLog.Instance.Error("LauncherResourceLib.Load()传入的目标类型为空", default(ReadOnlySpan<(string, object)>));
			return result;
		}
		if (!val.IsValid())
		{
			LauncherLog.Instance.Error("LauncherResourceLib.Load()传入的目标类型无效", default(ReadOnlySpan<(string, object)>));
			return result;
		}
		if (num2 == 1)
		{
			return GetAsset<T>(path, num);
		}
		if (!ResourceManager.WaitComplete(num, 0f))
		{
			LauncherLog.Instance.Error("LauncherResourceLib.Load()加载资源失败！", ("Path", (object)path));
			return result;
		}
		return GetAsset<T>(path, num);
	}

	public int LoadAsync<T>(string? path, Action<T?, string> callback, int priority = 0, string memoryTag = "js_call_launch") where T : UObject, IUnrealUObject
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		int id = -1;
		if (ResourceManager == null || !((UnrealObject)ResourceManager).IsValid())
		{
			LauncherLog.Instance.Error("LauncherResourceLib尚未初始化，就使用了Load接口！", default(ReadOnlySpan<(string, object)>));
			return id;
		}
		if (!CheckPath(path))
		{
			return id;
		}
		id = GlobalId++;
		int num;
		if (IsOpenMemoryTag)
		{
			FName dynamicFName = GetDynamicFName(memoryTag);
			num = ResourceManager.LoadAsyncWithIdAndTag(path, id, priority, dynamicFName);
		}
		else
		{
			num = ResourceManager.LoadAsyncWithId(path, id, priority);
		}
		if (num == 1)
		{
			Cb();
		}
		else
		{
			CallbackMap[id] = Cb;
		}
		return id;
		void Cb()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			UClassStackOnlyPtr val = ((IUnrealUObject)T/*cast due to constrained. prefix*/).StaticClass();
			if (!val.IsValid())
			{
				LauncherLog.Instance.Error("LauncherResourceLib.Load()传入的目标类型无效", default(ReadOnlySpan<(string, object)>));
				ReturnAsset(default, path);
			}
			else
			{
				T asset = GetAsset<T>(path, id);
				ReturnAsset(asset, path);
			}
		}
		void ReturnAsset(T? asset, string pathStr)
		{
			try
			{
				callback(asset, pathStr);
			}
			catch (Exception ex)
			{
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("路径", pathStr);
				buffer[1] = ("错误", ex.Message);
				instance.ErrorWithStack("资源加载回调方法执行异常", ex, buffer);
			}
		}
	}

	private T? GetAsset<T>(string path, int handleId) where T : UObject, IUnrealUObject
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		UObject asset = ResourceManager.GetAsset(handleId);
		ResourceManager.Release(handleId);
		UClassStackOnlyPtr val = ((IUnrealUObject)T/*cast due to constrained. prefix*/).StaticClass();
		if (!val.IsValid())
		{
			LauncherLog.Instance.Error("LauncherResourceLib.Load()加载的asset的type无效", ("path", (object)path));
			return default;
		}
		if (asset == null)
		{
			LauncherLog.Instance.Error("LauncherResourceLib.Load()加载到的资源为空", ("path", (object)path));
			return default;
		}
		if (!((UnrealObject)asset).IsValid())
		{
			LauncherLog.Instance.Error("LauncherResourceLib.Load()加载到的资源无效", ("path", (object)path));
			return default;
		}
		if (!(asset is T))
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("path", path);
			ref(string, object) reference = ref buffer[1];
			UClassStackOnlyPtr val2 = ((UnrealUObject)asset).GetClass();
			reference = ("assetType", val2.GetName());
			buffer[2] = ("desireType", val.GetName());
			instance.Error("LauncherResourceLib.Load()加载到的资源与传入类型不匹配", buffer);
			return default;
		}
		return (T)(object)((asset is T) ? asset : null);
	}

	private bool CheckPath(string? path)
	{
		if (path == null)
		{
			LauncherLog.Instance.Error("路径为空", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (path.Length == 0)
		{
			LauncherLog.Instance.Error("路径长度为零", ("路径", (object)path));
			return false;
		}
		if (!path.StartsWith("/"))
		{
			LauncherLog.Instance.Error("传入资源路径不符合规范", ("路径", (object)path));
			return false;
		}
		return true;
	}

	private void OnLoadComplete(int handleId)
	{
		if (CallbackMap != null && CallbackMap.TryGetValue(handleId, out Action value))
		{
			CallbackMap.Remove(handleId);
			value();
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		LauncherResourceLib? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static LauncherResourceLib()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}

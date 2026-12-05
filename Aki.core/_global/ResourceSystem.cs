using System;
using System.Collections.Generic;
using CSharpScript.Typing;
using UnrealEngine;
using UnrealEngine.Extension;
using UnrealEngine.Interface;

public class ResourceSystem : Singleton
{
	public enum EResourceLoadPriority
	{
		Default = 100,
		Preload,
		Ui,
		BattleUi,
		Catapult,
		BeginSkill,
		Max
	}

	public enum EAsyncLoadResult
	{
		Error = -1,
		Loading,
		Completed
	}

	public class LoadCallbackTask
	{
		public int Id { get; private set; }

		public int Priority { get; private set; }

		public TimerHandle? TimeoutTimer { get; private set; }

		public Action Callback { get; private set; }

		public LoadCallbackTask(int id, int priority, TimerHandle? timeoutTimer, Action callback)
		{
			Id = id;
			Priority = priority;
			TimeoutTimer = timeoutTimer;
			Callback = callback;
		}
	}

	public const int CHECK_STREAMING_INTERVAL = 100;

	public const int CHECK_RENDERASSETS_INTERVAL = 100;

	public const float STREAMING_SOURCE_RADIUS = 7000f;

	public const float RENDER_ASSETS_RADIUS = 7000f;

	public const int RENDER_ASSETS_TIMEOUT = 40000;

	public const int WAIT_RENDER_ASSET_DURATION = 42;

	public const int SYNC_LOAD_PRIORITY = 1073741823;

	public const int ASYNC_LOAD_TIMEOUT_MS = 60000;

	private UKuroResourceManager KuroResourceManager;

	private readonly Dictionary<int, LoadCallbackTask> LoadingTaskMap = new Dictionary<int, LoadCallbackTask>();

	private readonly PriorityQueue<LoadCallbackTask> DelayTaskQueue = new PriorityQueue<LoadCallbackTask>((LoadCallbackTask a, LoadCallbackTask b) => (a.Priority != b.Priority) ? (b.Priority - a.Priority) : (a.Id - b.Id));

	private readonly HashSet<int> CancelIdSet = new HashSet<int>();

	private readonly TimeLimit TaskTimeLimit = new TimeLimit();

	private bool Updating;

	private readonly Dictionary<string, UObject> TypeCache = new Dictionary<string, UObject>();

	private readonly Stat StatLoad = Stat.Create("RS.Load");

	private readonly Stat StatLoadAsync = Stat.Create("RS.LoadASync");

	private readonly Stat StatLoadAsyncCallback = Stat.Create("RS.LoadAsyncCallback");

	private readonly Stat StatUpdateDelayCallback = Stat.Create("RS.UpdateDelayCallback");

	private int HandleId;

	private bool InternalIsAsyncLoadingThreadEnabled;

	public const int InvalidId = -1;

	private bool IsOpenMemoryTag = true;

	private static ResourceSystem? _instance;

	public static ResourceSystem Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new ResourceSystem();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public bool IsMemoryTagOpen()
	{
		return IsOpenMemoryTag;
	}

	public void Initialize()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		IsOpenMemoryTag = !KuroApplication.IsBuildShipping();
		KuroResourceManager = new UKuroResourceManager();
		KuroResourceManager.LoadResourceDelegate.Bind((Action<int>)((int id) =>
		{
			Instance.OnLoadComplete(id);
		}));
		LoadingTaskMap.Clear();
		TypeCache.Clear();
		InternalIsAsyncLoadingThreadEnabled = KuroApplication.IsAsyncLoadingThreadEnabled();
	}

	public void SetCallbackTimeLimit(int millisecond)
	{
		TaskTimeLimit.Limit = millisecond * 1000;
	}

	public void UpdateDelayCallback(bool reset = true)
	{
		if (Updating)
		{
			return;
		}
		Updating = true;
		while (!DelayTaskQueue.Empty && !TaskTimeLimit.IsTimeLimitExceeded())
		{
			LoadCallbackTask loadCallbackTask = DelayTaskQueue.Pop();
			if (CancelIdSet.Remove(loadCallbackTask.Id))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("ResourceSystem.Instance.Instance.DelayTaskQueue.Empty", DelayTaskQueue.Empty);
				buffer[1] = ("IsTimeLimitExceeded", TaskTimeLimit.IsTimeLimitExceeded());
				instance.Info((ELogModule)20, (ELogAuthor)1, "预加载回调执行失败，任务已被取消", buffer);
			}
			else
			{
				loadCallbackTask.Callback();
			}
		}
		if (reset)
		{
			TaskTimeLimit.ResetCost();
		}
		Updating = false;
	}

	private void PreloadTypes(HashSet<string> set, Action? callback = null, string memoyTag = "js_undefined")
	{
		if (set.Count == 0)
		{
			callback?.Invoke();
		}
		long startTime = DateTime.Now.Ticks / 10000;
		foreach (string key in set)
		{
			LoadTypeAsync(key, () =>
			{
				set.Remove(key);
				if (set.Count == 0)
				{
					long num = DateTime.Now.Ticks / 10000;
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("count", set.Count);
					buffer[1] = ("cost", num - startTime);
					instance.Info((ELogModule)20, (ELogAuthor)1, "预加载类型结束 ", buffer);
					callback?.Invoke();
				}
			}, memoyTag);
		}
	}

	public void PreloadSimpleTypes(Action? callback = null)
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (string key in ClassDefine.typeDefined.Keys)
		{
			if (!TypeCache.ContainsKey(key) && ClassDefine.typeDefined[key].Item3 == ETypeLoadKind.Preload && ClassDefine.typeDefined[key].Item1 != ClassDefine.EType.Class)
			{
				hashSet.Add(key);
			}
		}
		PreloadTypes(hashSet, callback, "PreloadSimpleTypes");
	}

	public void PreloadOtherTypes(Action? callback = null)
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (string key in ClassDefine.typeDefined.Keys)
		{
			if (!TypeCache.ContainsKey(key) && ClassDefine.typeDefined[key].Item3 == ETypeLoadKind.Preload)
			{
				hashSet.Add(key);
			}
		}
		PreloadTypes(hashSet, callback, "PreloadOtherTypes");
	}

	private (ClassDefine.EType, string, ETypeLoadKind)? GetTypeDefined(string name)
	{
		if (!ClassDefine.typeDefined.TryGetValue(name, out (ClassDefine.EType, string, ETypeLoadKind) value))
		{
			Log.Instance.Error((ELogModule)20, (ELogAuthor)1, "该类型没有注册", ("name", (object)name));
			return null;
		}
		return value;
	}

	private string? GetTypePath(string name, (ClassDefine.EType, string, ETypeLoadKind) define)
	{
		string item = define.Item2;
		if (string.IsNullOrEmpty(item))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("name", name);
			buffer[1] = ("type", define.Item1);
			instance.Error((ELogModule)20, (ELogAuthor)1, "加载类型路径为空", buffer);
			return null;
		}
		return item;
	}

	private void LoadType(string name)
	{
		if (TypeCache.ContainsKey(name))
		{
			return;
		}
		(ClassDefine.EType, string, ETypeLoadKind)? typeDefined = GetTypeDefined(name);
		if (!typeDefined.HasValue)
		{
			return;
		}
		string typePath = GetTypePath(name, typeDefined.Value);
		if (!string.IsNullOrEmpty(typePath))
		{
			ClassDefine.EType item = typeDefined.Value.Item1;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("name", name);
			buffer[1] = ("type", item);
			buffer[2] = ("path", typePath);
			instance.Warn((ELogModule)20, (ELogAuthor)1, "运行时加载类型", buffer);
			UObject val = null;
			switch (item)
			{
			case ClassDefine.EType.Class:
				val = (UObject)(object)this.Load<UBlueprintGeneratedClass>(typePath, "js_undefined");
				break;
			case ClassDefine.EType.Struct:
				val = (UObject)(object)this.Load<UUserDefinedStruct>(typePath, "js_undefined");
				break;
			case ClassDefine.EType.Enum:
				val = (UObject)(object)this.Load<UUserDefinedEnum>(typePath, "js_undefined");
				break;
			default:
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("name", name);
				buffer2[1] = ("type", item);
				buffer2[2] = ("path", typePath);
				instance2.Error((ELogModule)20, (ELogAuthor)1, "加载类型错误", buffer2);
				return;
			}
			}
			if (val == null)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
				buffer3[0] = ("name", name);
				buffer3[1] = ("type", item);
				buffer3[2] = ("path", typePath);
				instance3.Error((ELogModule)20, (ELogAuthor)1, "加载类型失败", buffer3);
			}
			else
			{
				TypeCache[name] = val;
			}
		}
	}

	public UObject? GetLoadedType(string name)
	{
		if (!TypeCache.TryGetValue(name, out UObject value))
		{
			Log.Instance.Error((ELogModule)20, (ELogAuthor)1, "获取已加载类型失败，调用前请先加载", ("name", (object)name));
		}
		return value;
	}

	public void LoadTypeAsync(string name, Action callback, string memoryTag = "js_undefined")
	{
		if (TypeCache.ContainsKey(name))
		{
			callback();
			return;
		}
		(ClassDefine.EType, string, ETypeLoadKind)? typeDefined = GetTypeDefined(name);
		if (!typeDefined.HasValue)
		{
			return;
		}
		string typePath = GetTypePath(name, typeDefined.Value);
		if (string.IsNullOrEmpty(typePath))
		{
			return;
		}
		ClassDefine.EType type = typeDefined.Value.Item1;
		Action<UObject, string> callback2 = (UObject? asset, string p) =>
		{
			if (asset == null)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("name", name);
				buffer2[1] = ("type", type);
				buffer2[2] = ("path", p);
				instance2.Error((ELogModule)20, (ELogAuthor)1, "预加载类型失败", buffer2);
			}
			else
			{
				TypeCache[name] = asset;
			}
			callback();
		};
		switch (type)
		{
		case ClassDefine.EType.Class:
			this.LoadAsync<UBlueprintGeneratedClass>(typePath, (Action<UBlueprintGeneratedClass?, string>?)callback2, 100, memoryTag);
			return;
		case ClassDefine.EType.Struct:
			this.LoadAsync<UUserDefinedStruct>(typePath, (Action<UUserDefinedStruct?, string>?)callback2, 100, memoryTag);
			return;
		case ClassDefine.EType.Enum:
			this.LoadAsync<UUserDefinedEnum>(typePath, (Action<UUserDefinedEnum?, string>?)callback2, 100, memoryTag);
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("name", name);
		buffer[1] = ("type", type);
		buffer[2] = ("path", typePath);
		instance.Error((ELogModule)20, (ELogAuthor)1, "预加载类型错误", buffer);
		callback();
	}

	private void OnLoadComplete(int id)
	{
		if (LoadingTaskMap.TryGetValue(id, out LoadCallbackTask value))
		{
			LoadingTaskMap.Remove(id);
			DelayTaskQueue.Push(value);
			UpdateDelayCallback(reset: false);
		}
	}

	private bool CheckPath(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			Log.Instance.Error((ELogModule)20, (ELogAuthor)1, "路径为空", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (!path.StartsWith("/"))
		{
			Log.Instance.Error((ELogModule)20, (ELogAuthor)1, "传入资源路径不符合规范", ("path", (object)path));
			return false;
		}
		return true;
	}

	private Nullable GetClass<T>(string path) where T : UObject, IUnrealUObject
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckPath(path))
		{
			return null;
		}
		UClassStackOnlyPtr val = ((IUnrealUObject)T/*cast due to constrained. prefix*/).StaticClass();
		if (!val.IsValid())
		{
			Log.Instance.Error((ELogModule)20, (ELogAuthor)1, "传入类型获取到的 UE Class 无效", ("path", (object)path));
			return null;
		}
		return ClassExtension.ToWeakClass(val);
	}

	private T? GetAsset<T>(string path, int id) where T : UObject, IUnrealUObject
	{
		UObject asset = KuroResourceManager.GetAsset(id);
		KuroResourceManager.Release(id);
		if (!CheckAsset<T>(asset, path))
		{
			return default;
		}
		return (T)(object)((asset is T) ? asset : null);
	}

	private bool CheckAsset<T>(UObject? asset, string path) where T : UObject, IUnrealUObject
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		if (asset == null || !((UnrealObject)asset).IsValid())
		{
			Log.Instance.Error((ELogModule)20, (ELogAuthor)1, "资源加载资产无效", ("path", (object)path));
			return false;
		}
		if (!(asset is T))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("path", path);
			buffer[1] = ("type", typeof(T).Name);
			ref(string, object) reference = ref buffer[2];
			UClassStackOnlyPtr val = ((UnrealUObject)asset).GetClass();
			reference = ("asset", val.GetName());
			instance.Error((ELogModule)20, (ELogAuthor)1, "传入类型与资产类型不匹配", buffer);
			return false;
		}
		if (UKuroResourceSystemFunctionLibrary.IsAssetBlocked(path))
		{
			Log.Instance.Error((ELogModule)20, (ELogAuthor)1, "标记为废弃资源被加载", ("path", (object)path));
			return false;
		}
		return true;
	}

	public T? Load<T>(string path, string memoryTag = "js_undefined") where T : UObject
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (memoryTag == null)
		{
			memoryTag = "js_undefined";
		}
		if (!GetClass<T>(path).HasValue)
		{
			return default;
		}
		int num = ++HandleId;
		EAsyncLoadResult eAsyncLoadResult = EAsyncLoadResult.Error;
		if (IsOpenMemoryTag)
		{
			Nullable dynamicFName = FNameUtil.GetDynamicFName(memoryTag);
			eAsyncLoadResult = (EAsyncLoadResult)KuroResourceManager.LoadWithIdAndTag(path, num, dynamicFName.Value);
		}
		else
		{
			eAsyncLoadResult = (EAsyncLoadResult)KuroResourceManager.LoadWithId(path, num);
		}
		if (eAsyncLoadResult == EAsyncLoadResult.Error)
		{
			Log.Instance.Error((ELogModule)20, (ELogAuthor)1, "资源加载异常", ("path", (object)path));
			return default;
		}
		return GetAsset<T>(path, num);
	}

	public T? GetLoadedAsset<T>(string path) where T : UObject
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = GetClass<T>(path);
		if (!val.HasValue)
		{
			return default;
		}
		UClass val2 = val.Value.Get();
		if (val2 == null || !((UnrealObject)val2).IsValid())
		{
			return default;
		}
		UObject loadedAsset = KuroResourceManager.GetLoadedAsset(path);
		if (!CheckAsset<T>(loadedAsset, path))
		{
			return default;
		}
		return (T)(object)((loadedAsset is T) ? loadedAsset : null);
	}

	public bool CheckAssetLoaded<T>(string path) where T : UObject
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = GetClass<T>(path);
		if (!val.HasValue)
		{
			return false;
		}
		if (!val.Value.IsValid(false, false))
		{
			return false;
		}
		UObject loadedAsset = KuroResourceManager.GetLoadedAsset(path);
		if (loadedAsset == null || !((UnrealObject)loadedAsset).IsValid() || !((UnrealUObject)loadedAsset).IsA(TWeakObjectPtrExtensions.GetClass<UClass>(val.Value)))
		{
			return false;
		}
		return true;
	}

	public int LoadAsync<T>(string path, Action<T?, string>? callback, EResourceLoadPriority priority, string memoryTag = "js_undefined") where T : UObject, IUnrealUObject
	{
		return LoadAsync(path, callback, (int)priority, memoryTag);
	}

	public int LoadAsync<T>(string path, Action<T?, string>? callback, int priority = 100, string memoryTag = "js_undefined") where T : UObject, IUnrealUObject
	{
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		if (callback == null)
		{
			Log.Instance.Error((ELogModule)20, (ELogAuthor)1, "资源加载回调方法为空", ("path", (object)path));
			return -1;
		}
		if (priority < 100 || priority >= 106)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("path", path);
			buffer[1] = ("priority", priority);
			instance.Error((ELogModule)20, (ELogAuthor)1, "资源加载优先级错误", buffer);
			return -1;
		}
		int id = ++HandleId;
		Stat callbackStat = null;
		if (!GetClass<T>(path).HasValue)
		{
			DelayTaskQueue.Push(new LoadCallbackTask(id, priority, null, () =>
			{
				TryCallback(callback, default, path, callbackStat);
			}));
			return -1;
		}
		EAsyncLoadResult eAsyncLoadResult = EAsyncLoadResult.Error;
		if (IsOpenMemoryTag)
		{
			Nullable dynamicFName = FNameUtil.GetDynamicFName(memoryTag ?? "js_undefined");
			eAsyncLoadResult = (EAsyncLoadResult)KuroResourceManager.LoadAsyncWithIdAndTag(path, id, priority, dynamicFName.Value);
		}
		else
		{
			eAsyncLoadResult = (EAsyncLoadResult)KuroResourceManager.LoadAsyncWithId(path, id, priority);
		}
		switch (eAsyncLoadResult)
		{
		case EAsyncLoadResult.Error:
			Log.Instance.Error((ELogModule)20, (ELogAuthor)1, "资源加载错误", ("path", (object)path));
			DelayTaskQueue.Push(new LoadCallbackTask(id, priority, null, () =>
			{
				TryCallback(callback, default, path, callbackStat);
			}));
			id = -1;
			break;
		case EAsyncLoadResult.Loading:
		{
			TimerHandle timerHandle = TimerSystem.Instance.Delay((float _) =>
			{
				Log.Instance.Error((ELogModule)20, (ELogAuthor)31, "资源加载超时", ("path", (object)path));
			}, 60000f);
			LoadingTaskMap[id] = new LoadCallbackTask(id, priority, timerHandle, () =>
			{
				if (timerHandle != null && timerHandle.Valid())
				{
					TimerSystem.Instance.Remove(timerHandle);
				}
				TryCallback(callback, GetAsset<T>(path, id), path, callbackStat);
			});
			break;
		}
		case EAsyncLoadResult.Completed:
			DelayTaskQueue.Push(new LoadCallbackTask(id, priority, null, () =>
			{
				TryCallback(callback, GetAsset<T>(path, id), path, callbackStat);
			}));
			UpdateDelayCallback(reset: false);
			break;
		}
		return id;
	}

	private void TryCallback<T>(Action<T?, string> callback, T? asset, string path, Stat? stat)
	{
		double microseconds = KuroTime.GetMicroseconds64();
		try
		{
			callback(asset, path);
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("path", path);
			buffer[1] = ("error", ex.Message);
			instance.ErrorWithStack((ELogModule)20, (ELogAuthor)1, "资源加载回调方法执行异常", ex, buffer);
		}
		double microseconds2 = KuroTime.GetMicroseconds64();
		TaskTimeLimit.AddCost(microseconds2 - microseconds);
	}

	public void CancelAsyncLoad(int id)
	{
		KuroResourceManager.Release(id);
		if (LoadingTaskMap.TryGetValue(id, out LoadCallbackTask value))
		{
			if (value.TimeoutTimer != null && value.TimeoutTimer.Valid())
			{
				TimerSystem.Instance.Remove(value.TimeoutTimer);
			}
			LoadingTaskMap.Remove(id);
		}
		else
		{
			CancelIdSet.Add(id);
		}
	}

	public bool IsAsyncLoadingThreadEnabled()
	{
		return InternalIsAsyncLoadingThreadEnabled;
	}

	public void DebugDumpLoadingAssets()
	{
		KuroResourceManager.DebugDumpLoadingAssets();
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		ResourceSystem? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static ResourceSystem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

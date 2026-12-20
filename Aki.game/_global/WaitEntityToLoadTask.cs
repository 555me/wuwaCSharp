using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class WaitEntityToLoadTask : IStaticVariableResetter
{
	public static Func<Vector>? GetPlayerVelocityOverride;

	private readonly Func<EntityHandle?, Action<ELoadResultType>, ELoadResultType> LoadEntityCallback = (EntityHandle? _, Action<ELoadResultType> _) => ELoadResultType.None;

	private readonly Action<EntityHandle, Action<ELoadResultType>> AddEntityToAwake = (EntityHandle _, Action<ELoadResultType> _) =>
	{
	};

	private static Pool<EntityHandleCallbackPair> EntityHandleCallbackPairPool;

	private readonly Dictionary<EntityHandle, EntityHandleCallbackPair> QueuedAwakeEntities = new Dictionary<EntityHandle, EntityHandleCallbackPair>();

	private readonly EntityToLoadFilterChain FilterChain = EntityToLoadFilterChain.Create();

	private long InLoadingEntityCount;

	private long CurrentEntityFrameInterval;

	private TimerHandle? DelayTickTimerId;

	private long CachedFrame;

	static WaitEntityToLoadTask()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public WaitEntityToLoadTask(Func<EntityHandle?, Action<ELoadResultType>, ELoadResultType> loadEntityCallback, Action<EntityHandle, Action<ELoadResultType>> addEntityToAwake)
	{
		LoadEntityCallback = loadEntityCallback;
		AddEntityToAwake = addEntityToAwake;
	}

	public void OnInit()
	{
		RegisterEvents();
		InLoadingEntityCount = 0L;
	}

	public void OnClear()
	{
		UnregisterEvents();
		QueuedAwakeEntities.Clear();
		if (DelayTickTimerId != null)
		{
			TimerSystem.Instance.Remove(DelayTickTimerId);
			DelayTickTimerId = null;
		}
		FilterChain.Cleanup();
	}

	private void RegisterEvents()
	{
		EventSystem.Instance.Add(EEventName.EntityToLoadFilterCreated, (Delegate)new Action<EntityToLoadFilter>(OnEntityToLoadFilterCreated));
		EventSystem.Instance.Add(EEventName.EntityToLoadFilterDestroyed, (Delegate)new Action<EntityToLoadFilter>(OnEntityToLoadFilterDestroyed));
		EventSystem.Instance.Add<IEntityToLoadParam>(EEventName.EntityToLoadParamUpdated, DelayInvoke);
	}

	private void UnregisterEvents()
	{
		EventSystem.Instance.Remove(EEventName.EntityToLoadFilterCreated, (Delegate)new Action<EntityToLoadFilter>(OnEntityToLoadFilterCreated));
		EventSystem.Instance.Remove(EEventName.EntityToLoadFilterDestroyed, (Delegate)new Action<EntityToLoadFilter>(OnEntityToLoadFilterDestroyed));
		EventSystem.Instance.Remove(EEventName.EntityToLoadParamUpdated, (Delegate)new _003C_003Ef__AnonymousDelegate11<IEntityToLoadParam>(DelayInvoke));
	}

	private void OnEntityToLoadFilterCreated(EntityToLoadFilter filter)
	{
		FilterChain.AddFilter(filter);
		DelayInvoke();
	}

	private void OnEntityToLoadFilterDestroyed(EntityToLoadFilter filter)
	{
		FilterChain.RemoveFilter(filter);
		DelayInvoke();
	}

	private static EntityHandleCallbackPair GetOrCreatePair(EntityHandle handle, Action<ELoadResultType>? callback, long creatureDataId, int pbDataId)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		EntityHandleCallbackPair entityHandleCallbackPair = EntityHandleCallbackPairPool.Get();
		if (entityHandleCallbackPair == null)
		{
			entityHandleCallbackPair = EntityHandleCallbackPairPool.Create();
		}
		entityHandleCallbackPair.Handle = handle;
		entityHandleCallbackPair.CreatureDataId = creatureDataId;
		entityHandleCallbackPair.PbDataId = pbDataId;
		entityHandleCallbackPair.Priority = (float)handle.Priority;
		entityHandleCallbackPair.AngleRatio = 0f;
		entityHandleCallbackPair.Order = 0;
		entityHandleCallbackPair.AddCallback(callback);
		entityHandleCallbackPair.Version++;
		return entityHandleCallbackPair;
	}

	private EntityHandleCallbackPair? FindEntity(EntityHandle handle)
	{
		EntityHandleCallbackPair entityHandleCallbackPair = null;
		if (QueuedAwakeEntities.TryGetValue(handle, out EntityHandleCallbackPair value))
		{
			entityHandleCallbackPair = value;
		}
		if (entityHandleCallbackPair == null && FilterChain.QueuedEntitiesLookup.TryGetValue(handle, out EntityHandleCallbackPair value2))
		{
			entityHandleCallbackPair = value2;
		}
		return entityHandleCallbackPair;
	}

	private static bool ShouldPreloadEntity(EntityHandle handle)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataComponent component = ((Entity)handle.Entity).GetComponent<CreatureDataComponent>();
		if (PreloadSetting.UseNewPreload && component.GetPreloadFinished())
		{
			return false;
		}
		EEntityType entityType = component.GetEntityType();
		if ((int)entityType == 6 || (int)entityType == 11)
		{
			if ((int)entityType == 11)
			{
				handle.Priority = (EResourceLoadPriority)106;
			}
			return false;
		}
		return true;
	}

	public void QueueToInvoke(EntityHandle handle, Action<ELoadResultType>? callback, long creatureDataId, int pbDataId)
	{
		EntityHandleCallbackPair entityHandleCallbackPair = FindEntity(handle);
		if (entityHandleCallbackPair != null)
		{
			entityHandleCallbackPair.AddCallback(callback);
			return;
		}
		entityHandleCallbackPair = GetOrCreatePair(handle, callback, creatureDataId, pbDataId);
		if (!ShouldPreloadEntity(handle))
		{
			if (CreatureModel.Instance.EnableEntityLog)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray6<(string, object)> buffer = default;
				buffer[0] = ("EntityId", handle.Id);
				buffer[1] = ("CreatureDataId", entityHandleCallbackPair.CreatureDataId);
				buffer[2] = ("PbDataId", entityHandleCallbackPair.PbDataId);
				buffer[3] = ("Priority", entityHandleCallbackPair.Priority);
				buffer[4] = ("Order", entityHandleCallbackPair.Order);
				buffer[5] = ("Version", entityHandleCallbackPair.Version);
				instance.Info((ELogModule)25, (ELogAuthor)61, "预加载实体:不需要预加载，直接唤醒", (ReadOnlySpan<(string, object)>)buffer);
			}
			PushToAwake(entityHandleCallbackPair);
		}
		else
		{
			FilterChain.AddPair(entityHandleCallbackPair);
			DelayInvoke();
		}
	}

	public void DelayInvoke(IEntityToLoadParam _ = null)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		if (DelayTickTimerId == null && FilterChain.QueuedHeap.Size > 0)
		{
			DelayTickTimerId = TimerSystem.Instance.Next((TTimerAction)((float num) =>
			{
				DelayTickTimerId = null;
				ValidateToInvoke();
			}), (Stat)null, (string)null);
		}
	}

	public void Flush()
	{
		if (DelayTickTimerId != null)
		{
			TimerSystem.Instance.Remove(DelayTickTimerId);
			DelayTickTimerId = null;
		}
		while (!FilterChain.QueuedHeap.Empty)
		{
			InvokeTop();
		}
	}

	public void RemoveEntity(EntityHandle entityHandle)
	{
		EntityHandleCallbackPair entityHandleCallbackPair = FindEntity(entityHandle);
		if (entityHandleCallbackPair != null)
		{
			FilterChain.RemovePair(entityHandleCallbackPair);
			InvokeAwakeCallback(entityHandleCallbackPair, ELoadResultType.Destroy);
			if (CreatureModel.Instance.EnableEntityLog)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray9<(string, object)> buffer = default;
				buffer[0] = ("RemoveType", "Outside");
				buffer[1] = ("EntityId", entityHandle.Id);
				buffer[2] = ("CreatureDataId", entityHandleCallbackPair.CreatureDataId);
				buffer[3] = ("PbDataId", entityHandleCallbackPair.PbDataId);
				buffer[4] = ("AngleRatio", entityHandleCallbackPair.AngleRatio);
				buffer[5] = ("Priority", entityHandleCallbackPair.Priority);
				buffer[6] = ("Order", entityHandleCallbackPair.Order);
				buffer[7] = ("Version", entityHandleCallbackPair.Version);
				buffer[8] = ("Remain", FilterChain.QueuedHeap.Size);
				instance.Info((ELogModule)25, (ELogAuthor)61, "预加载实体:移除加载队列", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	private void InvokeAwakeCallback(EntityHandleCallbackPair pair, ELoadResultType result)
	{
		if (CreatureModel.Instance.EnableEntityLog)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray7<(string, object)> buffer = default;
			buffer[0] = ("EntityId", pair.Handle.Id);
			buffer[1] = ("CreatureDataId", pair.CreatureDataId);
			buffer[2] = ("PbDataId", pair.PbDataId);
			buffer[3] = ("Priority", pair.Priority);
			buffer[4] = ("Order", pair.Order);
			buffer[5] = ("Version", pair.Version);
			buffer[6] = ("Result", result);
			instance.Info((ELogModule)25, (ELogAuthor)61, "预加载实体:执行加载回调", (ReadOnlySpan<(string, object)>)buffer);
		}
		QueuedAwakeEntities.Remove(pair.Handle);
		pair.InvokeCallbacks(result);
		pair.ClearCallbacks();
		EntityHandleCallbackPairPool.Put(pair);
	}

	private void ValidateToAwake(EntityHandleCallbackPair pair, ELoadResultType result, long? version = null)
	{
		long pairVersion = version ?? pair.Version;
		if (!QueuedAwakeEntities.ContainsKey(pair.Handle) || pairVersion != pair.Version)
		{
			return;
		}
		if (result == ELoadResultType.Done || result == ELoadResultType.Fail)
		{
			AddEntityToAwake(pair.Handle, (ELoadResultType result2) =>
			{
				if (QueuedAwakeEntities.ContainsKey(pair.Handle) && pairVersion == pair.Version)
				{
					InvokeAwakeCallback(pair, result2);
				}
			});
		}
		else
		{
			InvokeAwakeCallback(pair, result);
		}
	}

	private void PushToAwake(EntityHandleCallbackPair pair)
	{
		QueuedAwakeEntities[pair.Handle] = pair;
		ValidateToAwake(pair, ELoadResultType.Done);
	}

	private void Invoke(EntityHandleCallbackPair pair)
	{
		bool loadDone = false;
		TimerHandle timeoutCheckTimerId = null;
		bool isTimeout = false;
		int pairVersion = pair.Version;
		InLoadingEntityCount++;
		QueuedAwakeEntities[pair.Handle] = pair;
		ELoadResultType eLoadResultType = LoadEntityCallback(pair.Handle, callback);
		if (eLoadResultType != ELoadResultType.Loading)
		{
			callback(eLoadResultType);
		}
		else if (!loadDone)
		{
			beginTimeoutCheck();
		}
		void beginTimeoutCheck()
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected Obj, but got Unknown
			timeoutCheckTimerId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				isTimeout = true;
				endTimeoutCheck();
			}), 60000f, (Stat)null, (string)null, true, 1f);
		}
		void callback(ELoadResultType result)
		{
			loadDone = true;
			ValidateToAwake(pair, result, pairVersion);
			endTimeoutCheck();
		}
		void endTimeoutCheck()
		{
			if (timeoutCheckTimerId != null)
			{
				if (timeoutCheckTimerId.Valid())
				{
					TimerSystem.Instance.Remove(timeoutCheckTimerId);
				}
				timeoutCheckTimerId = null;
			}
			if (!loadDone & isTimeout)
			{
				EntityAssetElement entityAssetElement = (PreloadModelNew.Instance.AllEntityAssetMap.TryGetValue(pair.CreatureDataId, out EntityAssetElement value) ? value : null);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray11<(string, object)> buffer = default;
				buffer[0] = ("EntityId", pair.Handle.Id);
				buffer[1] = ("CreatureDataId", pair.CreatureDataId);
				buffer[2] = ("PbDataId", pair.PbDataId);
				buffer[3] = ("Priority", pair.Priority);
				buffer[4] = ("Order", pair.Order);
				buffer[5] = ("Version", pair.Version);
				buffer[6] = ("Remain", FilterChain.QueuedHeap.Size);
				buffer[7] = ("InLoading", InLoadingEntityCount);
				buffer[8] = ("HasAssetElement", (entityAssetElement != null) ? "Yes" : "No");
				buffer[9] = ("LoadState", (entityAssetElement != null) ? ((object)entityAssetElement.LoadState) : "None");
				buffer[10] = ("CollectMinorAssets", (entityAssetElement != null) ? ((object)entityAssetElement.CollectMinorAsset) : "None");
				instance.Error((ELogModule)25, (ELogAuthor)61, "预加载实体:加载超时", (ReadOnlySpan<(string, object)>)buffer);
			}
			if (loadDone != isTimeout)
			{
				InLoadingEntityCount--;
				ValidateToInvoke();
			}
		}
	}

	private bool HasEntityForLoading()
	{
		if (FilterChain.QueuedHeap.Size > 0 && InLoadingEntityCount < FilterChain.EntityToLoadParam.MaxLoadingCount)
		{
			return CurrentEntityFrameInterval >= FilterChain.EntityToLoadParam.LoadingInterval;
		}
		return false;
	}

	private void InvokeTop()
	{
		EntityHandleCallbackPair entityHandleCallbackPair = FilterChain.PopTopPair();
		if (entityHandleCallbackPair != null)
		{
			if (CreatureModel.Instance.EnableEntityLog)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray9<(string, object)> buffer = default;
				buffer[0] = ("RemoveType", "InvokeTop");
				buffer[1] = ("EntityId", entityHandleCallbackPair.Handle.Id);
				buffer[2] = ("CreatureDataId", entityHandleCallbackPair.CreatureDataId);
				buffer[3] = ("PbDataId", entityHandleCallbackPair.PbDataId);
				buffer[4] = ("AngleRatio", entityHandleCallbackPair.AngleRatio);
				buffer[5] = ("Priority", entityHandleCallbackPair.Priority);
				buffer[6] = ("Order", entityHandleCallbackPair.Order);
				buffer[7] = ("Version", entityHandleCallbackPair.Version);
				buffer[8] = ("Remain", FilterChain.QueuedHeap.Size);
				instance.Info((ELogModule)25, (ELogAuthor)61, "预加载实体:移除加载队列", (ReadOnlySpan<(string, object)>)buffer);
			}
			Invoke(entityHandleCallbackPair);
		}
		else
		{
			Log.Instance.Error((ELogModule)25, (ELogAuthor)73, "预加载实体:调用InvokeTop之前需要确保优先队列不为空", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void StartUpdateFrameInterval()
	{
		int frame = Time.Instance.Frame;
		if (frame > CachedFrame)
		{
			CurrentEntityFrameInterval += frame - CachedFrame;
			CachedFrame = frame;
		}
	}

	private void EndUpdateFrameInternal()
	{
		if (FilterChain.QueuedHeap.Size == 0 || InLoadingEntityCount >= FilterChain.EntityToLoadParam.MaxLoadingCount || CurrentEntityFrameInterval >= FilterChain.EntityToLoadParam.LoadingInterval)
		{
			CurrentEntityFrameInterval = 0L;
		}
	}

	private void ValidateToInvoke()
	{
		StartUpdateFrameInterval();
		while (HasEntityForLoading())
		{
			Sort();
			InvokeTop();
		}
		EndUpdateFrameInternal();
		if (FilterChain.QueuedHeap.Size > 0 && InLoadingEntityCount < FilterChain.EntityToLoadParam.MaxLoadingCount)
		{
			DelayInvoke();
		}
	}

	private void Sort()
	{
		if (FilterChain.QueuedHeap.Size > FilterChain.EntityToLoadParam.MaxLoadingCount - InLoadingEntityCount)
		{
			FilterChain.UpdatePriority(GetPlayerVelocity());
		}
	}

	private Vector GetPlayerVelocity()
	{
		if (GetPlayerVelocityOverride != null)
		{
			return GetPlayerVelocityOverride();
		}
		return Vector.ZeroVectorProxy;
	}

	public static void CreateStaticDefaultValue()
	{
		EntityHandleCallbackPairPool = new Pool<EntityHandleCallbackPair>(200, (Func<EntityHandleCallbackPair>)(() => new EntityHandleCallbackPair()), (Action<EntityHandleCallbackPair>)null);
	}

	public static void ResetStaticDefaultValue()
	{
		GetPlayerVelocityOverride = null;
		EntityHandleCallbackPairPool = null;
	}
}

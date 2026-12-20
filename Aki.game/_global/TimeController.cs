using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Protocol;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.NewWorld.Pawn.Component;
using Google.Protobuf;

[TickController(0)]
public class TimeController : ControllerBase
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static TTimerAction _003C_003E9__11_0;

		internal void _003COnWorldDone_003Eb__11_0(float _)
		{
			Instance.TimeCheckRequest();
		}
	}

	private const int TIME_STOP_DISTANCE = 20000;

	private const string ABSOLUTE_TIME_STOP_TARGET_LOCK = "ANS AbsoluteTimeStop Other";

	private const string ABSOLUTE_TIME_STOP_SELF_LOCK = "ANS AbsoluteTimeStop Self";

	private const string ABSOLUTE_TIME_STOP_TARGET_SCALE_LOCK = "ANS AbsoluteTimeStop Other Scale";

	private const string TIME_STOP_REQUEST_SELF_LOCK = "TIME_STOP_REQUEST_SELF_LOCK";

	private double _predictedServerCombatTimeOffset;

	private double _predictedServerStopTimeOffset;

	private TimerHandle? _timeCheckTimerId;

	private Dictionary<int, TimeStopInfo> _instigatorList = new Dictionary<int, TimeStopInfo>();

	private HashSet<EntityHandle> _timeStopAnimEntitySet = new HashSet<EntityHandle>();

	private Dictionary<int, Dictionary<int, int>> _timeStopBulletScaleHandleMap = new Dictionary<int, Dictionary<int, int>>();

	private bool _stopState;

	private bool _lastAppliedStopMove = true;

	private float _lastAppliedStopScale;

	private HashSet<EntityHandle> _timeStopBuffEntitySet = new HashSet<EntityHandle>();

	private Dictionary<int, TimeStopInfo> _timeStopRequestInstigatorMap = new Dictionary<int, TimeStopInfo>();

	private float _lastAppliedRequestScale = 1f;

	private static TimeController? _Instance;

	public static TimeController Instance => _Instance;

	protected override bool OnInit()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.CharBornFinished, (Delegate)new Action<int>(OnCharBornFinished));
		return true;
	}

	protected override void OnTick(float delta)
	{
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.CharBornFinished, (Delegate)new Action<int>(OnCharBornFinished));
		if (_timeCheckTimerId != null)
		{
			TimerSystem.Instance.Remove(_timeCheckTimerId);
			_timeCheckTimerId = null;
		}
		return true;
	}

	private static void OnWorldDone()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		TimeController instance = Instance;
		if (instance._timeCheckTimerId != null)
		{
			return;
		}
		TimerSystemInstance instance2 = TimerSystem.Instance;
		TTimerAction val = _003C_003Ec._003C_003E9__11_0;
		if (val == null)
		{
			TTimerAction val2 = (float _) =>
			{
				Instance.TimeCheckRequest();
			};
			_003C_003Ec._003C_003E9__11_0 = val2;
			val = val2;
		}
		instance._timeCheckTimerId = instance2.Forever(val, 3000f, 1f, (Stat)null, (string)null, true);
	}

	public void TimeCheck(long lastClientTime, long serverTime, long serverStopTime, long flowTime, long combatTime)
	{
		double predictedServerCombatTimeOffset = _predictedServerCombatTimeOffset;
		double predictedServerStopTimeOffset = _predictedServerStopTimeOffset;
		_predictedServerCombatTimeOffset = (double)combatTime - Time.Instance.FlowTime;
		_predictedServerStopTimeOffset = (double)serverStopTime - Time.Instance.WorldTime;
		Time.Instance.SyncTime((double)serverTime, (double)flowTime, _predictedServerCombatTimeOffset, _predictedServerStopTimeOffset);
		EventSystem.Instance.Emit(EEventName.TsSyncTime, (double)serverTime, (double)flowTime, _predictedServerCombatTimeOffset, _predictedServerStopTimeOffset);
		if (_predictedServerStopTimeOffset - predictedServerStopTimeOffset > 3000.0 || _predictedServerCombatTimeOffset - predictedServerCombatTimeOffset > 3000.0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("clientTime", lastClientTime);
			buffer[1] = ("serverTime", serverTime);
			buffer[2] = ("serverStopTime", serverStopTime);
			buffer[3] = ("PredictedServerCombatTimeOffset", _predictedServerCombatTimeOffset);
			buffer[4] = ("PredictedServerStopTimeOffset", _predictedServerStopTimeOffset);
			instance.Warn((ELogModule)35, (ELogAuthor)36, "对时通知", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void TimeCheckNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		TimeCheckNotify val = (TimeCheckNotify)msg;
		long clientTime = val.ClientTime;
		long serverTime = val.ServerTime;
		long sceneStopTime = val.SceneStopTime;
		long flowTime = val.FlowTime;
		long serverStopTime = val.ServerStopTime;
		TimeCheck(clientTime, serverTime, sceneStopTime, flowTime, serverStopTime);
	}

	public void TimeCheckRequest()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		if (Net.Instance.IsServerConnected())
		{
			TimeCheckRequest val = new TimeCheckRequest();
			val.ClientTime = (long)Time.Instance.WorldTime;
			val.Dilation = GameModeController.Instance.GetTimeCheckDilation();
			val.RDilation = Time.Instance.FlowTimeDilation;
			Net.Instance.Call((ERequestMessageId)22521, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)Response, 0);
		}
		void Response(IMessage? msg, CallbackStatus? callbackStatus)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			TimeCheckResponse val2 = (TimeCheckResponse)msg;
			if (val2 != null)
			{
				long clientTime = val2.ClientTime;
				long serverTime = val2.ServerTime;
				long sceneStopTime = val2.SceneStopTime;
				long flowTime = val2.FlowTime;
				long serverStopTime = val2.ServerStopTime;
				TimeCheck(clientTime, serverTime, sceneStopTime, flowTime, serverStopTime);
			}
		}
	}

	private static float NormalizeTimeScale(float timeScale)
	{
		if (timeScale <= 0f)
		{
			return 0f;
		}
		return MathUtils.Instance.Clamp(timeScale, 0f, 1f);
	}

	private static float CalcFinalTimeScale(IEnumerable<TimeStopInfo> list)
	{
		float num = 1f;
		bool flag = false;
		foreach (TimeStopInfo item in list)
		{
			flag = true;
			if (item.TimeScale <= 0f)
			{
				return 0f;
			}
			num = Math.Min(num, item.TimeScale);
		}
		if (!flag)
		{
			return 1f;
		}
		return num;
	}

	public bool AddLock(int instigatorId, bool stopMove, float timeScale = 0f)
	{
		if (_instigatorList.ContainsKey(instigatorId))
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, (long)instigatorId, "同一实体重复添加时停，将不被处理", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		_instigatorList[instigatorId] = new TimeStopInfo
		{
			StopMove = stopMove,
			TimeScale = NormalizeTimeScale(timeScale)
		};
		Entity val = EntitySystem.Instance.Get(instigatorId);
		if (val != null)
		{
			val.GetComponent<PawnTimeScaleComponent>()?.AddNormalizeTimeScaleLock("ANS AbsoluteTimeStop Self");
		}
		RefreshStopState();
		return true;
	}

	public bool RemoveLock(int instigatorId)
	{
		if (!_instigatorList.Remove(instigatorId))
		{
			return false;
		}
		Entity val = EntitySystem.Instance.Get(instigatorId);
		if (val != null)
		{
			val.GetComponent<PawnTimeScaleComponent>()?.RemoveNormalizeTimeScaleLock("ANS AbsoluteTimeStop Self");
		}
		RefreshStopState();
		return true;
	}

	private void RefreshStopState()
	{
		if (GameModeModel.Instance.IsMulti)
		{
			_instigatorList.Clear();
		}
		List<int> list = new List<int>();
		foreach (int key2 in _instigatorList.Keys)
		{
			Entity val = EntitySystem.Instance.Get(key2);
			if (val == null || !((ObjectBase)val).Valid)
			{
				list.Add(key2);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			int key = list[i];
			_instigatorList.Remove(key);
		}
		bool flag = _instigatorList.Count > 0;
		bool flag2 = IsFinalStopMove();
		float num = CalcFinalTimeScale(_instigatorList.Values);
		if (_stopState != flag || flag || _lastAppliedStopMove != flag2 || _lastAppliedStopScale != num)
		{
			_stopState = flag;
			_lastAppliedStopMove = flag2;
			_lastAppliedStopScale = num;
			if (_stopState)
			{
				StopInner(flag2, num);
			}
			else
			{
				RecoverInner();
			}
		}
	}

	private bool IsFinalStopMove()
	{
		bool result = true;
		foreach (TimeStopInfo value in _instigatorList.Values)
		{
			if (!value.StopMove)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	private void StopInner(bool stopMove, float stopScale)
	{
		List<EntityHandle> list = new List<EntityHandle>();
		CreatureModel.Instance.GetEntitiesInRange(20000f, (EEntityTypeQuery)496, list, bResetArray: true, bContainPlayer: true);
		for (int i = 0; i < list.Count; i++)
		{
			EntityHandle entityHandle = list[i];
			if (!entityHandle.IsInit)
			{
				continue;
			}
			if (_instigatorList.ContainsKey(entityHandle.Id))
			{
				RecoverEntityInner(entityHandle);
				continue;
			}
			EntityHandle entityHandle2 = entityHandle;
			CreatureModel instance = CreatureModel.Instance;
			WorldEntity? entity = entityHandle2.Entity;
			EntityHandle entity2 = instance.GetEntity(((entity == null) ? ((long?)null) : ((Entity)entity).GetComponent<CreatureDataComponent>()?.GetSummonerId()) ?? (-1));
			bool flag = false;
			while (entity2 != null && entity2 != entityHandle2)
			{
				if (_instigatorList.ContainsKey(entity2.Id))
				{
					flag = true;
					break;
				}
				entityHandle2 = entity2;
				CreatureModel instance2 = CreatureModel.Instance;
				WorldEntity? entity3 = entity2.Entity;
				entity2 = instance2.GetEntity(((entity3 != null) ? ((Entity)entity3).GetComponent<CreatureDataComponent>()?.GetSummonerId() : ((long?)null)) ?? (-1));
			}
			if (flag)
			{
				RecoverEntityInner(entityHandle);
			}
			else
			{
				StopEntityInner(entityHandle, stopMove, stopScale);
			}
		}
	}

	private void RecoverInner()
	{
		List<EntityHandle> list = new List<EntityHandle>(_timeStopAnimEntitySet);
		for (int i = 0; i < list.Count; i++)
		{
			EntityHandle entityHandle = list[i];
			if (entityHandle.Valid)
			{
				RecoverEntityInner(entityHandle);
			}
		}
	}

	private void StopEntityInner(EntityHandle handle, bool stopMove, float stopScale)
	{
		_timeStopAnimEntitySet.Add(handle);
		WorldEntity? entity = handle.Entity;
		PawnTimeScaleComponent pawnTimeScaleComponent = ((entity != null) ? ((Entity)entity).GetComponent<PawnTimeScaleComponent>() : null);
		WorldEntity? entity2 = handle.Entity;
		BaseMoveComponent baseMoveComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseMoveComponent>() : null);
		pawnTimeScaleComponent?.RemoveForceTimeScale("ANS AbsoluteTimeStop Other Scale");
		pawnTimeScaleComponent?.RemovePauseLock("ANS AbsoluteTimeStop Other");
		baseMoveComponent?.RemovePauseLock("ANS AbsoluteTimeStop Other");
		RemoveCharacterBulletTimeScale(handle.Id);
		if (stopScale <= 0f)
		{
			pawnTimeScaleComponent?.AddPauseLock("ANS AbsoluteTimeStop Other");
			if (stopMove)
			{
				baseMoveComponent?.AddPauseLock("ANS AbsoluteTimeStop Other");
			}
			BulletUtil.FrozenCharacterBullet(handle.Id);
		}
		else
		{
			pawnTimeScaleComponent?.AddForceTimeScale(stopScale, "ANS AbsoluteTimeStop Other Scale", refreshImmediately: false, ETimeScaleSourceType.InnerPauseLock);
			BulletUtil.UnFrozenCharacterBullet(handle.Id);
			Dictionary<int, int> orCreateBulletScaleHandleMap = GetOrCreateBulletScaleHandleMap(handle.Id);
			BulletUtil.SetCharacterBulletTimeScale(handle.Id, stopScale, orCreateBulletScaleHandleMap);
		}
	}

	private void RecoverEntityInner(EntityHandle handle)
	{
		_timeStopAnimEntitySet.Remove(handle);
		WorldEntity? entity = handle.Entity;
		PawnTimeScaleComponent obj = ((entity != null) ? ((Entity)entity).GetComponent<PawnTimeScaleComponent>() : null);
		obj?.RemoveForceTimeScale("ANS AbsoluteTimeStop Other Scale");
		obj?.RemovePauseLock("ANS AbsoluteTimeStop Other");
		WorldEntity? entity2 = handle.Entity;
		((entity2 != null) ? ((Entity)entity2).GetComponent<BaseMoveComponent>() : null)?.RemovePauseLock("ANS AbsoluteTimeStop Other");
		BulletUtil.UnFrozenCharacterBullet(handle.Id);
		RemoveCharacterBulletTimeScale(handle.Id);
	}

	private Dictionary<int, int> GetOrCreateBulletScaleHandleMap(int entityId)
	{
		if (!_timeStopBulletScaleHandleMap.TryGetValue(entityId, out Dictionary<int, int> value))
		{
			value = new Dictionary<int, int>();
			_timeStopBulletScaleHandleMap[entityId] = value;
		}
		return value;
	}

	private void RemoveCharacterBulletTimeScale(int entityId)
	{
		if (_timeStopBulletScaleHandleMap.TryGetValue(entityId, out Dictionary<int, int> value))
		{
			BulletUtil.RemoveCharacterBulletTimeScale(entityId, value);
			_timeStopBulletScaleHandleMap.Remove(entityId);
		}
	}

	private void OnCharBornFinished(int entityId)
	{
		if (_stopState)
		{
			EntityHandle entityById = CreatureModel.Instance.GetEntityById(entityId);
			if (entityById != null && entityById.Valid)
			{
				StopEntityInner(entityById, _lastAppliedStopMove, _lastAppliedStopScale);
			}
		}
	}

	public bool AddTimeStopRequestLock(int instigatorId, float timeScale = 0f)
	{
		if (_timeStopRequestInstigatorMap.ContainsKey(instigatorId))
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, (long)instigatorId, "同一实体重复添加副本时停请求，将不被处理", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		_timeStopRequestInstigatorMap[instigatorId] = new TimeStopInfo
		{
			StopMove = false,
			TimeScale = NormalizeTimeScale(timeScale)
		};
		Entity val = EntitySystem.Instance.Get(instigatorId);
		if (val != null)
		{
			val.GetComponent<PawnTimeScaleComponent>()?.AddNormalizeTimeScaleLock("TIME_STOP_REQUEST_SELF_LOCK");
		}
		RefreshTimeStopRequestState();
		return true;
	}

	public bool RemoveTimeStopRequestLock(int instigatorId)
	{
		if (!_timeStopRequestInstigatorMap.Remove(instigatorId))
		{
			return false;
		}
		Entity val = EntitySystem.Instance.Get(instigatorId);
		if (val != null)
		{
			val.GetComponent<PawnTimeScaleComponent>()?.RemoveNormalizeTimeScaleLock("TIME_STOP_REQUEST_SELF_LOCK");
		}
		RefreshTimeStopRequestState();
		return true;
	}

	private void RefreshTimeStopRequestState()
	{
		float num = CalcFinalTimeScale(_timeStopRequestInstigatorMap.Values);
		if (_timeStopRequestInstigatorMap.Count == 0)
		{
			StopTimeStopRequest();
		}
		else if (_timeStopRequestInstigatorMap.Count == 1 || _lastAppliedRequestScale != num)
		{
			StartTimeStopRequest(num);
		}
	}

	private void StartTimeStopRequest(float timeScale)
	{
		_lastAppliedRequestScale = timeScale;
		float inverseSelfCenteredTimeDilation = CharacterModel.Instance.InverseSelfCenteredTimeDilation;
		float num = MathUtils.Instance.Clamp(timeScale, 0f, 1f);
		float flowTimeDilation = ((timeScale <= 0f) ? 0f : (inverseSelfCenteredTimeDilation * num));
		Time.Instance.SetFlowTimeDilation(flowTimeDilation);
		foreach (EntityHandle allEntity in CreatureModel.Instance.GetAllEntities())
		{
			if (allEntity.IsInit)
			{
				WorldEntity? entity = allEntity.Entity;
				((entity != null) ? ((Entity)entity).GetComponent<CharacterBuffComponent>() : null)?.AddPauseLock("ANS AbsoluteTimeStop", timeScale);
				_timeStopBuffEntitySet.Add(allEntity);
			}
		}
		FormationAttributeController.Instance.AddPauseLock("ANS AbsoluteTimeStop", timeScale);
		SkillCdController.Instance.Pause(ESkillCdPauseReason.AnsAbsoluteTimeStop, timeScale <= 0f);
	}

	private void StopTimeStopRequest()
	{
		_lastAppliedRequestScale = 1f;
		Time.Instance.SetFlowTimeDilation(CharacterModel.Instance.InverseSelfCenteredTimeDilation);
		foreach (EntityHandle item in _timeStopBuffEntitySet)
		{
			WorldEntity? entity = item.Entity;
			((entity != null) ? ((Entity)entity).GetComponent<CharacterBuffComponent>() : null)?.RemovePauseLock("ANS AbsoluteTimeStop");
		}
		_timeStopBuffEntitySet.Clear();
		FormationAttributeController.Instance.RemovePauseLock("ANS AbsoluteTimeStop");
		SkillCdController.Instance.Pause(ESkillCdPauseReason.AnsAbsoluteTimeStop, isPause: false);
	}

	public static TimeController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new TimeController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TimeController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

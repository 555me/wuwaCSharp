using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteractEavesdrop;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using Google.Protobuf;

namespace Aki.Game.Module.Eavesdrop;

[Controller(0)]
public class EavesdropController : ControllerBase
{
	private readonly InputLayerHelper InputLayerHelper = new InputLayerHelper();

	private EntityHandle? HintRangeEntity;

	private EntityHandle? ListenableRangeEntity;

	private EntityHandle? TooCloseRangeEntity;

	private WaitEntityTask? RangeEntityWaitTask;

	private TimerHandle? RebindRangeTimerId;

	private static EavesdropController? _Instance;

	public bool IsGameplayActive => EavesdropModel.Instance.IsGameplayActive;

	public int EavesdropEntityId
	{
		get
		{
			IEavesdropGamePlayConfig? config = EavesdropModel.Instance.Config;
			if (config == null)
			{
				return 0;
			}
			return config.EavesdropEntityId;
		}
	}

	public static EavesdropController Instance => _Instance;

	public void StartEavesdrop(IEavesdropGamePlayConfig config)
	{
		EndEavesdrop();
		EavesdropModel instance = EavesdropModel.Instance;
		instance.Config = config;
		instance.IsGameplayActive = true;
		instance.InHint = false;
		instance.InListenable = false;
		instance.InTooClose = false;
		instance.CurrentZone = EEavesdropZone.None;
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("EavesdropPbDataId", config.EavesdropEntityId);
		buffer[1] = ("HintRangePbDataId", config.HintRangeEntityId);
		buffer[2] = ("ListenableRangePbDataId", config.ListenableRangeEntityId);
		buffer[3] = ("TooCloseRangePbDataId", config.TooCloseRangeEntityId);
		instance2.Info((ELogModule)103, (ELogAuthor)32, "窃听玩法开始", (ReadOnlySpan<(string, object)>)buffer);
		AddOrRemoveEavesdropBuff(isAdd: true);
		InputLayerHelper.Init(EInputLayer.Eavesdrop);
		InputLayerHelper.AddInputLayer();
		BindRangeEntities();
	}

	public void EndEavesdrop()
	{
		EavesdropInteractController.Instance.ClearEavesdropInteract();
		if (IsGameplayActive)
		{
			RangeEntityWaitTask?.Cancel();
			RangeEntityWaitTask = null;
			if (TimerSystem.Instance.Has(RebindRangeTimerId))
			{
				TimerSystem.Instance.Remove(RebindRangeTimerId);
			}
			RebindRangeTimerId = null;
			RemoveRangeEvent(HintRangeEntity, OnHintRangeInOut);
			RemoveRangeEvent(ListenableRangeEntity, OnListenableRangeInOut);
			RemoveRangeEvent(TooCloseRangeEntity, OnTooCloseRangeInOut);
			HintRangeEntity = null;
			ListenableRangeEntity = null;
			TooCloseRangeEntity = null;
			AddOrRemoveEavesdropBuff(isAdd: false);
			InputLayerHelper.RemoveInputLayer();
			InputLayerHelper.Clear();
			EavesdropModel instance = EavesdropModel.Instance;
			instance.Config = null;
			instance.IsGameplayActive = false;
			instance.InHint = false;
			instance.InListenable = false;
			instance.InTooClose = false;
			instance.CurrentZone = EEavesdropZone.None;
			Log.Instance.Info((ELogModule)103, (ELogAuthor)32, "窃听玩法结束", default(ReadOnlySpan<(string, object)>));
		}
	}

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)15880, (Action<IMessage, CallbackStatus>)OnEntityExploreSkillInteractGroupChangeNotify);
		EventSystem.Instance.Add<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnEntityRemoved);
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		EndEavesdrop();
		return true;
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)15880);
		EventSystem.Instance.Remove<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnEntityRemoved);
		EndEavesdrop();
		return true;
	}

	public bool ShouldBlockNormalInteract()
	{
		EavesdropModel instance = EavesdropModel.Instance;
		if (!instance.IsGameplayActive)
		{
			return false;
		}
		IEavesdropGamePlayConfig? config = instance.Config;
		if (config == null || config.BlockInteractOnListen != true)
		{
			return true;
		}
		return EavesdropInteractModel.Instance.IsEavesdropping;
	}

	public EEavesdropZone GetZone(int pbDataId)
	{
		EavesdropModel instance = EavesdropModel.Instance;
		if (!instance.IsGameplayActive || pbDataId != EavesdropEntityId)
		{
			return EEavesdropZone.None;
		}
		return instance.CurrentZone;
	}

	public int GetZoneTag(EEavesdropZone zone)
	{
		IEavesdropGamePlayConfig config = EavesdropModel.Instance.Config;
		if (config == null)
		{
			return 0;
		}
		return zone switch
		{
			EEavesdropZone.Hint => config.HintTag, 
			EEavesdropZone.Listenable => config.ListenableTag, 
			EEavesdropZone.TooClose => config.TooCloseTag, 
			_ => 0, 
		};
	}

	public bool IsListened(int pbDataId)
	{
		return EavesdropModel.Instance.IsListened(pbDataId);
	}

	private void OnEntityRemoved(ERemoveEntityType removeType, EntityHandle handle)
	{
		int pbDataId = handle.PbDataId;
		if (pbDataId > 0)
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(pbDataId);
			if (entityByPbDataId == null || entityByPbDataId.CreatureDataId == handle.CreatureDataId)
			{
				EavesdropModel.Instance.SetListened(pbDataId, listened: false);
			}
		}
	}

	private void OnEntityExploreSkillInteractGroupChangeNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		EntityExploreSkillInteractGroupChangeNotify val = (EntityExploreSkillInteractGroupChangeNotify)msg;
		ExploreSkillInteractGroupComponentPb val2 = ((val != null) ? val.ExploreSkillInteractGroupComponentPb : null);
		if (val != null && val2 != null)
		{
			long entityId = val.EntityId;
			EntityHandle entity = CreatureModel.Instance.GetEntity(entityId);
			int pbDataIdByEntity = CreatureModel.Instance.GetPbDataIdByEntity(entity);
			if (pbDataIdByEntity == 0)
			{
				Log.Instance.Warn((ELogModule)103, (ELogAuthor)32, "窃听变更通知的实体未找到", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)entityId)));
				return;
			}
			bool finishEavesdrop = val2.FinishEavesdrop;
			EavesdropModel.Instance.SetListened(pbDataIdByEntity, finishEavesdrop);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", entityId);
			buffer[1] = ("PbDataId", pbDataIdByEntity);
			buffer[2] = ("FinishEavesdrop", finishEavesdrop);
			instance.Info((ELogModule)103, (ELogAuthor)32, "窃听已听过标记更新", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void BindRangeEntities()
	{
		EavesdropModel instance = EavesdropModel.Instance;
		IEavesdropGamePlayConfig config = instance.Config;
		if (instance.IsGameplayActive && config != null)
		{
			bool flag = false;
			if (HintRangeEntity == null)
			{
				(EntityHandle, bool, bool) tuple = AddRangeEvent(config.HintRangeEntityId, OnHintRangeInOut);
				HintRangeEntity = tuple.Item1;
				instance.InHint = tuple.Item2;
				bool item = tuple.Item3;
				flag |= (HintRangeEntity == null) & item;
			}
			if (ListenableRangeEntity == null)
			{
				(EntityHandle, bool, bool) tuple = AddRangeEvent(config.ListenableRangeEntityId, OnListenableRangeInOut);
				ListenableRangeEntity = tuple.Item1;
				instance.InListenable = tuple.Item2;
				bool item2 = tuple.Item3;
				flag |= (ListenableRangeEntity == null) & item2;
			}
			if (TooCloseRangeEntity == null)
			{
				(EntityHandle, bool, bool) tuple = AddRangeEvent(config.TooCloseRangeEntityId, OnTooCloseRangeInOut);
				TooCloseRangeEntity = tuple.Item1;
				instance.InTooClose = tuple.Item2;
				bool item3 = tuple.Item3;
				flag |= (TooCloseRangeEntity == null) & item3;
			}
			RefreshZone();
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray7<(string, object)> buffer = default;
			buffer[0] = ("CurrentZone", instance.CurrentZone);
			buffer[1] = ("HintBound", HintRangeEntity != null);
			buffer[2] = ("ListenableBound", ListenableRangeEntity != null);
			buffer[3] = ("TooCloseBound", TooCloseRangeEntity != null);
			buffer[4] = ("InHint", instance.InHint);
			buffer[5] = ("InListenable", instance.InListenable);
			buffer[6] = ("InTooClose", instance.InTooClose);
			instance2.Info((ELogModule)103, (ELogAuthor)32, "窃听范围实体绑定", (ReadOnlySpan<(string, object)>)buffer);
			if (flag)
			{
				ScheduleWaitRangeEntities();
			}
		}
	}

	private void ScheduleWaitRangeEntities()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		if (!TimerSystem.Instance.Has(RebindRangeTimerId))
		{
			RebindRangeTimerId = TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				WaitRangeEntities();
			}), (Stat)null, (string)null);
		}
	}

	private void WaitRangeEntities()
	{
		RebindRangeTimerId = null;
		EavesdropModel instance = EavesdropModel.Instance;
		IEavesdropGamePlayConfig config = instance.Config;
		if (!instance.IsGameplayActive || config == null)
		{
			return;
		}
		List<int> list = new List<int>();
		if (HintRangeEntity == null)
		{
			list.Add(config.HintRangeEntityId);
		}
		if (ListenableRangeEntity == null)
		{
			list.Add(config.ListenableRangeEntityId);
		}
		if (TooCloseRangeEntity == null)
		{
			list.Add(config.TooCloseRangeEntityId);
		}
		if (list.Count != 0)
		{
			RangeEntityWaitTask?.Cancel();
			RangeEntityWaitTask = WaitEntityTask.CreateWithPbDataId("EavesdropController.WaitRangeEntities", list, (bool? _) =>
			{
				BindRangeEntities();
			}, 60000, checkExist: false, waitUntil: true);
		}
	}

	private void OnRangeEntityRemoved(ERemoveEntityType removeType, EntityHandle handle)
	{
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		EavesdropModel instance = EavesdropModel.Instance;
		IEavesdropGamePlayConfig config = instance.Config;
		if (instance.IsGameplayActive && config != null)
		{
			int pbDataId = handle.PbDataId;
			if (pbDataId == config.HintRangeEntityId && HintRangeEntity != null)
			{
				RemoveRangeEvent(HintRangeEntity, OnHintRangeInOut);
				HintRangeEntity = null;
				instance.InHint = false;
			}
			if (pbDataId == config.ListenableRangeEntityId && ListenableRangeEntity != null)
			{
				RemoveRangeEvent(ListenableRangeEntity, OnListenableRangeInOut);
				ListenableRangeEntity = null;
				instance.InListenable = false;
			}
			if (pbDataId == config.TooCloseRangeEntityId && TooCloseRangeEntity != null)
			{
				RemoveRangeEvent(TooCloseRangeEntity, OnTooCloseRangeInOut);
				TooCloseRangeEntity = null;
				instance.InTooClose = false;
			}
			RefreshZone();
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", pbDataId);
			buffer[1] = ("RemoveType", removeType);
			buffer[2] = ("CurrentZone", instance.CurrentZone);
			instance2.Info((ELogModule)103, (ELogAuthor)32, "窃听范围实体被移除，等待重建", (ReadOnlySpan<(string, object)>)buffer);
			ScheduleWaitRangeEntities();
		}
	}

	private (EntityHandle? Handle, bool InRange, bool CanRetry) AddRangeEvent(int pbDataId, Action<bool> handler)
	{
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(pbDataId);
		WorldEntity worldEntity = entityByPbDataId?.Entity;
		if (worldEntity == null || !((ObjectBase)worldEntity).Valid)
		{
			return (Handle: null, InRange: false, CanRetry: true);
		}
		CreatureDataComponent component = ((Entity)worldEntity).GetComponent<CreatureDataComponent>();
		if (component != null && component.GetRemoveState())
		{
			return (Handle: null, InRange: false, CanRetry: true);
		}
		RangeComponent component2 = ((Entity)worldEntity).GetComponent<RangeComponent>();
		if (component2 == null)
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)32, "窃听范围实体没有RangeComponent", new ReadOnlySpan<(string, object)>(("PbDataId", (object)pbDataId)));
			return (Handle: null, InRange: false, CanRetry: false);
		}
		EventSystem.Instance.AddWithTarget(worldEntity, EEventName.OnMyPlayerInOutRangeLocal, handler);
		EventSystem.Instance.AddWithTarget<ERemoveEntityType, EntityHandle>(entityByPbDataId, EEventName.RemoveEntity, OnRangeEntityRemoved);
		return (Handle: entityByPbDataId, InRange: component2.IsOverlappingPlayer(), CanRetry: true);
	}

	private void RemoveRangeEvent(EntityHandle? handle, Action<bool> handler)
	{
		if (handle != null)
		{
			WorldEntity entity = handle.Entity;
			if (entity != null)
			{
				EventSystem.Instance.RemoveWithTarget(entity, EEventName.OnMyPlayerInOutRangeLocal, handler);
			}
			EventSystem.Instance.RemoveWithTarget<ERemoveEntityType, EntityHandle>(handle, EEventName.RemoveEntity, OnRangeEntityRemoved);
		}
	}

	private void OnHintRangeInOut(bool isEnter)
	{
		EavesdropModel.Instance.InHint = isEnter;
		RefreshZone();
	}

	private void OnListenableRangeInOut(bool isEnter)
	{
		EavesdropModel.Instance.InListenable = isEnter;
		RefreshZone();
	}

	private void OnTooCloseRangeInOut(bool isEnter)
	{
		EavesdropModel.Instance.InTooClose = isEnter;
		RefreshZone();
	}

	private void RefreshZone()
	{
		EavesdropModel instance = EavesdropModel.Instance;
		EEavesdropZone currentZone = EEavesdropZone.None;
		if (instance.InTooClose)
		{
			currentZone = EEavesdropZone.TooClose;
		}
		else if (instance.InListenable)
		{
			currentZone = EEavesdropZone.Listenable;
		}
		else if (instance.InHint)
		{
			currentZone = EEavesdropZone.Hint;
		}
		EEavesdropZone currentZone2 = instance.CurrentZone;
		instance.CurrentZone = currentZone;
	}

	private void AddOrRemoveEavesdropBuff(bool isAdd)
	{
		int num = 0;
		if (num != 0)
		{
			Entity? obj = Global.BaseCharacter?.GetEntityNoBlueprint();
			CharacterBuffComponent characterBuffComponent = ((obj != null) ? obj.GetComponent<CharacterBuffComponent>() : null);
			if (characterBuffComponent == null || !((EntityComponent)characterBuffComponent).Valid)
			{
				Log.Instance.Warn((ELogModule)103, (ELogAuthor)32, "窃听降智buff组件不存在", new ReadOnlySpan<(string, object)>(("IsAdd", (object)isAdd)));
			}
			else if (isAdd)
			{
				characterBuffComponent.AddBuff(num, new AddBuffParam
				{
					InstigatorId = characterBuffComponent.CreatureDataId,
					Reason = "EavesdropController"
				});
			}
			else
			{
				characterBuffComponent.RemoveBuff(num, -1, "EavesdropController");
			}
		}
	}

	public static EavesdropController GetOrCreateInstance()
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
		_Instance = new EavesdropController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static EavesdropController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

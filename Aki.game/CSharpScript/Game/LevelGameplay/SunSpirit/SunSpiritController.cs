using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.NPC.GPUNPC.BP.CrowdAi;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.SunSpirit.SunSpiritPerform;
using CSharpScript.Game.LevelGamePlay.SunSpirit.SunSpiritState;
using CSharpScript.Game.LevelGamePlay.SunSpirit.View;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.Ui;
using Google.Protobuf;

namespace CSharpScript.Game.LevelGamePlay.SunSpirit;

[TickController(0)]
public class SunSpiritController : ControllerBase
{
	public const string DEBUG_KEY = "SunSpirit";

	public const int TICK_INTERVAL = 33;

	[StaticVariableRuleIgnore]
	public readonly int[] ENABLE_TAGS = new int[1] { GameplayTagDefine.EGameplayTagId["关卡.日灵.3_0浮光林POI日灵"] };

	private SunSpiritHintView? SunSpiritHintView;

	private SunSpiritLauncherHintView? SunSpiritLauncherHintView;

	private readonly List<ITagTask> TagListeners = new List<ITagTask>();

	private double DeltaFromLastTick;

	private readonly List<SunSpiritData> TempSunSpiritList = new List<SunSpiritData>();

	private readonly Dictionary<SunSpiritActionOperationNotify, HashSet<SunSpiritPb>> ActiveActionOperationNotifyHandlerMap = new Dictionary<SunSpiritActionOperationNotify, HashSet<SunSpiritPb>>();

	private static SunSpiritController? _Instance;

	private bool IsInDebugMode
	{
		get
		{
			SundryModel instance = SundryModel.Instance;
			if (instance == null)
			{
				return false;
			}
			instance.GetModuleDebugLevel("SunSpirit");
			return true;
		}
	}

	public static SunSpiritController Instance => _Instance;

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)29895, (Action<IMessage, CallbackStatus>)OnSunSpiritListNotify);
		Net.Instance.Register((ENotifyMessageId)25288, (Action<IMessage, CallbackStatus>)OnSunSpiritCollectNotify);
		Net.Instance.Register((ENotifyMessageId)24465, (Action<IMessage, CallbackStatus>)OnSunSpiritUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)17365, (Action<IMessage, CallbackStatus>)OnSunSpiritActionOperationNotify);
		if (!EventSystem.Instance.Has(EEventName.WorldDone, OnWorldDone))
		{
			EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		}
		if (!EventSystem.Instance.Has<int?, int>(EEventName.ChangeArea, OnChangeArea))
		{
			EventSystem.Instance.Add<int?, int>(EEventName.ChangeArea, OnChangeArea);
		}
		EventSystem.Instance.Add<bool>(EEventName.OnBattleStateChanged, OnBattleStateChanged);
		return true;
	}

	private void OnWorldDone()
	{
		int? num = CreatureModel.Instance?.GetPlayerId();
		if (!num.HasValue)
		{
			return;
		}
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(num.Value);
		BaseTagComponent baseTagComponent = ((playerEntity != null) ? ((Entity)playerEntity).GetComponent<BaseTagComponent>() : null);
		if (baseTagComponent == null)
		{
			return;
		}
		int[] eNABLE_TAGS = ENABLE_TAGS;
		foreach (int value in eNABLE_TAGS)
		{
			ITagTask tagTask = baseTagComponent.ListenForTagAddOrRemove(value, OnEnableTagAddOrRemove);
			if (tagTask != null)
			{
				TagListeners.Add(tagTask);
			}
		}
		UpdateSunSpiritEnable();
	}

	private void OnSunSpiritEnableUpdate()
	{
		bool newEnable = SunSpiritModel.Instance.GetIsSunSpiritEnable();
		Log.Instance.Info((ELogModule)320, (ELogAuthor)40, "日灵系统开启状态更新", new ReadOnlySpan<(string, object)>(("NewEnable", (object)newEnable)));
		if (newEnable)
		{
			SunSpiritModel.Instance.LoadAndInitSunSpiritConfig(bAsync: false, (bool success) =>
			{
				if (success)
				{
					BP_CrowdAiConfig_C bP_CrowdAiConfig_C = SunSpiritModel.Instance?.GetSunSpiritConfig().CrowdAiConfig;
					if (bP_CrowdAiConfig_C == null)
					{
						Log.Instance.Error((ELogModule)320, (ELogAuthor)40, "日灵: 集群启用失败，日灵集群配置获取不到", default(ReadOnlySpan<(string, object)>));
						CrowdAiController.Instance.EnableCrowdAiSystemByConfigPath();
					}
					else
					{
						CrowdAiController.Instance.EnableCrowdAiSystemByConfigAsset(bP_CrowdAiConfig_C);
					}
					RefreshSunSpiritsStateFromCachedProto(bDoIfSameState: true);
					TryOpenHintView();
					EventSystem.Instance.Emit(EEventName.OnSunSpiritEnableUpdated, newEnable);
				}
				else
				{
					Log.Instance.Warn((ELogModule)320, (ELogAuthor)40, "日灵系统开启失败，加载并初始化SunSpiritConfig时被中断", default(ReadOnlySpan<(string, object)>));
				}
			});
		}
		else
		{
			CrowdAiController.Instance.DisableCrowdAiSystem();
			SunSpiritModel.Instance?.ClearAndReleaseSunSpiritConfig();
			RefreshSunSpiritsStateFromCachedProto(bDoIfSameState: true);
			TryCloseHintView();
			EventSystem.Instance.Emit(EEventName.OnSunSpiritEnableUpdated, newEnable);
		}
	}

	private void TryOpenHintView()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (SunSpiritHintView == null)
		{
			SunSpiritHintView = new SunSpiritHintView();
			SunSpiritHintView.CreateByResourceIdAsync("UiItem_LaHaiLuoRiLing", UiLayer.Instance.GetBattleViewUnit(1));
		}
		if (SunSpiritLauncherHintView == null)
		{
			SunSpiritLauncherHintView = new SunSpiritLauncherHintView();
			SunSpiritLauncherHintView.CreateByResourceIdAsync("UiItem_LaHaiLuoRiLing", UiLayer.Instance.GetBattleViewUnit(1));
		}
	}

	private void TryCloseHintView()
	{
		if (SunSpiritHintView != null)
		{
			SunSpiritHintView.Destroy();
			SunSpiritHintView = null;
		}
		if (SunSpiritLauncherHintView != null)
		{
			SunSpiritLauncherHintView.Destroy();
			SunSpiritLauncherHintView = null;
		}
	}

	private void UpdateSunSpiritEnable()
	{
		int? num = CreatureModel.Instance?.GetPlayerId();
		if (!num.HasValue)
		{
			return;
		}
		bool flag = false;
		int[] eNABLE_TAGS = ENABLE_TAGS;
		foreach (int tagId in eNABLE_TAGS)
		{
			flag = flag || FormationDataController.Instance.HasPlayerTag(num.Value, tagId, checkInTagContainer: true);
			if (flag)
			{
				break;
			}
		}
		SetSunSpiritEnable(flag);
	}

	public void SetSunSpiritEnable(bool targetEnable)
	{
		bool isSunSpiritEnable = SunSpiritModel.Instance.GetIsSunSpiritEnable();
		if (isSunSpiritEnable != targetEnable)
		{
			SunSpiritModel.Instance.SetIsSunSpiritEnable(targetEnable);
		}
		bool isSunSpiritEnable2 = SunSpiritModel.Instance.GetIsSunSpiritEnable();
		if (isSunSpiritEnable != isSunSpiritEnable2)
		{
			OnSunSpiritEnableUpdate();
		}
	}

	public void SetGmOverrideSunSpiritEnable(bool bIsEnable)
	{
		bool isSunSpiritEnable = SunSpiritModel.Instance.GetIsSunSpiritEnable();
		SunSpiritModel.Instance.GmOverrideIsSunSpiritEnable = bIsEnable;
		SunSpiritModel.Instance.IsUsingGmOverrideSunSpiritEnable = true;
		bool isSunSpiritEnable2 = SunSpiritModel.Instance.GetIsSunSpiritEnable();
		if (isSunSpiritEnable != isSunSpiritEnable2)
		{
			OnSunSpiritEnableUpdate();
		}
	}

	public void ClearGmOverrideSunSpiritEnable()
	{
		bool isSunSpiritEnable = SunSpiritModel.Instance.GetIsSunSpiritEnable();
		SunSpiritModel.Instance.GmOverrideIsSunSpiritEnable = false;
		SunSpiritModel.Instance.IsUsingGmOverrideSunSpiritEnable = false;
		bool isSunSpiritEnable2 = SunSpiritModel.Instance.GetIsSunSpiritEnable();
		if (isSunSpiritEnable != isSunSpiritEnable2)
		{
			OnSunSpiritEnableUpdate();
		}
	}

	private void RefreshSunSpiritsStateFromCachedProto(bool bDoIfSameState)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		TempSunSpiritList.Clear();
		SunSpiritModel instance = SunSpiritModel.Instance;
		if (instance != null)
		{
			int playerId = CreatureModel.Instance?.GetPlayerId() ?? 0;
			AreaModel instance2 = AreaModel.Instance;
			int? num;
			if (instance2 == null)
			{
				num = null;
			}
			else
			{
				Nullable areaInfo = instance2.AreaInfo;
				if (!areaInfo.HasValue)
				{
					num = null;
				}
				else
				{
					Area valueOrDefault = areaInfo.GetValueOrDefault();
					num = valueOrDefault.AreaId;
				}
			}
			int? num2 = num;
			instance.GetAllSunSpiritDataByPlayerIdAndAreaId(playerId, num2.GetValueOrDefault(), bIncludeParentAreas: true, null, TempSunSpiritList);
		}
		foreach (SunSpiritData tempSunSpirit in TempSunSpiritList)
		{
			tempSunSpirit.RefreshSunSpiritStateByCachedProto(bDoIfSameState);
		}
		TempSunSpiritList.Clear();
	}

	private void OnChangeArea(int? preAreaId, int curAreaId)
	{
		if (curAreaId == 0)
		{
			return;
		}
		SunSpiritModel instance = SunSpiritModel.Instance;
		if (instance == null || !instance.GetIsSunSpiritEnable())
		{
			return;
		}
		TempSunSpiritList.Clear();
		SunSpiritModel.Instance.GetAllSunSpiritDataByPlayerIdAndAreaId(CreatureModel.Instance?.GetPlayerId() ?? 0, curAreaId, bIncludeParentAreas: true, (SunSpiritData data) => data.StateType == ESunSpiritStateType.None && !data.HasPendingState, TempSunSpiritList);
		if (TempSunSpiritList.Count > 0)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("PreAreaId", preAreaId);
			buffer[1] = ("CurAreaId", curAreaId);
			buffer[2] = ("Count", TempSunSpiritList.Count);
			instance2.Info((ELogModule)320, (ELogAuthor)73, "日灵: 切换区域后补刷滞留None状态的日灵", (ReadOnlySpan<(string, object)>)buffer);
			foreach (SunSpiritData tempSunSpirit in TempSunSpiritList)
			{
				tempSunSpirit.RefreshSunSpiritStateByCachedProto(bDoIfSameState: false);
			}
		}
		TempSunSpiritList.Clear();
	}

	private void OnEnableTagAddOrRemove(int tagId, bool tagExist)
	{
		UpdateSunSpiritEnable();
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)29895);
		Net.Instance.UnRegister((ENotifyMessageId)25288);
		Net.Instance.UnRegister((ENotifyMessageId)24465);
		Net.Instance.UnRegister((ENotifyMessageId)17365);
		TryCloseHintView();
		TempSunSpiritList.Clear();
		if (EventSystem.Instance.Has(EEventName.WorldDone, OnWorldDone))
		{
			EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		}
		if (EventSystem.Instance.Has<int?, int>(EEventName.ChangeArea, OnChangeArea))
		{
			EventSystem.Instance.Remove(EEventName.ChangeArea, (Delegate)new Action<int?, int>(OnChangeArea));
		}
		EventSystem.Instance.Remove<bool>(EEventName.OnBattleStateChanged, OnBattleStateChanged);
		foreach (ITagTask tagListener in TagListeners)
		{
			tagListener.EndTask();
		}
		TagListeners.Clear();
		return true;
	}

	protected override void OnTick(float delta)
	{
		TickSunSpirits(delta);
		TickView(delta);
	}

	private void TickView(float delta)
	{
		if (SunSpiritHintView != null)
		{
			SunSpiritHintView.Tick(delta);
		}
		if (SunSpiritLauncherHintView != null)
		{
			SunSpiritLauncherHintView.Tick(delta);
		}
	}

	private void TickSunSpirits(double delta)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		DeltaFromLastTick += delta;
		if (DeltaFromLastTick < 33.0)
		{
			return;
		}
		float deltaSeconds = (float)(DeltaFromLastTick * 0.0010000000474974513);
		DeltaFromLastTick = 0.0;
		TempSunSpiritList.Clear();
		SunSpiritModel instance = SunSpiritModel.Instance;
		if (instance != null)
		{
			int playerId = CreatureModel.Instance?.GetPlayerId() ?? 0;
			AreaModel instance2 = AreaModel.Instance;
			int? num;
			if (instance2 == null)
			{
				num = null;
			}
			else
			{
				Nullable areaInfo = instance2.AreaInfo;
				if (!areaInfo.HasValue)
				{
					num = null;
				}
				else
				{
					Area valueOrDefault = areaInfo.GetValueOrDefault();
					num = valueOrDefault.AreaId;
				}
			}
			int? num2 = num;
			instance.GetAllSunSpiritDataByPlayerIdAndAreaId(playerId, num2.GetValueOrDefault(), bIncludeParentAreas: true, null, TempSunSpiritList);
		}
		foreach (SunSpiritData tempSunSpirit in TempSunSpiritList)
		{
			tempSunSpirit.TickState(deltaSeconds);
		}
		TempSunSpiritList.Clear();
	}

	private void OnSunSpiritListNotify(IMessage? msg, CallbackStatus? status = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		SunSpiritListNotify val = (SunSpiritListNotify)msg;
		if (IsInDebugMode)
		{
			Log.Instance.Info((ELogModule)320, (ELogAuthor)40, "日灵: 列表初始化", new ReadOnlySpan<(string, object)>(("SpiritConfigs", (object)val.SpiritInfo)));
		}
		else
		{
			Log.Instance.Info((ELogModule)320, (ELogAuthor)40, "日灵: 列表初始化", default(ReadOnlySpan<(string, object)>));
		}
		foreach (SunSpiritPb item in val.SpiritInfo)
		{
			SunSpiritModel.Instance?.AddOrUpdateSunSpiritDataByPb(item);
		}
	}

	private void OnSunSpiritCollectNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		SunSpiritPb spiritInfo = ((SunSpiritCollectNotify)msg).SpiritInfo;
		if (spiritInfo != null)
		{
			Log.Instance.Info((ELogModule)320, (ELogAuthor)40, "日灵: 收集", new ReadOnlySpan<(string, object)>(("SpiritConfigId", (object)spiritInfo.EntityConfigId)));
			SunSpiritModel.Instance?.AddOrUpdateSunSpiritDataByPb(spiritInfo);
		}
	}

	private void OnSunSpiritUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		SunSpiritUpdateNotify val = (SunSpiritUpdateNotify)msg;
		if (IsInDebugMode)
		{
			Log.Instance.Info((ELogModule)320, (ELogAuthor)40, "日灵: 列表更新", new ReadOnlySpan<(string, object)>(("SpiritConfigs", (object)val.SpiritInfo)));
		}
		else
		{
			Log.Instance.Info((ELogModule)320, (ELogAuthor)40, "日灵: 列表更新", default(ReadOnlySpan<(string, object)>));
		}
		foreach (SunSpiritPb item in val.SpiritInfo)
		{
			SunSpiritModel.Instance?.AddOrUpdateSunSpiritDataByPb(item);
		}
	}

	public void OnEntityInitSetSunSpirit(IEnumerable<SunSpiritPb> data)
	{
		if (IsInDebugMode)
		{
			Log.Instance.Info((ELogModule)320, (ELogAuthor)40, "日灵: 列表更新(实体添加)", new ReadOnlySpan<(string, object)>(("SpiritConfigs", (object)data)));
		}
		else
		{
			Log.Instance.Info((ELogModule)320, (ELogAuthor)40, "日灵: 列表更新(实体添加)", default(ReadOnlySpan<(string, object)>));
		}
		foreach (SunSpiritPb datum in data)
		{
			SunSpiritModel.Instance?.AddOrUpdateSunSpiritDataByPb(datum);
		}
	}

	private void OnSunSpiritActionOperationNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Invalid comparison between Unknown and I4
		SunSpiritActionOperationNotify val = (SunSpiritActionOperationNotify)msg;
		if (IsInDebugMode)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("RelatedSceneItemId", val.EntityId);
			buffer[1] = ("OperationType", val.OperationType);
			buffer[2] = ("SpiritConfigs", val.TakeUpInfo);
			instance.Info((ELogModule)320, (ELogAuthor)40, "日灵: 执行操作", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Log.Instance.Info((ELogModule)320, (ELogAuthor)40, "日灵: 执行操作", new ReadOnlySpan<(string, object)>(("OperationType", (object)val.OperationType)));
		}
		ActiveActionOperationNotifyHandlerMap[val] = new HashSet<SunSpiritPb>((IEnumerable<SunSpiritPb>)val.TakeUpInfo);
		SunSpiritOperationType operationType = val.OperationType;
		if ((int)operationType != 0)
		{
			if ((int)operationType == 1)
			{
				HandleSunSpiritActionOperationNotifyBack(val);
			}
		}
		else
		{
			HandleSunSpiritActionOperationNotifyFly(val);
		}
	}

	private void HandleSunSpiritActionOperationNotifyFly(SunSpiritActionOperationNotify notify)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if ((int)notify.OperationType != 0)
		{
			return;
		}
		SunSpiritConfig config = SunSpiritModel.Instance?.GetSunSpiritConfig();
		if (config == null)
		{
			return;
		}
		List<int> gearConfigIds = new List<int>();
		foreach (SunSpiritPb item in notify.TakeUpInfo)
		{
			SunSpiritTakeUpPb takeUpData = item.TakeUpData;
			int? num = ((takeUpData != null) ? new int?(takeUpData.TrapEntityConfigId) : ((int?)null));
			if (num.HasValue)
			{
				gearConfigIds.Add(num.Value);
			}
			SunSpiritModel.Instance?.AddOrUpdateSunSpiritDataByPb(item, bRefreshStateByProto: false);
		}
		WaitEntityTask.CreateWithPbDataId("HandleSunSpiritActionOperationNotifyFly", gearConfigIds, (bool? r) =>
		{
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_0290: Expected Obj, but got Unknown
			float num2 = config.FlyFromPlayerToGearDefaultDuration;
			EntityHandle entityHandle = CreatureModel.Instance?.GetEntityByPbDataId(gearConfigIds[0]);
			Vector val = Vector.Create();
			bool flag = false;
			if (entityHandle != null && entityHandle.Valid)
			{
				WorldEntity? entity = entityHandle.Entity;
				flag = entity != null && ((Entity)entity).GetComponent<SceneItemSunSpiritGearComponent>()?.GetSunSpiritSocketLocAndRot(0, val, null) == true;
			}
			if (flag)
			{
				Vector val2 = Global.BaseCharacter?.CharacterActorComponent?.ActorLocationProxy;
				if (val2 != null)
				{
					float num3 = (float)Vector.Dist(val, val2);
					float flyFromPlayerToGearSpeedForCalc = config.FlyFromPlayerToGearSpeedForCalc;
					if (flyFromPlayerToGearSpeedForCalc > 0f)
					{
						num2 = num3 / flyFromPlayerToGearSpeedForCalc;
					}
				}
			}
			float flyingDuration = num2;
			Dictionary<int, List<SunSpiritPb>> dictionary = new Dictionary<int, List<SunSpiritPb>>();
			List<SunSpiritPb> list = new List<SunSpiritPb>();
			foreach (SunSpiritPb item2 in notify.TakeUpInfo)
			{
				if (item2.TakeUpData == null)
				{
					list.Add(item2);
				}
				else
				{
					int trapEntityConfigId = item2.TakeUpData.TrapEntityConfigId;
					if (!dictionary.TryGetValue(trapEntityConfigId, out var value))
					{
						value = (dictionary[trapEntityConfigId] = new List<SunSpiritPb>());
					}
					value.Add(item2);
				}
			}
			foreach (List<SunSpiritPb> value2 in dictionary.Values)
			{
				value2.Sort((SunSpiritPb a, SunSpiritPb b) => (!config.FlyFromPlayerToGearInOrderFromMinToMax) ? (b.TakeUpData.Index - a.TakeUpData.Index) : (a.TakeUpData.Index - b.TakeUpData.Index));
			}
			float num4 = config.FlyFromPlayerToGearDelayInterval * 1000f;
			float waitBeforeFlyingDuration = config.FlyFromPlayerToGearWaitTimeBeforeFly;
			foreach (List<SunSpiritPb> value3 in dictionary.Values)
			{
				float num5 = 0f;
				foreach (SunSpiritPb sunSpiritPb in value3)
				{
					if (num5 < 20f)
					{
						HandleSunSpiritFlyFromPlayerToGear(notify, sunSpiritPb, waitBeforeFlyingDuration, flyingDuration);
					}
					else
					{
						TimerSystem.Instance.Delay((TTimerAction)((float _) =>
						{
							HandleSunSpiritFlyFromPlayerToGear(notify, sunSpiritPb, waitBeforeFlyingDuration, flyingDuration);
						}), Math.Min(num5, 180000f), (Stat)null, (string)null, true, 1f);
					}
					num5 += num4;
				}
			}
			foreach (SunSpiritPb item3 in list)
			{
				HandleSunSpiritFlyFromPlayerToGear(notify, item3, waitBeforeFlyingDuration, flyingDuration);
			}
		});
	}

	private void HandleSunSpiritActionOperationNotifyBack(SunSpiritActionOperationNotify notify)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		if ((int)notify.OperationType != 1)
		{
			return;
		}
		SunSpiritConfig config = SunSpiritModel.Instance?.GetSunSpiritConfig();
		if (config == null)
		{
			return;
		}
		List<int> gearConfigIds = new List<int>();
		foreach (SunSpiritPb item in notify.TakeUpInfo)
		{
			SunSpiritTakeUpPb takeUpData = item.TakeUpData;
			int? num = ((takeUpData != null) ? new int?(takeUpData.TrapEntityConfigId) : ((int?)null));
			if (num.HasValue)
			{
				gearConfigIds.Add(num.Value);
			}
		}
		WaitEntityTask.CreateWithPbDataId("HandleSunSpiritActionOperationNotifyBack", gearConfigIds, (bool? r) =>
		{
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Expected Obj, but got Unknown
			float num2 = config.FlyFromGearToPlayerDefaultDuration;
			EntityHandle entityHandle = CreatureModel.Instance?.GetEntityByPbDataId(gearConfigIds[0]);
			Vector val = Vector.Create();
			bool flag = false;
			if (entityHandle != null && entityHandle.Valid)
			{
				WorldEntity? entity = entityHandle.Entity;
				flag = entity != null && ((Entity)entity).GetComponent<SceneItemSunSpiritGearComponent>()?.GetSunSpiritSocketLocAndRot(0, val, null) == true;
			}
			if (flag)
			{
				Vector val2 = Global.BaseCharacter?.CharacterActorComponent?.ActorLocationProxy;
				if (val2 != null)
				{
					float num3 = (float)Vector.Dist(val, val2);
					float flyFromGearToPlayerSpeedForCalc = config.FlyFromGearToPlayerSpeedForCalc;
					if (flyFromGearToPlayerSpeedForCalc > 0f)
					{
						num2 = num3 / flyFromGearToPlayerSpeedForCalc;
					}
				}
			}
			float flyingDuration = num2;
			Dictionary<long, List<SunSpiritPb>> dictionary = new Dictionary<long, List<SunSpiritPb>>();
			List<SunSpiritPb> list = new List<SunSpiritPb>();
			foreach (SunSpiritPb item2 in notify.TakeUpInfo)
			{
				if (item2.TakeUpData == null)
				{
					list.Add(item2);
				}
				else
				{
					long key = item2.TakeUpData.TrapEntityConfigId;
					if (!dictionary.TryGetValue(key, out var value))
					{
						value = (dictionary[key] = new List<SunSpiritPb>());
					}
					value.Add(item2);
				}
			}
			foreach (List<SunSpiritPb> value2 in dictionary.Values)
			{
				value2.Sort((SunSpiritPb a, SunSpiritPb b) => (!config.FlyFromGearToPlayerInOrderFromMinToMax) ? (b.TakeUpData.Index - a.TakeUpData.Index) : (a.TakeUpData.Index - b.TakeUpData.Index));
			}
			float num4 = config.FlyFromGearToPlayerDelayInterval * 1000f;
			float waitBeforeFlyingDuration = config.FlyFromGearToPlayerWaitTimeBeforeFly;
			foreach (List<SunSpiritPb> value3 in dictionary.Values)
			{
				float num5 = 0f;
				foreach (SunSpiritPb sunSpiritPb in value3)
				{
					if (num5 < 20f)
					{
						HandleSunSpiritFlyFromGearToPlayer(notify, sunSpiritPb, waitBeforeFlyingDuration, flyingDuration);
					}
					else
					{
						TimerSystem.Instance.Delay((TTimerAction)((float _) =>
						{
							HandleSunSpiritFlyFromGearToPlayer(notify, sunSpiritPb, waitBeforeFlyingDuration, flyingDuration);
						}), Math.Min(num5, 180000f), (Stat)null, (string)null, true, 1f);
					}
					num5 += num4;
				}
			}
			foreach (SunSpiritPb item3 in list)
			{
				HandleSunSpiritFlyFromGearToPlayer(notify, item3, waitBeforeFlyingDuration, flyingDuration);
			}
		});
	}

	private void HandleSunSpiritFlyFromPlayerToGear(SunSpiritActionOperationNotify notify, SunSpiritPb singleSunSpiritPb, float waitBeforeFlyingDuration, float flyingDuration)
	{
		SunSpiritData sunSpiritData = SunSpiritModel.Instance?.GetSunSpiritDataByPlayerIdAndConfigId(CreatureModel.Instance.GetPlayerId(), singleSunSpiritPb.InstId, singleSunSpiritPb.EntityConfigId);
		if (sunSpiritData == null)
		{
			Log.Instance.Warn((ELogModule)320, (ELogAuthor)40, "日灵: 执行操作，未找到日灵数据", new ReadOnlySpan<(string, object)>(("SpiritConfigId", (object)singleSunSpiritPb.EntityConfigId)));
			OnActionOperationChildTaskFinish(notify, singleSunSpiritPb);
			return;
		}
		if (singleSunSpiritPb.TakeUpData == null)
		{
			Log.Instance.Warn((ELogModule)320, (ELogAuthor)40, "日灵: 操作协议内容有误", new ReadOnlySpan<(string, object)>(("SpiritConfigId", (object)singleSunSpiritPb.EntityConfigId)));
			OnActionOperationChildTaskFinish(notify, singleSunSpiritPb);
			return;
		}
		int trapEntityConfigId = singleSunSpiritPb.TakeUpData.TrapEntityConfigId;
		int index = singleSunSpiritPb.TakeUpData.Index;
		SunSpiritFlyingToGearState newState = new SunSpiritFlyingToGearState(sunSpiritData, waitBeforeFlyingDuration, flyingDuration, trapEntityConfigId, index, () =>
		{
			OnActionOperationChildTaskFinish(notify, singleSunSpiritPb);
		});
		sunSpiritData.StopAllAndSetNextSunSpiritState(newState);
	}

	private void HandleSunSpiritFlyFromGearToPlayer(SunSpiritActionOperationNotify notify, SunSpiritPb singleSunSpiritPb, float waitBeforeFlyingDuration, float flyingDuration)
	{
		SunSpiritData sunSpiritData = SunSpiritModel.Instance?.GetSunSpiritDataByPlayerIdAndConfigId(CreatureModel.Instance.GetPlayerId(), singleSunSpiritPb.InstId, singleSunSpiritPb.EntityConfigId);
		if (sunSpiritData == null)
		{
			Log.Instance.Warn((ELogModule)320, (ELogAuthor)40, "日灵: 执行操作，未找到日灵数据", new ReadOnlySpan<(string, object)>(("SpiritConfigId", (object)singleSunSpiritPb.EntityConfigId)));
			OnActionOperationChildTaskFinish(notify, singleSunSpiritPb);
			return;
		}
		if (singleSunSpiritPb.TakeUpData == null)
		{
			Log.Instance.Warn((ELogModule)320, (ELogAuthor)40, "日灵: 操作协议内容有误", new ReadOnlySpan<(string, object)>(("SpiritConfigId", (object)singleSunSpiritPb.EntityConfigId)));
			OnActionOperationChildTaskFinish(notify, singleSunSpiritPb);
			return;
		}
		int trapEntityConfigId = singleSunSpiritPb.TakeUpData.TrapEntityConfigId;
		int index = singleSunSpiritPb.TakeUpData.Index;
		SunSpiritFlyingToPlayerState newState = new SunSpiritFlyingToPlayerState(sunSpiritData, waitBeforeFlyingDuration, flyingDuration, trapEntityConfigId, index, () =>
		{
			OnActionOperationChildTaskFinish(notify, singleSunSpiritPb);
		});
		sunSpiritData.StopAllAndSetNextSunSpiritState(newState);
	}

	private void PushSunSpiritActionOperationEnd(SunSpiritActionOperationNotify reqData)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (IsInDebugMode)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("RelatedSceneItemId", reqData.EntityId);
			buffer[1] = ("OperationType", reqData.OperationType);
			buffer[2] = ("SpiritConfigs", reqData.TakeUpInfo);
			instance.Info((ELogModule)320, (ELogAuthor)40, "日灵: 执行操作完成", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Log.Instance.Info((ELogModule)320, (ELogAuthor)40, "日灵: 执行操作完成", new ReadOnlySpan<(string, object)>(("OperationType", (object)reqData.OperationType)));
		}
		SunSpiritActionOperationEndPush val = SunSpiritActionOperationEndPush.Create();
		val.IncId = reqData.IncId;
		val.Index = reqData.Index;
		val.PlayerId = reqData.PlayerId;
		Net.Instance.Send((EPushMessageId)21716, (IMessage)(object)val);
	}

	private void OnActionOperationChildTaskFinish(SunSpiritActionOperationNotify notify, SunSpiritPb childTaskPb)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		if (!ActiveActionOperationNotifyHandlerMap.TryGetValue(notify, out HashSet<SunSpiritPb> value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("RelatedSceneItemId", notify.EntityId);
			buffer[1] = ("OperationType", notify.OperationType);
			buffer[2] = ("SunSpiritConfigId", childTaskPb.EntityConfigId);
			instance.Warn((ELogModule)320, (ELogAuthor)40, "日灵: 执行操作，单个日灵执行操作完成回调时，发现所属的操作列表已非活跃", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (!value.Contains(childTaskPb))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("RelatedSceneItemId", notify.EntityId);
			buffer2[1] = ("OperationType", notify.OperationType);
			buffer2[2] = ("SunSpiritConfigId", childTaskPb.EntityConfigId);
			instance2.Warn((ELogModule)320, (ELogAuthor)40, "日灵: 执行操作，单个日灵执行操作完成回调时，发现所执行的操作已非活跃", (ReadOnlySpan<(string, object)>)buffer2);
			return;
		}
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
		buffer3[0] = ("RelatedSceneItemId", notify.EntityId);
		buffer3[1] = ("OperationType", notify.OperationType);
		buffer3[2] = ("SunSpiritConfigId", childTaskPb.EntityConfigId);
		instance3.Info((ELogModule)320, (ELogAuthor)40, "日灵: 执行操作，单个日灵执行操作完成", (ReadOnlySpan<(string, object)>)buffer3);
		value.Remove(childTaskPb);
		if (value.Count != 0)
		{
			return;
		}
		ActiveActionOperationNotifyHandlerMap.Remove(notify);
		if ((int)notify.OperationType == 0)
		{
			foreach (SunSpiritPb item in notify.TakeUpInfo)
			{
				SunSpiritModel.Instance?.AddOrUpdateSunSpiritDataByPb(item);
			}
		}
		PushSunSpiritActionOperationEnd(notify);
	}

	private void OnBattleStateChanged(bool isInBattleState)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		SunSpiritModel instance = SunSpiritModel.Instance;
		if (instance != null)
		{
			int playerId = CreatureModel.Instance?.GetPlayerId() ?? 0;
			AreaModel instance2 = AreaModel.Instance;
			int? num;
			if (instance2 == null)
			{
				num = null;
			}
			else
			{
				Nullable areaInfo = instance2.AreaInfo;
				if (!areaInfo.HasValue)
				{
					num = null;
				}
				else
				{
					Area valueOrDefault = areaInfo.GetValueOrDefault();
					num = valueOrDefault.AreaId;
				}
			}
			int? num2 = num;
			instance.GetAllSunSpiritDataByPlayerIdAndAreaId(playerId, num2.GetValueOrDefault(), bIncludeParentAreas: true, null, TempSunSpiritList);
		}
		foreach (SunSpiritData tempSunSpirit in TempSunSpiritList)
		{
			if (tempSunSpirit.GetSunSpiritState().StateType == ESunSpiritStateType.OccupiedByPlayer)
			{
				SunSpiritBasePerform sunSpiritPerform = tempSunSpirit.GetSunSpiritPerform();
				if (sunSpiritPerform is SunSpiritCrowdPerform)
				{
					((SunSpiritCrowdPerform)sunSpiritPerform).OnBattleStateChanged(isInBattleState);
				}
			}
		}
	}

	public static SunSpiritController GetOrCreateInstance()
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
		_Instance = new SunSpiritController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SunSpiritController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

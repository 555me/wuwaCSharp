using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.KuroSimpleCombat;
using CSharpScript.Game.KuroSimpleCombat.PB;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;
using KuroSimpleCombat.KscAction;
using UnrealEngine;

[TickController(0)]
public class KuroSimpleCombatController : ControllerBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass45_0
	{
		public Dictionary<int, UKSC_DA_Buff> buffAssetData;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCatchUpObservedLifecycleAfterOpenAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KscSubControllerBase expectedSubController;

		public KuroSimpleCombatController _003C_003E4__this;

		public string source;

		private string _003CpreloadName_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KuroSimpleCombatController kuroSimpleCombatController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011b;
				}
				if (expectedSubController == null || kuroSimpleCombatController.CurSubController == expectedSubController)
				{
					if (kuroSimpleCombatController.HasObservedLifecycleStage(EKscObservedLifecycleStage.InitMap))
					{
						kuroSimpleCombatController.TryInitMap(source + ":CatchUpInitMap");
					}
					if (kuroSimpleCombatController.HasObservedLifecycleStage(EKscObservedLifecycleStage.MapLoad))
					{
						kuroSimpleCombatController.TryMapLoaded(source + ":CatchUpMapLoaded");
					}
					if (kuroSimpleCombatController.HasObservedLifecycleStage(EKscObservedLifecycleStage.Preload))
					{
						(string, CustomPromise<bool>)? tuple = kuroSimpleCombatController.CurSubController?.OnPreload();
						if (tuple.HasValue)
						{
							_003CpreloadName_003E5__2 = tuple.Value.Item1;
							val = tuple.Value.Item2.Promise.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCatchUpObservedLifecycleAfterOpenAsync_003Ed__31>(ref val, ref this);
								return;
							}
							goto IL_011b;
						}
					}
					goto IL_01a4;
				}
				goto end_IL_000e;
				IL_01a4:
				if (kuroSimpleCombatController.HasObservedLifecycleStage(EKscObservedLifecycleStage.WorldDone))
				{
					kuroSimpleCombatController.TryWorldDone(source + ":CatchUpWorldDone");
				}
				goto end_IL_000e;
				IL_011b:
				if (!val.GetResult())
				{
					UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("source", source);
					buffer[1] = ("name", _003CpreloadName_003E5__2);
					KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)kscWorld, "KSC打开玩法后补跑Preload失败", buffer);
				}
				if (expectedSubController == null || kuroSimpleCombatController.CurSubController == expectedSubController)
				{
					_003CpreloadName_003E5__2 = null;
					goto IL_01a4;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadBuffAssets_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<int, UKSC_DA_Buff>> _003C_003Et__builder;

		public int[] buffKeys;

		private _003C_003Ec__DisplayClass45_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_023d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Expected Obj, but got Unknown
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Dictionary<int, UKSC_DA_Buff> result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass45_0();
					_003C_003E8__1.buffAssetData = new Dictionary<int, UKSC_DA_Buff>();
					List<UniTask> list = new List<UniTask>();
					int[] array = buffKeys;
					foreach (int num2 in array)
					{
						_003C_003Ec__DisplayClass45_0 obj = _003C_003E8__1;
						UniTaskCompletionSource tcs = new UniTaskCompletionSource();
						int buffId = num2;
						Nullable config = ConfigKSCBuffById.GetConfig(buffId, true);
						object obj2;
						if (!config.HasValue)
						{
							obj2 = null;
						}
						else
						{
							KSCBuff valueOrDefault = config.GetValueOrDefault();
							obj2 = valueOrDefault.AssetPath;
						}
						string text = (string)obj2;
						if (!string.IsNullOrEmpty(text))
						{
							LoadAssetParams<UKSC_DA_Buff> loadAssetParams = new LoadAssetParams<UKSC_DA_Buff>
							{
								Context = (UObject?)(object)KscEnv.Instance.KscWorld,
								Id = buffId,
								Path = text
							};
							UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
							loadAssetParams.NativeContainer = ((kscWorld != null) ? kscWorld.LoadedBuffDa : null);
							loadAssetParams.Callback = (UKSC_DA_Buff resultAsset) =>
							{
								obj.buffAssetData[buffId] = resultAsset;
								tcs.TrySetResult();
							};
							loadAssetParams.FailCallback = (string error) =>
							{
								tcs.TrySetException(new Exception(error));
							};
							loadAssetParams.KscWorldHandle = KscEnv.Instance.KscWorldHandle;
							KscUtil.AsyncLoadKscAsset<UKSC_DA_Buff>(loadAssetParams);
						}
						else
						{
							UKSC_World? kscWorld2 = KscEnv.Instance.KscWorld;
							_003C_003Ey__InlineArray2<(string, object)> buffer = default;
							buffer[0] = ("buffId", buffId);
							buffer[1] = ("path", text);
							KscLog.Error(KscLog.EModule.Load, (ELogAuthor)17, (UObject?)(object)kscWorld2, "Buff加载路径非法", buffer);
							tcs.TrySetException(new Exception($"Buff{buffId}安全加载路径非法"));
						}
						list.Add(tcs.Task);
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadBuffAssets_003Ed__45>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				result = _003C_003E8__1.buffAssetData;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private readonly Dictionary<EKscGameplayType, KscSubControllerBase> SubControllerMap = new Dictionary<EKscGameplayType, KscSubControllerBase>
	{
		{
			EKscGameplayType.TowerDefense,
			new TowerDefenseSubController()
		},
		{
			EKscGameplayType.SurvivorsRogue,
			new SurvivorsRogueSubController()
		},
		{
			EKscGameplayType.FinalBattle,
			new FinalBattleSubController()
		},
		{
			EKscGameplayType.MotorcycleArrow,
			new MotorcycleArrowSubController()
		},
		{
			EKscGameplayType.PinballBattle,
			new PinballBattleSubController()
		},
		{
			EKscGameplayType.Potato,
			new PotatoSubController()
		}
	};

	public KscSubControllerBase? CurSubController;

	private TArray<FKSC_MiniMapContext> EntityPositions = new TArray<FKSC_MiniMapContext>();

	private bool IsMapInit;

	private bool IsWorldInit;

	private List<EKscObservedLifecycleStage> ObservedLifecycleStages = new List<EKscObservedLifecycleStage>();

	private readonly Dictionary<long, KscActionEntityAdd> PendingAdds = new Dictionary<long, KscActionEntityAdd>();

	private readonly KscRemoveContext RemoveContext = new KscRemoveContext();

	public bool IsDebug;

	private UKSC_HeadStateManager? KscHeadStateManagerInternal;

	private static KuroSimpleCombatController? _Instance;

	public bool MapInit => IsMapInit;

	public bool WorldInit => IsWorldInit;

	public KscSubModelBase? CurSubModel => CurSubController?.Model;

	public UKSC_HeadStateManager? KscHeadStateManager => KscHeadStateManagerInternal;

	public static KuroSimpleCombatController Instance => _Instance;

	public void RegisterPendingAdd(long creatureId, KscActionEntityAdd action)
	{
		PendingAdds[creatureId] = action;
	}

	public void UnregisterPendingAdd(long creatureId, KscActionEntityAdd action)
	{
		if (PendingAdds.TryGetValue(creatureId, out KscActionEntityAdd value) && value == action)
		{
			PendingAdds.Remove(creatureId);
		}
	}

	private bool CancelPendingAddIfAny(long creatureId)
	{
		if (!PendingAdds.TryGetValue(creatureId, out KscActionEntityAdd value))
		{
			return false;
		}
		PendingAdds.Remove(creatureId);
		value.Task.Cancel();
		return true;
	}

	private void CancelPendingActionsForEntity(long creatureId)
	{
		CurSubModel?.EntityProcessMgr.CancelPendingByName($"KscAction_[{creatureId}]");
	}

	public KscSubControllerBase? GetSubController(EKscGameplayType kscGameplayType)
	{
		if (!SubControllerMap.TryGetValue(kscGameplayType, out KscSubControllerBase value))
		{
			return null;
		}
		return value;
	}

	public KscSubModelBase? GetSubModel(EKscGameplayType kscGameplayType)
	{
		return GetSubController(kscGameplayType)?.Model;
	}

	protected override bool OnInit()
	{
		((ControllerBase)this).PauseTick();
		foreach (KeyValuePair<EKscGameplayType, KscSubControllerBase> item in SubControllerMap)
		{
			item.Value.Init(item.Key);
		}
		EventSystem.Instance.Add(EEventName.OnSetGameModeDataDone, (Action)OnGameModeDataChange);
		EventSystem.Instance.Add(EEventName.AfterLoadMap, (Action)OnAfterLoadMap);
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.ClearWorld, (Action)OnWorldReset);
		Net.Instance.Register((ENotifyMessageId)18273, (Action<IMessage, CallbackStatus>)SimpleCombatEntityBuffUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)29187, (Action<IMessage, CallbackStatus>)SimpleCombatEntityBuffLayerCountNotify);
		Net.Instance.Register((ENotifyMessageId)25732, (Action<IMessage, CallbackStatus>)SimpleCombatEntitySubTypeChangeNotify);
		Net.Instance.Register((ENotifyMessageId)16636, (Action<IMessage, CallbackStatus>)SimpleCombatEntityAttributeUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)26690, (Action<IMessage, CallbackStatus>)SimpleCombatBeginNotify);
		Net.Instance.Register((ENotifyMessageId)26778, (Action<IMessage, CallbackStatus>)SimpleCombatEndNotify);
		return true;
	}

	protected override bool OnClear()
	{
		foreach (KscSubControllerBase value in SubControllerMap.Values)
		{
			value.Clear();
		}
		EventSystem.Instance.Remove(EEventName.OnSetGameModeDataDone, (Action)OnGameModeDataChange);
		EventSystem.Instance.Remove(EEventName.AfterLoadMap, (Action)OnAfterLoadMap);
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.ClearWorld, (Action)OnWorldReset);
		Net.Instance.UnRegister((ENotifyMessageId)18273);
		Net.Instance.UnRegister((ENotifyMessageId)29187);
		Net.Instance.UnRegister((ENotifyMessageId)16636);
		Net.Instance.UnRegister((ENotifyMessageId)26690);
		Net.Instance.UnRegister((ENotifyMessageId)26778);
		StopKscHeadStateManager();
		ResetObservedLifecycleStage();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		StopKscHeadStateManager();
		return true;
	}

	protected override (string, CustomPromise<bool>)? OnPreload()
	{
		ObserveLifecycleStage(EKscObservedLifecycleStage.Preload, "OnPreload");
		return CurSubController?.OnPreload();
	}

	private void ObserveLifecycleStage(EKscObservedLifecycleStage stage, string source)
	{
		ObservedLifecycleStages.Add(stage);
	}

	private void ResetObservedLifecycleStage()
	{
		ObservedLifecycleStages.Clear();
	}

	private bool HasObservedLifecycleStage(EKscObservedLifecycleStage stage)
	{
		return ObservedLifecycleStages.Contains(stage);
	}

	private KscSubControllerBase? FindSubControllerByInstSubType(int instSubType)
	{
		foreach (KscSubControllerBase value in SubControllerMap.Values)
		{
			if (value.IsTargetMap(instSubType))
			{
				return value;
			}
		}
		return null;
	}

	private KscSubControllerBase? ResolveSubControllerForLifecycle()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		GameModeModel instance = GameModeModel.Instance;
		int? num;
		if (instance == null)
		{
			num = null;
		}
		else
		{
			Nullable instanceDungeon = instance.InstanceDungeon;
			if (!instanceDungeon.HasValue)
			{
				num = null;
			}
			else
			{
				InstanceDungeon valueOrDefault = instanceDungeon.GetValueOrDefault();
				num = valueOrDefault.InstSubType;
			}
		}
		int? num2 = num;
		KscSubControllerBase kscSubControllerBase = ((GameModeController.Instance.IsInInstance() && num2.HasValue) ? FindSubControllerByInstSubType(num2.Value) : null);
		if (kscSubControllerBase != null)
		{
			CurSubController = kscSubControllerBase;
			return kscSubControllerBase;
		}
		return CurSubController;
	}

	private bool TryInitMap(string source)
	{
		KscSubControllerBase kscSubControllerBase = ResolveSubControllerForLifecycle();
		if (kscSubControllerBase == null)
		{
			return false;
		}
		kscSubControllerBase.InitMap();
		IsMapInit = true;
		return true;
	}

	private bool TryMapLoaded(string source)
	{
		if (CurSubController == null)
		{
			return false;
		}
		CurSubController.MapLoaded();
		IsWorldInit = true;
		return true;
	}

	private bool TryWorldDone(string source)
	{
		if (CurSubController == null)
		{
			return false;
		}
		CurSubController.WorldDone();
		((ControllerBase)this).ResumeTick();
		return true;
	}

	[AsyncStateMachine(typeof(_003CCatchUpObservedLifecycleAfterOpenAsync_003Ed__31))]
	private UniTask CatchUpObservedLifecycleAfterOpenAsync(string source, KscSubControllerBase? expectedSubController = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCatchUpObservedLifecycleAfterOpenAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.source = source;
		obj.expectedSubController = expectedSubController;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCatchUpObservedLifecycleAfterOpenAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void TryCatchUpObservedLifecycleAfterOpen(string source)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (ObservedLifecycleStages.Count != 0)
		{
			UniTaskExtensions.Forget(CatchUpObservedLifecycleAfterOpenAsync(source, CurSubController));
		}
	}

	private void OnGameModeDataChange()
	{
		ObserveLifecycleStage(EKscObservedLifecycleStage.InitMap, "OnSetGameModeDataDone");
		TryInitMap("OnSetGameModeDataDone");
	}

	private void OnAfterLoadMap()
	{
		ObserveLifecycleStage(EKscObservedLifecycleStage.MapLoad, "AfterLoadMap");
		TryMapLoaded("AfterLoadMap");
	}

	private void OnWorldDone()
	{
		ObserveLifecycleStage(EKscObservedLifecycleStage.WorldDone, "WorldDoneAndCloseLoading");
		TryWorldDone("WorldDoneAndCloseLoading");
	}

	private void OpenWorldByGameplayType(EKscGameplayType gamePlayType)
	{
		if (CurSubController == null && SubControllerMap.TryGetValue(gamePlayType, out KscSubControllerBase value))
		{
			KscLog.Info(KscLog.EModule.Common, (ELogAuthor)86, null, "打开KSCWorld", ("gamePlayType", (object)gamePlayType));
			CurSubController = value;
			TryCatchUpObservedLifecycleAfterOpen("OpenWorldByGameplayType");
		}
	}

	private void CloseCurrentWorld(KscSubControllerBase? expectedSubController = null)
	{
		if (CurSubController == null)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)null, "当前不在KSC玩法中", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (expectedSubController != null && CurSubController != expectedSubController)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)null, "当前不是目标KSC玩法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		KscLog.Info(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)null, "关闭KSCWorld", default(ReadOnlySpan<(string, object)>));
		OnWorldReset();
	}

	private void OnWorldReset()
	{
		if (IsWorldInit)
		{
			IsWorldInit = false;
			CurSubModel?.EntityProcessMgr.LogInfo("CancelAllTask Before");
			CurSubModel?.EntityProcessMgr.CancelAllTask();
			PendingAdds.Clear();
			CurSubController?.WorldReset();
		}
		if (IsMapInit)
		{
			IsMapInit = false;
			CurSubController?.ClearMap();
		}
		ResetObservedLifecycleStage();
		EntityPositions.Empty(true);
		CurSubController = null;
		((ControllerBase)this).PauseTick();
	}

	protected override void OnTick(float delta)
	{
		UKSC_World kscWorld = KscEnv.Instance.KscWorld;
		if (kscWorld != null)
		{
			CurSubController?.Tick(delta);
			kscWorld.GetEntityPositionsEx(ref EntityPositions);
			TowerDefensePlayerController.SyncMainLocations(delta);
		}
	}

	public string? GetSkillPathDt(int id)
	{
		if (!CurSubModel.SkillDataDt.TryGetValue(id, out (FKSCSkillTableRow, string) value))
		{
			return null;
		}
		return value.Item2;
	}

	public FKSCSkillTableRow? GetSkillRowDt(int id)
	{
		if (!CurSubModel.SkillDataDt.TryGetValue(id, out (FKSCSkillTableRow, string) value))
		{
			return null;
		}
		return value.Item1;
	}

	public (FKSCSkillTableRow, string)? GetSkillDataDt(int id)
	{
		if (!CurSubModel.SkillDataDt.TryGetValue(id, out (FKSCSkillTableRow, string) value))
		{
			return null;
		}
		return value;
	}

	public Dictionary<int, (FKSCSkillTableRow, string)> GetAllSkillDataDt()
	{
		return CurSubModel.SkillDataDt;
	}

	[AsyncStateMachine(typeof(_003CLoadBuffAssets_003Ed__45))]
	public UniTask<Dictionary<int, UKSC_DA_Buff>> LoadBuffAssets(int[] buffKeys)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadBuffAssets_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<Dictionary<int, UKSC_DA_Buff>>.Create();
		obj.buffKeys = buffKeys;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadBuffAssets_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public AKSC_Entity? AddEntityImpl(UKSC_DA_Entity asset, IKscEntityParam params_)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
		object obj;
		if (kscWorld == null)
		{
			obj = null;
		}
		else
		{
			FTransformDouble transform = params_.Transform;
			obj = kscWorld.D_AddDaEntity(asset, ref transform, params_.IsPreview == true, (int)params_.CreatureId);
		}
		AKSC_Entity val = (AKSC_Entity)obj;
		if (val != null)
		{
			if (params_.Faction.HasValue)
			{
				val.SetFaction(params_.Faction.Value);
			}
			if (asset is UKSC_DA_Entity_Enemy && params_.Spline != null)
			{
				UKSC_Move moveComponent = val.GetMoveComponent();
				UKSC_Move obj2 = ((moveComponent is UKSC_Move_Spline) ? moveComponent : null);
				if (obj2 != null)
				{
					((UKSC_Move_Spline)obj2).SetSpline(params_.Spline);
				}
			}
			if (asset is UKSC_DA_Entity_Tower && params_.RenderActor != null)
			{
				val.SetRenderActor(params_.RenderActor);
			}
			KscEntityHandle value = new KscEntityHandle(val, params_.CreatureId);
			CurSubModel.KscEntities[val.EntityId_] = value;
			CurSubController.SetAttrs(val, params_.PropertyId, params_.AttributeMap);
			CurSubModel.SetLogicProxy(params_.CreatureId, val.EntityId_);
			return val;
		}
		KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "加入战斗实体失败", ("asset", (object)asset));
		return null;
	}

	public void AsyncAddEntity(IKscEntityParam params_)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		KscActionEntityAdd kscActionEntityAdd = new KscActionEntityAdd(params_);
		CurSubModel?.EntityProcessMgr.RunTask(kscActionEntityAdd.Task);
	}

	public void RemoveEntityImpl(int kscEntityId, FName removeReason)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (!CurSubModel.KscEntities.TryGetValue(kscEntityId, out KscEntityHandle value) || !value.Valid)
		{
			KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "移除战斗实体失败", ("id", (object)kscEntityId));
			return;
		}
		if (CurSubModel.KscPlayerEntity == value.KscEntity)
		{
			CurSubModel.SetKscPlayerEntity(null, 0L);
		}
		long creatureDataId = value.CreatureDataId;
		UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
		if (kscWorld != null)
		{
			kscWorld.RemoveEntityReason(value.KscEntity, removeReason);
		}
		CurSubModel.KscEntities.Remove(kscEntityId);
		CurSubModel.RemoveLogicProxy(creatureDataId);
	}

	public void RemoveEntity(long creatureId, FName removeReason)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (CancelPendingAddIfAny(creatureId))
		{
			CancelPendingActionsForEntity(creatureId);
			return;
		}
		CancelPendingActionsForEntity(creatureId);
		KscActionEntityRemove kscActionEntityRemove = new KscActionEntityRemove(creatureId, removeReason);
		CurSubModel?.EntityProcessMgr.RunTask(kscActionEntityRemove.Task);
	}

	public void RemoveEntityImplByReasonType(int kscEntityId, EKscEntityRemoveReasonType removeReasonType)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		if (!CurSubModel.KscEntities.TryGetValue(kscEntityId, out KscEntityHandle value) || !value.Valid)
		{
			KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "移除战斗实体失败", ("id", (object)kscEntityId));
			return;
		}
		FName val = KscData.kscEntityRemoveReasonList[(int)removeReasonType];
		if (CurSubModel.KscPlayerEntity == value.KscEntity)
		{
			CurSubModel.SetKscPlayerEntity(null, 0L);
		}
		long creatureDataId = value.CreatureDataId;
		if (removeReasonType == EKscEntityRemoveReasonType.Dead)
		{
			if (value.KscEntity != null)
			{
				value.KscEntity.Dead(0);
			}
		}
		else
		{
			UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
			if (kscWorld != null)
			{
				kscWorld.RemoveEntityReason(value.KscEntity, val);
			}
		}
		CurSubModel.KscEntities.Remove(kscEntityId);
		CurSubModel.RemoveLogicProxy(creatureDataId);
	}

	public void RemoveEntityByReasonType(long creatureId, EKscEntityRemoveReasonType removeReasonType)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (CancelPendingAddIfAny(creatureId))
		{
			CancelPendingActionsForEntity(creatureId);
			return;
		}
		CancelPendingActionsForEntity(creatureId);
		KscActionEntityRemove kscActionEntityRemove = new KscActionEntityRemove(creatureId, null, removeReasonType);
		CurSubModel?.EntityProcessMgr.RunTask(kscActionEntityRemove.Task);
	}

	public void AddEntityDt(long creatureId, int key, int? propertyId, FTransformDouble transform, Action<AKSC_Entity> callback)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("creatureId", creatureId);
		buffer[1] = ("dt key", key);
		KscLog.Info(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)kscWorld, "加入Dt战斗实体加载中", buffer);
		if (!CurSubModel.EntityDataDt.TryGetValue(key, out (FKSCEntityTableRow, string) value))
		{
			return;
		}
		string assetPath = value.Item2;
		if (string.IsNullOrEmpty(assetPath))
		{
			return;
		}
		LoadAssetParams<UKSC_DA_Entity> loadAssetParams = new LoadAssetParams<UKSC_DA_Entity>
		{
			Context = (UObject?)(object)KscEnv.Instance.KscWorld,
			Id = key,
			Path = assetPath
		};
		UKSC_World? kscWorld2 = KscEnv.Instance.KscWorld;
		loadAssetParams.NativeContainer = ((kscWorld2 != null) ? kscWorld2.LoadedEntityDa : null);
		loadAssetParams.Callback = (UKSC_DA_Entity resultAsset) =>
		{
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			if (!IsWorldInit)
			{
				KscLog.Warn(KscLog.EModule.Load, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "战斗实体加载失败，KSC世界已清理", default(ReadOnlySpan<(string, object)>));
			}
			else if (resultAsset == null || !((UnrealObject)resultAsset).IsValid())
			{
				KscLog.Warn(KscLog.EModule.Load, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "从Dt加入战斗实体时加载失败", ("Path", (object)assetPath));
			}
			else
			{
				KscLog.Info(KscLog.EModule.Load, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "从Dt加入战斗实体时加载成功", ("Path", (object)assetPath));
				AKSC_Entity val = AddEntityImpl(resultAsset, new KscEntityParam
				{
					CreatureId = creatureId,
					PropertyId = propertyId.GetValueOrDefault(),
					Transform = transform
				});
				if (val != null && callback != null)
				{
					callback(val);
				}
			}
		};
		loadAssetParams.FailCallback = null;
		loadAssetParams.KscWorldHandle = KscEnv.Instance.KscWorldHandle;
		KscUtil.AsyncLoadKscAsset<UKSC_DA_Entity>(loadAssetParams);
	}

	public int GetLogicProxy(int creatureId)
	{
		return CurSubModel.GetLogicProxy(creatureId).GetValueOrDefault();
	}

	private void ReqSimpleCombatEntityDie(Dictionary<long, SimpleCombatEntityDieContext> requestInfos)
	{
		SimpleCombatEntityDieRequest val = SimpleCombatEntityDieRequest.Create();
		val.EntityDieCtxMap.Add((IDictionary<long, SimpleCombatEntityDieContext>)requestInfos);
		Net.Instance.Call((ERequestMessageId)24565, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			SimpleCombatEntityDieResponse val2 = (SimpleCombatEntityDieResponse)msg;
			if (val2 == null || (int)val2.ErrorCode != 0)
			{
				UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("requestInfos", requestInfos);
				buffer[1] = ("error", (val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null));
				KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)kscWorld, "请求实体死亡异常", buffer);
			}
		}), 0);
	}

	public void BatchRemove(TArray<FKSC_RemoveContext> contexts)
	{
		int num = contexts.Num();
		if (num != 0)
		{
			Dictionary<long, SimpleCombatEntityDieContext> dictionary = new Dictionary<long, SimpleCombatEntityDieContext>();
			for (int i = 0; i < num; i++)
			{
				RemoveContext.InitFromRemoveContext(contexts.Get(i), CurSubModel.KscEntities);
				TryReqRemove(RemoveContext, dictionary, isKscEntityRemoved: true);
			}
			if (dictionary.Count > 0)
			{
				ReqSimpleCombatEntityDie(dictionary);
			}
		}
	}

	public void LandFireSpawn(TArray<FKSC_LandFireContext> contexts)
	{
		int num = contexts.Num();
		if (num != 0)
		{
			Dictionary<long, SimpleCombatEntityDieContext> dictionary = new Dictionary<long, SimpleCombatEntityDieContext>();
			for (int i = 0; i < num; i++)
			{
				RemoveContext.InitFromLandFireContext(contexts.Get(i), CurSubModel.KscEntities);
				TryReqRemove(RemoveContext, dictionary);
			}
			if (dictionary.Count > 0)
			{
				ReqSimpleCombatEntityDie(dictionary);
			}
		}
	}

	private void TryReqRemove(KscRemoveContext context, Dictionary<long, SimpleCombatEntityDieContext> request, bool isKscEntityRemoved = false)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		if (IsDebugOn())
		{
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)KscEnv.Instance.KscWorld, context.Location.ToUeVector(false), 16f, 16, (Nullable)new FLinearColor(1f, 0f, 0f, 1f), 16f, 0f);
		}
		if (context.CreatureDataId != 0L)
		{
			if (CurSubController != null)
			{
				CurSubController.OnEntityRemoved(context, request);
			}
			else
			{
				KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)61, (UObject?)(object)KscEnv.Instance.KscWorld, "没有注册OnEntityRemoved回调, 无法批量移除实体", default(ReadOnlySpan<(string, object)>));
			}
			if (!isKscEntityRemoved)
			{
				RemoveEntity(context.CreatureDataId, context.ReasonName);
				return;
			}
			if (CancelPendingAddIfAny(context.CreatureDataId))
			{
				CancelPendingActionsForEntity(context.CreatureDataId);
				return;
			}
			CancelPendingActionsForEntity(context.CreatureDataId);
			KscActionEntityForget kscActionEntityForget = new KscActionEntityForget(context.CreatureDataId);
			CurSubModel?.EntityProcessMgr.RunTask(kscActionEntityForget.Task);
		}
	}

	private void SimpleCombatEntityBuffUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		SimpleCombatEntityBuffUpdateNotify val = (SimpleCombatEntityBuffUpdateNotify)msg;
		_ = val.BuffId;
		_ = val.EntityId;
		KscActionBuffUpdate kscActionBuffUpdate = new KscActionBuffUpdate(val);
		CurSubModel?.EntityProcessMgr.RunTask(kscActionBuffUpdate.Task);
	}

	private void SimpleCombatEntityBuffLayerCountNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		SimpleCombatEntityBuffLayerCountNotify val = (SimpleCombatEntityBuffLayerCountNotify)msg;
		_ = val.BuffId;
		_ = val.EntityId;
		KscActionBuffLayoutUpdate kscActionBuffLayoutUpdate = new KscActionBuffLayoutUpdate(val);
		CurSubModel?.EntityProcessMgr.RunTask(kscActionBuffLayoutUpdate.Task);
	}

	private void SimpleCombatEntitySubTypeChangeNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		SimpleCombatEntitySubTypeChangeNotify val = (SimpleCombatEntitySubTypeChangeNotify)msg;
		_ = val.EntityId;
		SimpleCombatComponentPb newComponentData = val.NewComponentData;
		MapField<int, int> val2 = ((newComponentData != null) ? newComponentData.BuffLayers : null);
		if (val2 != null && val2.Count > 0)
		{
			KscActionBuffsAdd kscActionBuffsAdd = new KscActionBuffsAdd(val);
			CurSubModel?.EntityProcessMgr.RunTask(kscActionBuffsAdd.Task);
		}
	}

	private void SimpleCombatEntityAttributeUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		SimpleCombatEntityAttributeUpdateNotify val = (SimpleCombatEntityAttributeUpdateNotify)msg;
		_ = val.EntityId;
		KscActionAttrUpdate kscActionAttrUpdate = new KscActionAttrUpdate(MathUtils.Instance.LongToNumber(val.EntityId), val);
		CurSubModel?.EntityProcessMgr.RunTask(kscActionAttrUpdate.Task);
	}

	public void ModifyBuffAsync(int kscEntityId, bool isAdd, int buffId)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (!CurSubModel.KscEntities.TryGetValue(kscEntityId, out KscEntityHandle value) || !value.Valid)
		{
			KscLog.Warn(KscLog.EModule.Skill, (ELogAuthor)17, (UObject?)(object)KscEnv.Instance.KscWorld, "刷新buff时失败", ("id", (object)kscEntityId));
			return;
		}
		KscActionBuffModifyLocal kscActionBuffModifyLocal = new KscActionBuffModifyLocal(value.CreatureDataId, kscEntityId, isAdd, buffId);
		CurSubModel?.EntityProcessMgr.RunTask(kscActionBuffModifyLocal.Task);
	}

	public FKSC_MiniMapContext[]? GetEntityPositions()
	{
		if (KscEnv.Instance.KscWorld == null)
		{
			return null;
		}
		List<FKSC_MiniMapContext> list = new List<FKSC_MiniMapContext>();
		int num = EntityPositions.Num();
		for (int i = 0; i < num; i++)
		{
			list.Add(EntityPositions.Get(i));
		}
		return list.ToArray();
	}

	public void PushSimpleCombatEntityHp(long creatureDataId, float hp, float hpMax)
	{
		SimpleCombatEntitySyncAttributePush val = SimpleCombatEntitySyncAttributePush.Create();
		Dictionary<long, SimpleCombatEntityAttributePbInfo> dictionary = new Dictionary<long, SimpleCombatEntityAttributePbInfo>();
		SimpleCombatEntityAttributePbInfo val2 = SimpleCombatEntityAttributePbInfo.Create();
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		dictionary2[3] = (int)hp;
		dictionary2[2] = (int)hpMax;
		val2.AttributeMap.Add((IDictionary<int, int>)dictionary2);
		dictionary[creatureDataId] = val2;
		val.EntityAttributeMap.Add((IDictionary<long, SimpleCombatEntityAttributePbInfo>)dictionary);
		Net.Instance.Send((EPushMessageId)24434, (IMessage)(object)val);
	}

	public void SetDebugOn(bool value)
	{
		IsDebug = value;
	}

	public bool IsDebugOn()
	{
		return IsDebug;
	}

	public void ToggleDebug()
	{
		IsDebug = !IsDebug;
	}

	public void StartKscHeadStateManager()
	{
		if (KscHeadStateManagerInternal == null)
		{
			KscHeadStateManagerInternal = UKSC_HeadStateManager.CreateInstance((UObject)(object)GlobalData.World);
		}
	}

	public void StopKscHeadStateManager()
	{
		if (KscHeadStateManagerInternal != null)
		{
			UKSC_HeadStateManager.DestroyInstance();
			KscHeadStateManagerInternal = null;
		}
	}

	private void SimpleCombatBeginNotify(IMessage? msg, CallbackStatus? status)
	{
		OpenWorldByGameplayType(EKscGameplayType.FinalBattle);
	}

	private void SimpleCombatEndNotify(IMessage? msg, CallbackStatus? status)
	{
		CloseCurrentWorld(SubControllerMap.TryGetValue(EKscGameplayType.FinalBattle, out KscSubControllerBase value) ? value : null);
	}

	public AKSC_Entity? GetKscEntityHandle(long creatureId)
	{
		KscEntityHandle kscEntityHandle = CurSubModel?.GetKscEntityHandle(creatureId);
		if (kscEntityHandle != null && kscEntityHandle.Valid && kscEntityHandle.KscEntity != null)
		{
			return kscEntityHandle.KscEntity;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || getCurrentEntity.Entity == null)
		{
			return null;
		}
		if (getCurrentEntity.CreatureDataId == creatureId)
		{
			return CurSubModel?.KscPlayerEntity;
		}
		return null;
	}

	public void GmCreateEntity(int simpleCombatId, float distance)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		string entityPathById = Instance.CurSubModel.GetEntityPathById(simpleCombatId);
		if (string.IsNullOrEmpty(entityPathById))
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]实体资产路径不存在", ("simpleCombatId", (object)simpleCombatId));
			return;
		}
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		if (worldEntity == null)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]playerEntity为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		BaseActorComponent component = ((Entity)worldEntity).GetComponent<BaseActorComponent>();
		if (component == null)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]baseActorComponent为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Vector val = component.ActorLocationProxy.Addition(component.ActorForwardProxy.Multiply((double)distance, MathUtils.Instance.CommonTempVector), MathUtils.Instance.CommonTempVector);
		FVectorDouble val2 = val.ToUeVector(false);
		FVector val3 = FVectorDouble.op_Implicit(ref Vector.OneVectorDouble);
		FTransformDouble transform = new FTransformDouble(ref Rotator.ZeroRotator, ref val2, ref val3);
		Instance.AsyncAddEntity(new KscEntityParam
		{
			CreatureId = -1L,
			SimpleCombatId = simpleCombatId,
			AssetPath = entityPathById,
			PropertyId = 0,
			Transform = transform
		});
	}

	public void GmAddBuff(int kscEntityId, int buffId)
	{
		if (kscEntityId == 0 && CurSubController is MotorcycleArrowSubController { EffectManager: var effectManager })
		{
			effectManager.AddBuffEffect(buffId, null, bPlayerBuff: true);
			return;
		}
		int num = ((kscEntityId == 0) ? GmGetPlayerEntityId() : kscEntityId);
		if (num != 0)
		{
			ModifyBuffAsync(num, isAdd: true, buffId);
		}
	}

	public void GmRemoveBuff(int kscEntityId, int buffId)
	{
		if (kscEntityId == 0 && CurSubController is MotorcycleArrowSubController motorcycleArrowSubController)
		{
			motorcycleArrowSubController.EffectManager.RemovePlayerBuff(buffId);
			return;
		}
		int num = ((kscEntityId == 0) ? GmGetPlayerEntityId() : kscEntityId);
		if (num != 0)
		{
			ModifyBuffAsync(num, isAdd: false, buffId);
		}
	}

	public int GmGetPlayerEntityId()
	{
		KscSubModelBase? curSubModel = CurSubModel;
		int? num;
		if (curSubModel == null)
		{
			num = null;
		}
		else
		{
			AKSC_Entity kscPlayerEntity = curSubModel.KscPlayerEntity;
			num = ((kscPlayerEntity != null) ? new int?(kscPlayerEntity.EntityId_) : ((int?)null));
		}
		int? num2 = num;
		return num2.GetValueOrDefault();
	}

	public void GmAddPlayerEntity(IKscGmPlayerEntityParam param)
	{
		if (CurSubController == null)
		{
			UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("SimpleCombatId", param.SimpleCombatId);
			buffer[1] = ("SubTypeId", param.SubTypeId);
			KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)17, (UObject?)(object)kscWorld, "Ksc尝试添加玩家角色,当前子控制器非法", buffer);
		}
		else
		{
			UKSC_World? kscWorld2 = KscEnv.Instance.KscWorld;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("SimpleCombatId", param.SimpleCombatId);
			buffer2[1] = ("SubTypeId", param.SubTypeId);
			KscLog.Info(KscLog.EModule.Common, (ELogAuthor)17, (UObject?)(object)kscWorld2, "Ksc转发添加玩家角色请求", buffer2);
			CurSubController.GmAddPlayerEntity(param);
		}
	}

	public void GmPrintInfo()
	{
		if (CurSubController != null)
		{
			CurSubController.GmPrintInfo();
		}
	}

	public void GmCreateKSCWorld(int GamePlayType)
	{
		OpenWorldByGameplayType((EKscGameplayType)GamePlayType);
	}

	public static KuroSimpleCombatController GetOrCreateInstance()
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
		_Instance = new KuroSimpleCombatController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static KuroSimpleCombatController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

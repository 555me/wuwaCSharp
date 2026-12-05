using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.KuroSimpleCombat;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;
using UnrealEngine.Extension;

public class KscSubControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadHeadStateCurve_003Ed__68 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KscSubControllerBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected Obj, but got Unknown
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					KscSubControllerBase kscSubControllerBase = _003C_003E4__this;
					string stringConfig = ConfigCommonParamById.GetStringConfig("HeadStateScaleCurvePath");
					UniTaskCompletionSource tcs = new UniTaskCompletionSource();
					ResourceSystem.Instance.LoadAsync<UCurveFloat>(stringConfig, (Action<UCurveFloat, string>)((UCurveFloat? res, string _) =>
					{
						if (res == null)
						{
							KscLog.Error(KscLog.EModule.Common, (ELogAuthor)17, (UObject?)(object)KscEnv.Instance.KscWorld, "LoadHeadStateCurve失败", default(ReadOnlySpan<(string, object)>));
						}
						else
						{
							kscSubControllerBase.HeadStateScaleCurve = res;
						}
						tcs.TrySetResult();
					}), 100, "js_undefined");
					UniTask task = tcs.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadHeadStateCurve_003Ed__68>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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
	private struct _003CLoadHeadStateDynamicBatchActor_003Ed__69 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KscSubControllerBase _003C_003E4__this;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KscSubControllerBase kscSubControllerBase = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					val = LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_TowerDefenseHPDynamicBatch", UiLayer.Instance.WorldSpaceUiRootItem, GlobalData.World, (EResourceLoadPriority)100, "Ui.HeadStateUi").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadHeadStateDynamicBatchActor_003Ed__69>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AActor result = val.GetResult();
				kscSubControllerBase.HeadStateDynamicBatchActor = (AUIBaseActor?)(object)((result is AUIBaseActor) ? result : null);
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
	private struct _003CLoadHeadStateViewActor_003Ed__70 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KscSubControllerBase _003C_003E4__this;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KscSubControllerBase kscSubControllerBase = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					val = LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_TowerDefenseHP", UiLayer.Instance.WorldSpaceUiRootItem, GlobalData.World, (EResourceLoadPriority)100, "Ui.HeadStateUi").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadHeadStateViewActor_003Ed__70>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AActor result = val.GetResult();
				kscSubControllerBase.HeadStateViewActor = (AUIBaseActor?)(object)((result is AUIBaseActor) ? result : null);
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
	private struct _003CPreloadAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KscSubControllerBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KscSubControllerBase kscSubControllerBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = kscSubControllerBase.PreloadHeadStateRes();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadAsync_003Ed__11>(ref val2, ref this);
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
	private struct _003CPreloadHeadStateRes_003Ed__67 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KscSubControllerBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KscSubControllerBase kscSubControllerBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						kscSubControllerBase.LoadHeadStateCurve(),
						kscSubControllerBase.LoadHeadStateDynamicBatchActor(),
						kscSubControllerBase.LoadHeadStateViewActor()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadHeadStateRes_003Ed__67>(ref val2, ref this);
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

	private float LastTimeDilation = 1f;

	protected KscSubModelBase? SubModel;

	protected bool EnableSyncEntityTimeScaleToPlayer;

	private int? KscEntitySyncTimeScaleId;

	private float LastKscEntitySyncTimeScale = 1f;

	public KscEntityRedirectFilter? RedirectFilter;

	protected TArray<FKSC_HeadHpContext> HeadInfos = new TArray<FKSC_HeadHpContext>();

	protected UCurveFloat? HeadStateScaleCurve;

	protected AUIBaseActor? HeadStateDynamicBatchActor;

	protected AUIBaseActor? HeadStateViewActor;

	public KscSubModelBase? Model => SubModel;

	public void Init(EKscGameplayType kscGameplayType)
	{
		CreateModel();
		Model.KscGameplayType = kscGameplayType;
		OnInit();
	}

	public void InitMap()
	{
		Model.Init();
		Model.KscInitState = EKscInitState.InitMap;
		InitConstVar();
		InitPropertyConfigs();
		InitEntityAndSkillDt();
		InitEntityFilter();
		OnInitMap();
		AddEvents();
	}

	public virtual (string Name, CustomPromise<bool> Promise)? OnPreload()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		CustomPromise<bool> promise = new CustomPromise<bool>();
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(PreloadAsync(), (Action)(() =>
		{
			promise.SetResult(true);
		})), (Action<Exception>)((Exception error) =>
		{
			if (error != null)
			{
				Log.Instance.ErrorWithStack((ELogModule)144, (ELogAuthor)17, "Preload异常", error, new ReadOnlySpan<(string, object)>(("error", (object)error.Message)));
			}
			else
			{
				Log.Instance.Error((ELogModule)144, (ELogAuthor)17, "Preload异常", new ReadOnlySpan<(string, object)>(("error", (object)error)));
			}
			promise.SetResult(false);
		}), true);
		return ("KSC Preload", promise);
	}

	[AsyncStateMachine(typeof(_003CPreloadAsync_003Ed__11))]
	public virtual UniTask PreloadAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void MapLoaded()
	{
		Model.KscInitState = EKscInitState.MapLoad;
		StartEngine();
		LastTimeDilation = 1f;
		InitDamageConfigs();
		OnMapLoaded();
	}

	public void WorldDone()
	{
		Model.KscInitState = EKscInitState.WorldDone;
		OnWorldDone();
		InitHeadStateManagerRes();
		AddKscPlayerEntity();
	}

	public void WorldReset()
	{
		ResetPlayerTurnRate();
		RemoveInputLayer();
		if (KscEntitySyncTimeScaleId.HasValue)
		{
			EntityHandle? possessedPlayerEntity = GetPossessedPlayerEntity();
			object obj;
			if (possessedPlayerEntity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = possessedPlayerEntity.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<PawnTimeScaleComponent>() : null);
			}
			((PawnTimeScaleComponent)obj)?.RemoveForeverTimeScale(KscEntitySyncTimeScaleId.Value, false);
		}
		EnableSyncEntityTimeScaleToPlayer = false;
		KscEntitySyncTimeScaleId = null;
		LastKscEntitySyncTimeScale = 1f;
		OnWorldReset();
		StopEngine();
	}

	public void ClearMap()
	{
		RemoveEvents();
		ResetEntityFilter();
		OnClearMap();
		ClearHeadState();
		Model.Clear();
	}

	public void Tick(float delta)
	{
		if (Time.Instance.TimeDilation != LastTimeDilation)
		{
			LastTimeDilation = Time.Instance.TimeDilation;
			UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
			if (kscWorld != null)
			{
				kscWorld.SetWorldTimeDilation(LastTimeDilation);
			}
		}
		SyncPlayerTransform();
		SyncPlayerTimeScale();
		HandleHeadHpInfos(delta);
		PushPlayerHp();
		OnTick(delta);
	}

	public void Clear()
	{
		OnClear();
	}

	public virtual bool IsTargetMap(int instSubType)
	{
		return false;
	}

	protected virtual void CreateModel()
	{
	}

	protected virtual void ClearModel()
	{
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnInitMap()
	{
	}

	protected virtual void OnMapLoaded()
	{
	}

	protected virtual void OnWorldDone()
	{
	}

	protected virtual void OnWorldReset()
	{
	}

	protected virtual void OnClearMap()
	{
	}

	protected virtual void OnTick(float delta)
	{
	}

	protected virtual void OnClear()
	{
	}

	public virtual void OnSystemInfoNotify()
	{
	}

	protected virtual void AddEvents()
	{
	}

	protected virtual void RemoveEvents()
	{
	}

	protected virtual UClass? GetKscWorldClass()
	{
		return null;
	}

	protected virtual void UnregisterCollisionAlgorithm()
	{
		if (GetCollisionAlgorithmConfig().HasValue)
		{
			KuroFastCollisionController.Instance.DestroyAlgorithm(Model.KfcAlgorithm);
		}
	}

	protected virtual void RegisterCollisionAlgorithm()
	{
		KscCollisionAlgorithmConfig? collisionAlgorithmConfig = GetCollisionAlgorithmConfig();
		if (!collisionAlgorithmConfig.HasValue)
		{
			KscLog.Info(KscLog.EModule.Common, (ELogAuthor)29, (UObject?)(object)KscEnv.Instance.KscWorld, "玩法不使用KFC碰撞系统，跳过注册", ("gameplayType", (object)Model.GameplayType));
		}
		else
		{
			Model.KfcAlgorithm = KuroFastCollisionController.Instance.CreateAlgorithm(collisionAlgorithmConfig.Value.AlgorithmClass, collisionAlgorithmConfig.Value.TickEnabled);
		}
	}

	protected virtual KscCollisionAlgorithmConfig? GetCollisionAlgorithmConfig()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return new KscCollisionAlgorithmConfig
		{
			AlgorithmClass = TWeakObjectPtr<UClass>.op_Implicit(ClassExtension.ToWeakClass(UKuroFastCollisionAlgorithm_Grid.StaticClass())),
			TickEnabled = true
		};
	}

	protected virtual void InitBulletWorld()
	{
		UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
		if (kscWorld != null)
		{
			kscWorld.SetKFCAlgorithm(Model.KfcAlgorithm);
		}
		BulletModel.Instance.StartKuroBulletWorld(Model.KfcAlgorithm);
		BulletModel.Instance.StartKscBullet();
	}

	protected virtual void ClearBulletWorld()
	{
		BulletModel.Instance.StopKuroBulletWorld();
		BulletModel.Instance.StopKscBullet();
	}

	private void StartEngine()
	{
		RegisterCollisionAlgorithm();
		KscEnv.Instance.Start(GetKscWorldClass());
		KuroSimpleCombatController.Instance.StartKscHeadStateManager();
	}

	private void StopEngine()
	{
		UnregisterCollisionAlgorithm();
		KuroSimpleCombatController.Instance.StopKscHeadStateManager();
		KscEnv.Instance.Stop();
	}

	public virtual void OnEntityRemoved(KscRemoveContext context, Dictionary<long, SimpleCombatEntityDieContext> protoContexts)
	{
	}

	protected virtual void InitConstVar()
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "ksc.damage.defense.const 1520.0", (APlayerController)null);
	}

	public virtual void InitPropertyConfigs()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (Model == null)
		{
			return;
		}
		IReadOnlyList<KSCBaseProperty> configList = ConfigKSCBasePropertyByKscGameplayType.GetConfigList((int)Model.GameplayType, true);
		if (configList == null)
		{
			return;
		}
		foreach (KSCBaseProperty item in configList)
		{
			KSCBaseProperty current = item;
			Model.PropertyConfigs[current.Id] = current;
		}
	}

	public virtual void SetAttrs(AKSC_Entity entity, int propertyId, Dictionary<int, int>? attributeMap = null)
	{
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected I4, but got Unknown
		if (propertyId == 0)
		{
			return;
		}
		if (entity == null)
		{
			KscLog.Warn(KscLog.EModule.Attr, (ELogAuthor)17, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防属性设置失败:异常Entity", ("propertyId", (object)propertyId));
			return;
		}
		Dictionary<EKSC_AttrType, float> attrsDefault = GetAttrsDefault(propertyId);
		if (attrsDefault == null || attrsDefault.Count <= 0)
		{
			UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("entityId", entity.EntityId_);
			buffer[1] = ("propertyId", propertyId);
			KscLog.Warn(KscLog.EModule.Attr, (ELogAuthor)17, (UObject?)(object)kscWorld, "塔防属性设置失败:异常配置", buffer);
			return;
		}
		if (attributeMap != null)
		{
			foreach (KeyValuePair<EKSC_AttrType, float> item in attrsDefault)
			{
				int num = (int)item.Key;
				float value = item.Value;
				float num2 = (attributeMap.TryGetValue(num, out var value2) ? ((float)value2) : value);
				if (num == 3)
				{
					float num3;
					if (attributeMap.TryGetValue(2, out var value3))
					{
						num3 = value3;
					}
					else
					{
						num3 = (attrsDefault.TryGetValue((EKSC_AttrType)2, out var value4) ? value4 : 0f);
					}
					if (num3 > 0f && num3 < num2)
					{
						entity.SetAttr((EKSC_AttrType)(byte)num, (int)num3);
						continue;
					}
				}
				entity.SetAttr((EKSC_AttrType)(byte)num, (int)num2);
			}
			return;
		}
		foreach (KeyValuePair<EKSC_AttrType, float> item2 in attrsDefault)
		{
			entity.SetAttr(item2.Key, (int)item2.Value);
		}
	}

	public virtual Dictionary<EKSC_AttrType, float> GetAttrsDefault(int propertyId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (Model.PropertyConfigs.TryGetValue(propertyId, out var value))
		{
			return KscUtil.GetAttrsDataByPropertyConfig(value);
		}
		return new Dictionary<EKSC_AttrType, float>();
	}

	public virtual void InitDamageConfigs()
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		UKSC_World kscWorld = KscEnv.Instance.KscWorld;
		if (kscWorld == null)
		{
			KscLog.Error(KscLog.EModule.Load, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防InitDamageIdConfig failed", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UKSC_DamageId damageData = kscWorld.DamageData;
		if (damageData == null || !((UnrealObject)damageData).IsValid())
		{
			KscLog.Error(KscLog.EModule.Load, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防InitDamageIdConfig failed", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Dictionary<int, FKSCDamage> damageIds = Model.DamageIds;
		IReadOnlyList<KSCDamage> configList = ConfigKSCDamageByKscGameplayType.GetConfigList((int)Model.GameplayType, true);
		if (configList == null)
		{
			return;
		}
		foreach (KSCDamage item in configList)
		{
			KSCDamage current = item;
			int num = (int)current.Id;
			FKSCDamage val = new FKSCDamage();
			val.DamageID = num;
			val.CalculateType = (EKSC_CalculateType)(byte)current.CalculateType;
			val.Element = (EKSC_Element)(byte)current.Element;
			val.Amplify = (float)current.Amplify * 0.0001f;
			val.RelatedProperty = (EKSC_AttrType)(byte)current.RelatedProperty;
			val.CritAttrType = (EKSC_AttrType)(byte)current.CritAttrType;
			val.Knocked = current.Knocked;
			damageIds[num] = val;
			damageData.AddDamageData(num, ref val);
		}
	}

	protected virtual void InitEntityAndSkillDt()
	{
		KscUtil.LoadDt<FKSCEntityTableRow>((UObject?)(object)KscEnv.Instance.KscWorld, Model.GetEntityDtPath(), Model.EntityDataDt);
		KscUtil.LoadDt<FKSCSkillTableRow>((UObject?)(object)KscEnv.Instance.KscWorld, Model.GetSkillDtPath(), Model.SkillDataDt);
	}

	protected void InitEntityFilter()
	{
		CreateEntityFilter();
		CreatureController.Instance.RegisterCreateEntityFilter(RedirectFilter);
	}

	protected virtual void CreateEntityFilter()
	{
		RedirectFilter = new KscEntityRedirectFilter();
	}

	protected void ResetEntityFilter()
	{
		RedirectFilter.Reset();
		CreatureController.Instance.UnregisterCreateEntityFilter(RedirectFilter);
	}

	protected virtual void AddKscPlayerEntity()
	{
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		if (KscEnv.Instance.KscWorld == null)
		{
			KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)17, (UObject?)(object)KscEnv.Instance.KscWorld, "Ksc尝试添加玩家角色,世界非法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		EntityHandle entityHandle = SceneTeamModel.Instance?.GetCurrentEntity;
		EntityHandle entityHandle2 = entityHandle;
		if (entityHandle2 == null || !entityHandle2.Valid)
		{
			KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)17, (UObject?)(object)KscEnv.Instance.KscWorld, "Ksc尝试添加玩家角色,entity非法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
		(string, object) reference = ("Player", entityHandle?.Id);
		KscLog.Info(KscLog.EModule.Common, (ELogAuthor)17, (UObject?)(object)kscWorld, "Ksc尝试添加玩家角色", new ReadOnlySpan<(string, object)>(in reference));
		FTransformDouble actorTransform = ((Entity)entityHandle.Entity).GetComponent<CharacterActorComponent>().ActorTransform;
		KuroSimpleCombatController.Instance.AddEntityDt(entityHandle.CreatureDataId, 1001, null, actorTransform, (AKSC_Entity kscEntity) =>
		{
			FinishPlayerEntityCreated(kscEntity, entityHandle.CreatureDataId);
		});
	}

	private void FinishPlayerEntityCreated(AKSC_Entity kscEntity, long creatureDataId)
	{
		Model.SetKscPlayerEntity(kscEntity, creatureDataId);
		OnPlayerEntityCreated();
		AddInputLayer();
		EventSystem.Instance.Emit(EEventName.OnKscPlayerCreate);
	}

	private bool TryAddGmPlayerEntityByConfig(EntityHandle entityHandle, IKscGmPlayerEntityParam param)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSimpleCombatDetailConfigBySimpleCombatIdAndSubTypeId.GetConfig(param.SimpleCombatId, param.SubTypeId, true);
		if (!config.HasValue)
		{
			UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("SimpleCombatId", param.SimpleCombatId);
			buffer[1] = ("SubTypeId", param.SubTypeId);
			KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)17, (UObject?)(object)kscWorld, "Ksc添加玩家角色失败,SimpleCombatDetailConfig不存在", buffer);
			return false;
		}
		SimpleCombatDetailConfig value = config.Value;
		string daPath = value.DaPath;
		if (string.IsNullOrEmpty(daPath))
		{
			UKSC_World? kscWorld2 = KscEnv.Instance.KscWorld;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("SimpleCombatId", param.SimpleCombatId);
			buffer2[1] = ("SubTypeId", param.SubTypeId);
			ref(string, object) reference = ref buffer2[2];
			value = config.Value;
			reference = ("PrefabPath", value.PrefabPath);
			buffer2[3] = ("DaPath", daPath);
			KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)17, (UObject?)(object)kscWorld2, "Ksc添加玩家角色失败,配置DaPath非法", buffer2);
			return false;
		}
		UKSC_World? kscWorld3 = KscEnv.Instance.KscWorld;
		_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
		buffer3[0] = ("SimpleCombatId", param.SimpleCombatId);
		buffer3[1] = ("SubTypeId", param.SubTypeId);
		ref(string, object) reference2 = ref buffer3[2];
		value = config.Value;
		reference2 = ("PropertyId", value.PropertyId);
		buffer3[3] = ("DaPath", daPath);
		KscLog.Info(KscLog.EModule.Common, (ELogAuthor)17, (UObject?)(object)kscWorld3, "Ksc添加玩家角色使用SimpleCombatDetailConfig", buffer3);
		FTransformDouble actorTransform = ((Entity)entityHandle.Entity).GetComponent<CharacterActorComponent>().ActorTransform;
		KuroSimpleCombatController instance = KuroSimpleCombatController.Instance;
		KscEntityParam kscEntityParam = new KscEntityParam
		{
			CreatureId = entityHandle.CreatureDataId,
			SimpleCombatId = param.SimpleCombatId,
			AssetPath = daPath
		};
		value = config.Value;
		kscEntityParam.PropertyId = value.PropertyId;
		kscEntityParam.Transform = actorTransform;
		kscEntityParam.FinishCallback = (AKSC_Entity kscEntity) =>
		{
			FinishPlayerEntityCreated(kscEntity, entityHandle.CreatureDataId);
		};
		instance.AsyncAddEntity(kscEntityParam);
		return true;
	}

	public virtual void OnPlayerEntityCreated()
	{
		SyncPlayerTransform();
		ApplyPlayerTurnRate();
	}

	protected virtual bool AddInputLayer()
	{
		return false;
	}

	protected virtual bool RemoveInputLayer()
	{
		return false;
	}

	protected virtual void SyncPlayerTransform()
	{
		GetPossessedPlayer()?.SyncEntityLocation();
	}

	protected virtual void SyncPlayerTimeScale()
	{
		if (!EnableSyncEntityTimeScaleToPlayer)
		{
			return;
		}
		AKSC_Entity val = Model?.KscPlayerEntity;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return;
		}
		float timeScale = val.GetTimeScale();
		if (MathUtils.Instance.IsNearlyEqual((double)timeScale, (double)LastKscEntitySyncTimeScale, (double?)null))
		{
			return;
		}
		EntityHandle possessedPlayerEntity = GetPossessedPlayerEntity();
		if (possessedPlayerEntity?.Entity != null)
		{
			PawnTimeScaleComponent component = ((Entity)possessedPlayerEntity.Entity).GetComponent<PawnTimeScaleComponent>();
			if (component != null)
			{
				ApplyKscTimeScaleToTs(component, timeScale);
				LastKscEntitySyncTimeScale = timeScale;
			}
		}
	}

	private void ApplyKscTimeScaleToTs(PawnTimeScaleComponent tsComp, float newScale)
	{
		if (newScale < 1f)
		{
			if (KscEntitySyncTimeScaleId.HasValue)
			{
				tsComp.RemoveForeverTimeScale(KscEntitySyncTimeScaleId.Value);
			}
			KscEntitySyncTimeScaleId = tsComp.SetForeverTimeScale(ETimeScaleSourceType.WithKscEntityUpdate, newScale, 100);
		}
		else if (KscEntitySyncTimeScaleId.HasValue)
		{
			tsComp.RemoveForeverTimeScale(KscEntitySyncTimeScaleId.Value);
			KscEntitySyncTimeScaleId = null;
		}
	}

	private void ApplyPlayerTurnRate()
	{
		KscSubModelBase? model = Model;
		object obj;
		if (model == null)
		{
			obj = null;
		}
		else
		{
			AKSC_Entity kscPlayerEntity = model.KscPlayerEntity;
			obj = ((kscPlayerEntity != null) ? kscPlayerEntity.DaEntity_ : null);
		}
		UKSC_DA_Entity_Player val = (UKSC_DA_Entity_Player)((obj is UKSC_DA_Entity_Player) ? obj : null);
		if (val == null)
		{
			return;
		}
		float turnRateScale = val.TurnRateScale;
		if (!float.IsFinite(turnRateScale) || turnRateScale <= 0f)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)21, null, "ApplyPlayerTurnRate: TurnRateScale非法", ("turnRate", (object)turnRateScale));
		}
		else if (!MathUtils.Instance.IsNearlyEqual(1.0, (double)turnRateScale, (double?)null))
		{
			EntityHandle? entityHandle = SceneTeamModel.Instance?.GetCurrentEntity;
			object obj2;
			if (entityHandle == null)
			{
				obj2 = null;
			}
			else
			{
				WorldEntity? entity = entityHandle.Entity;
				obj2 = ((entity != null) ? ((Entity)entity).GetComponent<BaseMoveComponent>() : null);
			}
			BaseMoveComponent baseMoveComponent = (BaseMoveComponent)obj2;
			if (baseMoveComponent == null)
			{
				KscLog.Error(KscLog.EModule.Common, (ELogAuthor)21, (UObject?)null, "ApplyPlayerTurnRate: 获取MoveComp失败", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				baseMoveComponent.SetTurnRate(turnRateScale);
			}
		}
	}

	private void ResetPlayerTurnRate()
	{
		EntityHandle? entityHandle = SceneTeamModel.Instance?.GetCurrentEntity;
		object obj;
		if (entityHandle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityHandle.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseMoveComponent>() : null);
		}
		((BaseMoveComponent)obj)?.ResetTurnRate();
	}

	private KscEntityHandle? GetPossessedPlayer()
	{
		AKSC_Entity val = Model?.KscPlayerEntity;
		if (val == null)
		{
			return null;
		}
		KscSubModelBase? model = Model;
		if (model == null || !model.KscEntities.TryGetValue(val.EntityId_, out KscEntityHandle value))
		{
			return null;
		}
		return value;
	}

	protected virtual EntityHandle? GetPossessedPlayerEntity()
	{
		KscEntityHandle possessedPlayer = GetPossessedPlayer();
		long? num = possessedPlayer?.CreatureDataId;
		if (num.HasValue && num.GetValueOrDefault() != 0L && possessedPlayer.Valid)
		{
			return CreatureModel.Instance.GetEntity(num.Value);
		}
		return null;
	}

	[AsyncStateMachine(typeof(_003CPreloadHeadStateRes_003Ed__67))]
	protected UniTask PreloadHeadStateRes()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadHeadStateRes_003Ed__67 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadHeadStateRes_003Ed__67>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadHeadStateCurve_003Ed__68))]
	protected virtual UniTask LoadHeadStateCurve()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadHeadStateCurve_003Ed__68 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadHeadStateCurve_003Ed__68>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadHeadStateDynamicBatchActor_003Ed__69))]
	protected virtual UniTask LoadHeadStateDynamicBatchActor()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadHeadStateDynamicBatchActor_003Ed__69 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadHeadStateDynamicBatchActor_003Ed__69>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadHeadStateViewActor_003Ed__70))]
	protected virtual UniTask LoadHeadStateViewActor()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadHeadStateViewActor_003Ed__70 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadHeadStateViewActor_003Ed__70>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void InitHeadStateManagerRes()
	{
		if (HeadStateScaleCurve != null && HeadStateViewActor != null && HeadStateDynamicBatchActor != null)
		{
			UKSC_HeadStateManager? kscHeadStateManager = KuroSimpleCombatController.Instance.KscHeadStateManager;
			if (kscHeadStateManager != null)
			{
				kscHeadStateManager.InitAllRes((USceneComponent)(object)UiLayer.Instance.WorldSpaceUiRootItem, HeadStateDynamicBatchActor, HeadStateViewActor, HeadStateScaleCurve);
			}
		}
	}

	protected void HandleHeadHpInfos(float delta)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (KuroSimpleCombatController.Instance.KscHeadStateManager != null)
		{
			Vector cameraLocation = CameraController.Instance.MainModel.CameraLocation;
			UKSC_HeadStateManager? kscHeadStateManager = KuroSimpleCombatController.Instance.KscHeadStateManager;
			float num = delta * (float)TimeUtil.Instance.Millisecond;
			FVectorDouble val = cameraLocation.ToUeVector(false);
			kscHeadStateManager.Update(ref num, ref val);
		}
		UKSC_World kscWorld = KscEnv.Instance.KscWorld;
		if (kscWorld == null)
		{
			return;
		}
		kscWorld.GetHeadHpInfos(ref HeadInfos);
		int num2 = HeadInfos.Num();
		KscHeadStateData kscHeadStateData = Model?.KscPlayerHeadStateData;
		if (kscHeadStateData == null)
		{
			for (int i = 0; i < num2; i++)
			{
				FKSC_HeadHpContext headInfo = HeadInfos.Get(i);
				OnHandleHeadHpInfo(headInfo);
			}
			return;
		}
		for (int j = 0; j < num2; j++)
		{
			FKSC_HeadHpContext val2 = HeadInfos.Get(j);
			if (val2.EntityId == kscHeadStateData.EntityId)
			{
				SubModel.IsHpModify = true;
				OnHandlePlayerHeadHpInfo(kscHeadStateData, val2);
			}
			else
			{
				OnHandleHeadHpInfo(val2);
			}
		}
	}

	protected virtual void PushPlayerHp()
	{
		KscSubModelBase? model = Model;
		if (model != null && model.IsHpModify && !((double)Model.NextPlayerHpSyncTime > Time.Instance.FlowTime) && Model.KscPlayerCreatureDataId != 0L)
		{
			KuroSimpleCombatController.Instance.PushSimpleCombatEntityHp(Model.KscPlayerCreatureDataId, Model.KscPlayerHeadStateData.Hp, Model.KscPlayerHeadStateData.MaxHp);
			SubModel.IsHpModify = false;
			Model.NextPlayerHpSyncTime = (float)Time.Instance.FlowTime + 1000f;
		}
	}

	protected virtual void OnHandlePlayerHeadHpInfo(KscHeadStateData kscPlayerHeadStateData, FKSC_HeadHpContext headInfo)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if ((int)headInfo.ActionType == 0 || (int)headInfo.ActionType == 1)
		{
			kscPlayerHeadStateData.MaxHp = headInfo.MaxHp;
			kscPlayerHeadStateData.Hp = headInfo.CurHp;
			kscPlayerHeadStateData.Shield = headInfo.Shield;
		}
		EventSystem.Instance.Emit(EEventName.OnKscPlayerHpChanged);
	}

	protected virtual void OnHandleHeadHpInfo(FKSC_HeadHpContext headInfo)
	{
		KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)17, (UObject?)(object)KscEnv.Instance.KscWorld, "推送的血条数据没有处理", default(ReadOnlySpan<(string, object)>));
	}

	protected void ClearHeadState()
	{
		HeadStateScaleCurve = null;
		AUIBaseActor? headStateDynamicBatchActor = HeadStateDynamicBatchActor;
		if (headStateDynamicBatchActor != null && ((UnrealObject)headStateDynamicBatchActor).IsValid())
		{
			ActorSystem.Instance.Put("Ksc.ClearHeadState", (AActor)(object)HeadStateDynamicBatchActor, (TClearFunction)null);
			HeadStateDynamicBatchActor = null;
		}
		AUIBaseActor? headStateViewActor = HeadStateViewActor;
		if (headStateViewActor != null && ((UnrealObject)headStateViewActor).IsValid())
		{
			ActorSystem.Instance.Put("Ksc.ClearHeadState", (AActor)(object)HeadStateViewActor, (TClearFunction)null);
			HeadStateViewActor = null;
		}
		HeadInfos.Empty(true);
	}

	public void GmAddPlayerEntity(IKscGmPlayerEntityParam param)
	{
		if (param.SimpleCombatId < 0 || param.SubTypeId < 0)
		{
			UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("SimpleCombatId", param.SimpleCombatId);
			buffer[1] = ("SubTypeId", param.SubTypeId);
			KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)17, (UObject?)(object)kscWorld, "Ksc尝试添加玩家角色,参数非法", buffer);
			return;
		}
		if (KscEnv.Instance.KscWorld == null)
		{
			UKSC_World? kscWorld2 = KscEnv.Instance.KscWorld;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("SimpleCombatId", param.SimpleCombatId);
			buffer2[1] = ("SubTypeId", param.SubTypeId);
			KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)17, (UObject?)(object)kscWorld2, "Ksc尝试添加玩家角色,世界非法", buffer2);
			return;
		}
		EntityHandle entityHandle = SceneTeamModel.Instance?.GetCurrentEntity;
		if (entityHandle == null || !entityHandle.Valid)
		{
			UKSC_World? kscWorld3 = KscEnv.Instance.KscWorld;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("SimpleCombatId", param.SimpleCombatId);
			buffer3[1] = ("SubTypeId", param.SubTypeId);
			KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)17, (UObject?)(object)kscWorld3, "Ksc尝试添加玩家角色,entity非法", buffer3);
		}
		else
		{
			UKSC_World? kscWorld4 = KscEnv.Instance.KscWorld;
			_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
			buffer4[0] = ("Player", entityHandle?.Id);
			buffer4[1] = ("SimpleCombatId", param.SimpleCombatId);
			buffer4[2] = ("SubTypeId", param.SubTypeId);
			KscLog.Info(KscLog.EModule.Common, (ELogAuthor)17, (UObject?)(object)kscWorld4, "Ksc尝试添加玩家角色", buffer4);
			TryAddGmPlayerEntityByConfig(entityHandle, param);
		}
	}

	public virtual void GmPrintInfo()
	{
	}
}

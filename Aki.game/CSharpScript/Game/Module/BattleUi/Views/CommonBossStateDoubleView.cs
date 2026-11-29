using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class CommonBossStateDoubleView : BossStateViewBase
{
	private enum EChildComponentType
	{
		PanelBossStateA,
		PanelBossStateB,
		LockedMarkerL,
		LockedMarkerR,
		LockedMarkerAnimL,
		LockedMarkerAnimR
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonBossStateDoubleView _003C_003E4__this;

		private AActor _003CsubActor_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonBossStateDoubleView CS_0024_003C_003E8__locals39 = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				UUIItem item;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0167;
					}
					item = CS_0024_003C_003E8__locals39.GetItem(0);
					_003CsubActor_003E5__2 = ((UActorComponent)item).GetOwner();
					if (_003CsubActor_003E5__2 == null)
					{
						goto IL_00cd;
					}
					CS_0024_003C_003E8__locals39.LeftBarLogic = new CommonBossStateViewForDouble();
					CS_0024_003C_003E8__locals39.LeftBarLogic.SkipDestroyActor = true;
					val2 = CS_0024_003C_003E8__locals39.LeftBarLogic.NewByRootActorAsync(_003CsubActor_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__17>(ref val, ref this);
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
				CS_0024_003C_003E8__locals39.LeftBarLogic.Initialize(_003CsubActor_003E5__2);
				goto IL_00cd;
				IL_00cd:
				item = CS_0024_003C_003E8__locals39.GetItem(1);
				_003CsubActor_003E5__2 = ((UActorComponent)item).GetOwner();
				if (_003CsubActor_003E5__2 != null)
				{
					CS_0024_003C_003E8__locals39.RightBarLogic = new CommonBossStateViewForDouble();
					CS_0024_003C_003E8__locals39.RightBarLogic.SkipDestroyActor = true;
					val2 = CS_0024_003C_003E8__locals39.RightBarLogic.NewByRootActorAsync(_003CsubActor_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_0167;
				}
				goto IL_017f;
				IL_0167:
				val.GetResult();
				CS_0024_003C_003E8__locals39.RightBarLogic.Initialize(_003CsubActor_003E5__2);
				goto IL_017f;
				IL_017f:
				CS_0024_003C_003E8__locals39.TweenAnim = new BattleUiTweenAnimPlayer();
				CS_0024_003C_003E8__locals39.TweenAnim.InitTweenAnim(4, CS_0024_003C_003E8__locals39.GetItem(4), stopOnInited: true);
				CS_0024_003C_003E8__locals39.TweenAnim.InitTweenAnim(5, CS_0024_003C_003E8__locals39.GetItem(5), stopOnInited: true);
				CS_0024_003C_003E8__locals39.LockedMarkerL = CS_0024_003C_003E8__locals39.GetItem(2);
				CS_0024_003C_003E8__locals39.LockedMarkerR = CS_0024_003C_003E8__locals39.GetItem(3);
				((USceneComponent)CS_0024_003C_003E8__locals39.LockedMarkerL).SetVisibility(false, false);
				((USceneComponent)CS_0024_003C_003E8__locals39.LockedMarkerR).SetVisibility(false, false);
				CS_0024_003C_003E8__locals39.LockedSeqPlayerL = new LevelSequencePlayer(CS_0024_003C_003E8__locals39.RootItem);
				CS_0024_003C_003E8__locals39.LockedSeqPlayerR = new LevelSequencePlayer(CS_0024_003C_003E8__locals39.RootItem);
				CS_0024_003C_003E8__locals39.LockedVisibleMachineL = new VisibleAnimMachine();
				CS_0024_003C_003E8__locals39.LockedVisibleMachineL.InitCallback((bool visible) =>
				{
					CS_0024_003C_003E8__locals39.TweenAnim.Active(4, visible);
					UUIItem? lockedMarkerL2 = CS_0024_003C_003E8__locals39.LockedMarkerL;
					if (lockedMarkerL2 != null)
					{
						lockedMarkerL2.SetUIActive(visible);
					}
				}, (bool visible) =>
				{
					CS_0024_003C_003E8__locals39.LockedSeqPlayerL.PlaySequencePurely(visible ? "SleL" : "UnSleL");
				}, null);
				CS_0024_003C_003E8__locals39.LockedVisibleMachineR = new VisibleAnimMachine();
				CS_0024_003C_003E8__locals39.LockedVisibleMachineR.InitCallback((bool visible) =>
				{
					CS_0024_003C_003E8__locals39.TweenAnim.Active(5, visible);
					UUIItem? lockedMarkerR2 = CS_0024_003C_003E8__locals39.LockedMarkerR;
					if (lockedMarkerR2 != null)
					{
						lockedMarkerR2.SetUIActive(visible);
					}
				}, (bool visible) =>
				{
					CS_0024_003C_003E8__locals39.LockedSeqPlayerR.PlaySequencePurely(visible ? "SleR" : "UnSleR");
				}, null);
				CS_0024_003C_003E8__locals39.LockedVisibleMachineL.InitVisible(value: false);
				CS_0024_003C_003E8__locals39.LockedVisibleMachineR.InitVisible(value: false);
				UUIItem? lockedMarkerL = CS_0024_003C_003E8__locals39.LockedMarkerL;
				if (lockedMarkerL != null)
				{
					lockedMarkerL.SetUIActive(false);
				}
				UUIItem? lockedMarkerR = CS_0024_003C_003E8__locals39.LockedMarkerR;
				if (lockedMarkerR != null)
				{
					lockedMarkerR.SetUIActive(false);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsubActor_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsubActor_003E5__2 = null;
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

	private const float SHOW_LOCKED_ANIM_TIME = 167f;

	private const float CLOSE_LOCKED_ANIM_TIME = 167f;

	private CommonBossStateView? LeftBarLogic;

	private CommonBossStateView? RightBarLogic;

	private UUIItem? LockedMarkerL;

	private UUIItem? LockedMarkerR;

	private BattleUiTweenAnimPlayer? TweenAnim;

	private LevelSequencePlayer? LockedSeqPlayerL;

	private LevelSequencePlayer? LockedSeqPlayerR;

	private VisibleAnimMachine? LockedVisibleMachineL;

	private VisibleAnimMachine? LockedVisibleMachineR;

	private bool IsFromSummoner = true;

	private bool IsShowInLeftSlot = true;

	private int BindMonsterEntityId;

	private bool IsDeactivating;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__17))]
	protected override UniTask InitializeAsync(object? param = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private (Entity? entity1, Entity? entity2) GetEntities()
	{
		(Entity, Entity)? bindMonsterEntities = GetBindMonsterEntities();
		if (bindMonsterEntities.HasValue)
		{
			return bindMonsterEntities.Value;
		}
		return GetSummonerRelationEntities();
	}

	private (Entity? entity1, Entity? entity2)? GetBindMonsterEntities()
	{
		if (BindMonsterEntityId <= 0)
		{
			return null;
		}
		Entity entity = GetEntity();
		WorldEntity worldEntity = CreatureModel.Instance.GetEntityByPbDataId(BindMonsterEntityId)?.Entity;
		if ((entity == null || worldEntity == null) && !IsDeactivating && !EventSystem.Instance.Has(EEventName.AddEntity, (Delegate)new Action<EAddEntityType, EntityHandle, AActor>(OnEntityCreated)))
		{
			EventSystem.Instance.Add<EAddEntityType, EntityHandle, AActor>(EEventName.AddEntity, OnEntityCreated);
		}
		if (!IsShowInLeftSlot)
		{
			return ((Entity)(object)worldEntity, entity);
		}
		return (entity, (Entity)(object)worldEntity);
	}

	private (Entity? entity1, Entity? entity2) GetSummonerRelationEntities()
	{
		Entity val = null;
		Entity entity = GetEntity();
		CreatureDataComponent creatureDataComponent = ((entity != null) ? entity.GetComponent<CreatureDataComponent>() : null);
		long num = creatureDataComponent?.GetSummonerId() ?? 0;
		Entity val2;
		if (num > 0)
		{
			IsFromSummoner = false;
			val2 = (Entity)(object)CreatureModel.Instance.GetEntity(num)?.Entity;
			val = entity;
		}
		else
		{
			IsFromSummoner = true;
			val2 = entity;
			IList<long> list = creatureDataComponent?.CustomServerEntityIds;
			if (list != null && list.Count > 0)
			{
				foreach (long item in list)
				{
					EntityHandle entityHandle = ((item > 0) ? CreatureModel.Instance.GetEntity(item) : null);
					if (entityHandle?.Entity != null)
					{
						val = (Entity)(object)entityHandle.Entity;
						break;
					}
				}
			}
		}
		if ((val2 == null || val == null) && !IsDeactivating && !EventSystem.Instance.Has(EEventName.AddEntity, (Delegate)new Action<EAddEntityType, EntityHandle, AActor>(OnEntityCreated)))
		{
			EventSystem.Instance.Add<EAddEntityType, EntityHandle, AActor>(EEventName.AddEntity, OnEntityCreated);
		}
		if ((IsFromSummoner && IsShowInLeftSlot) || (!IsFromSummoner && !IsShowInLeftSlot))
		{
			return (entity1: val2, entity2: val);
		}
		return (entity1: val, entity2: val2);
	}

	private void OnEntityCreated(EAddEntityType addType, EntityHandle? handle, AActor? actor)
	{
		if (handle != null)
		{
			if (IsNewEntityByBindMonsterEntityId(handle))
			{
				OnBindMonsterEntityCreated();
			}
			else if (IsNewEntityBySummonerRelation(handle))
			{
				OnSummonerRelationEntityCreated();
			}
		}
	}

	private void OnBindMonsterEntityCreated()
	{
		var (val, val2) = GetEntities();
		if (val != null && val2 != null)
		{
			EventSystem.Instance.Remove(EEventName.AddEntity, (Delegate)new Action<EAddEntityType, EntityHandle, AActor>(OnEntityCreated));
		}
		if (IsShowInLeftSlot && val2 != null)
		{
			RightBarLogic?.Activate(val2);
			EventSystem.Instance.AddWithTarget(val2, EEventName.CharOnRoleDeadTargetSelf, OnRightEntityDead);
			RefreshBossName();
		}
		else if (!IsShowInLeftSlot && val != null)
		{
			LeftBarLogic?.Activate(val);
			EventSystem.Instance.AddWithTarget(val, EEventName.CharOnRoleDeadTargetSelf, OnLeftEntityDead);
			RefreshBossName();
		}
	}

	private void OnSummonerRelationEntityCreated()
	{
		var (val, val2) = GetEntities();
		if (val != null && val2 != null)
		{
			EventSystem.Instance.Remove(EEventName.AddEntity, (Delegate)new Action<EAddEntityType, EntityHandle, AActor>(OnEntityCreated));
		}
		bool flag = (IsFromSummoner && IsShowInLeftSlot) || (!IsFromSummoner && !IsShowInLeftSlot);
		if (flag && val2 != null)
		{
			RightBarLogic?.Activate(val2);
			EventSystem.Instance.AddWithTarget(val2, EEventName.CharOnRoleDeadTargetSelf, OnRightEntityDead);
			RefreshBossName();
		}
		else if (!flag && val != null)
		{
			LeftBarLogic?.Activate(val);
			EventSystem.Instance.AddWithTarget(val, EEventName.CharOnRoleDeadTargetSelf, OnLeftEntityDead);
			RefreshBossName();
		}
	}

	private bool IsNewEntityByBindMonsterEntityId(EntityHandle handle)
	{
		if (BindMonsterEntityId <= 0)
		{
			return false;
		}
		return handle.PbDataId == BindMonsterEntityId;
	}

	private bool IsNewEntityBySummonerRelation(EntityHandle handle)
	{
		Entity? entity = GetEntity();
		CreatureDataComponent creatureDataComponent = ((entity != null) ? entity.GetComponent<CreatureDataComponent>() : null);
		if (creatureDataComponent == null)
		{
			return false;
		}
		if (handle.CreatureDataId != creatureDataComponent.GetSummonerId())
		{
			return creatureDataComponent.CustomServerEntityIds.Contains(handle.CreatureDataId);
		}
		return true;
	}

	public override void UpdateStyle(IDoubleViewBossStateViewStyle? bossStateViewStyle = null)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if (bossStateViewStyle != null)
		{
			IsShowInLeftSlot = (int)bossStateViewStyle.Slot == 0;
			BindMonsterEntityId = bossStateViewStyle.BindMonsterEntityId.GetValueOrDefault();
		}
		else
		{
			IsShowInLeftSlot = true;
			BindMonsterEntityId = 0;
		}
	}

	protected override void OnActivate()
	{
		if (CheckEntityValid())
		{
			base.OnActivate();
			if (!EventSystem.Instance.HasWithTarget(SceneTeam.Local, EEventName.CharSetShowTarget, (Delegate)new Action<int, string, bool>(OnCharSetShowTarget)))
			{
				EventSystem.Instance.AddWithTarget(SceneTeam.Local, EEventName.CharSetShowTarget, (Delegate)new Action<int, string, bool>(OnCharSetShowTarget));
				EventSystem.Instance.AddWithTarget(SceneTeam.Local, EEventName.CharEndShowTarget, (Delegate)new Action<int, string, bool>(OnCharSetShowTarget));
			}
			var (val, val2) = GetEntities();
			if (val != null)
			{
				LeftBarLogic?.Activate(val);
				EventSystem.Instance.AddWithTarget(val, EEventName.CharOnRoleDeadTargetSelf, OnLeftEntityDead);
			}
			if (val2 != null)
			{
				RightBarLogic?.Activate(val2);
				EventSystem.Instance.AddWithTarget(val2, EEventName.CharOnRoleDeadTargetSelf, OnRightEntityDead);
			}
			RefreshBossName();
		}
	}

	protected override void OnDeactivate()
	{
		IsDeactivating = true;
		base.OnDeactivate();
		if (EventSystem.Instance.Has(EEventName.AddEntity, (Delegate)new Action<EAddEntityType, EntityHandle, AActor>(OnEntityCreated)))
		{
			EventSystem.Instance.Remove(EEventName.AddEntity, (Delegate)new Action<EAddEntityType, EntityHandle, AActor>(OnEntityCreated));
		}
		var (val, val2) = GetEntities();
		if (val != null)
		{
			LeftBarLogic?.Deactivate(val);
			EventSystem.Instance.RemoveWithTarget(val, EEventName.CharOnRoleDeadTargetSelf, OnLeftEntityDead);
		}
		if (val2 != null)
		{
			RightBarLogic?.Deactivate(val2);
			EventSystem.Instance.RemoveWithTarget(val2, EEventName.CharOnRoleDeadTargetSelf, OnRightEntityDead);
		}
		Destroy();
		IsDeactivating = false;
	}

	private void OnLeftEntityDead()
	{
		LockedVisibleMachineL?.SetVisible(value: false, 167f);
	}

	private void OnRightEntityDead()
	{
		LockedVisibleMachineR?.SetVisible(value: false, 167f);
	}

	public override void Reset()
	{
	}

	protected override void OnBeforeDestroy()
	{
		if (EventSystem.Instance.Has(EEventName.AddEntity, (Delegate)new Action<EAddEntityType, EntityHandle, AActor>(OnEntityCreated)))
		{
			EventSystem.Instance.Remove(EEventName.AddEntity, (Delegate)new Action<EAddEntityType, EntityHandle, AActor>(OnEntityCreated));
		}
		EventSystem.Instance.RemoveWithTarget(SceneTeam.Local, EEventName.CharSetShowTarget, (Delegate)new Action<int, string, bool>(OnCharSetShowTarget));
		EventSystem.Instance.RemoveWithTarget(SceneTeam.Local, EEventName.CharEndShowTarget, (Delegate)new Action<int, string, bool>(OnCharSetShowTarget));
		TweenAnim?.Clear(stopAll: true);
		TweenAnim = null;
		LockedSeqPlayerL.Clear();
		LockedSeqPlayerL = null;
		LockedSeqPlayerR.Clear();
		LockedSeqPlayerR = null;
		LockedVisibleMachineL.Reset();
		LockedVisibleMachineL = null;
		LockedVisibleMachineR.Reset();
		LockedVisibleMachineR = null;
		LeftBarLogic?.Reset();
		LeftBarLogic = null;
		RightBarLogic?.Reset();
		RightBarLogic = null;
	}

	protected override bool DestroyOverride()
	{
		return false;
	}

	private void OnCharSetShowTarget(int targetId, string targetSocket, bool isHardLock)
	{
		bool flag = targetId == LeftBarLogic?.GetEntityId();
		bool flag2 = targetId == RightBarLogic?.GetEntityId() && !flag;
		LockedVisibleMachineL?.SetVisible(flag, flag ? 167f : 167f);
		LockedVisibleMachineR?.SetVisible(flag2, flag2 ? 167f : 167f);
	}

	private void RefreshBossName()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		string level = string.Empty;
		IBossStateViewConfig? monsterConfig = GetMonsterConfig();
		if (monsterConfig == null || (int)monsterConfig.BossStateInfoShowType.GetValueOrDefault() != 1)
		{
			IBossStateViewConfig? monsterConfig2 = GetMonsterConfig();
			string text = ((monsterConfig2 != null) ? monsterConfig2.TidLevelText : null);
			level = (string.IsNullOrEmpty(text) ? ((int)GetCurrentAttributeValueById((EAttributeType)1)).ToString(CultureInfo.InvariantCulture) : PublicUtil.Instance.GetConfigTextByKey(text));
		}
		string text2 = GetBossStateName(LeftBarLogic);
		string text3 = GetBossStateName(RightBarLogic);
		if (string.IsNullOrEmpty(text2) && string.IsNullOrEmpty(text3))
		{
			text2 = GetBossEntityName(LeftBarLogic);
			text3 = GetBossEntityName(RightBarLogic);
		}
		RightBarLogic?.SetNameAndLevel(text2, text3, level);
		static string GetBossEntityName(CommonBossStateView? bossBarLogic)
		{
			if (bossBarLogic != null && bossBarLogic.GetEntity() != null)
			{
				CreatureDataComponent component = bossBarLogic.GetEntity().GetComponent<CreatureDataComponent>();
				string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(component.GetEntityTidName());
				MonsterComponent? monsterComponent = component.GetMonsterComponent();
				object obj;
				if (monsterComponent == null)
				{
					obj = null;
				}
				else
				{
					IBossStateViewConfig bossViewConfig = monsterComponent.BossViewConfig;
					obj = ((bossViewConfig != null) ? bossViewConfig.TidBossSubTitle : null);
				}
				string text4 = (string)obj;
				string text5 = ((!string.IsNullOrEmpty(text4)) ? PublicUtil.Instance.GetConfigTextByKey(text4) : string.Empty);
				return configTextByKey + text5;
			}
			return string.Empty;
		}
		static string GetBossStateName(CommonBossStateView? bossBarLogic)
		{
			if (bossBarLogic != null && bossBarLogic.GetEntity() != null)
			{
				MonsterComponent? monsterComponent = bossBarLogic.GetEntity().GetComponent<CreatureDataComponent>().GetMonsterComponent();
				IBossStateViewConfig obj = ((monsterComponent != null) ? monsterComponent.BossViewConfig : null);
				IDoubleViewBossStateViewStyle obj2 = ((obj != null) ? obj.BossStateViewStyle : null);
				object obj3;
				if (obj2 == null)
				{
					obj3 = null;
				}
				else
				{
					IMarkMainStateTextTarget mainStateTextTarget = obj2.MainStateTextTarget;
					obj3 = ((mainStateTextTarget != null) ? mainStateTextTarget.TidTargetName : null);
				}
				string text4 = (string)obj3;
				if (string.IsNullOrEmpty(text4))
				{
					return string.Empty;
				}
				return PublicUtil.Instance.GetConfigTextByKey(text4);
			}
			return string.Empty;
		}
	}

	public override void Tick(float delta)
	{
		LeftBarLogic?.Tick(delta);
		RightBarLogic?.Tick(delta);
		base.Tick(delta);
	}

	public override void ChangeBuff(in GameplayCue cueConfig, bool isAdd, int handleId, int entityId = 0)
	{
		if (entityId == LeftBarLogic?.GetEntityId())
		{
			LeftBarLogic.ChangeBuff(in cueConfig, isAdd, handleId);
		}
		else if (entityId == RightBarLogic?.GetEntityId())
		{
			RightBarLogic.ChangeBuff(in cueConfig, isAdd, handleId);
		}
	}

	public override void HideBossName(bool bVisible)
	{
		LeftBarLogic?.HideBossName(bVisible);
		RightBarLogic?.HideBossName(bVisible);
	}

	protected override string GetResourceId()
	{
		return "UiItem_BossStateDouble_Prefab";
	}
}

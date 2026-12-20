using System;
using System.Collections.Generic;
using System.Diagnostics;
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

public class BossStatePanel : BattleChildViewPanel
{
	private enum EChildType
	{
		BossStateItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CActivateBossStateView_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BossStatePanel _003C_003E4__this;

		public EBossStateViewType bossStateViewType;

		public IDoubleViewBossStateViewStyle bossStateViewStyle;

		public Entity bossEntity;

		private BossStateViewBase _003Cview_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BossStatePanel CS_0024_003C_003E8__locals13 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0121;
				}
				if (CS_0024_003C_003E8__locals13.CurrentBossStateView == null)
				{
					if (CS_0024_003C_003E8__locals13.BossStateViewMap.TryGetValue(bossStateViewType, out CS_0024_003C_003E8__locals13.CurrentBossStateView))
					{
						goto IL_016c;
					}
					if (BattleUiDefine.bossStateViewResourceIdMap.TryGetValue(bossStateViewType, out string value) && BossStateViewClassMap.TryGetValue(bossStateViewType, out Func<BossStateViewBase> value2))
					{
						UUIItem item = CS_0024_003C_003E8__locals13.GetItem(0);
						if (item != null)
						{
							_003Cview_003E5__2 = value2();
							_003Cview_003E5__2.SetCheckValidCallback((BossStateViewBase from) =>
							{
								Log.Instance.Info((ELogModule)35, (ELogAuthor)97, "Boss状态条 已无效", default(ReadOnlySpan<(string, object)>));
								if (from == CS_0024_003C_003E8__locals13.CurrentBossStateView)
								{
									CS_0024_003C_003E8__locals13.DeactivateBossStateView();
								}
							});
							CS_0024_003C_003E8__locals13.BossStateViewMap[bossStateViewType] = _003Cview_003E5__2;
							UniTask val2 = _003Cview_003E5__2.NewByResourceId(item, value);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CActivateBossStateView_003Ed__21>(ref val, ref this);
								return;
							}
							goto IL_0121;
						}
					}
				}
				goto end_IL_000e;
				IL_0121:
				val.GetResult();
				CS_0024_003C_003E8__locals13.CurrentBossStateView = _003Cview_003E5__2;
				if (CS_0024_003C_003E8__locals13.IsTargetExist())
				{
					_003Cview_003E5__2 = null;
					goto IL_016c;
				}
				Log.Instance.Info((ELogModule)35, (ELogAuthor)97, "Boss状态条 目标已失效", default(ReadOnlySpan<(string, object)>));
				CS_0024_003C_003E8__locals13.DeactivateBossStateView();
				goto end_IL_000e;
				IL_016c:
				if (CS_0024_003C_003E8__locals13.CurrentBossStateView == null)
				{
					Log.Instance.Warn((ELogModule)35, (ELogAuthor)97, "显示Boss状态条时找不到对应View", new ReadOnlySpan<(string, object)>(("type:", (object)bossStateViewType)));
				}
				else
				{
					if (bossStateViewStyle != null)
					{
						CS_0024_003C_003E8__locals13.CurrentBossStateView.UpdateStyle(bossStateViewStyle);
					}
					CS_0024_003C_003E8__locals13.CurrentBossStateView.Activate(bossEntity);
					BattleUiModel.Instance.ExploreModeData.UpdateBossState(isBossFight: true);
					BattleUiModel.Instance.UpdateBossStateArea(EBossStateAreaType.BossHeadState, isAdd: true);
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
	private struct _003CInitAllBossStateViewAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BossStatePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BossStatePanel bossStatePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					bossStatePanel.BossStateViewMap = new Dictionary<EBossStateViewType, BossStateViewBase>();
					List<UniTask> list = new List<UniTask>();
					IEnumerator<KeyValuePair<EBossStateViewType, string>> enumerator = BattleUiDefine.bossStateViewResourceIdMap.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							var (key, resourceId) = enumerator.Current;
							UUIItem item = bossStatePanel.GetItem(0);
							AActor headStateView = BattleUiControl.Instance.Pool.GetHeadStateView(resourceId);
							if (headStateView != null)
							{
								headStateView.K2_AttachRootComponentTo((USceneComponent)(object)item, default(FName), (EAttachLocation)0, true);
								if (BossStateViewClassMap.TryGetValue(key, out Func<BossStateViewBase> value))
								{
									BossStateViewBase bossStateViewBase = value();
									bossStatePanel.BossStateViewMap[key] = bossStateViewBase;
									list.Add(bossStateViewBase.NewByRootActorAsync(headStateView));
								}
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAllBossStateViewAsync_003Ed__19>(ref val2, ref this);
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
	private struct _003CInitializeAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BossStatePanel _003C_003E4__this;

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
			BossStatePanel bossStatePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = bossStatePanel.InitAllBossStateViewAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__16>(ref val2, ref this);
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
				bossStatePanel.TryRefreshTargetBossBar();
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

	[StaticVariableRuleIgnore]
	private static readonly Stat BattleViewTickStatsObject = Stat.Create("[BattleView]BossStatePanelTick", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EBossStateViewType, Func<BossStateViewBase>> BossStateViewClassMap = new Dictionary<EBossStateViewType, Func<BossStateViewBase>>
	{
		{
			EBossStateViewType.Common,
			() => new CommonBossStateView()
		},
		{
			EBossStateViewType.DoubleBar,
			() => new CommonBossStateDoubleView()
		},
		{
			EBossStateViewType.MultiLayer,
			() => new CommonBossStateMultiLayerView()
		}
	};

	private readonly HashSet<int> BossBarIdSet = new HashSet<int>();

	private readonly Dictionary<int, float> BossBarSquaredDistanceMap = new Dictionary<int, float>();

	private int TargetEntityIdInternal = -1;

	private Dictionary<EBossStateViewType, BossStateViewBase>? BossStateViewMap;

	private BossStateViewBase? CurrentBossStateView;

	private MergeMonsterHeadStateView? MergeMonsterHeadStateView;

	private TowerMergeMonsterHeadStateView? TowerMergeMonsterHeadStateView;

	private float StateViewDisplayDistance;

	private float StateViewDisplayMaxDistance;

	private readonly List<int> TwinEntityIds = new List<int>();

	protected override void OnStart()
	{
		UseRenderableOnStart();
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void InitializeTemp()
	{
		StateViewDisplayDistance = ConfigCommonParamById.GetIntConfig("BossStateShowDistance").Value;
		StateViewDisplayMaxDistance = ConfigCommonParamById.GetIntConfig("BossStateShowMaxDistance").Value;
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__16))]
	public override UniTask InitializeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Reset()
	{
		DeactivateBossStateView();
		ResetBossBarData();
		ResetAllBossStateView();
		CurrentBossStateView = null;
		BattleUiModel.Instance.UpdateBossStateArea(EBossStateAreaType.BossHeadState, isAdd: false);
		BattleUiModel.Instance.UpdateBossStateArea(EBossStateAreaType.MergeHeadState, isAdd: false);
		BattleUiModel.Instance.UpdateBossStateArea(EBossStateAreaType.TowerMergeHeadState, isAdd: false);
		base.Reset();
	}

	public void InitializeBossBarList()
	{
		IReadOnlyList<EntityHandle> allEntities = CreatureModel.Instance.GetAllEntities();
		if (allEntities == null)
		{
			return;
		}
		foreach (EntityHandle item in allEntities)
		{
			if (item.IsInit && TryAddBossBar(item))
			{
				EventSystem.Instance.AddWithTargetUseHoldKey<ERemoveEntityType, EntityHandle>(this, item, EEventName.RemoveEntity, OnRemoveEntity);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CInitAllBossStateViewAsync_003Ed__19))]
	private UniTask InitAllBossStateViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAllBossStateViewAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAllBossStateViewAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ResetAllBossStateView()
	{
		if (BossStateViewMap == null)
		{
			return;
		}
		foreach (BossStateViewBase value in BossStateViewMap.Values)
		{
			value.DestroyCompatible();
		}
		BossStateViewMap = null;
	}

	[AsyncStateMachine(typeof(_003CActivateBossStateView_003Ed__21))]
	private UniTask ActivateBossStateView(Entity bossEntity, EBossStateViewType bossStateViewType, IDoubleViewBossStateViewStyle? bossStateViewStyle = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CActivateBossStateView_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.bossEntity = bossEntity;
		obj.bossStateViewType = bossStateViewType;
		obj.bossStateViewStyle = bossStateViewStyle;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CActivateBossStateView_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void DeactivateBossStateView(bool immediately = true)
	{
		if (CurrentBossStateView != null)
		{
			Entity entity = EntitySystem.Instance.Get(TargetEntityIdInternal);
			CurrentBossStateView.Deactivate(entity);
			if (immediately)
			{
				CurrentBossStateView.Hide();
			}
			else
			{
				CurrentBossStateView.HideWithAnim();
			}
			if (CurrentBossStateView is CommonBossStateDoubleView)
			{
				TwinEntityIds.Clear();
				BossStateViewMap.Remove(EBossStateViewType.DoubleBar);
			}
			else if (CurrentBossStateView is CommonBossStateMultiLayerView)
			{
				BossStateViewMap.Remove(EBossStateViewType.MultiLayer);
			}
			CurrentBossStateView = null;
			BattleUiModel.Instance.ExploreModeData.UpdateBossState(isBossFight: false);
			BattleUiModel.Instance.UpdateBossStateArea(EBossStateAreaType.BossHeadState, isAdd: false);
		}
	}

	public override void OnTickBattleChildViewPanel(float delta)
	{
		TryRefreshTargetBossBar();
		CurrentBossStateView?.Tick(delta);
		MergeMonsterHeadStateView?.Tick(delta);
		TowerMergeMonsterHeadStateView?.Tick(delta);
	}

	private void OnChangeBossBar(int entityId)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected I4, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentBossStateView != null)
		{
			DeactivateBossStateView();
			ResetBossBarData();
		}
		TargetEntityIdInternal = entityId;
		MonsterComponent? targetMonsterConfig = GetTargetMonsterConfig();
		Nullable val;
		if (targetMonsterConfig == null)
		{
			val = null;
		}
		else
		{
			IBossStateViewConfig bossViewConfig = targetMonsterConfig.BossViewConfig;
			val = ((bossViewConfig != null) ? new Nullable(bossViewConfig.BossStateViewType) : ((Nullable)null));
		}
		Nullable val2 = val;
		EBossStateViewType eBossStateViewType = (EBossStateViewType)val2.GetValueOrDefault();
		object obj;
		if (targetMonsterConfig == null)
		{
			obj = null;
		}
		else
		{
			IBossStateViewConfig bossViewConfig2 = targetMonsterConfig.BossViewConfig;
			obj = ((bossViewConfig2 != null) ? bossViewConfig2.BossStateViewStyle : null);
		}
		IDoubleViewBossStateViewStyle val3 = (IDoubleViewBossStateViewStyle)obj;
		if (targetMonsterConfig != null && targetMonsterConfig.LifeMaxCustomizationId > 0)
		{
			eBossStateViewType = EBossStateViewType.MultiLayer;
		}
		else if (val3 != null && (int)((IBossStateViewStyle)val3).Type == 0)
		{
			eBossStateViewType = EBossStateViewType.DoubleBar;
		}
		if (BossStateViewClassMap.ContainsKey(eBossStateViewType))
		{
			Entity val4 = EntitySystem.Instance.Get(TargetEntityIdInternal);
			if (val4 == null)
			{
				Log.Instance.Warn((ELogModule)35, (ELogAuthor)17, "显示Boss状态条时找不到对应Boss实体", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				UniTaskExtensions.Forget(ActivateBossStateView(val4, eBossStateViewType, val3));
			}
		}
	}

	private void TryRefreshTargetBossBar()
	{
		int targetEntityId = GetTargetEntityId();
		if (targetEntityId == -1)
		{
			if (IsTargetExist())
			{
				DeactivateBossStateView(immediately: false);
				ResetBossBarData();
			}
		}
		else if (TargetEntityIdInternal != targetEntityId && !IsTwinEntity(TargetEntityIdInternal, targetEntityId))
		{
			OnChangeBossBar(targetEntityId);
		}
	}

	private bool IsTwinEntity(int entityId1, int entityId2)
	{
		if (!(CurrentBossStateView is CommonBossStateDoubleView))
		{
			return false;
		}
		if (TwinEntityIds.Contains(entityId1) && TwinEntityIds.Contains(entityId2))
		{
			return true;
		}
		Entity val = EntitySystem.Instance.Get(entityId1);
		CreatureDataComponent creatureDataComponent = ((val != null) ? val.GetComponent<CreatureDataComponent>() : null);
		Entity val2 = EntitySystem.Instance.Get(entityId2);
		CreatureDataComponent creatureDataComponent2 = ((val2 != null) ? val2.GetComponent<CreatureDataComponent>() : null);
		if (creatureDataComponent == null || creatureDataComponent2 == null)
		{
			TwinEntityIds.Clear();
			return false;
		}
		if (IsTwinByBindMonsterEntityId(creatureDataComponent, creatureDataComponent2) || IsTwinBySummonerRelation(creatureDataComponent, creatureDataComponent2))
		{
			TwinEntityIds.Add(entityId1);
			TwinEntityIds.Add(entityId2);
			return true;
		}
		TwinEntityIds.Clear();
		return false;
	}

	private bool IsTwinByBindMonsterEntityId(CreatureDataComponent creatureDataCp1, CreatureDataComponent creatureDataCp2)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		int pbDataId = creatureDataCp1.GetPbDataId();
		int pbDataId2 = creatureDataCp2.GetPbDataId();
		MonsterComponent? monsterComponent = creatureDataCp1.GetMonsterComponent();
		object obj;
		if (monsterComponent == null)
		{
			obj = null;
		}
		else
		{
			IBossStateViewConfig bossViewConfig = monsterComponent.BossViewConfig;
			obj = ((bossViewConfig != null) ? bossViewConfig.BossStateViewStyle : null);
		}
		IDoubleViewBossStateViewStyle val = (IDoubleViewBossStateViewStyle)obj;
		MonsterComponent? monsterComponent2 = creatureDataCp2.GetMonsterComponent();
		object obj2;
		if (monsterComponent2 == null)
		{
			obj2 = null;
		}
		else
		{
			IBossStateViewConfig bossViewConfig2 = monsterComponent2.BossViewConfig;
			obj2 = ((bossViewConfig2 != null) ? bossViewConfig2.BossStateViewStyle : null);
		}
		IDoubleViewBossStateViewStyle val2 = (IDoubleViewBossStateViewStyle)obj2;
		if (val != null && (int)((IBossStateViewStyle)val).Type == 0 && val != null)
		{
			IDoubleViewBossStateViewStyle val3 = val;
			if (val3.BindMonsterEntityId == pbDataId2)
			{
				return true;
			}
		}
		if (val2 != null && (int)((IBossStateViewStyle)val2).Type == 0 && val2 != null)
		{
			IDoubleViewBossStateViewStyle val4 = val2;
			if (val4.BindMonsterEntityId == pbDataId)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsTwinBySummonerRelation(CreatureDataComponent creatureDataCp1, CreatureDataComponent creatureDataCp2)
	{
		if (creatureDataCp1.GetSummonerId() > 0 && creatureDataCp2.CustomServerEntityIds.Contains(creatureDataCp1.GetCreatureDataId()))
		{
			return true;
		}
		if (creatureDataCp2.GetSummonerId() > 0 && creatureDataCp1.CustomServerEntityIds.Contains(creatureDataCp2.GetCreatureDataId()))
		{
			return true;
		}
		return false;
	}

	private void ResetBossBarData()
	{
		TargetEntityIdInternal = -1;
	}

	private int GetTargetEntityId()
	{
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null)
		{
			return -1;
		}
		if (BossBarIdSet.Count == 0)
		{
			return -1;
		}
		int result = -1;
		int num = int.MaxValue;
		foreach (int item in BossBarIdSet)
		{
			Entity val = EntitySystem.Instance.Get(item);
			if (val == null)
			{
				continue;
			}
			CharacterActorComponent component = val.GetComponent<CharacterActorComponent>();
			if (component == null)
			{
				continue;
			}
			float squaredDistanceTo = component.Owner.GetSquaredDistanceTo((AActor)(object)baseCharacter);
			if (BossBarSquaredDistanceMap.TryGetValue(item, out var value))
			{
				if (squaredDistanceTo <= value && squaredDistanceTo < (float)num)
				{
					num = (int)squaredDistanceTo;
					result = item;
				}
			}
			else if (!(squaredDistanceTo > StateViewDisplayMaxDistance))
			{
				if (squaredDistanceTo <= StateViewDisplayDistance && squaredDistanceTo < (float)num)
				{
					num = (int)squaredDistanceTo;
					result = item;
				}
				if (squaredDistanceTo > StateViewDisplayDistance && squaredDistanceTo <= StateViewDisplayMaxDistance && TargetEntityIdInternal != -1 && squaredDistanceTo < (float)num)
				{
					num = (int)squaredDistanceTo;
					result = item;
				}
			}
		}
		return result;
	}

	private MonsterComponent? GetTargetMonsterConfig()
	{
		if (TargetEntityIdInternal == 0)
		{
			return null;
		}
		return GetMonsterComponent(TargetEntityIdInternal);
	}

	private MonsterComponent? GetMonsterComponent(int entityId)
	{
		return EntitySystem.Instance.Get(entityId).GetComponent<CreatureDataComponent>()?.GetMonsterComponent();
	}

	protected bool IsTargetExist()
	{
		return TargetEntityIdInternal != -1;
	}

	private bool TryAddBossBar(EntityHandle? handle)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected I4, but got Unknown
		if (handle == null || !handle.Valid)
		{
			return false;
		}
		CreatureDataComponent component = ((Entity)handle.Entity).GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			return false;
		}
		MonsterComponent monsterComponent = component.GetMonsterComponent();
		if (monsterComponent == null)
		{
			return false;
		}
		EBossStateViewType eBossStateViewType = EBossStateViewType.None;
		IBossStateViewConfig bossViewConfig = monsterComponent.BossViewConfig;
		if (bossViewConfig != null)
		{
			eBossStateViewType = (EBossStateViewType)bossViewConfig.BossStateViewType;
		}
		if (eBossStateViewType == EBossStateViewType.None)
		{
			return false;
		}
		if (!BossBarIdSet.Add(handle.Id))
		{
			return false;
		}
		if (bossViewConfig != null && bossViewConfig.ShowDistance.HasValue)
		{
			int num = bossViewConfig.ShowDistance.Value * bossViewConfig.ShowDistance.Value;
			BossBarSquaredDistanceMap[handle.Id] = num;
		}
		return true;
	}

	protected override void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.CharOnBuffAddUITexture, (Delegate)new Action<int, GameplayCue, bool, int>(OnAddOrRemoveBuff));
		EventSystem.Instance.Add<MergeHeadStateInfo>(EEventName.BattleUiMergeHeadStateVisibleChanged, OnMergeHeadStateVisibleChanged);
		EventSystem.Instance.Add<MergeHeadStateInfo>(EEventName.BattleUiMergeHeadStateHealthChanged, OnMergeHeadStateHealthChanged);
		EventSystem.Instance.Add<TowerMergeHeadStateInfo>(EEventName.BattleUiTowerMergeHeadStateVisibleChanged, OnTowerMergeHeadStateVisibleChanged);
		EventSystem.Instance.Add<TowerMergeHeadStateInfo>(EEventName.BattleUiTowerMergeHeadStateMonsterHpChanged, OnTowerMergeHeadStateMonsterHpChanged);
		EventSystem.Instance.Add<string, string>(EEventName.TextLanguageChange, OnLanguageChange);
		EventSystem.Instance.Add(EEventName.GmHideMissionAndBossName, (Delegate)new Action<bool>(OnGmHideBossName));
	}

	protected override void RemoveEvents()
	{
		EventSystem.Instance.RemoveAllTargetUseKey(this);
		EventSystem.Instance.Remove(EEventName.CharOnBuffAddUITexture, (Delegate)new Action<int, GameplayCue, bool, int>(OnAddOrRemoveBuff));
		EventSystem.Instance.Remove(EEventName.BattleUiMergeHeadStateVisibleChanged, (Delegate)new Action<MergeHeadStateInfo>(OnMergeHeadStateVisibleChanged));
		EventSystem.Instance.Remove(EEventName.BattleUiMergeHeadStateHealthChanged, (Delegate)new Action<MergeHeadStateInfo>(OnMergeHeadStateHealthChanged));
		EventSystem.Instance.Remove(EEventName.BattleUiTowerMergeHeadStateVisibleChanged, (Delegate)new Action<TowerMergeHeadStateInfo>(OnTowerMergeHeadStateVisibleChanged));
		EventSystem.Instance.Remove(EEventName.BattleUiTowerMergeHeadStateMonsterHpChanged, (Delegate)new Action<TowerMergeHeadStateInfo>(OnTowerMergeHeadStateMonsterHpChanged));
		EventSystem.Instance.Remove(EEventName.TextLanguageChange, (Delegate)new Action<string, string>(OnLanguageChange));
		EventSystem.Instance.Remove(EEventName.GmHideMissionAndBossName, (Delegate)new Action<bool>(OnGmHideBossName));
	}

	public void OnCreateEntity(EntityHandle? handle)
	{
		if (handle != null && TryAddBossBar(handle))
		{
			EventSystem.Instance.AddWithTargetUseHoldKey<ERemoveEntityType, EntityHandle>(this, handle, EEventName.RemoveEntity, OnRemoveEntity);
		}
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle? handle)
	{
		if (handle == null || !handle.Valid)
		{
			return;
		}
		int id = handle.Id;
		if (BossBarIdSet.Contains(id))
		{
			BossBarIdSet.Remove(id);
			BossBarSquaredDistanceMap.Remove(id);
			TwinEntityIds.Remove(id);
			EventSystem.Instance.RemoveWithTargetUseKey((object)this, (object)handle, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
			if (id == TargetEntityIdInternal && IsTargetExist())
			{
				DeactivateBossStateView(immediately: false);
				ResetBossBarData();
			}
		}
	}

	private void OnAddOrRemoveBuff(int entityId, GameplayCue cue, bool isAdd, int handleId)
	{
		if (TargetEntityIdInternal == entityId || IsTwinEntity(TargetEntityIdInternal, entityId))
		{
			ECueType cueType = (ECueType)cue.CueType;
			if (cueType == ECueType.UITexture || cueType == ECueType.StateUITexture || cueType == ECueType.CustomStyleUITexture)
			{
				CurrentBossStateView?.ChangeBuff(in cue, isAdd, handleId, entityId);
			}
		}
	}

	public override AActor? GetUiActorForGuide()
	{
		return CurrentBossStateView?.GetRootActor();
	}

	private void OnMergeHeadStateVisibleChanged(MergeHeadStateInfo info)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		BattleUiModel.Instance.UpdateBossStateArea(EBossStateAreaType.MergeHeadState, info.IsVisible);
		if (!info.IsVisible)
		{
			if (MergeMonsterHeadStateView != null && !MergeMonsterHeadStateView.IsHideOrHiding)
			{
				MergeMonsterHeadStateView.Refresh(null);
				MergeMonsterHeadStateView.Hide();
			}
			return;
		}
		if (MergeMonsterHeadStateView != null)
		{
			MergeMonsterHeadStateView.Refresh(info);
			if (!MergeMonsterHeadStateView.IsShowOrShowing)
			{
				MergeMonsterHeadStateView.Show();
			}
			return;
		}
		MergeMonsterHeadStateView = new MergeMonsterHeadStateView();
		MergeMonsterHeadStateView.Refresh(info);
		UUIItem item = GetItem(0);
		AActor srcActor = BattleUiControl.Instance.Pool.GetSrcActor(MergeMonsterHeadStateView.GetResourceId());
		AActor rootActor = LguiUtil.Instance.DuplicateActor(srcActor, (USceneComponent?)(object)item);
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(MergeMonsterHeadStateView.NewByRootActorAsync(rootActor), (Action)(() =>
		{
			if (MergeMonsterHeadStateView.Info != null)
			{
				MergeMonsterHeadStateView.Show();
			}
		})));
	}

	private void OnMergeHeadStateHealthChanged(MergeHeadStateInfo info)
	{
		if (MergeMonsterHeadStateView != null && MergeMonsterHeadStateView.Info == info)
		{
			MergeMonsterHeadStateView.OnHealthChanged();
		}
	}

	private void OnTowerMergeHeadStateVisibleChanged(TowerMergeHeadStateInfo info)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		BattleUiModel.Instance.UpdateBossStateArea(EBossStateAreaType.TowerMergeHeadState, info.IsVisible);
		if (!info.IsVisible)
		{
			if (TowerMergeMonsterHeadStateView != null && !TowerMergeMonsterHeadStateView.IsHideOrHiding)
			{
				TowerMergeMonsterHeadStateView.Refresh(null);
				TowerMergeMonsterHeadStateView.Hide();
			}
			return;
		}
		if (TowerMergeMonsterHeadStateView != null)
		{
			TowerMergeMonsterHeadStateView.Refresh(info);
			if (!TowerMergeMonsterHeadStateView.IsShowOrShowing)
			{
				TowerMergeMonsterHeadStateView.Show();
			}
			return;
		}
		TowerMergeMonsterHeadStateView = new TowerMergeMonsterHeadStateView();
		TowerMergeMonsterHeadStateView.Refresh(info);
		UUIItem item = GetItem(0);
		AActor srcActor = BattleUiControl.Instance.Pool.GetSrcActor(TowerMergeMonsterHeadStateView.GetResourceId());
		AActor rootActor = LguiUtil.Instance.DuplicateActor(srcActor, (USceneComponent?)(object)item);
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(TowerMergeMonsterHeadStateView.NewByRootActorAsync(rootActor), (Action)(() =>
		{
			if (TowerMergeMonsterHeadStateView.Info != null)
			{
				TowerMergeMonsterHeadStateView.Show();
			}
		})));
	}

	private void OnTowerMergeHeadStateMonsterHpChanged(TowerMergeHeadStateInfo info)
	{
		if (TowerMergeMonsterHeadStateView != null && TowerMergeMonsterHeadStateView.Info == info)
		{
			TowerMergeMonsterHeadStateView.OnHealthChanged();
		}
	}

	private void OnLanguageChange(string s, string s1)
	{
		CurrentBossStateView?.OnLanguageChange();
		MergeMonsterHeadStateView?.OnLanguageChange();
		TowerMergeMonsterHeadStateView?.OnLanguageChange();
	}

	private void OnGmHideBossName(bool bVisible)
	{
		CurrentBossStateView?.HideBossName(bVisible);
	}
}

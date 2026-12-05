using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BattleTeam2D(UiViewInfo viewInfo) : FormationViewBase<BattleTeamDataProvider, BattleTeamContextValidator, SlotPresenter2D>(viewInfo), IUiViewResource
{
	private enum EChildType
	{
		RoleSlot1 = 0,
		RoleSlot2 = 1,
		RoleSlot3 = 2,
		CloseButton = 3,
		EnterButton = 4,
		EnterButtonText = 5,
		AddPlayerButton = 6,
		InviteButton = 7,
		ChatButton = 8,
		ChatInfoItem = 9,
		ChatInfoText = 10,
		TabComponent = 11,
		TabItem = 12,
		TowerItem = 13,
		TowerDetailsBtn = 14,
		TowerRecommendBtn = 15,
		BattleTitleText = 16,
		BattleIcon = 17,
		TitleText = 18,
		QuickSelectButton = 19,
		ElementContent = 20,
		ElementItem = 21,
		RecommendElementItem = 22,
		LowLevelItem = 23,
		TitleItem = 24,
		DragItem = 25,
		DragRoleItem = 26,
		BtnTipsItem = 27,
		LoadingItem = 28,
		WarningTipsSprite = 31,
		WarningTipsText = 32
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateAllSlotsAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleTeam2D _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleTeam2D CS_0024_003C_003E8__locals5 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = CS_0024_003C_003E8__locals5.Presenter.CreateAllAsync(new ISlotPresenterCreateConfig
					{
						GetItem = (int k) => CS_0024_003C_003E8__locals5.GetItem(k),
						SlotKeys = new int[3] { 0, 1, 2 },
						DragRoleItemKey = 26,
						OnAddRole = CS_0024_003C_003E8__locals5.OnAddRoleButtonClicked,
						ExchangeCallback = CS_0024_003C_003E8__locals5.ExchangeRoleCallBack,
						Provider = CS_0024_003C_003E8__locals5.Provider
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAllSlotsAsync_003Ed__27>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleTeam2D _003C_003E4__this;

		private BattleTeamModel _003CbattleTeamModel_003E5__2;

		private bool _003CisInTower_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_027b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04be: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0299: Unknown result type (might be due to invalid IL or missing references)
			//IL_029e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02be: Unknown result type (might be due to invalid IL or missing references)
			//IL_047e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0483: Unknown result type (might be due to invalid IL or missing references)
			//IL_0487: Unknown result type (might be due to invalid IL or missing references)
			//IL_048c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			//IL_0235: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleTeam2D CS_0024_003C_003E8__locals43 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				List<int> list;
				List<RoleDataBase>.Enumerator enumerator2;
				switch (num)
				{
				default:
				{
					CS_0024_003C_003E8__locals43.InitCommonStartContext();
					CS_0024_003C_003E8__locals43.InitViewParam();
					_003CbattleTeamModel_003E5__2 = BattleTeamModel.Instance;
					_003CbattleTeamModel_003E5__2.InitAllRoleSlotData();
					bool isMultiInstanceDungeon = _003CbattleTeamModel_003E5__2.Context.IsMultiInstanceDungeon;
					_003CisInTower_003E5__3 = TowerModel.Instance.IsOpenFloorFormation();
					bool isMowingInstance = _003CbattleTeamModel_003E5__2.Context.IsMowingInstance;
					CS_0024_003C_003E8__locals43.RefreshQuickSelectButton();
					((ULGUIBehaviour)CS_0024_003C_003E8__locals43.GetButton(8)).RootUIComp.Get().SetUIActive(isMultiInstanceDungeon);
					CS_0024_003C_003E8__locals43.GetItem(12).SetUIActive(!isMultiInstanceDungeon && !_003CisInTower_003E5__3 && !isMowingInstance);
					((ULGUIBehaviour)CS_0024_003C_003E8__locals43.GetButton(14)).RootUIComp.Get().SetUIActive(_003CisInTower_003E5__3 | isMowingInstance);
					((ULGUIBehaviour)CS_0024_003C_003E8__locals43.GetButton(15)).RootUIComp.Get().SetUIActive(_003CisInTower_003E5__3);
					CS_0024_003C_003E8__locals43.GetItem(13).SetUIActive(_003CisInTower_003E5__3 | isMowingInstance);
					if (_003CisInTower_003E5__3)
					{
						RoleModel.Instance.StartGamePlayRoleEdit(ESkillBranchCacheType.Tower);
						int currentSelectFloor = TowerModel.Instance.CurrentSelectFloor;
						TowerFloorInfo floorData = TowerModel.Instance.GetFloorData(currentSelectFloor);
						if (floorData != null)
						{
							List<TowerRolePb>.Enumerator enumerator = floorData.Formation.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									TowerRolePb current = enumerator.Current;
									RoleModel.Instance.SetRoleSkillBranchGamePlayCache(current.RoleId, current.SkillBranchId, ESkillBranchCacheType.Tower);
									_ = current.SkillBranchId;
									_ = 0;
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								}
							}
						}
					}
					else if (isMowingInstance)
					{
						RoleModel.Instance.StartGamePlayRoleEdit(ESkillBranchCacheType.Mowing);
					}
					else
					{
						RoleModel.Instance.StartGamePlayRoleEdit(ESkillBranchCacheType.Normal);
					}
					if (isMultiInstanceDungeon)
					{
						CS_0024_003C_003E8__locals43.GetItem(12).SetUIActive(false);
						CS_0024_003C_003E8__locals43.GetItem(9).SetUIActive(false);
					}
					else if (_003CisInTower_003E5__3)
					{
						CS_0024_003C_003E8__locals43.GetItem(12).SetUIActive(false);
						LguiUtil.Instance.SetLocalText(CS_0024_003C_003E8__locals43.GetText(18), "EditBattleTeamTitle");
					}
					else
					{
						CS_0024_003C_003E8__locals43.IsTabInit = true;
						if (!CS_0024_003C_003E8__locals43.IfNeedHideMultiFormationTab())
						{
							val2 = CS_0024_003C_003E8__locals43.CreateAllFormationButtons();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val, ref this);
								return;
							}
							goto IL_028a;
						}
						CS_0024_003C_003E8__locals43.GetItem(12).SetUIActive(false);
					}
					goto IL_0291;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_028a;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02f3;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_02f3:
					val.GetResult();
					CS_0024_003C_003E8__locals43.RecommendElement = new RecommendElementComponent(CS_0024_003C_003E8__locals43.GetItem(22), CS_0024_003C_003E8__locals43.GetItem(20), CS_0024_003C_003E8__locals43.GetItem(21), CS_0024_003C_003E8__locals43.GetItem(23));
					CS_0024_003C_003E8__locals43.MultiPlayerExt = new MultiPlayerViewExtension(CS_0024_003C_003E8__locals43.GetRootItem(), CS_0024_003C_003E8__locals43.GetItem(9), CS_0024_003C_003E8__locals43.GetText(10), () => CS_0024_003C_003E8__locals43.Presenter.RoleSlots, () =>
					{
						CS_0024_003C_003E8__locals43.RefreshConfirmButton();
					}, () =>
					{
						CS_0024_003C_003E8__locals43.RefreshEnterButtonEnable();
					}, () => BattleTeamModel.Instance.Context.IsMultiInstanceDungeon);
					CS_0024_003C_003E8__locals43.TowerExt = new TowerViewExtension(() =>
					{
						CS_0024_003C_003E8__locals43.RefreshEnterButtonEnable();
					});
					CS_0024_003C_003E8__locals43.ViewExtensions = ViewExtensionRegistry.AttachAll(new List<IViewExtension>
					{
						CS_0024_003C_003E8__locals43.MultiPlayerExt,
						CS_0024_003C_003E8__locals43.TowerExt,
						new DangoAbyssViewExtension(() =>
						{
							CS_0024_003C_003E8__locals43.RefreshEnterButtonEnable();
						})
					});
					CS_0024_003C_003E8__locals43.RefreshAllRoleView(CS_0024_003C_003E8__locals43.EditFormationId);
					CS_0024_003C_003E8__locals43.RefreshEnterButtonEnable();
					CS_0024_003C_003E8__locals43.RefreshConfirmButton();
					CS_0024_003C_003E8__locals43.RefreshTitle(_003CisInTower_003E5__3);
					CS_0024_003C_003E8__locals43.AddEvents();
					CS_0024_003C_003E8__locals43.UpdateRecommendLevel();
					list = new List<int>();
					enumerator2 = _003CbattleTeamModel_003E5__2.GetRoleList().GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							int dataId = enumerator2.Current.GetDataId();
							if (RoleUtils.IsTrialRole(dataId))
							{
								list.Add(dataId);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					if (list.Count > 0)
					{
						val2 = RoleController.Instance.RobotRolePropRequest(list.ToArray());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_028a:
					val.GetResult();
					goto IL_0291;
					IL_0291:
					CS_0024_003C_003E8__locals43.SetCloseButtonVisible(bVisible: true);
					val2 = CS_0024_003C_003E8__locals43.CreateAllSlotsAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_02f3;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbattleTeamModel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbattleTeamModel_003E5__2 = null;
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

	private bool IsTabInit;

	private RecommendElementComponent? RecommendElement;

	private MultiPlayerViewExtension? MultiPlayerExt;

	private TowerViewExtension? TowerExt;

	private List<IViewExtension> ViewExtensions = new List<IViewExtension>();

	protected override BattleTeamDataProvider Provider { get; } = new BattleTeamDataProvider();

	protected override BattleTeamContextValidator Validator { get; } = new BattleTeamContextValidator();

	protected override SlotPresenter2D Presenter { get; } = new SlotPresenter2D();

	protected override FormationViewKeys Keys { get; } = new FormationViewKeys
	{
		Close = 3,
		Tab = 11,
		Confirm = 4,
		QuickSelect = 19,
		Loading = 28,
		ConfirmText = 5
	};

	protected override void OnRegisterComponent()
	{
		int num = 31;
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
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(UUISprite));
		num2++;
		span[num2] = (18, typeof(UUIText));
		num2++;
		span[num2] = (19, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		num2++;
		span[num2] = (31, typeof(UUISprite));
		num2++;
		span[num2] = (32, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 8;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickConfirm));
		num++;
		span2[num] = (3, new Action(OnClickClose));
		num++;
		span2[num] = (19, new Action(OnClickQuickSelect));
		num++;
		span2[num] = (6, new Action(OnAddPlayerButtonClicked));
		num++;
		span2[num] = (7, new Action(OnInviteButtonClicked));
		num++;
		span2[num] = (8, new Action(OnClickChat));
		num++;
		span2[num] = (14, new Action(OnClickTowerDetailsBtn));
		num++;
		span2[num] = (15, new Action(OnClickTowerRecommendBtn));
		BtnBindInfo = list2;
	}

	public string GetExtraResourceId(object? param = null)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		int? instanceDungeonId = BattleTeamModel.Instance.Context.InstanceDungeonId;
		if (instanceDungeonId.HasValue)
		{
			Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceDungeonId.Value);
			if (config.HasValue)
			{
				InstanceDungeon value = config.Value;
				if (value.InstSubType == 33)
				{
					return "UiView_CelebrationBattleTeam";
				}
			}
		}
		return "UiView_BattleTeam";
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__21))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitViewParam()
	{
		IEditBattleTeamViewParam editBattleTeamViewParam = OpenParam as IEditBattleTeamViewParam;
		BattleTeamModel instance = BattleTeamModel.Instance;
		bool isMultiInstanceDungeon = instance.Context.IsMultiInstanceDungeon;
		CanUseSpecialTrailRole = (editBattleTeamViewParam == null || editBattleTeamViewParam.CanUseSpecialTrailRole) && !isMultiInstanceDungeon;
		instance.CanUseSpecialTrialRole = CanUseSpecialTrailRole;
	}

	private void RefreshQuickSelectButton()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent button = GetButton(19);
		if (button == null)
		{
			return;
		}
		BattleTeamModel instance = BattleTeamModel.Instance;
		int? instanceDungeonId = instance.Context.InstanceDungeonId;
		if (instanceDungeonId.HasValue)
		{
			Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceDungeonId.Value);
			if (config.HasValue)
			{
				InstanceDungeon value = config.Value;
				if (value.InstSubType == 33)
				{
					((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
					return;
				}
			}
		}
		((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!instance.Context.IsMultiInstanceDungeon);
	}

	protected override void OnBeforeShow()
	{
		Presenter.ActivateDragData();
		if (UiManager.Instance.IsViewOpen(EUiViewName.OnlineInstanceMatchTips))
		{
			UiManager.Instance.CloseView(EUiViewName.OnlineInstanceMatchTips);
		}
		UUIItem? item = GetItem(27);
		if (item != null)
		{
			item.SetUIActive(MultiMotorModel.Instance.CheckInMultiMotorEditFormationState());
		}
	}

	protected override void OnStart()
	{
		if (TabComponent != null)
		{
			int index = (FormationModel.Instance.CurrentFormationId ?? 1) - 1;
			TabComponent.SelectToggleByIndex(index);
			TabComponent.ScrollToToggleByIndex(index);
			TabComponent.GetTabItemByIndex(index)?.ShowTeamBattleTips();
			TabComponent.SetCanChange((int _) => FormationViewDragController.DraggingIndex <= 0);
		}
	}

	protected override void OnBeforeDestroy()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		RecommendElement?.Destroy();
		RecommendElement = null;
		ViewExtensionRegistry.DetachAll(ViewExtensions);
		ViewExtensions = new List<IViewExtension>();
		MultiPlayerExt = null;
		TowerExt = null;
		InstanceDungeonEntranceModel.Instance.SetEditBattleTeamMatching(bMatching: false);
		MatchTeamInfo val = InstanceDungeonModel.Instance?.GetMatchTeamInfo();
		if (val != null && (int)val.TeamState != 3)
		{
			InstanceDungeonEntranceController.Instance.LeaveMatchTeamRequest();
		}
		BattleTeamModel instance = BattleTeamModel.Instance;
		bool flag = TowerModel.Instance.CheckInTower();
		if (!instance.Context.IsMultiInstanceDungeon && !flag)
		{
			InstanceDungeonEntranceController.Instance.RevertEntranceFlowStep();
			instance.Context.SetInstanceDungeonId(null);
		}
		InstanceDungeonEntranceController.Instance.OnEditBattleViewClose();
		if (instance.Context.IsMultiEntry)
		{
			instance.Context.SetMultiEntry(value: false);
		}
		instance.CanUseSpecialTrialRole = false;
		RemoveEvents();
		IsTabInit = false;
		if (instance.IsFormTeleportAction)
		{
			instance.IsFormTeleportAction = false;
			InstanceDungeonController.Instance.TeleportDungeonRequest(new List<int>(), isConfirm: false);
		}
		base.OnBeforeDestroy();
	}

	[AsyncStateMachine(typeof(_003CCreateAllSlotsAsync_003Ed__27))]
	protected UniTask CreateAllSlotsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateAllSlotsAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateAllSlotsAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRefreshRoleView(int[]? needRefreshPosition = null)
	{
		if (!IsDestroyOrDestroying)
		{
			RefreshAllRoleView(EditFormationId, needRefreshPosition);
			RefreshConfirmButton();
			RefreshEnterButtonEnable();
			UpdateRecommendLevel();
		}
	}

	protected override void RefreshAllRoleView(int formationId, int[]? needRefreshPosition = null)
	{
		BattleTeamModel instance = BattleTeamModel.Instance;
		instance.RefreshAllEmptySlotData();
		List<BattleRoleSlotData> allSlots = instance.GetAllSlots();
		if (allSlots.Count == 0)
		{
			return;
		}
		for (int i = 1; i <= 4; i++)
		{
			BattleRoleSlotData battleRoleSlotData = ((i - 1 < allSlots.Count) ? allSlots[i - 1] : null);
			if (battleRoleSlotData == null)
			{
				continue;
			}
			FormationRoleSlot byPosition = Presenter.GetByPosition(i);
			if (byPosition == null)
			{
				continue;
			}
			if (battleRoleSlotData.IsProhibit)
			{
				Presenter.Reset(i);
				byPosition.SetCanAddRole(canAddRole: false);
			}
			else if (needRefreshPosition == null || Array.IndexOf(needRefreshPosition, i) != -1)
			{
				byPosition.SetCanAddRole(canAddRole: true);
				RefreshRoleView(formationId, i);
				if (instance.Context.IsMultiInstanceDungeon)
				{
					byPosition.RefreshThirdPartyItem(battleRoleSlotData.RoleData?.ThirdPartyOnlineId);
					byPosition.RefreshPrepareState();
				}
			}
		}
		UpdateRecommendLevel();
		ViewExtensionRegistry.InvokeViewRefresh(ViewExtensions);
	}

	protected override void RefreshRoleView(int formationId, int position)
	{
		IRoleSlotDisplayData roleSlotDisplayData = Provider.BuildSlotDisplayData(position);
		if (roleSlotDisplayData.ConfigId <= 0)
		{
			Presenter.Reset(position);
		}
		else
		{
			Presenter.Refresh(position, roleSlotDisplayData);
		}
	}

	protected override void RefreshConfirmButton()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(5);
		UUIItem val = ((ULGUIBehaviour)GetButton(6)).RootUIComp.Get();
		UUIItem val2 = ((ULGUIBehaviour)GetButton(7)).RootUIComp.Get();
		BattleTeamModel instance = BattleTeamModel.Instance;
		if (!instance.Context.IsMultiInstanceDungeon)
		{
			LguiUtil.Instance.SetLocalText(text, "MatchingButtonLeader");
			val.SetUIActive(false);
			val2.SetUIActive(false);
			return;
		}
		InstanceDungeonModel instance2 = InstanceDungeonModel.Instance;
		if (!instance2.IsMatchTeamHost())
		{
			string textTableId = (instance.IsSelfReady ? "MatchingButtonMemberCancel" : "MatchingButtonMember");
			LguiUtil.Instance.SetLocalText(text, textTableId);
			val.SetUIActive(false);
			val2.SetUIActive(false);
		}
		else
		{
			bool editBattleTeamMatching = InstanceDungeonEntranceModel.Instance.EditBattleTeamMatching;
			string textTableId2 = (editBattleTeamMatching ? "EditBattleTeamCancelMatch" : "MatchingButtonLeader");
			LguiUtil.Instance.SetLocalText(text, textTableId2);
			bool uIActive = instance2.IsTeamNotFull() && !editBattleTeamMatching;
			val.SetUIActive(uIActive);
			bool uIActive2 = !instance2.IsAllPlayerInMatchTeam();
			val2.SetUIActive(uIActive2);
		}
	}

	private void RefreshEnterButtonEnable()
	{
		RefreshTowerDefenceWarningTips();
		UUIButtonComponent button = GetButton(4);
		BattleTeamModel instance = BattleTeamModel.Instance;
		if (instance.Context.IsMultiInstanceDungeon && InstanceDungeonModel.Instance.IsMatchTeamHost())
		{
			if (InstanceDungeonEntranceModel.Instance.EditBattleTeamMatching)
			{
				((UUISelectableComponent)button).SetSelfInteractive(true);
			}
			else if (!instance.IsAllReady)
			{
				Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "[BattleTeam2D] 有玩家未准备", default(ReadOnlySpan<(string, object)>));
				((UUISelectableComponent)button).SetSelfInteractive(false);
			}
			else if (!ViewExtensionRegistry.CollectEnterGate(ViewExtensions).Ok)
			{
				((UUISelectableComponent)button).SetSelfInteractive(false);
			}
			else
			{
				((UUISelectableComponent)button).SetSelfInteractive(true);
			}
		}
		else if (!LordGymController.Instance.IsInLordGymDungeon() && !TowerModel.Instance.IsOpenFloorFormation() && instance.IsAllRoleDie)
		{
			Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "[BattleTeam2D] 全角色已死亡", default(ReadOnlySpan<(string, object)>));
			((UUISelectableComponent)button).SetSelfInteractive(false);
		}
		else if (!instance.GetAllRoleCanAddToTeam().CanAdd)
		{
			Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "[BattleTeam2D] 未通过副本条件检测", default(ReadOnlySpan<(string, object)>));
			((UUISelectableComponent)button).SetSelfInteractive(false);
		}
		else
		{
			int roleCountInRoleSlot = instance.RoleCountInRoleSlot;
			if ((instance.Context.IsMultiInstanceDungeon || TowerDefenseController.Instance.CheckInUiFlow()) && !instance.Context.IsInLimitRoleCount(roleCountInRoleSlot))
			{
				Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "[BattleTeam2D] 角色人数不符合要求", default(ReadOnlySpan<(string, object)>));
				((UUISelectableComponent)button).SetSelfInteractive(false);
			}
			else if (!ViewExtensionRegistry.CollectEnterGate(ViewExtensions).Ok)
			{
				((UUISelectableComponent)button).SetSelfInteractive(false);
			}
			else
			{
				((UUISelectableComponent)button).SetSelfInteractive(true);
			}
		}
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshBattleRoleSlot, (Delegate)new Action<ERefreshRoleSlotReason>(OnRefreshBattleRoleSlot));
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshBattleRoleSlot, (Delegate)new Action<ERefreshRoleSlotReason>(OnRefreshBattleRoleSlot));
	}

	private void OnRefreshBattleRoleSlot(ERefreshRoleSlotReason reason)
	{
		OnRefreshRoleView();
	}

	protected override void OnClickConfirm()
	{
		BattleTeamEnterFlow.Execute(new IBattleTeamEnterContext
		{
			CanUseSpecialTrialRole = CanUseSpecialTrailRole,
			RefreshConfirm = () =>
			{
				RefreshConfirmButton();
			}
		});
	}

	protected override bool IsAllowClose()
	{
		return true;
	}

	protected override void OnClickClose()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		BattleTeamModel instance = BattleTeamModel.Instance;
		if (!instance.Context.IsMultiInstanceDungeon)
		{
			bool flag = TowerModel.Instance.CheckInTower();
			UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.TowerFloorView);
			if (flag && viewByName == null)
			{
				Nullable towerInfo = TowerClimbConfig.Instance.GetTowerInfo(TowerModel.Instance.CurrentSelectFloor);
				UiManager instance2 = UiManager.Instance;
				EUiViewName towerFloorView = EUiViewName.TowerFloorView;
				TowerConfig value = towerInfo.Value;
				instance2.OpenView(towerFloorView, value.AreaNum);
			}
			FormationController.Instance.ExitBattleTeam();
		}
		else
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(instance.IsLeaderSelf ? EConfirmBoxConfigId.EditBattleTeamDisband : EConfirmBoxConfigId.EditBattleTeamExit);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				FormationController.Instance.ExitBattleTeam();
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	protected override void OnClickQuickSelect()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.QuickRoleSelectView))
		{
			return;
		}
		BattleTeamModel instance = BattleTeamModel.Instance;
		List<int> list = new List<int>();
		foreach (BattleRoleSlotData allSlot in instance.GetAllSlots())
		{
			BattleRoleData roleData = allSlot.RoleData;
			if (roleData != null)
			{
				list.Add(roleData.ConfigId);
			}
		}
		List<RoleDataBase> roleList = instance.GetRoleList();
		QuickRoleSelectViewData quickRoleSelectViewData = new QuickRoleSelectViewData(GetUseWay(), list.ToArray(), roleList);
		quickRoleSelectViewData.OnConfirm = OnQuickSelectConfirm;
		quickRoleSelectViewData.CanConfirm = OnQuickSelectCanConfirm;
		quickRoleSelectViewData.CanSelectRole = OnQuickSelectCanSelect;
		quickRoleSelectViewData.OnBack = OnCloseSelectedRoleView;
		quickRoleSelectViewData.OnHideFinish = OnRoleSelectionHideFinished;
		quickRoleSelectViewData.CanUseSpecialTrialRole = CanUseSpecialTrailRole;
		UiManager.Instance.OpenView(EUiViewName.QuickRoleSelectView, quickRoleSelectViewData, (bool isSuccess, int viewId) =>
		{
			if (isSuccess)
			{
				AddChildViewById(viewId);
			}
		});
		SetCloseButtonVisible(bVisible: false);
	}

	protected override void OnAddRoleButtonClicked(int position)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		BattleTeamModel instance = BattleTeamModel.Instance;
		Nullable fightFormation = instance.Context.GetFightFormation();
		if (fightFormation.HasValue)
		{
			FightFormation value = fightFormation.Value;
			if (value.ChooseRole)
			{
				instance.SetCurrentEditPosition(position);
				EditPosition = position;
				BattleRoleSlotData slot = instance.GetSlot(position);
				if (slot == null)
				{
					return;
				}
				BattleRoleData selectedRoleData = slot.RoleData;
				if (selectedRoleData != null)
				{
					if (instance.Context.IsMultiInstanceDungeon && InstanceDungeonModel.Instance.IsMatchTeamHost() && !selectedRoleData.IsSelf)
					{
						ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.MatchingKickOut);
						confirmBoxDataNew.FunctionMap[2] = () =>
						{
							//IL_0010: Unknown result type (might be due to invalid IL or missing references)
							InstanceDungeonEntranceController.Instance.KickMatchTeamPlayerRequest(selectedRoleData.PlayerId);
						};
						ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
						return;
					}
					if (!slot.CanEditRoleSlot)
					{
						ScrollingTipsController.Instance.ShowTipsById("BattleTeamNotMyRole");
						return;
					}
					if (!instance.IsLeaderSelf && selectedRoleData.IsReady)
					{
						ScrollingTipsController.Instance.ShowTipsById("BattleTeamReadyRole");
						return;
					}
					OpenTeamSelectView(position);
				}
				else
				{
					if (instance.Context.IsMultiInstanceDungeon && !InstanceDungeonModel.Instance.IsMatchTeamHost())
					{
						ScrollingTipsController.Instance.ShowTipsById("BattleTeamNotMyRole");
						return;
					}
					if (slot.IsProhibit)
					{
						ScrollingTipsController.Instance.ShowTipsById("BattleTeamPositionCanNotEdit");
						return;
					}
					OpenTeamSelectView(position);
				}
				SetCloseButtonVisible(bVisible: false);
				return;
			}
		}
		ScrollingTipsController.Instance.ShowTipsById("NoChangeRole");
	}

	private void OpenTeamSelectView(int position)
	{
		if (!UiManager.Instance.IsViewShow(EUiViewName.TeamRoleSelectView))
		{
			if (BattleTeamModel.Instance.Context.IsMultiInstanceDungeon)
			{
				OnlineController.Instance.MatchChangePlayerUiStateRequest((EMatchPlayerUiState)5);
			}
			UiManager.Instance.OpenView(EUiViewName.TeamRoleSelectView, GetRoleSelectViewData());
		}
	}

	protected override TeamRoleSelectViewData GetRoleSelectViewData()
	{
		BattleTeamModel instance = BattleTeamModel.Instance;
		List<RoleDataBase> roleList = instance.GetRoleList();
		int? num = instance.GetSlot(EditPosition)?.RoleData?.ConfigId;
		TeamRoleSelectViewData teamRoleSelectViewData = new TeamRoleSelectViewData(GetUseWay(), num.GetValueOrDefault(), roleList, OnEnsureFormation, OnCloseSelectedRoleView, EditPosition);
		teamRoleSelectViewData.SetGetConfirmButtonEnableFunction((int roleId) => Validator.IsConfirmButtonEnable(roleId, 0, EditPosition));
		teamRoleSelectViewData.SetGetConfirmButtonTextFunction((int roleId) => Validator.GetConfirmButtonTextId(roleId, 0, EditPosition));
		teamRoleSelectViewData.SetHideFinishCallBack(OnRoleSelectionHideFinished);
		if (instance.Context.IsMultiInstanceDungeon)
		{
			teamRoleSelectViewData.SetOtherTeamSlotData(BattleTeamModel.Instance.GetAllSlots());
		}
		teamRoleSelectViewData.SetConfirmCheckFunction((int roleId) => Validator.ConfirmCheck(roleId, 0, EditPosition));
		teamRoleSelectViewData.IsNeedRevive = (int roleId) => Validator.IsNeedRevive(roleId, 0);
		teamRoleSelectViewData.CanJoinTeam = (int roleId) => Validator.CanJoinTeam(roleId, 0);
		teamRoleSelectViewData.CanUseSpecialTrialRole = CanUseSpecialTrailRole;
		List<int> list = new List<int>();
		int playerId = CreatureModel.Instance.GetPlayerId();
		foreach (BattleRoleSlotData allSlot in instance.GetAllSlots())
		{
			BattleRoleData roleData = allSlot.RoleData;
			if (roleData != null && (!instance.Context.IsMultiInstanceDungeon || roleData.PlayerId == playerId))
			{
				list.Add(roleData.ConfigId);
			}
		}
		teamRoleSelectViewData.FormationRoleList = list.ToArray();
		return teamRoleSelectViewData;
	}

	protected override void OnEnsureFormation(int roleId)
	{
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		BattleTeamModel instance = BattleTeamModel.Instance;
		BattleRoleSlotData currentEditRoleSlotData = instance.CurrentEditRoleSlotData;
		BattleRoleData battleRoleData = currentEditRoleSlotData?.RoleData;
		if (battleRoleData != null && !battleRoleData.IsSelf)
		{
			Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "[BattleTeam2D]无法改变别的玩家的角色", default(ReadOnlySpan<(string, object)>));
			ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamLastRole");
			return;
		}
		SetCloseButtonVisible(bVisible: true);
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
		if (roleDataById == null || (!roleDataById.IsTrialRole() && !instance.Context.CanAddRoleToEditTeam(roleId)))
		{
			return;
		}
		switch (Validator.GetEditResultType(roleId))
		{
		case EEditResultType.GoDown:
			if (battleRoleData != null)
			{
				TowerDefenseModel.Instance.ResetPhantomOwnerDataByConfigId(battleRoleData.ConfigId);
			}
			currentEditRoleSlotData.ResetRoleData();
			break;
		case EEditResultType.InOtherSlot:
		{
			if (currentEditRoleSlotData == null)
			{
				ScrollingTipsController.Instance.ShowTipsById("IsInTeam");
				return;
			}
			BattleRoleSlotData slotDataByConfigId = instance.GetSlotDataByConfigId(roleId);
			if (slotDataByConfigId == null)
			{
				return;
			}
			BattleRoleData roleData = slotDataByConfigId.RoleData;
			if (roleData == null)
			{
				return;
			}
			BattleRoleData roleData2 = currentEditRoleSlotData.RoleData;
			if (roleData2 == null)
			{
				slotDataByConfigId.ResetRoleData();
				return;
			}
			slotDataByConfigId.SetRoleData(roleData2);
			currentEditRoleSlotData.SetRoleData(roleData);
			break;
		}
		case EEditResultType.SelectedNone:
			return;
		default:
		{
			RoleLevelData levelData = roleDataById.GetLevelData();
			BattleRoleData battleRoleData2 = currentEditRoleSlotData.RoleData;
			if (battleRoleData2 == null)
			{
				battleRoleData2 = instance.CreateRoleDataFromRoleInstance(roleDataById);
			}
			else
			{
				TowerDefenseModel.Instance.ResetPhantomOwnerDataByConfigId(battleRoleData2.ConfigId);
			}
			battleRoleData2.ConfigId = roleId;
			battleRoleData2.Level = levelData.GetLevel();
			battleRoleData2.SkinId = roleDataById.GetRoleSkinId();
			currentEditRoleSlotData.SetRoleData(battleRoleData2);
			break;
		}
		}
		if (instance.Context.IsMultiInstanceDungeon)
		{
			(List<int>, List<int>) ownRoleConfigIdList = instance.OwnRoleConfigIdList;
			Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "[BattleTeam2D]请求改变战前编队角色:RoleConfigList", new ReadOnlySpan<(string, object)>(("RoleConfigList", (object)ownRoleConfigIdList)));
			InstanceDungeonEntranceController.Instance.MatchChangeRoleRequest(instance.OwnRoleConfigIdList.Item1);
		}
		else
		{
			RefreshEnterButtonEnable();
			EventSystem.Instance.Emit(EEventName.OnRefreshBattleRoleSlot, ERefreshRoleSlotReason.ClickConfirmTeam);
		}
	}

	protected override void OnQuickSelectConfirm(int[] roleIdList)
	{
		SetCloseButtonVisible(bVisible: true);
		BattleTeamModel instance = BattleTeamModel.Instance;
		foreach (int selfRoleSlotDataRoleId in instance.SelfRoleSlotDataRoleIdList)
		{
			if (Array.IndexOf(roleIdList, selfRoleSlotDataRoleId) == -1)
			{
				TowerDefenseModel.Instance.ResetPhantomOwnerDataByConfigId(selfRoleSlotDataRoleId);
			}
		}
		for (int i = 1; i <= 4; i++)
		{
			BattleRoleSlotData slot = instance.GetSlot(i);
			if (slot.IsProhibit)
			{
				slot.ResetRoleData();
				continue;
			}
			if (i > roleIdList.Length)
			{
				slot.ResetRoleData();
				continue;
			}
			int id = roleIdList[i - 1];
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(id);
			BattleRoleData roleData = instance.CreateRoleDataFromRoleInstance(roleDataById);
			slot.SetRoleData(roleData);
		}
		RefreshEnterButtonEnable();
		EventSystem.Instance.Emit(EEventName.OnRefreshBattleRoleSlot, ERefreshRoleSlotReason.ClickConfirmTeam);
	}

	private void OnRoleSelectionHideFinished()
	{
		SetCloseButtonVisible(bVisible: true);
		OnRefreshRoleView();
		BattleTeamModel instance = BattleTeamModel.Instance;
		if (instance.Context.IsMultiInstanceDungeon && instance.LeaderPlayerId.HasValue)
		{
			OnlineController.Instance.MatchChangePlayerUiStateRequest((EMatchPlayerUiState)(InstanceDungeonEntranceModel.Instance.EditBattleTeamMatching ? 3 : 0));
		}
	}

	private void OnCloseSelectedRoleView()
	{
		SetCloseButtonVisible(bVisible: true);
	}

	private void ExchangeRoleCallBack(int position1, int position2, int roleId1, int roleId2)
	{
		BattleTeamModel instance = BattleTeamModel.Instance;
		for (int i = 1; i <= 4; i++)
		{
			BattleRoleSlotData slot = instance.GetSlot(i);
			if (slot.IsProhibit)
			{
				slot.ResetRoleData();
				continue;
			}
			int num = 0;
			if (i == position1)
			{
				num = roleId1;
			}
			if (i == position2)
			{
				num = roleId2;
			}
			if (num != 0)
			{
				RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(num);
				BattleRoleData roleData = instance.CreateRoleDataFromRoleInstance(roleDataById);
				slot.SetRoleData(roleData);
			}
		}
		OnRefreshRoleView(new int[2] { position1, position2 });
	}

	private void OnAddPlayerButtonClicked()
	{
		MultiPlayerExt?.OnClickAddPlayer();
	}

	private void OnInviteButtonClicked()
	{
		MultiPlayerExt?.OnClickInvite();
	}

	private void OnClickChat()
	{
		MultiPlayerExt?.OnClickChat();
	}

	private void OnClickTowerDetailsBtn()
	{
		TowerExt?.OnClickTowerDetails();
	}

	private void OnClickTowerRecommendBtn()
	{
		TowerExt?.OnClickTowerRecommend();
	}

	private EFilterSortGroupId GetUseWay()
	{
		if (TowerModel.Instance.IsOpenFloorFormation())
		{
			return EFilterSortGroupId.TowerFormation;
		}
		if (WeeklyRogueModel.Instance.IsWeeklyRogueOpen())
		{
			return EFilterSortGroupId.WeeklyRogueEditFormation;
		}
		return EFilterSortGroupId.EditBattleTeam;
	}

	private bool IfNeedHideMultiFormationTab()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		BattleTeamDungeonContext context = BattleTeamModel.Instance.Context;
		Nullable dungeonConfig = context.GetDungeonConfig();
		if (dungeonConfig.HasValue)
		{
			InstanceDungeon value = dungeonConfig.Value;
			if (value.InstSubType == 33)
			{
				return true;
			}
		}
		Nullable fightFormation = context.GetFightFormation();
		if (!GameModeModel.Instance.IsMulti && fightFormation.HasValue)
		{
			FightFormation value2 = fightFormation.Value;
			return !value2.ChooseRole;
		}
		return true;
	}

	protected override bool IsCurrentTab(int formationId)
	{
		return false;
	}

	protected override void OnFormationButtonClicked(int index)
	{
		if (IsTabInit)
		{
			IsTabInit = false;
			return;
		}
		int num = index + 1;
		Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "[BattleTeam2D] 当点击编队按钮时", new ReadOnlySpan<(string, object)>(("formationId", (object)num)));
		BattleTeamModel instance = BattleTeamModel.Instance;
		RoleModel instance2 = RoleModel.Instance;
		List<int> list = FormationModel.Instance.GetFormationData(num)?.RoleIdList;
		foreach (int selfRoleSlotDataRoleId in instance.SelfRoleSlotDataRoleIdList)
		{
			TowerDefenseModel.Instance.ResetPhantomOwnerDataByConfigId(selfRoleSlotDataRoleId);
		}
		for (int i = 1; i <= 4; i++)
		{
			BattleRoleSlotData slot = instance.GetSlot(i);
			if (list == null)
			{
				slot.ResetRoleData();
				continue;
			}
			if (slot.IsProhibit)
			{
				slot.ResetRoleData();
				continue;
			}
			int num2 = ((i - 1 < list.Count) ? list[i - 1] : 0);
			if (num2 == 0)
			{
				slot.ResetRoleData();
				continue;
			}
			RoleDataBase roleDataById = instance2.GetRoleDataById(num2);
			BattleRoleData roleData = instance.CreateRoleDataFromRoleInstance(roleDataById);
			slot.SetRoleData(roleData);
		}
		OnRefreshRoleView();
		EventSystem.Instance.Emit(EEventName.OnRefreshBattleRoleSlot, ERefreshRoleSlotReason.ChangeTeamOffline);
	}

	private void RefreshTitle(bool isInTower)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		BattleTeamModel instance = BattleTeamModel.Instance;
		UUIText text = GetText(16);
		int[] elementList = null;
		if (OpenParam is IEditBattleTeamViewParam { IsHideTitle: not false })
		{
			GetItem(24).SetUIActive(false);
			return;
		}
		if (isInTower)
		{
			int currentSelectFloor = TowerModel.Instance.CurrentSelectFloor;
			TowerConfig value = TowerClimbConfig.Instance.GetTowerInfo(currentSelectFloor).Value;
			string towerAreaName = TowerClimbConfig.Instance.GetTowerAreaName(currentSelectFloor);
			LguiUtil.Instance.SetLocalTextNew(GetText(16), "Text_TowerAreaFloor_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { towerAreaName, value.Floor }));
			elementList = value.GetRecommendElementArray();
		}
		else
		{
			Nullable dungeonConfig = instance.Context.GetDungeonConfig();
			if (dungeonConfig.HasValue)
			{
				InstanceDungeon value2 = dungeonConfig.Value;
				string text2 = ConfigMultiTextLang.GetLocalTextNew(value2.MapName, (string)null) ?? "";
				value2 = dungeonConfig.Value;
				elementList = value2.GetRecommendElementArray();
				if (GameModeModel.Instance.IsMulti)
				{
					string text3 = text2;
					OnlineModel instance2 = OnlineModel.Instance;
					value2 = dungeonConfig.Value;
					text2 = text3 + instance2.GetMultiInstanceRecommendLevelText(value2.Id);
				}
				if (text != null)
				{
					text.SetText(text2, true);
				}
			}
		}
		RecommendElement?.RefreshElements(elementList);
	}

	private void UpdateRecommendLevel()
	{
		RecommendElement?.UpdateRecommendLevel(CanShowLowLevelTips());
	}

	private void RefreshTowerDefenceWarningTips()
	{
		UUISprite sprite = GetSprite(31);
		if (sprite == null)
		{
			return;
		}
		if (!TowerDefenseController.Instance.CheckInUiFlow())
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		bool flag = TowerDefenseController.Instance.CheckNeedSurvivalWarning();
		((UUIItem)sprite).SetUIActive(flag);
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(32), "TowerDefence_Survive_WarnText");
		}
	}

	private bool CanShowLowLevelTips()
	{
		if (!TowerDefenseController.Instance.CheckInUiFlow())
		{
			return true;
		}
		return !TowerDefenseController.Instance.CheckNeedSurvivalWarning();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length < 1)
		{
			return null;
		}
		string text = configParams[0];
		if (text.Contains("FirstSelf"))
		{
			BattleTeamModel instance = BattleTeamModel.Instance;
			for (int i = 0; i < 4; i++)
			{
				BattleRoleSlotData? slot = instance.GetSlot(i + 1);
				if (slot != null && slot.RoleData?.IsSelf == true)
				{
					return Presenter.RoleSlots[i]?.GetGuideUiItemAndUiItemForShowEx(configParams);
				}
			}
		}
		if (text.Contains("FirstDangoSlot"))
		{
			return Presenter.RoleSlots[0]?.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
		return null;
	}
}

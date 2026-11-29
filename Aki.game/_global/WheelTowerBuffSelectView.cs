using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerBuffSelectView(UiViewInfo viewInfo) : UiViewBase(viewInfo), IUiViewResource
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerBuffSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerBuffSelectView wheelTowerBuffSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUILoopScrollViewComponent? loopScrollViewComponent = wheelTowerBuffSelectView.GetLoopScrollViewComponent(1);
					AActor owner = ((UActorComponent)wheelTowerBuffSelectView.GetItem(2)).GetOwner();
					wheelTowerBuffSelectView._cardScroll = new LoopScrollView<WheelTowerBuffCardPanel.BuffCard, int>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), wheelTowerBuffSelectView.CreateCard);
					wheelTowerBuffSelectView._captionItem = new PopupCaptionItem();
					wheelTowerBuffSelectView._assistancePanel = new WheelTowerAssistancePanel
					{
						ConfirmCallback = wheelTowerBuffSelectView.OnConfirmAssistance,
						MediaClickCallback = wheelTowerBuffSelectView.OnClickBurnRoleSlot
					};
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						wheelTowerBuffSelectView._captionItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerBuffSelectView.GetItem(0)).GetOwner()),
						wheelTowerBuffSelectView._assistancePanel.CreateThenShowByActorAsync(((UActorComponent)wheelTowerBuffSelectView.GetItem(10)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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
				UUIItem? item = wheelTowerBuffSelectView.GetItem(5);
				if (item != null)
				{
					item.SetUIActive(WheelTowerModel.Instance.EndlessMode);
				}
				UUIItem? item2 = wheelTowerBuffSelectView.GetItem(6);
				if (item2 != null)
				{
					item2.SetUIActive(!WheelTowerModel.Instance.EndlessMode);
				}
				wheelTowerBuffSelectView.InitModeLayout();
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

	private PopupCaptionItem? _captionItem;

	private LoopScrollView<WheelTowerBuffCardPanel.BuffCard, int>? _cardScroll;

	private int _selectedBuffId = -1;

	private GenericLayout<WheelTowerBuffModeItem, bool>? _modeLayout;

	private WheelTowerAssistancePanel? _assistancePanel;

	private EWheelTowerBuffTab _currentTab;

	private UUIExtendToggle? _currentModeToggle;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickConfirm));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseView);
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (!(viewName != EUiViewName.WheelTowerBurnRoleSelectView) && _currentTab == EWheelTowerBuffTab.Assistance)
		{
			RefreshAssistancePanel();
		}
	}

	protected override void OnBeforeShow()
	{
		RefreshAssistancePanel();
	}

	private void RefreshAssistancePanel()
	{
		_assistancePanel?.Refresh(WheelTowerModel.Instance.GetAssistanceBuffId(), WheelTowerModel.Instance.GetAssistanceRemainActiveNum());
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitModeLayout()
	{
		UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(7);
		if (horizontalLayout != null)
		{
			Func<WheelTowerBuffModeItem> gridProxyCreateFunction = CreateModeItem;
			AActor owner = ((UActorComponent)GetItem(8)).GetOwner();
			_modeLayout = new GenericLayout<WheelTowerBuffModeItem, bool>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
			_modeLayout.RefreshByData(new _003C_003Ez__ReadOnlyArray<bool>(new bool[2] { false, true }), () =>
			{
				_modeLayout.SelectGridProxy(0, fireEvent: true);
			});
		}
	}

	private WheelTowerBuffModeItem CreateModeItem()
	{
		return new WheelTowerBuffModeItem
		{
			OnClickToggleBack = OnClickMode
		};
	}

	private void OnClickMode(bool isAssistance, UUIExtendToggle toggle, bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? currentModeToggle = _currentModeToggle;
		if (currentModeToggle != null)
		{
			currentModeToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		_currentModeToggle = toggle;
		_currentModeToggle.SetToggleState((EToggleState)1, false, false, false);
		if (!fireEvent)
		{
			return;
		}
		_currentTab = (isAssistance ? EWheelTowerBuffTab.Assistance : EWheelTowerBuffTab.Normal);
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(!isAssistance);
		}
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(isAssistance);
		}
		UUIButtonComponent button = GetButton(4);
		if (isAssistance)
		{
			_selectedBuffId = -1;
			if (button != null)
			{
				((UUISelectableComponent)button).SetSelfInteractive(false);
			}
		}
		else
		{
			if (WheelTowerModel.Instance.IsSpecialBuff(WheelTowerModel.Instance.SelectedBuff))
			{
				WheelTowerModel.Instance.SelectedBuff = -1;
			}
			if (button != null)
			{
				((UUISelectableComponent)button).SetSelfInteractive(_selectedBuffId != -1);
			}
		}
		if (isAssistance)
		{
			RefreshAssistancePanel();
		}
	}

	private void OnClickBurnRoleSlot()
	{
		UiManager.Instance.OpenView(EUiViewName.WheelTowerBurnRoleSelectView, GetBurnRoleSelectData());
	}

	private WheelTowerBurnRoleSelectData GetBurnRoleSelectData()
	{
		WheelTowerModel instance = WheelTowerModel.Instance;
		List<WheelTowerBurnRoleGridData> list = new List<WheelTowerBurnRoleGridData>();
		Dictionary<int, WheelTowerBurnRoleGridData> dictionary = new Dictionary<int, WheelTowerBurnRoleGridData>();
		foreach (int burnRoleSorted in instance.GetBurnRoleSortedList())
		{
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(burnRoleSorted);
			if (roleDataById != null)
			{
				WheelTowerBurnRoleGridData wheelTowerBurnRoleGridData = WheelTowerBurnRoleGridData.PhraseBurnRole(roleDataById, instance.GetRoleBurnState(burnRoleSorted));
				list.Add(wheelTowerBurnRoleGridData);
				dictionary[instance.TryGetRealRoleId(burnRoleSorted)] = wheelTowerBurnRoleGridData;
			}
		}
		foreach (int burnedRoleId in instance.GetBurnedRoleIdList())
		{
			if (dictionary.TryGetValue(burnedRoleId, out var value))
			{
				value.SetBurnState(EWheelTowerRoleBurnState.Burned);
			}
		}
		List<WheelTowerBurnRoleGroupData> multiTeamRoleDataList = new List<WheelTowerBurnRoleGroupData> { WheelTowerBurnRoleGroupData.Phrase(string.Empty, list) };
		WheelTowerBurnRoleSelectData wheelTowerBurnRoleSelectData = WheelTowerBurnRoleSelectData.Phrase(EFilterSortGroupId.TowerFormation, 3, instance.GetAssistanceBurnRoleIdList().ToArray(), null, null, OnConfirmBurnRoleSelect, null, multiTeamRoleDataList);
		wheelTowerBurnRoleSelectData.IfCanSelectCheck = IfCanBurnSelectCheck;
		return wheelTowerBurnRoleSelectData;
	}

	private bool IfCanBurnSelectCheck(int roleConfigId, int[] selectedRoleList)
	{
		if (WheelTowerModel.Instance.IsRoleBurned(roleConfigId))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("NewTower_SPBUFFRoleNofull");
			return false;
		}
		EWheelTowerRoleBurnState roleBurnState = WheelTowerModel.Instance.GetRoleBurnState(roleConfigId);
		if (roleBurnState == EWheelTowerRoleBurnState.Burnable)
		{
			return true;
		}
		ScrollingTipsController.Instance.ShowTipsByTextId((roleBurnState == EWheelTowerRoleBurnState.InTeam) ? "NewTower_SPBUFFRoleInteam" : "NewTower_SPBUFFRoleNofull");
		return false;
	}

	private void OnConfirmBurnRoleSelect(int[] roleIdList, int[] tagConfigIdList)
	{
		WheelTowerModel.Instance.SetTmpAssistanceBurnRoles(roleIdList);
	}

	private void OnConfirmAssistance(int buffId)
	{
		WheelTowerModel.Instance.SelectedBuff = buffId;
		CloseMe();
	}

	protected override void OnStart()
	{
		List<int> levelNormalBuffList = WheelTowerModel.Instance.GetLevelNormalBuffList();
		_cardScroll?.RefreshByData(new _003C_003Ez__ReadOnlyArray<int>(levelNormalBuffList.ToArray()));
		_captionItem?.SetCloseCallBack(() =>
		{
			CloseMe();
		});
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(_selectedBuffId != -1);
		}
	}

	private WheelTowerBuffCardPanel.BuffCard CreateCard()
	{
		WheelTowerBuffCardPanel.BuffCard buffCard = new WheelTowerBuffCardPanel.BuffCard();
		buffCard.SetToggleCallback(OnClickCard);
		return buffCard;
	}

	private void OnClickCard(int buffId, int index)
	{
		_selectedBuffId = buffId;
		_cardScroll?.SelectGridProxy(index);
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(true);
		}
	}

	private void OnClickConfirm()
	{
		if (_selectedBuffId != -1)
		{
			WheelTowerModel.Instance.SelectedBuff = _selectedBuffId;
		}
		CloseMe();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length < 2 || configParams[0] != "TabMenuPanel" || !int.TryParse(configParams[1], out var result) || result < 1)
		{
			return null;
		}
		UUIItem val = _modeLayout?.GetItemByIndex(result - 1);
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}

	public string GetExtraResourceId(object? param = null)
	{
		if (param as int? != 32)
		{
			return string.Empty;
		}
		return "UiView_WheelTowerBuffSelect32";
	}
}

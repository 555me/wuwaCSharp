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
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerBuffSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerBuffSelectView wheelTowerBuffSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					wheelTowerBuffSelectView.BurnRoleDraft.AddRange(WheelTowerModel.Instance.GetAssistanceBurnRoleIdList());
					UUILoopScrollViewComponent? loopScrollViewComponent = wheelTowerBuffSelectView.GetLoopScrollViewComponent(1);
					AActor owner = ((UActorComponent)wheelTowerBuffSelectView.GetItem(2)).GetOwner();
					wheelTowerBuffSelectView.CardScroll = new LoopScrollView<WheelTowerBuffCardPanel.BuffCard, int>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), wheelTowerBuffSelectView.CreateCard);
					wheelTowerBuffSelectView.CaptionItem = new PopupCaptionItem();
					wheelTowerBuffSelectView.AssistancePanel = new WheelTowerAssistancePanel
					{
						OnConfirm = wheelTowerBuffSelectView.OnConfirmAssistance,
						OnClickAvatarSlot = wheelTowerBuffSelectView.OnClickBurnRoleSlot
					};
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						wheelTowerBuffSelectView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerBuffSelectView.GetItem(0)).GetOwner()),
						wheelTowerBuffSelectView.AssistancePanel.CreateThenShowByActorAsync(((UActorComponent)wheelTowerBuffSelectView.GetItem(10)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val2, ref this);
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
				UUIItem? item3 = wheelTowerBuffSelectView.GetItem(10);
				if (item3 != null)
				{
					item3.SetUIActive(WheelTowerModel.Instance.EndlessMode);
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

	private PopupCaptionItem? CaptionItem;

	private LoopScrollView<WheelTowerBuffCardPanel.BuffCard, int>? CardScroll;

	private int SelectedBuffId = -1;

	private readonly List<int> BurnRoleDraft = new List<int>();

	private GenericLayout<WheelTowerBuffModeItem, bool>? ModeLayout;

	private WheelTowerAssistancePanel? AssistancePanel;

	private EWheelTowerBuffTab CurrentTab;

	private UUIExtendToggle? CurrentModeToggle;

	protected override void OnRegisterComponent()
	{
		int num = 12;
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
		num2++;
		span[num2] = (11, typeof(UUIItem));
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
		if (!(viewName != EUiViewName.WheelTowerBurnRoleSelectView) && CurrentTab == EWheelTowerBuffTab.Assistance)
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
		RefreshNoActiveNumPanel();
		if (WheelTowerModel.Instance.EndlessMode)
		{
			AssistancePanel?.Refresh(WheelTowerModel.Instance.GetAssistanceBuffId(), WheelTowerModel.Instance.GetAssistanceRemainActiveNum(), BurnRoleDraft);
		}
	}

	private void RefreshNoActiveNumPanel()
	{
		WheelTowerModel instance = WheelTowerModel.Instance;
		bool uIActive = instance.EndlessMode && CurrentTab == EWheelTowerBuffTab.Assistance && instance.GetAssistanceRemainActiveNum() <= 0;
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitModeLayout()
	{
		UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(7);
		if (horizontalLayout == null)
		{
			return;
		}
		Func<WheelTowerBuffModeItem> gridProxyCreateFunction = CreateModeItem;
		AActor owner = ((UActorComponent)GetItem(8)).GetOwner();
		ModeLayout = new GenericLayout<WheelTowerBuffModeItem, bool>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		bool endlessMode = WheelTowerModel.Instance.EndlessMode;
		int defaultTabIndex = ((endlessMode && WheelTowerModel.Instance.GetLastBuffTab() == EWheelTowerBuffTab.Assistance) ? 1 : 0);
		if (endlessMode)
		{
			ModeLayout.RefreshByData(new _003C_003Ez__ReadOnlyArray<bool>(new bool[2] { false, true }), () =>
			{
				ModeLayout.SelectGridProxy(defaultTabIndex, fireEvent: true);
			});
		}
		else
		{
			ModeLayout.RefreshByData(new _003C_003Ez__ReadOnlySingleElementList<bool>(item: false), () =>
			{
				ModeLayout.SelectGridProxy(0, fireEvent: true);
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
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (isAssistance && !WheelTowerModel.Instance.EndlessMode)
		{
			return;
		}
		UUIExtendToggle? currentModeToggle = CurrentModeToggle;
		if (currentModeToggle != null)
		{
			currentModeToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentModeToggle = toggle;
		CurrentModeToggle.SetToggleState((EToggleState)1, false, false, false);
		if (!fireEvent)
		{
			return;
		}
		CurrentTab = (isAssistance ? EWheelTowerBuffTab.Assistance : EWheelTowerBuffTab.Normal);
		WheelTowerModel.Instance.SelectedBuffTab = CurrentTab;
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
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(!isAssistance && SelectedBuffId != -1);
		}
		if (isAssistance)
		{
			RefreshAssistancePanel();
		}
		else
		{
			RefreshNoActiveNumPanel();
		}
		LoopScrollView<WheelTowerBuffCardPanel.BuffCard, int>? cardScroll = CardScroll;
		if (cardScroll != null && cardScroll.DataInited)
		{
			PlayOrReplaySequence("Switch");
			if (!isAssistance)
			{
				PlayCardListAnim("Start");
			}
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
		WheelTowerBurnRoleSelectData wheelTowerBurnRoleSelectData = WheelTowerBurnRoleSelectData.Phrase(EFilterSortGroupId.EditFormation, 3, BurnRoleDraft.ToArray(), null, null, OnConfirmBurnRoleSelect, null, multiTeamRoleDataList);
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
		BurnRoleDraft.Clear();
		foreach (int num in roleIdList)
		{
			if (num != 0)
			{
				BurnRoleDraft.Add(num);
			}
		}
	}

	private void OnConfirmAssistance(int buffId)
	{
		WheelTowerModel.Instance.SetTmpAssistanceBurnRoles(BurnRoleDraft);
		WheelTowerModel.Instance.SelectedBuff = buffId;
		CloseMe();
	}

	protected override void OnStart()
	{
		List<int> levelNormalBuffList = WheelTowerModel.Instance.GetLevelNormalBuffList();
		CardScroll?.RefreshByData(new _003C_003Ez__ReadOnlyArray<int>(levelNormalBuffList.ToArray()), keepContentPosition: false, () =>
		{
			PlayCardListAnim("Start");
		});
		CaptionItem?.SetCloseCallBack(() =>
		{
			CloseMe();
		});
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(SelectedBuffId != -1);
		}
	}

	private void PlayCardListAnim(string animName)
	{
		UUIInturnAnimController val = CardScroll?.GetUiAnimController();
		if (val != null)
		{
			val.Play(animName, CardScroll.GetDisplayGridNum(), true);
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
		SelectedBuffId = buffId;
		CardScroll?.SelectGridProxy(index);
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(true);
		}
	}

	private void OnClickConfirm()
	{
		if (CurrentTab == EWheelTowerBuffTab.Normal && SelectedBuffId != -1)
		{
			WheelTowerModel.Instance.SelectedBuff = SelectedBuffId;
			WheelTowerModel.Instance.SetTmpAssistanceBurnRoles(new List<int>());
		}
		CloseMe();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length < 2 || configParams[0] != "TabMenuPanel" || !int.TryParse(configParams[1], out var result) || result < 1)
		{
			return null;
		}
		UUIItem val = ModeLayout?.GetItemByIndex(result - 1);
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

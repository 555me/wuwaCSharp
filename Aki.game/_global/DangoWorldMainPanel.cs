using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DangoWorldMainPanel : BattleChildViewPanel
{
	private enum EComponent
	{
		CloseBtn,
		GoalScroller,
		GoalItem,
		RightTopPanel,
		ShopItem,
		DangoUpItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoWorldMainPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoWorldMainPanel dangoWorldMainPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoWorldMainPanel.UiSequencePlayer = new UiSequencePlayer(dangoWorldMainPanel.RootItem);
					List<UniTask> list = new List<UniTask>();
					dangoWorldMainPanel.DangoUpItem = new AbyssButtonItem();
					list.Add(dangoWorldMainPanel.DangoUpItem.CreateThenShowByActorAsync(((UActorComponent)dangoWorldMainPanel.GetItem(5)).GetOwner()));
					dangoWorldMainPanel.DangoUpItem.BindClickCallBack(dangoWorldMainPanel.OnClickDangoUp);
					dangoWorldMainPanel.ShopItem = new AbyssButtonItem();
					list.Add(dangoWorldMainPanel.ShopItem.CreateThenShowByActorAsync(((UActorComponent)dangoWorldMainPanel.GetItem(4)).GetOwner()));
					dangoWorldMainPanel.ShopItem.BindClickCallBack(dangoWorldMainPanel.OnClickShop);
					dangoWorldMainPanel.RightTopPanel = new DangoWorldMainProgressPanel();
					list.Add(dangoWorldMainPanel.RightTopPanel.CreateThenShowByActorAsync(((UActorComponent)dangoWorldMainPanel.GetItem(3)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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
				dangoWorldMainPanel.DangoWorldQuestItem = new DangoWorldQuestItem();
				dangoWorldMainPanel.DangoWorldQuestItem.Init(dangoWorldMainPanel.GetScrollViewWithScrollbar(1), dangoWorldMainPanel.GetItem(2));
				dangoWorldMainPanel.CurrentData = DangoAbyssModel.Instance.GetCurrentOpenAbyssActivityData();
				dangoWorldMainPanel.Visible = true;
				dangoWorldMainPanel.ShowBattleChildViewPanel();
				dangoWorldMainPanel.AddEvents();
				dangoWorldMainPanel.UiSequencePlayer.PlaySequencePurely("Loop");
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

	private DangoAbyssActivityData? CurrentData;

	private DangoWorldMainProgressPanel? RightTopPanel;

	private AbyssButtonItem? DangoUpItem;

	private AbyssButtonItem? ShopItem;

	private DangoWorldQuestItem? DangoWorldQuestItem;

	private UiSequencePlayer? UiSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnCloseBtnClick)) };
	}

	protected override void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnAbyssRoleInfoUpdate, (Action)OnRoleChange);
		EventSystem.Instance.Add(EEventName.OnAbyssAddRole, (Action)OnRoleChange);
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.OnActivityOpen, OnActivityOpen);
	}

	protected override void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnAbyssRoleInfoUpdate, (Action)OnRoleChange);
		EventSystem.Instance.Remove(EEventName.OnAbyssAddRole, (Action)OnRoleChange);
		EventSystem.Instance.Remove<IReadOnlySet<int>>(EEventName.OnActivityOpen, OnActivityOpen);
	}

	private void OnActivityOpen(IReadOnlySet<int> _)
	{
		CurrentData = DangoAbyssModel.Instance.GetCurrentOpenAbyssActivityData();
		RefreshView();
	}

	private void OnRoleChange()
	{
		RefreshRightTopPanel();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEvents();
		DangoWorldQuestItem?.Clear();
		BattleUiModel.Instance.ChildViewData?.SetChildVisible(EBattleUiVisibleReason.UiControl, EBattleUiChild.Mission, bVisible: true);
		BattleUiModel.Instance.ChildViewData?.SetChildVisible(EBattleUiVisibleReason.UiControl, EBattleUiChild.Formation, bVisible: true);
		BattleUiModel.Instance.ChildViewData?.SetChildVisible(EBattleUiVisibleReason.UiControl, EBattleUiChild.GamepadFormation, bVisible: true);
		UiSequencePlayer?.Clear();
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
		RefreshRedDot();
	}

	private void RefreshRedDot()
	{
		DangoUpItem?.BindRedDot(ERedDotName.RedDotDangoDevelop);
		ShopItem?.BindRedDot(ERedDotName.RedDotDangoPayShop);
	}

	private void RefreshView()
	{
		DangoWorldQuestItem?.Refresh();
		RefreshRightTopPanel();
		RefreshBtns();
	}

	private void RefreshRightTopPanel()
	{
		if (CurrentData != null)
		{
			RightTopPanel.Refresh(CurrentData);
		}
	}

	private void RefreshBtns()
	{
		if (CurrentData != null)
		{
			bool dangoUpAvailable = DangoAbyssModel.Instance.GetDangoUpAvailable();
			DangoUpItem.SetUiActive(dangoUpAvailable);
			bool shopAvailable = DangoAbyssModel.Instance.GetShopAvailable();
			ShopItem.SetUiActive(shopAvailable);
		}
	}

	private void OnClickDangoUp()
	{
		if (DangoAbyssModel.Instance.GetDangoUpAvailable())
		{
			DangoAbyssActivityController.Instance.OpenCurrentRoleUpView();
		}
	}

	private void OnClickShop()
	{
		if (DangoAbyssModel.Instance.GetShopAvailable())
		{
			UiManager.Instance.OpenView(EUiViewName.DangoAbyssShopView);
		}
	}

	private void OnCloseBtnClick()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (!DangoAbyssController.Instance.OpenCurrentActivityAbyssEntrance())
		{
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon());
		}
	}

	public override void OnTickBattleChildViewPanel(float delta)
	{
		DangoWorldQuestItem?.Tick();
	}

	protected override void OnBeforeHide()
	{
		UnbindRedDot();
	}

	private void UnbindRedDot()
	{
		DangoUpItem?.UnBindRedDot();
		ShopItem?.UnBindRedDot();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (configParams.Length != 2)
		{
			return null;
		}
		UUIItem val = null;
		if (configParams[1] == "DangoUp")
		{
			val = GetItem(5);
		}
		if (configParams[1] == "DangoShop")
		{
			val = GetItem(4);
		}
		if (configParams[1] == "CloseBtn")
		{
			UUIButtonComponent? button = GetButton(0);
			val = ((button != null) ? ((ULGUIBehaviour)button).RootUIComp.Get() : null);
		}
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}
}

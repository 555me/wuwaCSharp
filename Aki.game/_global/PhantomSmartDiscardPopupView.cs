using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhantomSmartDiscardPopupView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EPhantomSmartDiscardComp
	{
		BtnHelpInfo,
		TogRecommendFilter,
		BtnChoose,
		TogUserFilter,
		PanelEmptyTips,
		TxtDiscardNumber,
		BtnConfirmA
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteBatchDiscard_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomSmartDiscardPopupView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomSmartDiscardPopupView phantomSmartDiscardPopupView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					List<int> list = new List<int>();
					List<PhantomItemData>.Enumerator enumerator = phantomSmartDiscardPopupView.DiscardPhantomList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PhantomItemData current = enumerator.Current;
							list.Add(current.GetUniqueId());
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val = InventoryController.Instance.PhantomFuncValueBatchRequest(list.ToArray(), (PhantomBatchOper)1).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteBatchDiscard_003Ed__25>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult())
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("PhantomProject_Warning07");
					phantomSmartDiscardPopupView.ViewData?.OnConfirm?.Invoke();
					phantomSmartDiscardPopupView.CloseMe();
				}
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomSmartDiscardPopupView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomSmartDiscardPopupView phantomSmartDiscardPopupView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_012f;
					}
					phantomSmartDiscardPopupView.ActivatePanel = new PhantomSmartDiscardPopupActivatePanel();
					UniTask val2 = phantomSmartDiscardPopupView.ActivatePanel.CreateByActorAsync(((UActorComponent)phantomSmartDiscardPopupView.GetItem(4)).GetOwner());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				phantomSmartDiscardPopupView.ViewData = phantomSmartDiscardPopupView.OpenParam as IPhantomSmartDiscardViewData;
				phantomSmartDiscardPopupView.ConfigData = PhantomBattleModel.Instance.GetPhantomConfigData();
				if (FunctionModel.Instance.IsOpen(10096) && !phantomSmartDiscardPopupView.ConfigData.CheckHasInited())
				{
					val = PhantomBattleController.Instance.RequestPhBaPlanUsePlan().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_012f;
				}
				goto IL_0137;
				IL_012f:
				val.GetResult();
				goto IL_0137;
				IL_0137:
				UUIButtonComponent? button = phantomSmartDiscardPopupView.GetButton(6);
				if (button != null)
				{
					((UUISelectableComponent)button).SetCanClickWhenDisable(true);
				}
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

	private const int HELP_ID = 532;

	private IPhantomSmartDiscardViewData? ViewData;

	protected PhantomManagerConfigData ConfigData;

	private bool UseUserFilter;

	private bool UseRecommendFilter;

	private List<PhantomItemData> DiscardPhantomRecommendList = new List<PhantomItemData>();

	private List<PhantomItemData> DiscardPhantomUserPlanList = new List<PhantomItemData>();

	private List<PhantomItemData> DiscardPhantomList = new List<PhantomItemData>();

	private bool HasUserOnPlan;

	private PhantomSmartDiscardPopupActivatePanel ActivatePanel;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 5;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickHelpBtn));
		num++;
		span2[num] = (2, new Action(OnClickChoose));
		num++;
		span2[num] = (3, new Action<EToggleState>(OnToggleUserFilter));
		num++;
		span2[num] = (1, new Action<EToggleState>(OnToggleRecommendFilter));
		num++;
		span2[num] = (6, new Action(OnClickConfirmBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		InitPlanList();
		UpdateUserFilterToggleInteractive();
		UpdateDiscardFilter();
	}

	private void UpdateDiscardFilter()
	{
		DiscardPhantomList = CalculateDiscardList();
		int count = DiscardPhantomList.Count;
		int stackUnitCountByDataList = PhantomStackUtil.GetStackUnitCountByDataList(DiscardPhantomList);
		UUIText text = GetText(5);
		LguiUtil.Instance.SetLocalTextNew(text, "PrefabTextItem_1413403477_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(stackUnitCountByDataList));
		((UUISelectableComponent)GetButton(6)).SetSelfInteractive(count > 0);
	}

	private void InitPlanList()
	{
		DiscardPhantomRecommendList = ConfigData.GetPhantomSmartDiscardRecommendPlan();
		DiscardPhantomUserPlanList = ConfigData.GetPhantomSmartDiscardUserPlan();
	}

	private void UpdateUserFilterToggleInteractive()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, bool> isUsingMap = ConfigData.IsUsingMap;
		bool flag = false;
		foreach (KeyValuePair<int, bool> item in isUsingMap)
		{
			if (item.Value)
			{
				flag = true;
				break;
			}
		}
		HasUserOnPlan = flag;
		ActivatePanel.SetUiActive(!flag);
		if (!flag)
		{
			UseUserFilter = false;
			UUIExtendToggle? extendToggle = GetExtendToggle(3);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)0, false, false, false);
			}
		}
	}

	private List<PhantomItemData> CalculateDiscardList()
	{
		HashSet<PhantomItemData> hashSet = new HashSet<PhantomItemData>();
		if (UseRecommendFilter)
		{
			foreach (PhantomItemData discardPhantomRecommend in DiscardPhantomRecommendList)
			{
				hashSet.Add(discardPhantomRecommend);
			}
		}
		if (UseUserFilter)
		{
			foreach (PhantomItemData discardPhantomUserPlan in DiscardPhantomUserPlanList)
			{
				hashSet.Add(discardPhantomUserPlan);
			}
		}
		List<PhantomItemData> list = new List<PhantomItemData>();
		foreach (PhantomItemData item in hashSet)
		{
			list.Add(item);
		}
		return list;
	}

	private void OnClickHelpBtn()
	{
		HelpController.Instance.OpenHelpById(532);
	}

	private void OnClickChoose()
	{
		HashSet<int> player = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.PhantomDiscardPlanRecycleSet);
		if (player == null || !player.Contains(2))
		{
			HashSet<int> hashSet = player ?? new HashSet<int>();
			hashSet.Add(2);
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.PhantomDiscardPlanRecycleSet, hashSet);
			PhantomDiscardPlanSmartDiscardReport phantomDiscardPlanSmartDiscardReport = new PhantomDiscardPlanSmartDiscardReport();
			phantomDiscardPlanSmartDiscardReport.i_type = 2;
			LogReportController.Instance.LogReport(phantomDiscardPlanSmartDiscardReport);
		}
		InventoryController.Instance.OpenManageConfigNewView();
	}

	private void OnToggleUserFilter(EToggleState state)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = FunctionModel.Instance.IsOpen(10096);
		if (!flag || !HasUserOnPlan)
		{
			string textId = (flag ? "PrefabTextItem_18455432_Text" : "PhantomManagementLocked_Tips");
			UUIExtendToggle? extendToggle = GetExtendToggle(3);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)0, false, false, false);
			}
			ScrollingTipsController.Instance.ShowTipsByTextId(textId);
			return;
		}
		UseUserFilter = (int)state == 1;
		UpdateDiscardFilter();
		HashSet<int> player = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.PhantomDiscardPlanRecycleSet);
		if (player == null || !player.Contains(3))
		{
			HashSet<int> hashSet = player ?? new HashSet<int>();
			hashSet.Add(3);
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.PhantomDiscardPlanRecycleSet, hashSet);
			PhantomDiscardPlanSmartDiscardReport phantomDiscardPlanSmartDiscardReport = new PhantomDiscardPlanSmartDiscardReport();
			phantomDiscardPlanSmartDiscardReport.i_type = 3;
			LogReportController.Instance.LogReport(phantomDiscardPlanSmartDiscardReport);
		}
	}

	private void OnToggleRecommendFilter(EToggleState state)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		HashSet<int> player = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.PhantomDiscardPlanRecycleSet);
		if (player == null || !player.Contains(1))
		{
			HashSet<int> hashSet = player ?? new HashSet<int>();
			hashSet.Add(1);
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.PhantomDiscardPlanRecycleSet, hashSet);
			PhantomDiscardPlanSmartDiscardReport phantomDiscardPlanSmartDiscardReport = new PhantomDiscardPlanSmartDiscardReport();
			phantomDiscardPlanSmartDiscardReport.i_type = 1;
			LogReportController.Instance.LogReport(phantomDiscardPlanSmartDiscardReport);
		}
		UseRecommendFilter = (int)state == 1;
		UpdateDiscardFilter();
	}

	private void OnClickConfirmBtn()
	{
		if (DiscardPhantomList.Count == 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("NoPhantomDiscarded_Tips");
		}
		else
		{
			ShowConfirmPopup();
		}
	}

	private void ShowConfirmPopup()
	{
		PhantomDiscardPlanSmartDiscardConfirmReport logData = new PhantomDiscardPlanSmartDiscardConfirmReport();
		List<int> list = new List<int>();
		foreach (PhantomItemData discardPhantom in DiscardPhantomList)
		{
			list.Add(discardPhantom.GetUniqueId());
		}
		PhantomConfirmPopupViewData param = new PhantomConfirmPopupViewData
		{
			Title = "PhantomFilterDiscardConfirmTitle",
			SubTitle = "PhantomFilterDiscardDisplayTips",
			PhantomUniqueIdList = list,
			OnMiddle = () =>
			{
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				logData.i_type = 1;
				LogReportController.Instance.LogReport(logData);
				ExecuteBatchDiscard();
			},
			OnRight = () =>
			{
				//IL_006d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0091: Unknown result type (might be due to invalid IL or missing references)
				logData.i_type = 2;
				LogReportController.Instance.LogReport(logData);
				List<int> list2 = new List<int>();
				foreach (PhantomItemData discardPhantom2 in DiscardPhantomList)
				{
					list2.Add(discardPhantom2.GetUniqueId());
				}
				UniTaskExtensions.ContinueWith<bool>(InventoryController.Instance.ShowPhantomDiscardFusionTip(list2.ToArray()), (Action<bool>)((bool value) =>
				{
					if (value)
					{
						ScrollingTipsController.Instance.ShowTipsByTextId("PhantomProject_Warning07");
						CloseMe();
					}
				}));
			},
			MiddleTxtKey = "PhantomFilterButtonText_Confirm",
			RightTxtKey = "PhantomFilterButtonText_Merge"
		};
		UiManager.Instance.OpenView(EUiViewName.PhantomBatchConfirmPopupView, param);
	}

	[AsyncStateMachine(typeof(_003CExecuteBatchDiscard_003Ed__25))]
	private UniTask ExecuteBatchDiscard()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteBatchDiscard_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteBatchDiscard_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}

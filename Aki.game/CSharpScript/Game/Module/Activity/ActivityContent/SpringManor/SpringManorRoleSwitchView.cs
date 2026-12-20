using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorRoleSwitchView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpringManorRoleSwitchView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpringManorRoleSwitchView springManorRoleSwitchView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					springManorRoleSwitchView.ConfirmButton = new ButtonItem();
					springManorRoleSwitchView.ConfirmButton.SetFunction(springManorRoleSwitchView.ConfirmClick);
					UniTask val = springManorRoleSwitchView.ConfirmButton.CreateThenShowByActorAsync(((UActorComponent)springManorRoleSwitchView.GetItem(3)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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

	private int SelectedRoleId;

	protected LoopScrollView<SpringManorRoleGridItem, RoleDataBase>? RoleScrollView;

	protected FilterSortEntrance<RoleDataBase>? FilterSortEntrance;

	protected TimerHandle? DelayLoadingTimer;

	protected TimerHandle? AutoCloseTimer;

	protected UiSequencePlayer? LoadingSequencePlayer;

	private ButtonItem? ConfirmButton;

	private bool IsClosed;

	private const string ROLE_LOADING_MASK_TAG = "SpringManorRoleSwitchViewLoading";

	public SpringManorRoleSwitchView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(BackClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIText? text = GetText(9);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUIText? text2 = GetText(18);
		if (text2 != null)
		{
			text2.ShowTextNew("Spring26_RoleSwitch_Loading");
		}
		ConfirmButton?.SetShowText("Spring26_ChangeRoleBtn_Text");
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		AActor owner = ((UActorComponent)GetItem(10)).GetOwner();
		RoleScrollView = new LoopScrollView<SpringManorRoleGridItem, RoleDataBase>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), OnGridProxyCreate);
		UUIItem item2 = GetItem(8);
		FilterSortEntrance = new FilterSortEntrance<RoleDataBase>(item2, UpdateRoleList);
		FilterSortEntrance.UpdateData(EFilterSortGroupId.EditFormation, RoleModel.Instance.GetRoleDataList(includeRobots: true));
		LoadingSequencePlayer = new UiSequencePlayer(GetItem(13));
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
	}

	private void RefreshView()
	{
		bool flag = FormationModel.Instance.CurrentFormationData?.CurrentRoleConfigId == SelectedRoleId;
		ButtonItem? confirmButton = ConfirmButton;
		if (confirmButton != null)
		{
			UUIButtonComponent? btn = confirmButton.GetBtn();
			if (btn != null)
			{
				((UUISelectableComponent)btn).SetSelfInteractive(SelectedRoleId != 0 && !flag);
			}
		}
	}

	private void ConfirmClick(int __)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedRoleId == 0)
		{
			return;
		}
		if (SpringManorModel.Instance.IsRoleDead(SelectedRoleId))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_300038_Text");
			return;
		}
		FormationData formationData = FormationModel.Instance?.CurrentFormationData;
		if (formationData == null)
		{
			Log.Instance.Error((ELogModule)324, (ELogAuthor)91, "检查试用角色时无当前编队数据！", default(ReadOnlySpan<(string, object)>));
			return;
		}
		List<int> roleIdList = formationData.RoleIdList;
		int value = formationData.CurrentRolePosition - 1;
		if (RoleUtils.HasMultiTrialRole(SelectedRoleId, roleIdList.ToArray(), value))
		{
			ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamMultiTrialRole");
			return;
		}
		ShowLoading();
		UniTaskExtensions.ContinueWith(SpringManorController.Instance.ChangeRoleRequest(SelectedRoleId), (Action)TryCloseMe);
	}

	private void ShowLoading()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		if (DelayLoadingTimer == null)
		{
			UiLayer.Instance.SetShowMaskLayer("SpringManorRoleSwitchViewLoading", show: true);
			DelayLoadingTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				//IL_000d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				UUIButtonComponent? button = GetButton(4);
				if (button != null)
				{
					((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
				}
				UUIItem? item = GetItem(13);
				if (item != null)
				{
					item.SetUIActive(true);
				}
				LoadingSequencePlayer?.PlaySequence("Progressing");
			}), 500f, (Stat)null, (string)null, true, 1f);
		}
		if (AutoCloseTimer == null)
		{
			AutoCloseTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				TryCloseMe();
			}), 30000f, (Stat)null, (string)null, true, 1f);
		}
	}

	private void BackClick()
	{
		TryCloseMe();
	}

	protected override void OnBeforeDestroy()
	{
		if (DelayLoadingTimer != null)
		{
			if (TimerSystem.GameplayTimeInstance.Has(DelayLoadingTimer))
			{
				TimerSystem.GameplayTimeInstance.Remove(DelayLoadingTimer);
			}
			DelayLoadingTimer = null;
		}
		if (AutoCloseTimer != null)
		{
			if (TimerSystem.GameplayTimeInstance.Has(AutoCloseTimer))
			{
				TimerSystem.GameplayTimeInstance.Remove(AutoCloseTimer);
			}
			AutoCloseTimer = null;
		}
		UiLayer.Instance.SetShowMaskLayer("SpringManorRoleSwitchViewLoading", show: false);
	}

	private void TryCloseMe()
	{
		if (!IsClosed)
		{
			IsClosed = true;
			CloseMe();
		}
	}

	private void UpdateRoleList(List<RoleDataBase> list, bool isShowText, EFilterSortType OperationType)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		List<RoleDataBase> list2 = new List<RoleDataBase>();
		RoleDataBase roleDataBase = RoleModel.Instance?.GetRoleDataById(SelectedRoleId);
		if (roleDataBase != null)
		{
			list2.Add(roleDataBase);
		}
		list2.AddRange(list);
		if (roleDataBase != null)
		{
			for (int num = list2.Count - 1; num >= 1; num--)
			{
				if (list2[num] == roleDataBase)
				{
					list2.RemoveAt(num);
				}
			}
		}
		bool flag = list2.Count > 0;
		GetItem(11).SetUIActive(!flag);
		ConfirmButton?.SetUiActive(flag);
		((ULGUIBehaviour)GetLoopScrollViewComponent(1)).RootUIComp.Get().SetUIActive(flag);
		if (flag)
		{
			RoleScrollView.RefreshByData(list2, keepContentPosition: false, () =>
			{
				RoleScrollView?.UnsafeGetGridProxy(0)?.SetToggleState(select: true, fireEvent: true);
			});
		}
	}

	private SpringManorRoleGridItem OnGridProxyCreate()
	{
		SpringManorRoleGridItem springManorRoleGridItem = new SpringManorRoleGridItem();
		springManorRoleGridItem.BindOnExtendToggleStateChanged(ToggleFunction);
		springManorRoleGridItem.BindOnCanExecuteChange(CanExecuteChange);
		return springManorRoleGridItem;
	}

	protected void ToggleFunction(MediumItemGridExtendCallback parameters)
	{
		RoleDataBase roleDataBase = parameters.Data as RoleDataBase;
		SelectedRoleId = roleDataBase.GetDataId();
		SpringManorRoleGridItem springManorRoleGridItem = parameters.MediumItemGrid as SpringManorRoleGridItem;
		RoleScrollView?.SelectGridProxy(springManorRoleGridItem.GridIndex);
		RefreshView();
	}

	protected bool CanExecuteChange(object data, bool isForceSelected, EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		return (int)state != 1;
	}
}

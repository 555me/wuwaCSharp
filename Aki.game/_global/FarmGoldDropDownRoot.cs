using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.FarmGold;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FarmGoldDropDownRoot : UiPanelBase
{
	private enum EComponents
	{
		RootToggle,
		RootText,
		SortToggle,
		ScrollView,
		TogItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowMaskButton_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FarmGoldDropDownRoot _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FarmGoldDropDownRoot farmGoldDropDownRoot = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (farmGoldDropDownRoot.MaskButton != null)
					{
						goto IL_009f;
					}
					farmGoldDropDownRoot.MaskButton = new DynamicMaskButton();
					farmGoldDropDownRoot.MaskButton.SetButtonFunction(farmGoldDropDownRoot.HideScroll);
					UniTask val = farmGoldDropDownRoot.MaskButton.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowMaskButton_003Ed__17>(ref val2, ref this);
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
				goto IL_009f;
				IL_009f:
				farmGoldDropDownRoot.MaskButton.SetAttachChildItem(farmGoldDropDownRoot.RootItem);
				farmGoldDropDownRoot.MaskButton.SetActive(visibility: true);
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

	private FarmGoldData? ActivityData;

	private FarmGoldLevelData? Data;

	private DynamicMaskButton? MaskButton;

	private GenericScrollViewNew<FarmGoldDropDownItem, FarmGoldDifficulty>? ScrollView;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickRootToggle));
		BtnBindInfo = list2;
	}

	private void OnClickRootToggle(EToggleState toggleState)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		bool bIsUIActive = ((ULGUIBehaviour)GetScrollViewWithScrollbar(3)).RootUIComp.Get().bIsUIActive;
		ChangeScrollActive(!bIsUIActive);
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
		Func<FarmGoldDropDownItem> gridProxyCreateFunction = InitDropDownItem;
		AActor owner = ((UActorComponent)GetItem(4)).GetOwner();
		ScrollView = new GenericScrollViewNew<FarmGoldDropDownItem, FarmGoldDifficulty>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		ChangeScrollActive(showView: false);
	}

	private FarmGoldDropDownItem InitDropDownItem()
	{
		FarmGoldDropDownItem farmGoldDropDownItem = new FarmGoldDropDownItem();
		farmGoldDropDownItem.SetActivityData(ActivityData);
		farmGoldDropDownItem.SetClickCallback(OnClickDropDownItem);
		return farmGoldDropDownItem;
	}

	private void OnClickDropDownItem(int diffcultId, int selectIndex)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (ScrollView.GetSelectedIndex() != selectIndex)
		{
			FarmGoldData? activityData = ActivityData;
			FarmGoldActivity config = Data.GetConfig();
			FarmGoldLevelData levelDataByIndex = activityData.GetLevelDataByIndex(config.SortId - 1);
			FarmGoldController.Instance.RequestSetDifficulty(ActivityData.Id, levelDataByIndex.GetInstId(), diffcultId);
			ChangeScrollActive(showView: false);
		}
	}

	public void SetActivityData(FarmGoldData data)
	{
		ActivityData = data;
	}

	public void RefreshLevelData(FarmGoldLevelData data)
	{
		Data = data;
		RefreshRootText();
		RefresDifficulScroll();
	}

	private void RefresDifficulScroll()
	{
		if (Data != null)
		{
			IReadOnlyList<FarmGoldDifficulty> farmGoldDifficultList = FarmGoldConfig.Instance.GetFarmGoldDifficultList(ActivityData.Id, Data.GetInstId());
			ScrollView.RefreshByData(farmGoldDifficultList);
			ScrollView.SelectGridProxy(Data.GetSelectDifficultIndex());
		}
	}

	private void RefreshRootText()
	{
		if (Data != null)
		{
			string difficultTogText = ActivityData.GetDifficultTogText(Data.GetSelectDifficult());
			GetText(1).SetText(difficultTogText, true);
		}
	}

	private void ChangeScrollActive(bool showView)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		ScrollView.SetActive(showView);
		SetToggleState(!showView);
		if (showView)
		{
			UniTaskExtensions.Forget(ShowMaskButton());
		}
		else
		{
			HideMaskButton();
		}
	}

	private void SetToggleState(bool foldView)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(foldView ? 1 : 0), false, false, false);
		}
	}

	private void HideScroll()
	{
		ChangeScrollActive(showView: false);
	}

	[AsyncStateMachine(typeof(_003CShowMaskButton_003Ed__17))]
	private UniTask ShowMaskButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowMaskButton_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowMaskButton_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HideMaskButton()
	{
		if (MaskButton != null)
		{
			MaskButton.ResetItemParent();
			MaskButton.SetActive(visibility: false);
		}
	}
}

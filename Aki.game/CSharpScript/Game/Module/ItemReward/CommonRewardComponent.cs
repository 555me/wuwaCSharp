using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

public class CommonRewardComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonRewardComponent _003C_003E4__this;

		public EUiViewName? viewName;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonRewardComponent commonRewardComponent = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01d7;
					}
					commonRewardComponent.ViewName = viewName;
					UUIItem itemForComponent = commonRewardComponent.UiAccessor.GetItemForComponent(commonRewardComponent.ChildType.RewardItemListItem);
					commonRewardComponent.RewardItemList = new RewardItemList();
					val2 = commonRewardComponent.RewardItemList.CreateThenShowByActorAsync(((UActorComponent)itemForComponent).GetOwner(), itemForComponent);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__13>(ref val, ref this);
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
				commonRewardComponent.LeftButton = new ButtonItem(commonRewardComponent.UiAccessor.GetItemForComponent(commonRewardComponent.ChildType.LeftButton));
				commonRewardComponent.RightButton = new ButtonItem(commonRewardComponent.UiAccessor.GetItemForComponent(commonRewardComponent.ChildType.RightButton));
				commonRewardComponent.LeftButton?.SetFunction(commonRewardComponent.OnClickLeftButton);
				commonRewardComponent.RightButton?.SetFunction(commonRewardComponent.OnClickRightButton);
				commonRewardComponent.MaskButton = commonRewardComponent.UiAccessor.GetButtonForComponent(commonRewardComponent.ChildType.MaskButton);
				UUIItem itemForComponent2 = commonRewardComponent.UiAccessor.GetItemForComponent(commonRewardComponent.ChildType.RewardItemLoopListItem);
				commonRewardComponent.RewardItemLoopList = new RewardItemLoopList();
				val2 = commonRewardComponent.RewardItemLoopList.CreateByActorAsync(((UActorComponent)itemForComponent2).GetOwner(), itemForComponent2);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__13>(ref val, ref this);
					return;
				}
				goto IL_01d7;
				IL_01d7:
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

	private const int MAXROWCNT = 2;

	private RewardData<ICommonRewardInfo>? RewardData;

	private RewardItemList? RewardItemList;

	private ButtonItem? LeftButton;

	private ButtonItem? RightButton;

	private UUIButtonComponent? MaskButton;

	private RewardItemLoopList? RewardItemLoopList;

	private readonly ICommonRewardComponentUiAccessor UiAccessor;

	private readonly ICommonRewardComponentChildType ChildType;

	private readonly ICommonRewardComponentCallbacks Callbacks;

	private EUiViewName? ViewName;

	private bool EventListenStatus;

	public CommonRewardComponent(ICommonRewardComponentUiAccessor uiAccessor, ICommonRewardComponentChildType childType, ICommonRewardComponentCallbacks? callbacks = null)
	{
		UiAccessor = uiAccessor;
		ChildType = childType;
		Callbacks = callbacks;
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__13))]
	public UniTask InitializeAsync(EUiViewName? viewName = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.viewName = viewName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void AddEventListener()
	{
		EventListenStatus = true;
		EventSystem.Instance.Add<IReadOnlyList<RewardItemData>>(EEventName.OnRefreshRewardViewItemList, OnRefreshRewardItemList);
		EventSystem.Instance.Add<EUiTabViewName, int?>(EEventName.ChangeChildView, OnChangeChildView);
	}

	public void RemoveEventListener()
	{
		if (EventListenStatus)
		{
			EventListenStatus = false;
			EventSystem.Instance.Remove(EEventName.OnRefreshRewardViewItemList, (Delegate)new Action<IReadOnlyList<RewardItemData>>(OnRefreshRewardItemList));
			EventSystem.Instance.Remove(EEventName.ChangeChildView, (Delegate)new Action<EUiTabViewName, int?>(OnChangeChildView));
		}
	}

	public void Refresh(RewardData<ICommonRewardInfo> rewardData)
	{
		RewardData = rewardData;
		if (RefreshTitleVisible())
		{
			RefreshTitle();
		}
		if (RefreshContinueTextVisible())
		{
			RefreshContinueText();
		}
		if (RefreshItemListVisible())
		{
			RefreshItemList();
		}
		RefreshButton(rewardData);
	}

	public RewardData<ICommonRewardInfo>? GetRewardData()
	{
		return RewardData;
	}

	public ICommonRewardInfo? GetRewardInfo()
	{
		return RewardData?.GetRewardInfo();
	}

	public bool HasButtons()
	{
		ICommonRewardInfo commonRewardInfo = RewardData?.GetRewardInfo();
		if (commonRewardInfo != null && commonRewardInfo.LeftBtnTextId != null && commonRewardInfo != null && commonRewardInfo.RightBtnTextId != null)
		{
			return true;
		}
		return false;
	}

	public void HandleCloseCallback()
	{
		((RewardData?.GetRewardInfo())?.OnCloseCallback)?.Invoke();
	}

	public void Destroy()
	{
		RemoveEventListener();
		RewardItemLoopList = null;
		RewardItemList = null;
		LeftButton = null;
		RightButton = null;
		RewardData = null;
		ViewName = null;
	}

	private bool RefreshTitleVisible()
	{
		bool flag = !StringUtils.IsEmpty(RewardData.GetRewardInfo().Title);
		UiAccessor.GetItemForComponent(ChildType.TitlePanelItem).SetUIActive(flag);
		return flag;
	}

	private void RefreshTitle()
	{
		string title = RewardData.GetRewardInfo().Title;
		if (!StringUtils.IsEmpty(title))
		{
			UUIText textForComponent = UiAccessor.GetTextForComponent(ChildType.TitleText);
			LguiUtil.Instance.SetLocalTextNew(textForComponent, title);
		}
	}

	private bool RefreshContinueTextVisible()
	{
		ICommonRewardInfo rewardInfo = RewardData.GetRewardInfo();
		bool flag = !StringUtils.IsEmpty(rewardInfo.ContinueText) && rewardInfo.LeftBtnTextId == null && rewardInfo.RightBtnTextId == null;
		UiAccessor.GetItemForComponent(ChildType.ContinueText).SetUIActive(flag);
		return flag;
	}

	private void RefreshContinueText()
	{
		string continueText = RewardData.GetRewardInfo().ContinueText;
		if (!StringUtils.IsEmpty(continueText))
		{
			UUIText textForComponent = UiAccessor.GetTextForComponent(ChildType.ContinueText);
			LguiUtil.Instance.SetLocalTextNew(textForComponent, continueText);
		}
	}

	private bool RefreshItemListVisible()
	{
		bool isItemVisible = RewardData.GetRewardInfo().IsItemVisible;
		List<RewardItemData> itemList = RewardData.GetItemList();
		bool flag = isItemVisible && itemList != null && itemList != null && itemList.Count > 0;
		if (RewardItemList.GetActive() != flag)
		{
			RewardItemList.SetActive(flag);
		}
		return flag;
	}

	private int CalcMaxCountPerRow()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		float x = UiAccessor.GetGridLayoutForComponent(ChildType.ListContentItem).GetCellSize().X;
		return (int)Math.Floor(((ULGUIBehaviour)UiAccessor.GetGridLayoutForComponent(ChildType.ListContentItem)).RootUIComp.Get().GetWidth() / x) * 2;
	}

	private void RefreshItemList()
	{
		if (RewardData != null && RewardItemList != null && RewardItemLoopList != null)
		{
			if (RewardData.GetItemList().Count < CalcMaxCountPerRow())
			{
				RewardItemList.Show();
				RewardItemLoopList.Hide();
				RewardItemList.Refresh(RewardData.GetItemList(), RewardData.GetRewardInfo().TipsCanSkip ?? true);
			}
			else
			{
				RewardItemList.Hide();
				RewardItemLoopList.Show();
				RewardItemLoopList.Refresh(RewardData.GetItemList(), RewardData.GetRewardInfo().TipsCanSkip ?? true);
			}
		}
	}

	private void RefreshButton(RewardData<ICommonRewardInfo> rewardData)
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		ICommonRewardInfo rewardInfo = rewardData.GetRewardInfo();
		if (!string.IsNullOrEmpty(rewardInfo?.LeftBtnTextId))
		{
			LeftButton?.SetShowText(rewardInfo.LeftBtnTextId);
			LeftButton?.SetUiActive(visibility: true);
		}
		else
		{
			LeftButton?.SetUiActive(visibility: false);
		}
		if (!string.IsNullOrEmpty(rewardInfo?.RightBtnTextId))
		{
			RightButton?.SetShowText(rewardInfo.RightBtnTextId);
			RightButton?.SetUiActive(visibility: true);
		}
		else
		{
			RightButton?.SetUiActive(visibility: false);
		}
		if (rewardInfo != null && rewardInfo.DisableMaskClose == true)
		{
			UUIButtonComponent? maskButton = MaskButton;
			if (maskButton != null)
			{
				((ULGUIBehaviour)maskButton).RootUIComp.Get().SetUIActive(false);
			}
		}
		else
		{
			UUIButtonComponent? maskButton2 = MaskButton;
			if (maskButton2 != null)
			{
				((ULGUIBehaviour)maskButton2).RootUIComp.Get().SetUIActive(true);
			}
		}
	}

	private void OnRefreshRewardItemList(IReadOnlyList<RewardItemData> itemList)
	{
		if (RefreshItemListVisible())
		{
			RefreshItemList();
		}
	}

	public void OnRefreshRewardView(IRewardDataInterface rewardData)
	{
		if (!(rewardData is RewardData<ICommonRewardInfo> rewardData2))
		{
			return;
		}
		ICommonRewardInfo rewardInfo = rewardData2.GetRewardInfo();
		if (rewardInfo.Type != ERewardInfoType.Common)
		{
			return;
		}
		if (ViewName.HasValue)
		{
			EUiViewName viewName = rewardInfo.ViewName;
			EUiViewName? viewName2 = ViewName;
			if (viewName != viewName2)
			{
				return;
			}
		}
		if (Callbacks != null)
		{
			Callbacks.OnRefreshView();
		}
		Refresh(rewardData2);
	}

	private void OnChangeChildView(EUiTabViewName eUiTabViewName, int? o)
	{
		OnClickMaskButton();
	}

	public void OnClickMaskButton()
	{
		ICommonRewardInfo commonRewardInfo = RewardData?.GetRewardInfo();
		if ((commonRewardInfo == null || commonRewardInfo.DisableMaskClose != true) && !HasButtons() && Callbacks != null)
		{
			Callbacks.OnCloseView();
		}
	}

	private void OnClickLeftButton(int _)
	{
		(RewardData?.GetRewardInfo())?.LeftAction?.Invoke();
		if (Callbacks != null)
		{
			Callbacks.OnCloseView();
		}
	}

	private void OnClickRightButton(int _)
	{
		(RewardData?.GetRewardInfo())?.RightAction?.Invoke();
		if (Callbacks != null)
		{
			Callbacks.OnCloseView();
		}
	}
}

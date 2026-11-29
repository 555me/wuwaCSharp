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

public class CompositeRewardView : UiTickViewBase
{
	private class EChildType
	{
		public const int MaskButton = 0;

		public const int TitleText = 1;

		public const int TitleTexture = 2;

		public const int TitleBgTexture = 3;

		public const int TitlePanelItem = 4;

		public const int RewardItemListItem = 5;

		public const int RewardProgressBarItem = 6;

		public const int ContinueText = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CompositeRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CompositeRewardView compositeRewardView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					compositeRewardView.RewardItemList = new RewardItemList();
					UUIItem item = compositeRewardView.GetItem(5);
					UniTask val = compositeRewardView.RewardItemList.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner(), item);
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
				compositeRewardView.RewardProgressBar = new RewardProgressBar(((UActorComponent)compositeRewardView.GetItem(6)).GetOwner());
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

	private RewardData<ICompositeRewardInfo>? RewardData;

	private RewardItemList? RewardItemList;

	private RewardProgressBar? RewardProgressBar;

	public CompositeRewardView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedMaskButton));
		BtnBindInfo = list2;
	}

	private void OnClickedMaskButton()
	{
		UiManager.Instance.CloseView(EUiViewName.CompositeRewardView);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<IReadOnlyList<RewardItemData>>(EEventName.OnRefreshRewardViewItemList, OnRefreshRewardItemList);
		EventSystem.Instance.Add(EEventName.OnRefreshRewardProgressBar, (Action)OnRefreshRewardProgressBar);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshRewardViewItemList, (Delegate)new Action<IReadOnlyList<RewardItemData>>(OnRefreshRewardItemList));
		EventSystem.Instance.Remove(EEventName.OnRefreshRewardProgressBar, (Action)OnRefreshRewardProgressBar);
	}

	private void OnRefreshRewardItemList(IReadOnlyList<RewardItemData> itemList)
	{
		if (RefreshItemListVisible())
		{
			RefreshItemList();
		}
	}

	private void OnRefreshRewardProgressBar()
	{
		if (RefreshProgressVisible())
		{
			RefreshProgressBar();
		}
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
		RewardData = OpenParam as RewardData<ICompositeRewardInfo>;
		if (RefreshTitleVisible())
		{
			RefreshTitle();
		}
		if (RefreshTitleTextureVisible())
		{
			RefreshTitleTexture();
		}
		if (RefreshContinueTextVisible())
		{
			RefreshContinueText();
		}
		if (RefreshItemListVisible())
		{
			RefreshItemList();
		}
		if (RefreshProgressVisible())
		{
			RefreshProgressBar();
		}
		string audioId = RewardData.GetRewardInfo().AudioId;
		ItemRewardController.Instance.PlayAudio(audioId);
	}

	protected override void OnAfterShow()
	{
		if (RewardData.GetRewardInfo().IsSuccess)
		{
			UiViewSequence.PlaySequence("Success", blockClick: true);
		}
		else
		{
			UiViewSequence.PlaySequence("Fail", blockClick: true);
		}
		EventSystem.Instance.Emit(EEventName.OnShowRewardView);
	}

	protected override void OnBeforeDestroy()
	{
		RewardProgressBar = null;
		RewardData = null;
		ItemRewardModel.Instance.ClearCurrentRewardData();
	}

	protected override void OnTick(float delta)
	{
		RewardProgressBar.Tick(delta);
	}

	private bool RefreshTitleVisible()
	{
		bool flag = !StringUtils.IsEmpty(RewardData.GetRewardInfo().Title);
		GetItem(4).SetUIActive(flag);
		return flag;
	}

	private void RefreshTitle()
	{
		string title = RewardData.GetRewardInfo().Title;
		if (!StringUtils.IsEmpty(title))
		{
			UUIText text = GetText(1);
			LguiUtil.Instance.SetLocalTextNew(text, title);
		}
	}

	private bool RefreshTitleTextureVisible()
	{
		bool flag = !StringUtils.IsEmpty(RewardData.GetRewardInfo().TitleIconPath);
		UUITexture texture = GetTexture(2);
		UUITexture? texture2 = GetTexture(3);
		((UUIItem)texture).SetUIActive(flag);
		((UUIItem)texture2).SetUIActive(flag);
		return flag;
	}

	private void RefreshTitleTexture()
	{
		string titleIconPath = RewardData.GetRewardInfo().TitleIconPath;
		if (!StringUtils.IsEmpty(titleIconPath))
		{
			UUITexture titleTexture = GetTexture(2);
			((UUIItem)titleTexture).SetUIActive(false);
			SetTextureByPath(titleIconPath, titleTexture, null, (bool _) =>
			{
				((UUIItem)titleTexture).SetUIActive(true);
			});
		}
	}

	private bool RefreshContinueTextVisible()
	{
		bool flag = !StringUtils.IsEmpty(RewardData.GetRewardInfo().ContinueText);
		GetItem(7).SetUIActive(flag);
		return flag;
	}

	private void RefreshContinueText()
	{
		string continueText = RewardData.GetRewardInfo().ContinueText;
		if (!StringUtils.IsEmpty(continueText))
		{
			UUIText text = GetText(7);
			LguiUtil.Instance.SetLocalTextNew(text, continueText);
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

	private void RefreshItemList()
	{
		RewardItemList.Refresh(RewardData.GetItemList());
	}

	private bool RefreshProgressVisible()
	{
		ICompositeRewardInfo rewardInfo = RewardData.GetRewardInfo();
		IExtendRewardInfo? extendRewardInfo = RewardData.GetExtendRewardInfo();
		bool isProgressVisible = rewardInfo.IsProgressVisible;
		List<IRewardProgress> progressQueue = extendRewardInfo.ProgressQueue;
		bool flag = isProgressVisible && progressQueue != null && progressQueue != null && progressQueue.Count > 0;
		RewardProgressBar.SetActive(flag);
		return flag;
	}

	private void RefreshProgressBar()
	{
		ICompositeRewardInfo rewardInfo = RewardData.GetRewardInfo();
		List<IRewardProgress> progressQueue = RewardData.GetExtendRewardInfo().ProgressQueue;
		if (progressQueue != null && progressQueue.Count != 0)
		{
			RewardProgressBar.Refresh(rewardInfo.ProgressBarTitle, progressQueue, rewardInfo.ProgressBarAnimationTime);
		}
	}
}

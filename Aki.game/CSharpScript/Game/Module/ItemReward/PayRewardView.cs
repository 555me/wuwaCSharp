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

public class PayRewardView : UiViewBase, ICommonRewardComponentUiAccessor, ICommonRewardComponentChildType, ICommonRewardComponentCallbacks
{
	private class EChildType
	{
		public const int MaskButton = 0;

		public const int TitleText = 1;

		public const int TitlePanelItem = 2;

		public const int RewardItemListItem = 3;

		public const int ContinueText = 4;

		public const int LeftButton = 5;

		public const int RightButton = 6;

		public const int RewardItemLoopListItem = 7;

		public const int ListContentItem = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PayRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PayRewardView payRewardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007c;
				}
				if (payRewardView.CommonRewardComponent != null)
				{
					UniTask val2 = payRewardView.CommonRewardComponent.InitializeAsync(EUiViewName.PayRewardView);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__31>(ref val, ref this);
						return;
					}
					goto IL_007c;
				}
				goto end_IL_000e;
				IL_007c:
				val.GetResult();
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
	private struct _003COnCreateAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PayRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PayRewardView payRewardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					payRewardView.CommonRewardComponent = new CommonRewardComponent(payRewardView, payRewardView, payRewardView);
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__30>(ref val, ref this);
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

	private CommonRewardComponent? CommonRewardComponent;

	public int TitleText => 1;

	public int TitlePanelItem => 2;

	public int RewardItemListItem => 3;

	public int ContinueText => 4;

	public int LeftButton => 5;

	public int RightButton => 6;

	public int RewardItemLoopListItem => 7;

	public int ListContentItem => 8;

	public int MaskButton => 0;

	public UUIItem? GetItemForComponent(int childType)
	{
		return GetItem(childType);
	}

	public UUIText? GetTextForComponent(int childType)
	{
		return GetText(childType);
	}

	public UUIGridLayout? GetGridLayoutForComponent(int childType)
	{
		return GetGridLayout(childType);
	}

	public UUIButtonComponent? GetButtonForComponent(int childType)
	{
		return GetButton(childType);
	}

	void ICommonRewardComponentCallbacks.OnCloseView()
	{
		OnCloseView();
	}

	void ICommonRewardComponentCallbacks.OnRefreshView()
	{
		OnRefreshView();
	}

	public PayRewardView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIGridLayout));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedMaskButton));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		CommonRewardComponent?.AddEventListener();
	}

	protected override void OnRemoveEventListener()
	{
		CommonRewardComponent?.RemoveEventListener();
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__30))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__31))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RewardData<ICommonRewardInfo> rewardData = PickLastRewardData();
		if (rewardData != null)
		{
			RefreshDisplay(rewardData);
		}
	}

	private void RefreshDisplay(RewardData<ICommonRewardInfo> rewardData)
	{
		CommonRewardComponent?.OnRefreshRewardView(rewardData);
		string audioId = rewardData.GetRewardInfo().AudioId;
		ItemRewardController.Instance.PlayAudio(audioId);
	}

	protected override void OnAfterPlayStartSequence()
	{
		UiViewSequence.PlaySequence("Switch");
	}

	protected override void OnAfterShow()
	{
		EventSystem.Instance.Emit(EEventName.OnShowRewardView);
	}

	protected override void OnBeforePlayCloseSequence()
	{
		UiViewSequence.StopSequenceByKey("Switch");
	}

	protected override void OnBeforeDestroy()
	{
		CommonRewardComponent?.HandleCloseCallback();
		CommonRewardComponent?.Destroy();
		CommonRewardComponent = null;
		EventSystem.Instance.Emit(EEventName.OnCloseRewardView);
		ItemRewardModel.Instance.ClearCurrentRewardData();
	}

	private void OnCloseView()
	{
		RewardData<ICommonRewardInfo> rewardData = PickLastRewardData();
		if (rewardData == null)
		{
			UiInteractLogReport.ReportSpaceKeyInteract(EUiInteractSpaceKeyType.Reward);
			CloseMe();
		}
		else
		{
			RefreshDisplay(rewardData);
		}
	}

	private void OnRefreshView()
	{
		UiViewSequence?.PlaySequencePurely("Start01", blockClick: true);
	}

	private void OnClickedMaskButton()
	{
		CommonRewardComponent?.OnClickMaskButton();
	}

	private RewardData<ICommonRewardInfo>? PickLastRewardData()
	{
		List<RewardData<ICommonRewardInfo>> cacheCommonRewardDataList = ItemRewardModel.Instance.CacheCommonRewardDataList;
		if (cacheCommonRewardDataList.Count > 0)
		{
			RewardData<ICommonRewardInfo> rewardData = cacheCommonRewardDataList[0];
			cacheCommonRewardDataList.RemoveAt(0);
			if (rewardData != null)
			{
				return rewardData;
			}
		}
		return null;
	}
}

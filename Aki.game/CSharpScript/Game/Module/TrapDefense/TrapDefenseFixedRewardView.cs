using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseFixedRewardView(UiViewInfo info) : UiViewBase(info)
{
	private class EChildType
	{
		public const int ItemCaption = 0;

		public const int ScrollReward = 1;

		public const int ItemReward = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseFixedRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseFixedRewardView trapDefenseFixedRewardView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)trapDefenseFixedRewardView).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
				trapDefenseFixedRewardView.PopupCaption = new PopupCaptionItem(trapDefenseFixedRewardView.GetItem(0));
				trapDefenseFixedRewardView.PopupCaption.SetCloseCallBack(trapDefenseFixedRewardView.OnBtnClose);
				trapDefenseFixedRewardView.PopupCaption.SetHelpBtnActive(state: true);
				trapDefenseFixedRewardView.PopupCaption.SetHelpCallBack(trapDefenseFixedRewardView.OnBtnHelp);
				UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = trapDefenseFixedRewardView.GetScrollViewWithScrollbar(1);
				AActor owner = ((UActorComponent)trapDefenseFixedRewardView.GetItem(2)).GetOwner();
				AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
				trapDefenseFixedRewardView.ScrollFixedReward = new GenericScrollViewNew<TrapDefenseRewardItem, TrapDefenseRewardItemData>(scrollViewWithScrollbar, trapDefenseFixedRewardView.CreateItemReward, gridActor);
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

	public TrapDefenseFixedRewardViewModel ViewModel = TrapDefenseModel.Instance.ViewModelFixedReward;

	public PopupCaptionItem PopupCaption;

	public GenericScrollViewNew<TrapDefenseRewardItem, TrapDefenseRewardItemData> ScrollFixedReward;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UpdateData();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.TrapDefenseRewardUpdate, (Action)EventTrapDefenseRewardUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.TrapDefenseRewardUpdate, (Action)EventTrapDefenseRewardUpdate);
	}

	protected override void OnBeforeShow()
	{
	}

	protected override void OnBeforeDestroy()
	{
	}

	public void OnBtnHelp()
	{
		int helpIdFixedReward = TrapDefenseConfig.Instance.GetHelpIdFixedReward();
		HelpController.Instance.OpenHelpById(helpIdFixedReward);
	}

	public void OnBtnClose()
	{
		CloseMe();
	}

	public TrapDefenseRewardItem CreateItemReward()
	{
		return new TrapDefenseRewardItem
		{
			OnClaimRewardCallback = OnClaimReward
		};
	}

	public void UpdateData()
	{
		ScrollFixedReward.RefreshByData(ViewModel.GetFixedRewardDataList(), null, playGridAnim: true);
	}

	public void EventTrapDefenseRewardUpdate()
	{
		UpdateData();
	}

	private void OnClaimReward(TrapDefenseRewardItemData _)
	{
		TrapDefenseModel.Instance.RewardData.RequestFixedReward();
	}
}

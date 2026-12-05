using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Activity;

public class KurotatoNormalRewardView(UiViewInfo info) : UiViewBase(info)
{
	private enum EComponents
	{
		Caption,
		QuestScroll,
		QuestItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoNormalRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoNormalRewardView kurotatoNormalRewardView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					kurotatoNormalRewardView.CaptionItem = new PopupCaptionItem();
					UniTask val = UniTask.WhenAll(new UniTask[1] { kurotatoNormalRewardView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)kurotatoNormalRewardView.GetItem(0)).GetOwner()) });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				kurotatoNormalRewardView.CaptionItem.SetCloseCallBack(kurotatoNormalRewardView.OnCloseClick);
				kurotatoNormalRewardView.InitQuestScroll();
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

	private GenericLayout<KurotatoRewardItem, KurotatoRewardItemData>? QuestScroll;

	private readonly EKurotatoRewardStatus[] StatusOrder = new EKurotatoRewardStatus[3]
	{
		EKurotatoRewardStatus.CanReceive,
		EKurotatoRewardStatus.Doing,
		EKurotatoRewardStatus.Taken
	};

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshKurotatoNormalRewardData, (Action)RefreshView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshKurotatoNormalRewardData, (Action)RefreshView);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
	}

	private void InitQuestScroll()
	{
		QuestScroll = new GenericLayout<KurotatoRewardItem, KurotatoRewardItemData>((UUILayoutBase)(object)GetVerticalLayout(1), CreateQuestItem);
	}

	private void RefreshQuestScroll()
	{
		List<KurotatoNormalRewardItemData> normalRewardDataList = KurotatoActivityController.Instance.GetActivityData().GetNormalRewardDataList();
		normalRewardDataList.Sort((KurotatoNormalRewardItemData a, KurotatoNormalRewardItemData b) => Array.IndexOf(StatusOrder, a.Status) - Array.IndexOf(StatusOrder, b.Status));
		QuestScroll?.RefreshByData(normalRewardDataList, null, playGridAnim: true);
	}

	private KurotatoRewardItem CreateQuestItem()
	{
		KurotatoRewardItem kurotatoRewardItem = new KurotatoRewardItem();
		kurotatoRewardItem.SetReceiveClickCallback(OnClickTaskReceive);
		return kurotatoRewardItem;
	}

	private void OnClickTaskReceive()
	{
		List<int> normalRewardCanClaimableIdList = KurotatoActivityController.Instance.GetActivityData().GetNormalRewardCanClaimableIdList();
		if (normalRewardCanClaimableIdList.Count > 0)
		{
			KurotatoActivityController.Instance.RequestNormalReward(normalRewardCanClaimableIdList);
		}
	}

	private void RefreshView()
	{
		RefreshQuestScroll();
	}

	private void OnCloseClick()
	{
		CloseMe();
	}
}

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

public class TrapDefenseRewardView : UiTickViewBase
{
	private class EComponentDefine
	{
		public const int ItemCaption = 0;

		public const int LayoutTabs = 1;

		public const int ItemTab = 2;

		public const int TextTime = 3;

		public const int LayoutRewards = 4;

		public const int ItemReward = 5;

		public const int ItemSpecialReward = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseRewardView CS_0024_003C_003E8__locals9 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals9.LayoutRewards = new GenericScrollViewNew<TrapDefenseRewardItem, TrapDefenseRewardItemData>(CS_0024_003C_003E8__locals9.GetScrollViewWithScrollbar(4), () => new TrapDefenseRewardItem
					{
						OnClaimRewardCallback = CS_0024_003C_003E8__locals9.OnClaimReward
					});
					CS_0024_003C_003E8__locals9.SpecialRewardItem = new TrapDefenseSpecialRewardItem();
					list.Add(CS_0024_003C_003E8__locals9.SpecialRewardItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals9.GetItem(6)).GetOwner()));
					CS_0024_003C_003E8__locals9.LayoutTabs = new GenericLayout<TrapDefenseRewardTabItem, TrapDefenseRewardTabData>((UUILayoutBase)(object)CS_0024_003C_003E8__locals9.GetVerticalLayout(1), () => new TrapDefenseRewardTabItem());
					list.Add(CS_0024_003C_003E8__locals9.LayoutTabs.RefreshByDataAsync(TrapDefenseModel.Instance.ViewModelReward.GetRewardTypeDataList(), playGridAnim: true));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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

	private GenericLayout<TrapDefenseRewardTabItem, TrapDefenseRewardTabData> LayoutTabs;

	private PopupCaptionItem CaptionItem;

	private GenericScrollViewNew<TrapDefenseRewardItem, TrapDefenseRewardItemData> LayoutRewards;

	private TrapDefenseSpecialRewardItem SpecialRewardItem;

	private bool HasStartAnimPlayed;

	public TrapDefenseRewardView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnStart()
	{
		TrapDefenseModel.Instance.ViewModelReward.RegisterOnSelectRewardTypeChange(OnSelectedTypeChange);
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(() =>
		{
			CloseMe();
		});
		CaptionItem.SetHelpCallBack(() =>
		{
			int helpIdFixedReward = TrapDefenseConfig.Instance.GetHelpIdFixedReward();
			HelpController.Instance.OpenHelpById(helpIdFixedReward);
		});
		SpecialRewardItem.Refresh(TrapDefenseModel.Instance.RewardData.SpecialRewardData);
		LayoutTabs.SelectGridProxy(0);
		HasStartAnimPlayed = true;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.TrapDefenseRewardUpdate, (Action)OnRewardUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.TrapDefenseRewardUpdate, (Action)OnRewardUpdate);
	}

	protected override void OnTick(float deltaTime)
	{
		string limitRewardRemainTimeStr = TrapDefenseModel.Instance.RewardData.GetLimitRewardRemainTimeStr();
		GetText(3).SetText(limitRewardRemainTimeStr, true);
	}

	protected override void OnBeforeDestroy()
	{
		TrapDefenseModel.Instance.ViewModelReward.UnregisterOnSelectRewardTypeChange(OnSelectedTypeChange);
		TrapDefenseModel.Instance.ViewModelReward.Clear();
	}

	private void OnSelectedTypeChange(ETrapDefenseRewardType type)
	{
		if (HasStartAnimPlayed)
		{
			LayoutRewards.GetGenericLayout().GetUiAnimController().StartTime = 0f;
		}
		LayoutRewards.RefreshByData(TrapDefenseModel.Instance.RewardData.GetRewardListByType(type), null, playGridAnim: true);
	}

	private void OnRewardUpdate()
	{
		ETrapDefenseRewardType curSelectRewardType = TrapDefenseModel.Instance.ViewModelReward.CurSelectRewardType;
		List<TrapDefenseRewardItemData> rewardListByType = TrapDefenseModel.Instance.RewardData.GetRewardListByType(curSelectRewardType);
		LayoutTabs.RefreshByData(TrapDefenseModel.Instance.ViewModelReward.GetRewardTypeDataList());
		LayoutRewards.RefreshByData(rewardListByType);
		SpecialRewardItem.Refresh(TrapDefenseModel.Instance.RewardData.SpecialRewardData);
	}

	private void OnClaimReward(TrapDefenseRewardItemData data)
	{
		TrapDefenseModel.Instance.RewardData.RequestClaimRewardByType(data.Type);
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MoonSignIn;

public class MoonSignInRewardView : UiViewBase
{
	private class EComponentDefine
	{
		public const int CaptionItem = 0;

		public const int RewardScrollView = 1;

		public const int RewardContentItem = 2;

		public const int RewardItem = 3;

		public const int MoonGrandRewardTitleText = 4;

		public const int MoonGrandRewardDesText = 5;

		public const int MoonGrandRewardScrollView = 6;

		public const int MoonGrandRewardContentItem = 7;

		public const int MoonGrandRewardItem = 8;

		public const int RewardBtn = 9;

		public const int UnFinishItem = 10;

		public const int ObtainedItem = 11;

		public const int LeftButton = 12;

		public const int RightButton = 13;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoonSignInRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoonSignInRewardView CS_0024_003C_003E8__locals7 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					UUIItem item = CS_0024_003C_003E8__locals7.GetItem(0);
					CS_0024_003C_003E8__locals7.CaptionItem = new PopupCaptionItem();
					list.Add(CS_0024_003C_003E8__locals7.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					int? num2 = MoonSignInController.Instance.GetData()?.UseItemId;
					if (num2.HasValue)
					{
						list.Add(CS_0024_003C_003E8__locals7.CaptionItem.SetCurrencyItemList(new int[1] { num2.Value }));
					}
					CS_0024_003C_003E8__locals7.CaptionItem.SetCurrencyItemVisible(bVisible: true);
					CS_0024_003C_003E8__locals7.CaptionItem.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals7.CloseMe();
					});
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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

	private PopupCaptionItem CaptionItem;

	private GenericScrollViewNew<NormalRewardItem, int> NormalRewardGenericScrollView;

	private GenericScrollViewNew<RewardItem, IRewardItemData> GrandRewardGenericScrollView;

	public MoonSignInRewardView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action(OnClickRewardBtn));
		BtnBindInfo = list2;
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

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.MoonSignRewardRefresh, (Action)MoonSignRewardRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.MoonSignRewardRefresh, (Action)MoonSignRewardRefresh);
	}

	protected override void OnStart()
	{
		NormalRewardGenericScrollView = new GenericScrollViewNew<NormalRewardItem, int>(GetScrollViewWithScrollbar(1), InitGridItem);
		GrandRewardGenericScrollView = new GenericScrollViewNew<RewardItem, IRewardItemData>(GetScrollViewWithScrollbar(6), InitGrandRewardGridItem);
		GetItem(12).SetUIActive(false);
		GetItem(13).SetUIActive(true);
		NormalRewardGenericScrollView.BindScrollValueChange((FVector2D progress) =>
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			GetItem(12).SetUIActive(progress.X < 1f);
			GetItem(13).SetUIActive(progress.X > 0f);
		});
	}

	protected override void OnBeforeShow()
	{
		MoonSignRewardRefresh();
	}

	private void RefreshGrandRewardScrollView()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		MoonSignInData data = MoonSignInController.Instance.GetData();
		if (data == null)
		{
			return;
		}
		Nullable moonSignReward = MoonSignInConfig.Instance.GetMoonSignReward(data.Id);
		if (!moonSignReward.HasValue)
		{
			return;
		}
		RewardConfig instance = RewardConfig.Instance;
		MoonPhaseReward value = moonSignReward.Value;
		List<TItem> dropPackagePreviewItemList = instance.GetDropPackagePreviewItemList(value.Reward);
		bool moonGrandReward = data.MoonGrandReward;
		List<IRewardItemData> list = new List<IRewardItemData>();
		foreach (TItem item2 in dropPackagePreviewItemList)
		{
			RewardItemDataImpl item = new RewardItemDataImpl
			{
				ItemData = item2,
				HaveFinish = moonGrandReward
			};
			list.Add(item);
		}
		GrandRewardGenericScrollView.RefreshByData(list);
	}

	private NormalRewardItem InitGridItem()
	{
		return new NormalRewardItem();
	}

	private RewardItem InitGrandRewardGridItem()
	{
		return new RewardItem();
	}

	private void MoonSignRewardRefresh()
	{
		NormalRewardGenericScrollView?.RefreshByData(MoonSignInController.Instance.GetData()?.GetMoonNormalRewardData() ?? new List<int>());
		RefreshGrandRewardScrollView();
		RefreshBtnState();
		RefreshDesText();
	}

	private void RefreshDesText()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		MoonSignInData data = MoonSignInController.Instance.GetData();
		if (data != null)
		{
			Nullable moonSignReward = MoonSignInConfig.Instance.GetMoonSignReward(data.Id);
			if (moonSignReward.HasValue)
			{
				int count = data.HaveSelectMoonPhaseSelectList.Count;
				MoonPhaseReward value = moonSignReward.Value;
				int needMoonNum = value.NeedMoonNum;
				LguiUtil.Instance.SetLocalTextNew(GetText(5), "MoonSignInGrandRewardDes", new _003C_003Ez__ReadOnlyArray<object>(new object[3]
				{
					needMoonNum.ToString(),
					count.ToString(),
					needMoonNum.ToString()
				}));
			}
		}
	}

	private void RefreshBtnState()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		MoonSignInData data = MoonSignInController.Instance.GetData();
		if (data != null)
		{
			bool moonGrandReward = data.MoonGrandReward;
			bool canGetMoonGrandReward = data.GetCanGetMoonGrandReward();
			GetItem(11).SetUIActive(moonGrandReward);
			GetItem(10).SetUIActive(!moonGrandReward && !canGetMoonGrandReward);
			((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(!moonGrandReward & canGetMoonGrandReward);
		}
	}

	private void OnClickRewardBtn()
	{
		MoonSignInData data = MoonSignInController.Instance.GetData();
		if (data != null && data.GetCanGetMoonGrandReward())
		{
			MoonSignInController.Instance.MoonPhaseRewardRequest(data.Id);
		}
	}
}

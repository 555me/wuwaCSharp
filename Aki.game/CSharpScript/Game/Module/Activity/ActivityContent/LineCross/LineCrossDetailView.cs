using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.LineCross;

public class LineCrossDetailView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponent
	{
		public const int CaptionItem = 0;

		public const int DifficultItem1 = 1;

		public const int DifficultItem2 = 2;

		public const int DifficultItem3 = 3;

		public const int NumText = 4;

		public const int TitleText = 5;

		public const int DescText = 6;

		public const int RewardLayout = 7;

		public const int RewardItem = 8;

		public const int Btn = 9;

		public const int ClawItem = 10;

		public const int DifficultDesc = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LineCrossDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LineCrossDetailView CS_0024_003C_003E8__locals20 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals20.CaptionItem = new PopupCaptionItem(CS_0024_003C_003E8__locals20.GetItem(0));
					CS_0024_003C_003E8__locals20.CaptionItem?.SetCloseCallBack(CS_0024_003C_003E8__locals20.OnCloseBtnClick);
					CS_0024_003C_003E8__locals20.CaptionItem.SetTitle(ConfigMultiTextLang.GetLocalTextNew("LineCrossDetailTitle", (string)null) ?? "");
					CS_0024_003C_003E8__locals20.CaptionItem.SetHelpBtnActive(state: true);
					CS_0024_003C_003E8__locals20.CaptionItem.SetCloseCallBack(CS_0024_003C_003E8__locals20.OnCloseBtnClick);
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals20.RewardLayout = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(CS_0024_003C_003E8__locals20.GetScrollViewWithScrollbar(7), () => new CommonItemSmallItemGrid
					{
						ShowReceivedCallBack = (TItem _) => CS_0024_003C_003E8__locals20.LineCrossDetailViewModel?.GetCurrentChallengeFinishRewardState() ?? false
					});
					DifficultLineCrossItem difficultLineCrossItem = new DifficultLineCrossItem();
					UUIItem? item = CS_0024_003C_003E8__locals20.GetItem(1);
					list.Add(difficultLineCrossItem.CreateByActorAsync((item != null) ? ((UActorComponent)item).GetOwner() : null));
					CS_0024_003C_003E8__locals20.LineCrossItemList.Add(difficultLineCrossItem);
					DifficultLineCrossItem difficultLineCrossItem2 = new DifficultLineCrossItem();
					UUIItem? item2 = CS_0024_003C_003E8__locals20.GetItem(2);
					list.Add(difficultLineCrossItem2.CreateByActorAsync((item2 != null) ? ((UActorComponent)item2).GetOwner() : null));
					CS_0024_003C_003E8__locals20.LineCrossItemList.Add(difficultLineCrossItem2);
					DifficultLineCrossItem difficultLineCrossItem3 = new DifficultLineCrossItem();
					UUIItem? item3 = CS_0024_003C_003E8__locals20.GetItem(3);
					list.Add(difficultLineCrossItem3.CreateByActorAsync((item3 != null) ? ((UActorComponent)item3).GetOwner() : null));
					CS_0024_003C_003E8__locals20.LineCrossItemList.Add(difficultLineCrossItem3);
					CS_0024_003C_003E8__locals20.LineCrossClawItem = new LineCrossClawItem();
					LineCrossClawItem? lineCrossClawItem = CS_0024_003C_003E8__locals20.LineCrossClawItem;
					UUIItem? item4 = CS_0024_003C_003E8__locals20.GetItem(10);
					list.Add(lineCrossClawItem.CreateThenShowByActorAsync((item4 != null) ? ((UActorComponent)item4).GetOwner() : null));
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

	private readonly List<DifficultLineCrossItem> LineCrossItemList = new List<DifficultLineCrossItem>();

	private PopupCaptionItem? CaptionItem;

	private LineCrossDetailViewModel? LineCrossDetailViewModel;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardLayout;

	private LineCrossClawItem? LineCrossClawItem;

	protected override void OnRegisterComponent()
	{
		LineCrossDetailViewModel = OpenParam as LineCrossDetailViewModel;
		LineCrossDetailViewModel?.RegisterView(this);
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action(OnClickBtn));
		BtnBindInfo = list2;
	}

	private void OnClickBtn()
	{
		LineCrossActivityController.Instance.RequestStartChallenge((LineCrossDetailViewModel?.LineCrossActivityData?.Id).GetValueOrDefault(), LineCrossDetailViewModel?.GetCurrentChallengeId() ?? 0);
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

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	public void RefreshRewardLayout(List<TItem> list)
	{
		RewardLayout?.RefreshByData(list);
	}

	protected override void OnBeforeShow()
	{
		LineCrossDetailViewModel?.OnShowView();
	}

	public void ShowDescText(string desc)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(6), desc);
	}

	public void RefreshTitleText(string title)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(5), title);
	}

	public void RefreshDifficultDescText(string desc)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(11), desc);
	}

	public void RefreshNumText(int num)
	{
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText(num.ToString(), true);
		}
	}

	public void RefreshDifficultItem(IReadOnlyList<int> dataList, int selectData)
	{
		for (int i = 0; i < LineCrossItemList.Count; i++)
		{
			DifficultLineCrossItem difficultLineCrossItem = LineCrossItemList[i];
			if (i < dataList.Count)
			{
				difficultLineCrossItem.SetModel(LineCrossDetailViewModel);
				difficultLineCrossItem.Refresh(dataList[i], selectData);
				difficultLineCrossItem.Show();
			}
			else
			{
				difficultLineCrossItem.Hide();
			}
		}
	}

	public void RefreshDifficultItemSelection(int data)
	{
		foreach (DifficultLineCrossItem lineCrossItem in LineCrossItemList)
		{
			lineCrossItem.RefreshToggle(data);
		}
	}

	public void RefreshMiddleByChallengeState(bool ifHiddenGroup, ELineCrossGroupState state)
	{
		LineCrossClawItem?.Refresh(ifHiddenGroup, state);
	}

	public void PlaySwitchSequence()
	{
		PlaySequence("Switch");
	}
}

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

public class LifePointDrawDetailView : UiViewBase
{
	private class EComponent
	{
		public const int CaptionItem = 0;

		public const int VerticalLayout = 1;

		public const int LayoutItem = 2;

		public const int RightUpTitleText = 3;

		public const int DescText = 4;

		public const int RewardLayout = 5;

		public const int RewardItem = 6;

		public const int DifficultTexture = 7;

		public const int LevelNumSprite = 8;

		public const int Btn = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LifePointDrawDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LifePointDrawDetailView CS_0024_003C_003E8__locals13 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals13.CaptionItem = new PopupCaptionItem(CS_0024_003C_003E8__locals13.GetItem(0));
					CS_0024_003C_003E8__locals13.CaptionItem.SetTitle(ConfigMultiTextLang.GetLocalTextNew("Activity_105600001_Title", (string)null) ?? "");
					CS_0024_003C_003E8__locals13.CaptionItem.SetHelpBtnActive(state: true);
					CS_0024_003C_003E8__locals13.CaptionItem.SetCloseCallBack(CS_0024_003C_003E8__locals13.OnCloseBtnClick);
					UUIVerticalLayout? verticalLayout = CS_0024_003C_003E8__locals13.GetVerticalLayout(1);
					Func<LifePointDrawDetailItem> gridProxyCreateFunction = CS_0024_003C_003E8__locals13.CreateChallengeItem;
					UUIItem? item = CS_0024_003C_003E8__locals13.GetItem(2);
					AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
					CS_0024_003C_003E8__locals13.ChallengeLayout = new GenericLayout<LifePointDrawDetailItem, int>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null));
					CS_0024_003C_003E8__locals13.RewardLayout = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(CS_0024_003C_003E8__locals13.GetScrollViewWithScrollbar(5), () => new CommonItemSmallItemGrid
					{
						ShowReceivedCallBack = (TItem data) => CS_0024_003C_003E8__locals13.LifePointDrawDetailViewModel?.GetCurrentChallengeFinishRewardState() ?? false
					});
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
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

	private LifePointDrawViewModel? LifePointDrawDetailViewModel;

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<LifePointDrawDetailItem, int>? ChallengeLayout;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardLayout;

	public LifePointDrawDetailView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		LifePointDrawDetailViewModel = OpenParam as LifePointDrawViewModel;
		LifePointDrawDetailViewModel?.RegisterView(this);
		int num = 10;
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
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUISprite));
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
		LifePointDrawActivityController.Instance.RequestStartChallenge((LifePointDrawDetailViewModel?.LifePointDrawActivityData?.Id).GetValueOrDefault(), LifePointDrawDetailViewModel?.GetCurrentChallengeId() ?? 0);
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

	private LifePointDrawDetailItem CreateChallengeItem()
	{
		LifePointDrawDetailItem lifePointDrawDetailItem = new LifePointDrawDetailItem();
		lifePointDrawDetailItem.SetModel(LifePointDrawDetailViewModel);
		return lifePointDrawDetailItem;
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	public void RefreshLayout(IReadOnlyList<int> list)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		ChallengeLayout?.RefreshByData(list);
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(1);
		if (verticalLayout != null)
		{
			((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(list.Count > 1);
		}
	}

	public void RefreshRewardLayout(List<TItem> list)
	{
		RewardLayout?.RefreshByData(list);
	}

	protected override void OnBeforeShow()
	{
		LifePointDrawDetailViewModel?.OnShowView();
	}

	public void ShowRightUpTitle(string title)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(3), title);
	}

	public void ShowDescText(string desc)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(4), desc);
	}

	public void RefreshLevelNumSprite(string sprite)
	{
		SetSpriteByPath(sprite, GetSprite(8), setSize: false);
	}

	public void RefreshDifficultTexture(string texture)
	{
		SetTextureByPath(texture, GetTexture(7));
	}

	public void PlaySwitchSequence()
	{
		PlaySequence("Switch");
	}
}

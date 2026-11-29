using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MoonSignIn;

public class MoonSignInMainView : UiViewBase
{
	private class EComponentDefine
	{
		public const int CaptionItem = 0;

		public const int CurrentMoonNameText = 1;

		public const int CurrentMoonDesBtn = 2;

		public const int IllustratedBtn = 3;

		public const int WishBtn = 4;

		public const int IllustratedItem = 5;

		public const int WishItem = 6;

		public const int CurrentMoonTipsItem = 7;

		public const int CurrentMoonTipsText = 8;

		public const int CurrentMoonNameItem = 9;

		public const int WishBtnRedDotItem = 10;

		public const int CurrentMoonTipsCloseBtn = 13;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoonSignInMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoonSignInMainView CS_0024_003C_003E8__locals14 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					UUIItem item = CS_0024_003C_003E8__locals14.GetItem(0);
					CS_0024_003C_003E8__locals14.CaptionItem = new PopupCaptionItem();
					list.Add(CS_0024_003C_003E8__locals14.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					int? num2 = MoonSignInController.Instance.GetData()?.UseItemId;
					if (num2.HasValue)
					{
						list.Add(CS_0024_003C_003E8__locals14.CaptionItem.SetCurrencyItemList(new int[1] { num2.Value }));
					}
					CS_0024_003C_003E8__locals14.CaptionItem.SetCurrencyItemVisible(bVisible: true);
					CS_0024_003C_003E8__locals14.CaptionItem.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals14.CloseMe();
					});
					CS_0024_003C_003E8__locals14.IllustratedView = new MoonSignInIllustrated();
					list.Add(CS_0024_003C_003E8__locals14.IllustratedView.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals14.GetItem(5)).GetOwner()));
					CS_0024_003C_003E8__locals14.IllustratedView.OnClickSwitchWishBtnCallBack = CS_0024_003C_003E8__locals14.OnClickIllustratedViewSwitchBtn;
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
				CS_0024_003C_003E8__locals14.LevelSequencePlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals14.RootItem);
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

	private MoonSignInIllustrated IllustratedView;

	private LevelSequencePlayer LevelSequencePlayer;

	public MoonSignInMainView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickIllustratedBtn));
		num++;
		span2[num] = (4, new Action(OnClickWishBtn));
		num++;
		span2[num] = (2, new Action(OnClickCurrentMoonDesBtn));
		num++;
		span2[num] = (13, new Action(OnClickCurrentMoonTipsCloseBtn));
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

	protected override void OnStart()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		LevelSequencePlayer?.BindSequenceCloseEvent((string name) =>
		{
			if (name == "TjStart")
			{
				GetItem(6).SetUIActive(false);
			}
			if (name == "TjHideView")
			{
				IllustratedView?.SetUiActive(visibility: false);
			}
		});
		((ULGUIBehaviour)GetButton(13)).RootUIComp.Get().SetUIActive(false);
		GetItem(6).SetUIActive(false);
		GetItem(5).SetUIActive(false);
		if ((MoonSignInController.Instance.GetData()?.GetCurrentItemCount() ?? 0) > 0)
		{
			OpenWishView();
		}
		else
		{
			OpenIllustratedView();
		}
	}

	protected override void OnBeforeShow()
	{
		RefreshTitle();
		RefreshRedDot();
	}

	private void RefreshTitle()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		GetItem(7).SetUIActive(false);
		int? num = MoonSignInController.Instance.GetData()?.CurrentMoonId;
		if (!num.HasValue || num.Value == 0)
		{
			GetItem(9).SetUIActive(false);
			return;
		}
		Nullable phaseOfMoonById = MoonSignInConfig.Instance.GetPhaseOfMoonById(num.Value);
		if (phaseOfMoonById.HasValue)
		{
			GetItem(9).SetUIActive(true);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			PhaseOfMoon value = phaseOfMoonById.Value;
			instance.SetLocalTextNew(text, value.MoonName);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(8);
			value = phaseOfMoonById.Value;
			instance2.SetLocalTextNew(text2, value.BuffDes);
		}
	}

	private void RefreshRedDot()
	{
		GetItem(10).SetUIActive((MoonSignInController.Instance.GetData()?.GetCurrentItemCount() ?? 0) >= 1);
	}

	private void OpenWishView(bool playWishShow = false)
	{
		GetItem(6).SetUIActive(true);
		LevelSequencePlayer?.PlayLevelSequenceByName("TjHideView");
		if (playWishShow)
		{
			LevelSequencePlayer?.PlayLevelSequenceByName("WishShowView", blockClick: true);
		}
		RefreshRedDot();
	}

	private void OpenIllustratedView()
	{
		IllustratedView?.SetUiActive(visibility: true);
		IllustratedView?.RefreshPhaseView();
		LevelSequencePlayer?.PlayLevelSequenceByName("TjStart", blockClick: true);
		LevelSequencePlayer?.PlayLevelSequenceByName("WishHideView");
	}

	private void OnClickIllustratedBtn()
	{
		OpenIllustratedView();
	}

	private void OnClickWishBtn()
	{
		MoonSignInData data = MoonSignInController.Instance.GetData();
		if (data != null)
		{
			if (data.GetCurrentItemCount() > 0)
			{
				MoonSignInController.Instance.MoonPhaseRandomRequest(data.Id);
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("MoonSignInItemCountNotEnough");
			}
		}
	}

	private void OnClickCurrentMoonDesBtn()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		GetItem(7).SetUIActive(true);
		UUIButtonComponent? button = GetButton(13);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
		}
	}

	private void OnClickCurrentMoonTipsCloseBtn()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		GetItem(7).SetUIActive(false);
		UUIButtonComponent? button = GetButton(13);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
	}

	private void OnClickIllustratedViewSwitchBtn()
	{
		OpenWishView(playWishShow: true);
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}
}

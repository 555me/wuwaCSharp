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

public class MoonChasingHandbookView : UiViewBase
{
	private static class EComponents
	{
		public const int Caption = 0;

		public const int DisplayLayout = 1;

		public const int DisplayItem = 2;

		public const int TxtUnlock = 3;

		public const int PanelReward = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoonChasingHandbookView _003C_003E4__this;

		private void MoveNext()
		{
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Expected Obj, but got Unknown
			MoonChasingHandbookView CS_0024_003C_003E8__locals10 = _003C_003E4__this;
			try
			{
				CS_0024_003C_003E8__locals10.CaptionItem = new PopupCaptionItem(CS_0024_003C_003E8__locals10.GetItem(0));
				CS_0024_003C_003E8__locals10.CaptionItem.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals10.CloseMe();
				});
				CS_0024_003C_003E8__locals10.DisplayGridLayout = new LoopScrollView<HandbookDisplayGrid, IHandbookGridData>(CS_0024_003C_003E8__locals10.GetLoopScrollViewComponent(1), (AUIBaseActor)((UActorComponent)CS_0024_003C_003E8__locals10.GetItem(2)).GetOwner(), CS_0024_003C_003E8__locals10.OnCreateDisplayGrid);
				CS_0024_003C_003E8__locals10.RewardPopup = new CommonRewardPopup(CS_0024_003C_003E8__locals10.RootItem);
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

	private LoopScrollView<HandbookDisplayGrid, IHandbookGridData> DisplayGridLayout;

	private CommonRewardPopup RewardPopup;

	public MoonChasingHandbookView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		RefreshLayout();
		RefreshCount();
		ActivityMoonChasingController.Instance.CheckIsActivityClose();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RefreshRewardPopUp, (Delegate)new Action<RewardPopupData>(OnRefreshRewardPopUp));
		EventSystem.Instance.Add(EEventName.TrackMoonHandbookUpdate, (Action)OnTrackMoonHandbookUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshRewardPopUp, (Delegate)new Action<RewardPopupData>(OnRefreshRewardPopUp));
		EventSystem.Instance.Remove(EEventName.TrackMoonHandbookUpdate, (Action)OnTrackMoonHandbookUpdate);
	}

	private HandbookDisplayGrid OnCreateDisplayGrid()
	{
		return new HandbookDisplayGrid();
	}

	private void RefreshCount()
	{
		int handbookUnlockCount = MoonChasingModel.Instance.GetHandbookUnlockCount();
		GetText(3).SetText(handbookUnlockCount.ToString(), true);
	}

	private void RefreshLayout()
	{
		List<IHandbookGridData> handbookGridList = MoonChasingModel.Instance.GetHandbookGridList();
		DisplayGridLayout.RefreshByData(handbookGridList, keepContentPosition: false, null, playGridAnim: true);
	}

	private void OnRefreshRewardPopUp(RewardPopupData data)
	{
		RewardPopup.Refresh(data);
	}

	private void OnTrackMoonHandbookUpdate()
	{
		RewardPopup.SetActive(visibility: false);
	}
}

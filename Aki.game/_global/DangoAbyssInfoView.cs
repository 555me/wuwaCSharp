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

public class DangoAbyssInfoView : UiViewBase
{
	private enum EComponent
	{
		CaptionItem,
		CurrentLevelTitleItem,
		DeadInfoItem,
		RewardItem,
		TimeItem,
		RoomInfoItem,
		DescItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoAbyssInfoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Expected Obj, but got Unknown
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoAbyssInfoView dangoAbyssInfoView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoAbyssInfoView.CaptionItem = new PopupCaptionItem(dangoAbyssInfoView.GetItem(0));
					dangoAbyssInfoView.CaptionItem.SetCloseCallBack(dangoAbyssInfoView.OnCloseBtnClick);
					List<UniTask> list = new List<UniTask>();
					dangoAbyssInfoView.CurrentLevelTitleItem = new SpriteTextItem();
					list.Add(dangoAbyssInfoView.CurrentLevelTitleItem.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssInfoView.GetItem(1)).GetOwner()));
					dangoAbyssInfoView.DeadInfoItem = new SpriteTextItem();
					list.Add(dangoAbyssInfoView.DeadInfoItem.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssInfoView.GetItem(2)).GetOwner()));
					dangoAbyssInfoView.TimeItem = new SpriteTextItem();
					list.Add(dangoAbyssInfoView.TimeItem.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssInfoView.GetItem(4)).GetOwner()));
					dangoAbyssInfoView.RoomInfoItem = new SpriteTextItem();
					list.Add(dangoAbyssInfoView.RoomInfoItem.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssInfoView.GetItem(5)).GetOwner()));
					dangoAbyssInfoView.RewardItem = new RewardInfoItem();
					list.Add(dangoAbyssInfoView.RewardItem.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssInfoView.GetItem(3)).GetOwner()));
					dangoAbyssInfoView.DescItem = new DescItem();
					list.Add(dangoAbyssInfoView.DescItem.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssInfoView.GetItem(6)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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
				dangoAbyssInfoView.RefreshTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)dangoAbyssInfoView.OnRefreshTime, 1000f, 1f, (Stat)null, (string)null, true);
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

	private SpriteTextItem? CurrentLevelTitleItem;

	private SpriteTextItem? DeadInfoItem;

	private SpriteTextItem? TimeItem;

	private SpriteTextItem? RoomInfoItem;

	private RewardInfoItem? RewardItem;

	private DescItem? DescItem;

	private TimerHandle? RefreshTimer;

	public DangoAbyssInfoView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnAbyssRoomInfoUpdate, (Action)OnAbyssRoomInfoUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnAbyssRoomInfoUpdate, (Action)OnAbyssRoomInfoUpdate);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnAbyssRoomInfoUpdate()
	{
		RefreshProgressElements();
	}

	private void OnRefreshTime(float _)
	{
		RefreshTimeText();
	}

	private void RefreshProgressElements()
	{
		float instanceProgress = DangoAbyssModel.Instance.GetInstanceProgress();
		RefreshRewardItem(instanceProgress);
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	protected override void OnBeforeShow()
	{
		RefreshDeadText();
		RefreshFloorText();
		RefreshTimeText();
		RefreshProgressElements();
		RefreshTitleText();
		RefreshDescText();
	}

	private void RefreshDeadText()
	{
		string instanceReviveTipTips = DangoAbyssModel.Instance.GetInstanceReviveTipTips();
		DeadInfoItem?.SetDesc(instanceReviveTipTips);
	}

	private void RefreshFloorText()
	{
		string instanceFloorDetailProgressText = DangoAbyssModel.Instance.GetInstanceFloorDetailProgressText();
		RoomInfoItem?.SetDesc(instanceFloorDetailProgressText);
	}

	private void RefreshTimeText()
	{
		string instanceRemainTimeText = DangoAbyssModel.Instance.GetInstanceRemainTimeText();
		TimeItem?.SetDesc(instanceRemainTimeText);
	}

	private void RefreshTitleText()
	{
		string currentAbyssName = DangoAbyssModel.Instance.GetCurrentAbyssName();
		if (currentAbyssName != "")
		{
			CurrentLevelTitleItem?.SetDesc(currentAbyssName);
		}
	}

	private void RefreshDescText()
	{
		string currentRouteDesc = DangoAbyssModel.Instance.GetCurrentRouteDesc();
		DescItem?.SetDesc(currentRouteDesc);
	}

	private void RefreshRewardItem(float progress)
	{
		RewardItem?.RefreshByProgress(progress);
	}

	protected override void OnBeforeDestroy()
	{
		if (RefreshTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(RefreshTimer);
			RefreshTimer = null;
		}
	}
}

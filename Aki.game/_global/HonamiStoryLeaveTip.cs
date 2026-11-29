using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryLeaveTip : UiViewBase
{
	private enum EComponentType
	{
		TitleText,
		SubTitleText,
		ContentText,
		SubContentText,
		CancelButton,
		ConfirmButton,
		BackButton,
		BgButton,
		CancelButtonText,
		ConfirmButtonText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnPlayingCloseSequenceAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryLeaveTip _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryLeaveTip honamiStoryLeaveTip = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					string sequenceName = (honamiStoryLeaveTip.IsConfirmClose ? "Close1" : "Close2");
					UniTask val = honamiStoryLeaveTip.PlaySequenceAsync(sequenceName, blockClick: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingCloseSequenceAsync_003Ed__8>(ref val2, ref this);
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

	private bool IsConfirmClose;

	private bool ShowSafeLeaveUpdate;

	private Action? ConfirmCallback;

	private Action? CancelCallback;

	public HonamiStoryLeaveTip(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnCancelClick));
		num++;
		span2[num] = (5, new Action(OnConfirmClick));
		num++;
		span2[num] = (6, new Action(OnCancelClick));
		num++;
		span2[num] = (7, new Action(OnCancelClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		if (OpenParam is IHonamiStoryLeaveTipParams honamiStoryLeaveTipParams)
		{
			ShowSafeLeaveUpdate = honamiStoryLeaveTipParams.ShowSafeLeaveUpdate;
			ConfirmCallback = honamiStoryLeaveTipParams.ConfirmCallback;
			CancelCallback = honamiStoryLeaveTipParams.CancelCallback;
			EHonamiStoryLeaveType eHonamiStoryLeaveType = (HonamiStoryUtil.CheckInHonamiStoryTopTower() ? EHonamiStoryLeaveType.TopTowerLeave : honamiStoryLeaveTipParams.LeaveType);
			string textStringId = string.Empty;
			string textStringId2 = string.Empty;
			string textStringId3 = string.Empty;
			string textStringId4 = string.Empty;
			string textStringId5 = string.Empty;
			string textStringId6 = string.Empty;
			switch (eHonamiStoryLeaveType)
			{
			case EHonamiStoryLeaveType.SafeLeave:
				textStringId = "HonamiStory_EvacuationWindow_1";
				textStringId2 = "HonamiStory_EvacuationWindow_4";
				textStringId3 = "HonamiStory_EvacuationWindow_5";
				textStringId4 = "HonamiStory_EvacuationWindow_6";
				textStringId5 = "HonamiStory_EvacuationWindow_2";
				textStringId6 = "HonamiStory_EvacuationWindow_3";
				break;
			case EHonamiStoryLeaveType.DangerLeave:
				textStringId = "HonamiStory_EvacuationWindow_9";
				textStringId2 = "HonamiStory_EvacuationWindow_12";
				textStringId3 = "HonamiStory_EvacuationWindow_13";
				textStringId4 = "HonamiStory_EvacuationWindow_14";
				textStringId5 = "HonamiStory_EvacuationWindow_10";
				textStringId6 = "HonamiStory_EvacuationWindow_11";
				break;
			case EHonamiStoryLeaveType.InteractLeave:
				textStringId = "HonamiStory_EvacuationWindow_1";
				textStringId2 = "HonamiStory_EvacuationWindow_4";
				textStringId3 = "HonamiStory_EvacuationWindow_5";
				textStringId4 = "HonamiStory_EvacuationWindow_6";
				textStringId5 = "HonamiStory_EvacuationWindow_7";
				textStringId6 = "HonamiStory_EvacuationWindow_8";
				break;
			case EHonamiStoryLeaveType.TopTowerLeave:
				textStringId = "HonamiStory_EvacuationWindow_15";
				textStringId2 = "HonamiStory_EvacuationWindow_18";
				textStringId3 = "HonamiStory_EvacuationWindow_19";
				textStringId4 = "HonamiStory_EvacuationWindow_20";
				textStringId5 = "HonamiStory_EvacuationWindow_16";
				textStringId6 = "HonamiStory_EvacuationWindow_17";
				break;
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(0), textStringId);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId5);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), textStringId6);
			LguiUtil.Instance.SetLocalTextNew(GetText(3), textStringId2);
			LguiUtil.Instance.SetLocalTextNew(GetText(8), textStringId3);
			LguiUtil.Instance.SetLocalTextNew(GetText(9), textStringId4);
			if (UiViewSequence != null)
			{
				UiViewSequence.StartSequenceName = ((eHonamiStoryLeaveType == EHonamiStoryLeaveType.DangerLeave) ? "FailStart" : "SuccessStart");
			}
		}
	}

	[AsyncStateMachine(typeof(_003COnPlayingCloseSequenceAsync_003Ed__8))]
	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingCloseSequenceAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingCloseSequenceAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		if (ShowSafeLeaveUpdate)
		{
			HonamiStoryController.Instance.ShowSafeLeaveUpdate();
			ShowSafeLeaveUpdate = false;
		}
	}

	private void OnCancelClick()
	{
		IsConfirmClose = false;
		CloseMe();
		CancelCallback?.Invoke();
	}

	private void OnConfirmClick()
	{
		IsConfirmClose = true;
		CloseMe();
		ConfirmCallback?.Invoke();
	}
}

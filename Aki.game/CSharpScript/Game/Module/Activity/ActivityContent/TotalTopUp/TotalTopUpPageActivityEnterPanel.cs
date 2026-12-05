using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpPageActivityEnterPanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TotalTopUpPageActivityEnterPanel _003C_003E4__this;

		private void MoveNext()
		{
			TotalTopUpPageActivityEnterPanel totalTopUpPageActivityEnterPanel = _003C_003E4__this;
			try
			{
				totalTopUpPageActivityEnterPanel.LevelSequencePlayer = new LevelSequencePlayer(totalTopUpPageActivityEnterPanel.RootItem);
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

	private LevelSequencePlayer? LevelSequencePlayer;

	private long EndTime;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(0, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		TotalTopUpData totalTopUpData = TotalTopUpController.Instance?.GetSingleActivityData();
		EndTime = totalTopUpData?.EndOpenTime ?? 0;
		RedDotController.Instance.BindRedDot(ERedDotName.CommonActivityPage, GetItem(2), null, totalTopUpData?.Id ?? 0);
	}

	protected override void OnAfterHide()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.CommonActivityPage, GetItem(2));
	}

	private void OnClick()
	{
		TotalTopUpController.Instance?.SkipToCurrentActivityView();
	}

	public void PlayStartSequence()
	{
		if (GetActive())
		{
			LevelSequencePlayer?.PlayLevelSequenceByName("Start");
		}
	}

	public void OnTick()
	{
		if (GetActive())
		{
			double serverTime = TimeUtil.Instance.GetServerTime();
			double num = (double)EndTime - serverTime;
			if (num < 0.0)
			{
				SetActive(visibility: false);
				return;
			}
			SetActive(visibility: true);
			RefreshTime((long)num);
		}
	}

	public void RefreshTime(long time)
	{
		ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat3(time);
		UUIText text = GetText(1);
		LguiUtil.Instance.SetLocalTextNew(text, "TotalTopUp_1002", new _003C_003Ez__ReadOnlySingleElementList<object>(remainTimeDataFormat.CountDownText ?? ""));
	}
}

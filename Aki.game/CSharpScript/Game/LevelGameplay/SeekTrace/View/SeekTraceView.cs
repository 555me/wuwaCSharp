using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.LineCross;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SeekTrace.View;

public class SeekTraceView : UiTickViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SeekTraceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_027b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0290: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SeekTraceView CS_0024_003C_003E8__locals18 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					SeekTraceModel instance = SeekTraceModel.Instance;
					int panelWidth = instance.PanelWidth;
					int panelHeight = instance.PanelHeight;
					string text = null;
					if (panelWidth == 5 && panelHeight == 5)
					{
						text = "UiItem_CrosslGridS";
					}
					if (panelWidth == 8 && panelHeight == 8)
					{
						text = "UiItem_CrosslGridB";
					}
					if (!string.IsNullOrEmpty(text))
					{
						string resourcePath = UiResourceConfig.Instance.GetResourcePath("SeekTraceResetCurve");
						ResourceSystem.Instance.LoadAsync<UCurveFloat>(resourcePath, (Action<UCurveFloat, string>)((UCurveFloat? result, string _) =>
						{
							if (result != null && ((UnrealObject)result).IsValid())
							{
								CS_0024_003C_003E8__locals18.ResetCurve = result;
							}
						}), 100, "js_undefined");
						CS_0024_003C_003E8__locals18.ContentPanel = new SeekTraceContentPanel();
						val2 = CS_0024_003C_003E8__locals18.ContentPanel.CreateThenShowByResourceIdAsync(text, CS_0024_003C_003E8__locals18.GetItem(1));
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_0164;
					}
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("Width", panelWidth);
					buffer[1] = ("Height", panelHeight);
					instance2.Error((ELogModule)107, (ELogAuthor)49, "SeekTrace尺寸不符合规格", (ReadOnlySpan<(string, object)>)buffer);
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0164;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0214;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0214:
					val.GetResult();
					CS_0024_003C_003E8__locals18.CaptionItem.SetTitle("");
					CS_0024_003C_003E8__locals18.CaptionItem.SetHelpBtnActive(state: true);
					CS_0024_003C_003E8__locals18.CaptionItem.SetCloseCallBack(CS_0024_003C_003E8__locals18.OnCloseClick);
					CS_0024_003C_003E8__locals18.ClawItem = new SeekTraceClawItem();
					val2 = CS_0024_003C_003E8__locals18.ClawItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals18.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					break;
					IL_0164:
					val.GetResult();
					CS_0024_003C_003E8__locals18.ContentPanel.SetItemCallback(CS_0024_003C_003E8__locals18.OnSelectedItem, CS_0024_003C_003E8__locals18.OnPlacedItem);
					CS_0024_003C_003E8__locals18.ContentPanel.SetInteractEnable(enable: true);
					CS_0024_003C_003E8__locals18.CaptionItem = new PopupCaptionItem();
					val2 = CS_0024_003C_003E8__locals18.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals18.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0214;
				}
				val.GetResult();
				end_IL_000e:;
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

	private SeekTraceContentPanel? ContentPanel;

	private SeekTraceClawItem? ClawItem;

	private bool IsReseting;

	private UiSequencePlayer? SequencePlayer;

	private ULTweener? Tweener;

	private UCurveFloat? ResetCurve;

	private SeekTraceJoystickInput? JoystickInput;

	private bool WaitRewardViewClose;

	public SeekTraceView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnResetClick)) };
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnCloseRewardView, (Action)OnCloseRewardView);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		EventSystem.Instance.Add(EEventName.SeekTraceMoveActionInput, (Delegate)new Action<ESeekTraceMoveDirection, bool>(MoveActionInput));
		EventSystem.Instance.Add<ESeekTraceMoveDirection, float>(EEventName.SeekTraceMoveAxisInput, MoveAxisInput);
		EventSystem.Instance.Add(EEventName.SeekTraceSelectItemInput, (Action)SelectItemInput);
		EventSystem.Instance.Add(EEventName.SeekTraceResetItemInput, (Action)ResetItemInput);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnCloseRewardView, (Action)OnCloseRewardView);
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(OnInputControllerChange));
		EventSystem.Instance.Remove(EEventName.SeekTraceMoveActionInput, (Delegate)new Action<ESeekTraceMoveDirection, bool>(MoveActionInput));
		EventSystem.Instance.Remove(EEventName.SeekTraceMoveAxisInput, (Delegate)new Action<ESeekTraceMoveDirection, float>(MoveAxisInput));
		EventSystem.Instance.Remove(EEventName.SeekTraceSelectItemInput, (Action)SelectItemInput);
		EventSystem.Instance.Remove(EEventName.SeekTraceResetItemInput, (Action)ResetItemInput);
	}

	private void OnCloseRewardView()
	{
		if (WaitRewardViewClose)
		{
			CloseMe();
		}
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		ContentPanel?.OnInputControllerChange();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(RootItem);
		SequencePlayer.BindOnEndSequenceEvent(OnSequenceEnd);
		RefreshStepText();
		JoystickInput = new SeekTraceJoystickInput();
		JoystickInput?.RegisterMovePress(OnMovePress);
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
		ResetCurve = null;
		LineCrossModel.Instance.CurrentChallengeFinishState = false;
	}

	private void OnSequenceEnd(string sequenceName)
	{
		if (sequenceName == "Reset")
		{
			ContentPanel?.SetInteractEnable(enable: true);
			IsReseting = false;
		}
		else if (sequenceName == "Success")
		{
			if (!SeekTraceModel.Instance.RemainUiAfterCompletion || LineCrossModel.Instance.CurrentChallengeFinishState)
			{
				CloseMe();
			}
			else if (SeekTraceModel.Instance.RemainUiAfterCompletion && !LineCrossModel.Instance.CurrentChallengeFinishState)
			{
				WaitRewardViewClose = true;
			}
			if (LineCrossModel.Instance.CurrentChallengeFinishState)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("LineCross_Challenge_Pass");
			}
			int currentInteractEntityId = SeekTraceModel.Instance.CurrentInteractEntityId;
			Entity val = EntitySystem.Instance.Get(currentInteractEntityId);
			if (val == null || !val.Active)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Gameplay_Locked");
			}
			SeekTraceController.FinishSeekTrace();
		}
	}

	protected override void OnTick(float delta)
	{
		JoystickInput?.Tick(delta);
		ContentPanel?.UpdateKeyBoardSelectFrame();
	}

	private void OnResetClick()
	{
		if (!SeekTraceModel.Instance.IsGameFinish)
		{
			ResetSeekTrace("CrossLine_Reset_Tips");
		}
	}

	private void OnCloseClick()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SeekTraceExit);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			CloseMe();
			SeekTraceController.FinishSeekTrace();
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnSelectedItem()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		GetItem(0).SetUIActive(false);
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(false);
	}

	private void OnPlacedItem()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		GetItem(0).SetUIActive(true);
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(true);
		SeekTraceModel instance = SeekTraceModel.Instance;
		RefreshStepText();
		if (instance.IsGameFinish)
		{
			if (!instance.GameFinishResult)
			{
				ResetSeekTrace("CrossLine_Fail_Tips");
				return;
			}
			SequencePlayer.PlaySequencePurely("Success");
			ContentPanel.OnSeekTraceSucceed();
		}
	}

	private void ResetSeekTrace(string tipsId)
	{
		if (IsReseting)
		{
			return;
		}
		IsReseting = true;
		int lastStep = SeekTraceModel.Instance.StepLimit;
		SeekTraceController.ResetSeekTrace(() =>
		{
			ScrollingTipsController.Instance.ShowTipsByTextId(tipsId);
			SequencePlayer.PlaySequencePurely("Reset");
			ContentPanel?.SetInteractEnable(enable: false);
			ContentPanel?.ResetView();
			int stepLimit = SeekTraceModel.Instance.StepLimit;
			Tweener = ULTweenBPLibrary.IntTo((UObject)(object)GlobalData.World, DelegateUtils.ToManualReleaseDelegate<FLTweenIntSetterDynamic>((Delegate)new Action<int>(PlayRefreshStepText)), lastStep, stepLimit, 1f, 0f, (LTweenEase)5);
			if (Tweener != null)
			{
				if (ResetCurve != null)
				{
					Tweener.SetEase((LTweenEase)28);
					Tweener.SetCurveFloat(ResetCurve);
				}
				Tweener.OnCompleteCallBack.Bind((Action)PlayRefreshStepTextComplete);
			}
		});
	}

	private void PlayRefreshStepText(int value)
	{
		GetText(2).SetText(value.ToString(), true);
	}

	private void PlayRefreshStepTextComplete()
	{
		if (Tweener != null)
		{
			Tweener.Kill(false);
			((FScriptDelegate)Tweener.OnCompleteCallBack).Unbind();
			Tweener = null;
		}
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<int>(PlayRefreshStepText));
	}

	private void RefreshStepText()
	{
		GetText(2).SetText(SeekTraceModel.Instance.StepLimit.ToString(), true);
	}

	private void MoveAxisInput(ESeekTraceMoveDirection direction, float value)
	{
		JoystickInput?.MoveAxisInput(direction, value);
	}

	private void MoveActionInput(ESeekTraceMoveDirection direction, bool isPress)
	{
		JoystickInput?.MoveActionInput(direction, isPress);
	}

	private void SelectItemInput()
	{
		ContentPanel?.GamePadSelectItem();
	}

	private void ResetItemInput()
	{
		ContentPanel?.GamePadResetItem();
	}

	private void OnMovePress(ESeekTraceMoveDirection direction)
	{
		int offsetX = 0;
		int offsetY = 0;
		switch (direction)
		{
		case ESeekTraceMoveDirection.Up:
			offsetY = -1;
			break;
		case ESeekTraceMoveDirection.Down:
			offsetY = 1;
			break;
		case ESeekTraceMoveDirection.Left:
			offsetX = -1;
			break;
		case ESeekTraceMoveDirection.Right:
			offsetX = 1;
			break;
		}
		ContentPanel?.GamePadMovePosition(offsetX, offsetY);
	}
}

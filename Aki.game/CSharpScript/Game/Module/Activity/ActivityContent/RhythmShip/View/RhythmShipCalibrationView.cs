using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public class RhythmShipCalibrationView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RhythmShipCalibrationView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RhythmShipCalibrationView rhythmShipCalibrationView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = rhythmShipCalibrationView.GetItem(0);
					rhythmShipCalibrationView.CaptionItem = new PopupCaptionItem();
					UniTask val = rhythmShipCalibrationView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
				rhythmShipCalibrationView.CaptionItem.SetCloseCallBack(rhythmShipCalibrationView.OnClickCloseBtn);
				rhythmShipCalibrationView.AddLongPress = new LongPressButtonItem(null, LongPressButtonItem.ELongPressConfigId.LongPressOne);
				rhythmShipCalibrationView.AddLongPress.Initialize(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(rhythmShipCalibrationView.GetButton(6)), null, rhythmShipCalibrationView.OnAddBtnPointerDown, rhythmShipCalibrationView.OnAddBtnPointerEnd, rhythmShipCalibrationView.OnAddBtnPointerEnd);
				rhythmShipCalibrationView.ReduceLongPress = new LongPressButtonItem(null, LongPressButtonItem.ELongPressConfigId.LongPressOne);
				rhythmShipCalibrationView.ReduceLongPress.Initialize(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(rhythmShipCalibrationView.GetButton(5)), null, rhythmShipCalibrationView.OnReduceBtnPointerDown, rhythmShipCalibrationView.OnReduceBtnPointerEnd, rhythmShipCalibrationView.OnReduceBtnPointerEnd);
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

	private int CurrentCalibrationValue;

	private bool CurrentShowNoteFlag = true;

	private float MaxOffsetX;

	private LevelSequencePlayer? CircleItemLevelSequencePlayer;

	private LongPressButtonItem? AddLongPress;

	private LongPressButtonItem? ReduceLongPress;

	private string CurrentAudioHandle = "";

	private bool StarMoveTick;

	private float MoveTime;

	private float BtnLongClickTime;

	private bool AddBtnStartPointerDown;

	private bool ReduceBtnStartPointerDown;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action<EToggleState>(OnClickShowNoteToggle)),
			(5, new Action(OnClickReduceBtn)),
			(6, new Action(OnClickAddBtn)),
			(7, new Action(OnClickCalibrationBtn)),
			(9, new Action(OnClickConfirmBtn))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickCloseBtn()
	{
		if (RhythmShipModel.Instance.LocalCalibrationValue == CurrentCalibrationValue)
		{
			CloseMe();
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RhythmCalibrationExitConfirm);
		confirmBoxDataNew.FunctionMap.Add(1, () =>
		{
			CloseMe();
		});
		confirmBoxDataNew.FunctionMap.Add(2, OnClickConfirmBtn);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	protected override void OnStart()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		CurrentAudioHandle = RhythmShipController.Instance.LastLoopAudio;
		CurrentCalibrationValue = RhythmShipModel.Instance.LocalCalibrationValue;
		GetExtendToggle(1).SetToggleState((EToggleState)1, false, false, false);
		GetItem(12).SetAlpha(0f);
		GetItem(12).SetUIActive(true);
		MaxOffsetX = GetItem(3).GetWidth();
		CircleItemLevelSequencePlayer = new LevelSequencePlayer(GetItem(12));
		CircleItemLevelSequencePlayer.BindSequenceCloseEvent((string name) =>
		{
			if (name == "Click")
			{
				GetItem(12).SetAlpha(0f);
			}
		});
		RefreshView();
	}

	protected override void OnBeforeDestroy()
	{
		if (!StringUtils.IsEmpty(CurrentAudioHandle))
		{
			RhythmShipController.Instance.PlayLoopAudioEvent(CurrentAudioHandle);
		}
		else
		{
			RhythmShipController.Instance.StopLoopAudioEvent();
		}
	}

	private void RefreshView()
	{
		GetText(4).SetText(CurrentCalibrationValue.ToString(), true);
		GetItem(10).SetAnchorOffsetX((float)CurrentCalibrationValue / 150f * (MaxOffsetX / 2f));
		((UUISelectableComponent)GetButton(5)).SetSelfInteractive(CurrentCalibrationValue > -150);
		((UUISelectableComponent)GetButton(6)).SetSelfInteractive(CurrentCalibrationValue < 150);
	}

	private void StartCalibration()
	{
		GetItem(11).SetAnchorOffsetX(0f);
		RhythmShipController.Instance.PlayLoopAudioEvent("play_ui_rhythmship_rhythm_set");
		StarMoveTick = true;
	}

	private void EndCalibration()
	{
		GetItem(11).SetAlpha(0f);
		ShowStopMoveShowCircleItem();
	}

	private void ShowStopMoveShowCircleItem()
	{
		GetItem(12).SetAlpha(1f);
		GetItem(12).SetAnchorOffsetX(GetItem(11).GetAnchorOffsetX());
		LevelSequencePlayer? circleItemLevelSequencePlayer = CircleItemLevelSequencePlayer;
		if (circleItemLevelSequencePlayer == null || !circleItemLevelSequencePlayer.IsPlayingSequence("Click"))
		{
			CircleItemLevelSequencePlayer?.PlayLevelSequenceByName("Click");
		}
		else
		{
			CircleItemLevelSequencePlayer?.ReplaySequenceByKey("Click");
		}
	}

	protected override void OnTick(float delta)
	{
		if (AddBtnStartPointerDown)
		{
			if (BtnLongClickTime > 100f)
			{
				OnClickAddBtn();
				BtnLongClickTime = 0f;
			}
			BtnLongClickTime += delta;
		}
		else if (ReduceBtnStartPointerDown)
		{
			if (BtnLongClickTime > 100f)
			{
				OnClickReduceBtn();
				BtnLongClickTime = 0f;
			}
			BtnLongClickTime += delta;
		}
		if (StarMoveTick)
		{
			MoveTime += delta;
			float num = MoveTime / 3000f * MaxOffsetX;
			if (num > MaxOffsetX)
			{
				num = 0f;
			}
			GetItem(11).SetAlpha((float)(CurrentShowNoteFlag ? 1 : 0));
			GetItem(11).SetAnchorOffsetX(num);
			if (MoveTime >= 3000f)
			{
				MoveTime -= 3000f;
			}
		}
	}

	private void OnClickShowNoteToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			CurrentShowNoteFlag = true;
			GetItem(11).SetAlpha(1f);
		}
		else
		{
			CurrentShowNoteFlag = false;
			GetItem(11).SetAlpha(0f);
		}
	}

	private void OnClickReduceBtn()
	{
		if (CurrentCalibrationValue > -150)
		{
			CurrentCalibrationValue--;
			RefreshView();
		}
	}

	private void OnClickAddBtn()
	{
		if (CurrentCalibrationValue < 150)
		{
			CurrentCalibrationValue++;
			RefreshView();
		}
	}

	private void OnClickCalibrationBtn()
	{
		if (!StarMoveTick)
		{
			StartCalibration();
		}
		else
		{
			EndCalibration();
		}
	}

	private void OnClickConfirmBtn()
	{
		RhythmShipModel.Instance.SetLocalCalibrationValue(CurrentCalibrationValue);
		CloseMe();
	}

	private void OnAddBtnPointerDown()
	{
		AddBtnStartPointerDown = true;
	}

	private void OnAddBtnPointerEnd()
	{
		AddBtnStartPointerDown = false;
		BtnLongClickTime = 0f;
	}

	private void OnReduceBtnPointerDown()
	{
		ReduceBtnStartPointerDown = true;
	}

	private void OnReduceBtnPointerEnd()
	{
		ReduceBtnStartPointerDown = false;
		BtnLongClickTime = 0f;
	}
}

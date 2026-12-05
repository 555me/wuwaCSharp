using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Ui;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.GravityFlip;

public class GravityFlipView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EGravityFlipView
	{
		public const int BtnUpArrow = 0;

		public const int BtnLeftArrow = 1;

		public const int BtnRightArrow = 2;

		public const int BtnClose = 3;

		public const int BtnDownArrow = 4;

		public const int ArrowPanel = 5;

		public const int TargetArrow = 6;
	}

	private UUIButtonComponent? BtnUpArrow;

	private UUIButtonComponent? BtnRightArrow;

	private UUIButtonComponent? BtnLeftArrow;

	private UUIButtonComponent? BtnDownArrow;

	private LevelSequencePlayer? DownArrowSeqPlayer;

	private LevelSequencePlayer? SeqPlayer;

	private int TargetDirection = -1;

	private bool IsPlayingTurnAnim;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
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
		ComponentRegisterInfos = list;
		num2 = 5;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnUpArrowClick));
		num++;
		span2[num] = (1, new Action(OnLeftArrowClick));
		num++;
		span2[num] = (2, new Action(OnRightArrowClick));
		num++;
		span2[num] = (3, new Action(OnCloseClick));
		num++;
		span2[num] = (4, new Action(OnDownArrowClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		BtnUpArrow = GetButton(0);
		BtnLeftArrow = GetButton(1);
		BtnRightArrow = GetButton(2);
		BtnDownArrow = GetButton(4);
		SeqPlayer = new LevelSequencePlayer(RootItem);
		DownArrowSeqPlayer = new LevelSequencePlayer(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)BtnDownArrow).RootUIComp));
		TargetDirection = (int)GravityFlipModel.Instance.TargetDirection;
		if (TargetDirection == -1)
		{
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
		GravityFlipViewOpenParam gravityFlipViewOpenParam = OpenParam as GravityFlipViewOpenParam;
		GravityFlipModel.Instance.ViewCallBackCache = gravityFlipViewOpenParam?.SelectCallback;
	}

	protected override void OnBeforeShow()
	{
		SetBtnState(isInit: true);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnGravityFlipAnimFinish, (Action)OnGravityFlipAnimFinish);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnGravityFlipAnimFinish, (Action)OnGravityFlipAnimFinish);
	}

	private void OnCloseClick()
	{
		if (!IsPlayingTurnAnim)
		{
			Action<int> callback = (OpenParam as GravityFlipViewOpenParam)?.SelectCallback;
			GravityFlipController.Instance.ListenTeleportCompleteEvent(callback);
			GravityFlipModel.Instance.GravityFlipComp?.OnExitInteract();
			RequestGravityFlip();
			CloseMe();
		}
	}

	private void OnUpArrowClick()
	{
		OnArrowBtnClick(0);
	}

	private void OnLeftArrowClick()
	{
		OnArrowBtnClick(1);
	}

	private void OnRightArrowClick()
	{
		OnArrowBtnClick(2);
	}

	private void OnDownArrowClick()
	{
		OnArrowBtnClick(4);
	}

	private void OnArrowBtnClick(int btn)
	{
		if (!IsPlayingTurnAnim)
		{
			int num = -1;
			int num2 = 0;
			string sequenceName = "Turn_180";
			switch (btn)
			{
			case 0:
				num2 = 180;
				num = 2;
				sequenceName = "Turn_180";
				break;
			case 1:
				num2 = 90;
				num = 1;
				sequenceName = "Turn_90_Zheng";
				break;
			case 2:
				num2 = 270;
				num = 0;
				sequenceName = "Turn_90_Fu";
				break;
			case 4:
				num2 = 0;
				break;
			}
			EGravityDirection currentGravityDirection = GravityFlipModel.Instance.CurrentGravityDirection;
			GravityFlipModel.Instance.CurrentGravityDirection = (EGravityDirection)((int)(num2 + currentGravityDirection) % 360);
			if (num != -1)
			{
				((OpenParam as GravityFlipViewOpenParam)?.SelectCallback)?.Invoke(num);
				SeqPlayer?.PlayLevelSequenceByName("Turn");
				UiViewSequence?.PlaySequence(sequenceName);
				GravityFlipController.Instance.OnChangeGravityDirection((EGravityDirection)num2);
				IsPlayingTurnAnim = true;
			}
			SetAllBtnInteractive(interactiveEnable: false);
		}
	}

	private void OnGravityFlipAnimFinish()
	{
		SetBtnState();
		SeqPlayer?.PlayLevelSequenceByName("Turn_Finish");
		UiViewSequence?.PlaySequence("Turn_Finish");
		IsPlayingTurnAnim = false;
	}

	private void SetBtnState(bool isInit = false)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		SetAllBtnInteractive(interactiveEnable: false);
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		int num = ((TargetDirection != -1) ? TargetDirection : 0);
		EGravityDirection curGravityDirection = GravityFlipModel.Instance.GravityFlipComp.CurGravityDirection;
		int num2 = (int)(360 + curGravityDirection - num) % 360;
		if (isInit && TargetDirection != -1)
		{
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				FRotator val = new FRotator(0f, (float)num2, 0f);
				item.SetUIRelativeRotation(ref val);
			}
		}
		foreach (EGravityDirection validGravityDirection in GravityFlipModel.Instance.ValidGravityDirections)
		{
			switch (((int)(360 - GravityFlipModel.Instance.CurrentGravityDirection) + (int)validGravityDirection) % 360)
			{
			case 270:
				flag2 = true;
				break;
			case 180:
				flag3 = true;
				break;
			case 90:
				flag = true;
				break;
			}
		}
		if (flag2 != ((UUISelectableComponent)BtnRightArrow).GetSelfInteractive())
		{
			UUIButtonComponent? btnRightArrow = BtnRightArrow;
			if (btnRightArrow != null)
			{
				((UUISelectableComponent)btnRightArrow).SetSelfInteractive(flag2);
			}
			UUIButtonComponent? btnRightArrow2 = BtnRightArrow;
			if (btnRightArrow2 != null)
			{
				((ULGUIBehaviour)btnRightArrow2).RootUIComp.Get().SetUIActive(flag2);
			}
		}
		if (flag != ((UUISelectableComponent)BtnLeftArrow).GetSelfInteractive())
		{
			UUIButtonComponent? btnLeftArrow = BtnLeftArrow;
			if (btnLeftArrow != null)
			{
				((UUISelectableComponent)btnLeftArrow).SetSelfInteractive(flag);
			}
			UUIButtonComponent? btnLeftArrow2 = BtnLeftArrow;
			if (btnLeftArrow2 != null)
			{
				((ULGUIBehaviour)btnLeftArrow2).RootUIComp.Get().SetUIActive(flag);
			}
		}
		if (flag3 != ((UUISelectableComponent)BtnUpArrow).GetSelfInteractive())
		{
			UUIButtonComponent? btnUpArrow = BtnUpArrow;
			if (btnUpArrow != null)
			{
				((UUISelectableComponent)btnUpArrow).SetSelfInteractive(flag3);
			}
			UUIButtonComponent? btnUpArrow2 = BtnUpArrow;
			if (btnUpArrow2 != null)
			{
				((ULGUIBehaviour)btnUpArrow2).RootUIComp.Get().SetUIActive(flag3);
			}
		}
		DownArrowSeqPlayer?.StopCurrentSequence();
		DownArrowSeqPlayer?.PlayLevelSequenceByName("Gray");
	}

	private void SetAllBtnInteractive(bool interactiveEnable)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? btnUpArrow = BtnUpArrow;
		if (btnUpArrow != null)
		{
			((UUISelectableComponent)btnUpArrow).SetSelfInteractive(interactiveEnable);
		}
		UUIButtonComponent? btnUpArrow2 = BtnUpArrow;
		if (btnUpArrow2 != null)
		{
			((ULGUIBehaviour)btnUpArrow2).RootUIComp.Get().SetUIActive(interactiveEnable);
		}
		UUIButtonComponent? btnLeftArrow = BtnLeftArrow;
		if (btnLeftArrow != null)
		{
			((UUISelectableComponent)btnLeftArrow).SetSelfInteractive(interactiveEnable);
		}
		UUIButtonComponent? btnLeftArrow2 = BtnLeftArrow;
		if (btnLeftArrow2 != null)
		{
			((ULGUIBehaviour)btnLeftArrow2).RootUIComp.Get().SetUIActive(interactiveEnable);
		}
		UUIButtonComponent? btnRightArrow = BtnRightArrow;
		if (btnRightArrow != null)
		{
			((UUISelectableComponent)btnRightArrow).SetSelfInteractive(interactiveEnable);
		}
		UUIButtonComponent? btnRightArrow2 = BtnRightArrow;
		if (btnRightArrow2 != null)
		{
			((ULGUIBehaviour)btnRightArrow2).RootUIComp.Get().SetUIActive(interactiveEnable);
		}
		UUIButtonComponent? btnDownArrow = BtnDownArrow;
		if (btnDownArrow != null)
		{
			((UUISelectableComponent)btnDownArrow).SetSelfInteractive(interactiveEnable);
		}
	}

	private void RequestGravityFlip()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (!GravityFlipModel.Instance.NeedChangeGravity())
		{
			GravityFlipController.Instance.CancelWaitTeleport();
			return;
		}
		long gravityFlipEntityCreatureDataId = GravityFlipModel.Instance.GravityFlipEntityCreatureDataId;
		if (gravityFlipEntityCreatureDataId == -1)
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)32, "[GravityFlipView] 未找到重力翻转实体", default(ReadOnlySpan<(string, object)>));
			GravityFlipController.Instance.CancelWaitTeleport();
			return;
		}
		GravityFlipType flipType = GravityFlipModel.Instance.CurGravityFlipType;
		GravityFlipInteractRequest val = GravityFlipInteractRequest.Create();
		val.GravityFlipEntityId = MathUtils.Instance.NumberToLong(gravityFlipEntityCreatureDataId);
		val.TargetGravityFlipType = flipType;
		Net.Instance.Call((ERequestMessageId)24889, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Invalid comparison between Unknown and I4
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Invalid comparison between Unknown and I4
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			GravityFlipInteractResponse val2 = (GravityFlipInteractResponse)msg;
			ErrorCode errorCode = val2.ErrorCode;
			if ((int)errorCode != 0)
			{
				if (errorCode - 700204 <= 1 || (int)errorCode == 2200091)
				{
					GravityFlipController.Instance.CancelWaitTeleport();
				}
				else
				{
					GravityFlipController.Instance.CancelWaitTeleport();
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)24551);
				}
			}
			GravityFlipModel.Instance.GravityFlipComp.SetGravityDirection(flipType);
			if (flipType != val2.CurGravityFlipType)
			{
				EventSystem.Instance.Add<PlotResultInfo>(EEventName.PlotNetworkEnd, OnPlotNetworkEnd);
				GravityFlipModel.Instance.CacheCorrectDirection = val2.CurGravityFlipType;
			}
		}), 0);
	}

	private void OnPlotNetworkEnd(PlotResultInfo _)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.Remove(EEventName.PlotNetworkEnd, (Delegate)new Action<PlotResultInfo>(OnPlotNetworkEnd));
		GravityFlipModel.Instance.GravityFlipComp.OnNotifyUpdateGravityDirection(GravityFlipModel.Instance.CacheCorrectDirection);
	}
}

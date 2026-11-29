using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.TimeTrackControl;

public class TimeTrackControlView : UiTickViewBase
{
	public enum ETimeTrackControlComponent
	{
		LeftBtn,
		RightBtn,
		LockBarL,
		NotchList,
		FirstNotch,
		IndicatorCircle,
		Indicator,
		CloseBtn,
		LockBarR
	}

	private UUIItem? NotchListPanel;

	private int Notches;

	private TimeTrackControlPoint[]? ControlPoints;

	private float BoxWidth;

	private float BaseDistance;

	private int CurNotch;

	private int MaxCounts;

	private float CurLength;

	private float TargetLength;

	private float DeltaSpeed;

	private bool IsInAnimated;

	private bool IsBtnClose;

	private bool IsHitClose;

	private float SegmentTime;

	private UUIItem? IndicatorCircle;

	private Rotator? CurRotator;

	private LongPressButtonItem? LeftBtnLongPress;

	private LongPressButtonItem? RightBtnLongPress;

	public TimeTrackControlView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUISprite))
		};
		int num = 1;
		List<(int, Delegate)> list = new List<(int, Delegate)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Delegate)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (7, new Action(OnClickBackBtn));
		BtnBindInfo = list;
	}

	protected override void OnStart()
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		BoxWidth = 26f;
		MaxCounts = TimeTrackControlModel.Instance.GetConfigStatesCounts();
		SegmentTime = TimeTrackControlModel.Instance.GetConfigSegmentTime();
		Notches = ((MaxCounts - 2 > 0) ? (MaxCounts - 2) : 0);
		if (Notches > 0)
		{
			InitNotches();
		}
		else
		{
			BaseDistance = BoxWidth;
			Notches = 0;
		}
		CurNotch = TimeTrackControlModel.Instance.ControlPoint;
		CurLength = GetTargetLength(CurNotch);
		IndicatorCircle = GetItem(5);
		CurRotator = Rotator.Create(0f, CurLength, 0f);
		UUIItem? indicatorCircle = IndicatorCircle;
		FRotator val = CurRotator.ToUeRotator();
		indicatorCircle.SetUIRelativeRotation(ref val);
		IsInAnimated = false;
		UUIItem item = GetItem(4);
		NotchListPanel = GetItem(3);
		ControlPoints = new TimeTrackControlPoint[MaxCounts];
		item.SetUIActive(false);
		for (int i = 0; i < MaxCounts; i++)
		{
			UUIItem val2 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)NotchListPanel);
			val2.SetUIActive(true);
			float targetLength = GetTargetLength(i);
			TimeTrackControlPoint timeTrackControlPoint = new TimeTrackControlPoint(val2, i, targetLength);
			timeTrackControlPoint.UpdateState(TimeTrackControlModel.Instance.IsControlPointUsable(i));
			ControlPoints[i] = timeTrackControlPoint;
		}
		ControlPoints[CurNotch].ToggleSelected(isSelected: true);
		HandleLockBar();
		LeftBtnLongPress = new LongPressButtonItem(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(GetButton(0)), LongPressButtonItem.ELongPressConfigId.LongPressFourth, (bool _) =>
		{
			OnClickLeftBtn();
		});
		RightBtnLongPress = new LongPressButtonItem(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(GetButton(1)), LongPressButtonItem.ELongPressConfigId.LongPressFourth, (bool _) =>
		{
			OnClickRightBtn();
		});
	}

	private void InitNotches()
	{
		BaseDistance = BoxWidth / (float)(Notches + 1);
	}

	protected override void OnAfterShow()
	{
		EventSystem.Instance.Add(EEventName.OnTimeTrackControlUpdate, (Delegate)new Action<int, ErrorCode>(HandleInputUpdate));
	}

	protected override void OnAfterHide()
	{
		EventSystem.Instance.Remove(EEventName.OnTimeTrackControlUpdate, (Delegate)new Action<int, ErrorCode>(HandleInputUpdate));
	}

	protected override void OnAddEventListener()
	{
		if (!EventSystem.Instance.HasWithTarget(SceneTeam.Local, EEventName.CharBeHitLocal, (Delegate)new Action<HitInformation, HitContext>(OnCharBeHit)))
		{
			EventSystem.Instance.AddWithTarget(SceneTeam.Local, EEventName.CharBeHitLocal, (Delegate)new Action<HitInformation, HitContext>(OnCharBeHit));
		}
	}

	protected override void OnRemoveEventListener()
	{
		if (EventSystem.Instance.HasWithTarget(SceneTeam.Local, EEventName.CharBeHitLocal, (Delegate)new Action<HitInformation, HitContext>(OnCharBeHit)))
		{
			EventSystem.Instance.RemoveWithTarget(SceneTeam.Local, EEventName.CharBeHitLocal, (Delegate)new Action<HitInformation, HitContext>(OnCharBeHit));
		}
	}

	private void OnCharBeHit(HitInformation hitData, HitContext hitContext)
	{
		if (hitData.CalculateType == 0)
		{
			TimeTrackController.Instance.HandleTimeTrackControlViewClose();
			IsHitClose = true;
			CloseMe();
		}
	}

	protected override void OnBeforeDestroy()
	{
		LeftBtnLongPress?.Clear();
		RightBtnLongPress?.Clear();
		if (ControlPoints != null)
		{
			TimeTrackControlPoint[] controlPoints = ControlPoints;
			for (int i = 0; i < controlPoints.Length; i++)
			{
				controlPoints[i].Destroy();
			}
		}
		ControlPoints = null;
		AudioSystem.Instance.ExecuteAction("play_ui_com_time_loop", (EAudioActionType)0, (Nullable)null);
		if (!IsBtnClose && !IsHitClose)
		{
			TimeTrackController.Instance.HandleTimeTrackControlViewClose();
		}
	}

	private void HandleInputUpdate(int curPoint, ErrorCode code)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)code == 1000070)
		{
			HandleLockHint();
		}
		else if (CurNotch != curPoint)
		{
			if (ControlPoints != null)
			{
				ControlPoints[CurNotch].ToggleSelected(isSelected: false);
			}
			CurNotch = curPoint;
			TargetLength = GetTargetLength(curPoint);
			DeltaSpeed = (TargetLength - CurLength) / SegmentTime / 1000f;
			IsInAnimated = true;
			AudioSystem.Instance.PostEvent("play_ui_com_time_loop");
		}
	}

	protected override void OnTick(float deltaTime)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (IsInAnimated)
		{
			float num = deltaTime * DeltaSpeed;
			CurLength += num;
			if (Math.Abs(TargetLength - CurLength) < Math.Abs(num))
			{
				FinishedAnim();
			}
			CurRotator.Yaw = CurLength;
			UUIItem? indicatorCircle = IndicatorCircle;
			FRotator val = CurRotator.ToUeRotator();
			indicatorCircle.SetUIRelativeRotation(ref val);
		}
	}

	private void FinishedAnim()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		CurLength = TargetLength;
		CurRotator.Yaw = CurLength;
		UUIItem? indicatorCircle = IndicatorCircle;
		FRotator val = CurRotator.ToUeRotator();
		indicatorCircle.SetUIRelativeRotation(ref val);
		AudioSystem.Instance.ExecuteAction("play_ui_com_time_loop", (EAudioActionType)0, (Nullable)null);
		IsInAnimated = false;
		if (ControlPoints == null)
		{
			return;
		}
		ControlPoints[CurNotch].ToggleSelected(isSelected: true);
		TimeTrackControlPoint[] controlPoints = ControlPoints;
		foreach (TimeTrackControlPoint timeTrackControlPoint in controlPoints)
		{
			bool flag = TimeTrackControlModel.Instance.IsControlPointUsable(timeTrackControlPoint.Index);
			timeTrackControlPoint.UpdateState(flag);
			if (flag)
			{
				AudioSystem.Instance.PostEvent("play_ui_com_time_bell");
			}
		}
		HandleLockBar();
	}

	private float GetTargetLength(int inTargetPoint)
	{
		return MathUtils.Instance.RangeClamp((float)inTargetPoint * BaseDistance, 0f, 26f, -13f, 13f);
	}

	private void OnClickBackBtn()
	{
		TimeTrackController.Instance.HandleTimeTrackControlViewClose();
		IsBtnClose = true;
		CloseMe();
	}

	private void OnClickRightBtn()
	{
		HandleTraceControl(inForward: true);
	}

	private void OnClickLeftBtn()
	{
		HandleTraceControl(inForward: false);
	}

	private void HandleTraceControl(bool inForward)
	{
		if (IsInAnimated || !TimeTrackControlModel.Instance.CanUpdated)
		{
			return;
		}
		if (!inForward)
		{
			if (CurNotch > 0)
			{
				TimeTrackController.Instance.TimelineTraceControlRequest(inForward: false);
			}
		}
		else if (CurNotch < MaxCounts - 1)
		{
			TimeTrackController.Instance.TimelineTraceControlRequest(inForward: true);
		}
	}

	private void HandleLockHint()
	{
		UiViewSequence.PlaySequencePurely("Shake", blockClick: true);
	}

	private void HandleLockBar()
	{
		int curNotch = CurNotch;
		int curNotch2 = CurNotch;
		curNotch--;
		while (curNotch >= 0 && TimeTrackControlModel.Instance.IsControlPointUsable(curNotch))
		{
			curNotch--;
		}
		if (curNotch >= 0)
		{
			int num = (curNotch + 1) / (MaxCounts - 1);
			((UUIItem)GetSprite(2)).SetUIActive(true);
			GetSprite(2).SetFillAmount((float)num);
		}
		else
		{
			((UUIItem)GetSprite(2)).SetUIActive(false);
		}
		for (curNotch2++; curNotch2 < MaxCounts && TimeTrackControlModel.Instance.IsControlPointUsable(curNotch2); curNotch2++)
		{
		}
		if (curNotch2 < MaxCounts)
		{
			int num2 = (MaxCounts - curNotch2) / (MaxCounts - 1);
			((UUIItem)GetSprite(8)).SetUIActive(true);
			GetSprite(8).SetFillAmount((float)num2);
		}
		else
		{
			((UUIItem)GetSprite(8)).SetUIActive(false);
		}
	}
}

using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi;

public class RoleElementDragger
{
	private const float DEFAULT_EASE_DURATION = 350f;

	private const float DEFAULT_ATTACH_THRESHOLD = 80f;

	private const float DEFAULT_CHANGE_SPEED = 1f;

	private readonly UUIDraggableComponent DragComponent;

	private readonly UUIItem Panel;

	private readonly UUIItem AttachItem;

	private readonly List<UUIItem> ElementItems;

	private readonly float[] BaseXList;

	private readonly float AttachX;

	private float EaseDuration = 350f;

	private float AttachThreshold = 80f;

	private float ChangeSpeed = 1f;

	private UCurveFloat? TrajectoryCurve;

	private UCurveFloat? AlphaCurve;

	private UCurveFloat? ScaleCurve;

	private float ScrollX;

	private float DockedScrollX;

	private bool DragState;

	private int CurAttachedIndex = -1;

	private bool CurUndocked;

	private int CandidateIndex = -1;

	private double StartPointerX;

	private float StartScrollX;

	private int EaseTickId = -1;

	private float EaseElapsed;

	private float EaseStartScroll;

	private float EaseTargetScroll;

	private Action? EaseDoneCallback;

	private bool EaseTrackCandidate;

	public Action<int>? OnCurrentItemUndock;

	public Action<int>? OnCandidateEnter;

	public Action<int>? OnCandidateExit;

	public Action<int>? OnSnapped;

	public Action<int, float>? OnItemAlphaChange;

	public Func<bool>? CanNavigate;

	public RoleElementDragger(UUIDraggableComponent dragComponent, UUIItem panel, UUIItem attachItem, List<UUIItem> elementItems)
	{
		DragComponent = dragComponent;
		Panel = panel;
		AttachItem = attachItem;
		ElementItems = elementItems;
		int count = ElementItems.Count;
		BaseXList = new float[count];
		for (int i = 0; i < count; i++)
		{
			BaseXList[i] = ElementItems[i].GetAnchorOffsetX();
		}
		AttachX = CalcAttachX();
		DragComponent.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPanelBeginDrag);
		DragComponent.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPanelDrag);
		DragComponent.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPanelEndDrag);
		DragComponent.NavigateToPrevDelegate.Bind((Action)OnNavigatePrev);
		DragComponent.NavigateToNextDelegate.Bind((Action)OnNavigateNext);
	}

	private void OnNavigatePrev()
	{
		NavigateStep(-1);
	}

	private void OnNavigateNext()
	{
		NavigateStep(1);
	}

	private void NavigateStep(int direction)
	{
		Func<bool>? canNavigate = CanNavigate;
		if ((canNavigate == null || canNavigate()) && EaseTickId == -1 && !DragState)
		{
			int num = GetCurAttachedIndex() + direction;
			if (num >= 0 && num < ElementItems.Count)
			{
				AttachByIndex(num);
			}
		}
	}

	public void SetAttachThreshold(float threshold)
	{
		AttachThreshold = threshold;
	}

	public void SetEaseDuration(float duration)
	{
		EaseDuration = duration;
	}

	public void SetChangeSpeed(int speed)
	{
		ChangeSpeed = (float)speed * 0.01f;
	}

	public void SetTrajectoryCurve(string path)
	{
		ResourceSystem.Instance.LoadAsync<UCurveFloat>(path, (Action<UCurveFloat, string>)((UCurveFloat? curve, string _) =>
		{
			TrajectoryCurve = curve;
			ApplyLayout();
		}), 100, "js_undefined");
	}

	public void SetAlphaCurve(string path)
	{
		ResourceSystem.Instance.LoadAsync<UCurveFloat>(path, (Action<UCurveFloat, string>)((UCurveFloat? curve, string _) =>
		{
			AlphaCurve = curve;
			ApplyLayout();
		}), 100, "js_undefined");
	}

	public void SetScaleCurve(string path)
	{
		ResourceSystem.Instance.LoadAsync<UCurveFloat>(path, (Action<UCurveFloat, string>)((UCurveFloat? curve, string _) =>
		{
			ScaleCurve = curve;
			ApplyLayout();
		}), 100, "js_undefined");
	}

	private float CalcAttachX()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (ElementItems.Count == 0)
		{
			return 0f;
		}
		FVector lGUISpaceCenterAbsolutePosition = ElementItems[0].GetLGUISpaceCenterAbsolutePosition();
		FVector lGUISpaceCenterAbsolutePosition2 = AttachItem.GetLGUISpaceCenterAbsolutePosition();
		return BaseXList[0] + (lGUISpaceCenterAbsolutePosition2.X - lGUISpaceCenterAbsolutePosition.X);
	}

	public int GetCurAttachedIndex()
	{
		return CurAttachedIndex;
	}

	public void AttachByIndex(int index, bool animate = true)
	{
		if (index != CurAttachedIndex)
		{
			DragState = false;
			if (CandidateIndex >= 0)
			{
				OnCandidateExit?.Invoke(CandidateIndex);
				CandidateIndex = -1;
			}
			if (CurAttachedIndex >= 0 && CurAttachedIndex != index)
			{
				OnCurrentItemUndock?.Invoke(CurAttachedIndex);
			}
			SnapToIndex(index, fireSnapped: true, animate, animate);
		}
	}

	private void OnPanelBeginDrag(ULGUIPointerEventData? eventData)
	{
		RemoveEaseTick();
		DragState = true;
		StartPointerX = GetPointerLguiPos().Item1;
		StartScrollX = ScrollX;
		CurUndocked = false;
		CandidateIndex = -1;
	}

	private void OnPanelDrag(ULGUIPointerEventData? eventData)
	{
		if (DragState)
		{
			double item = GetPointerLguiPos().Item1;
			ScrollX = (float)((double)StartScrollX + (double)ChangeSpeed * (item - StartPointerX));
			ApplyLayout();
			UpdateThresholdState();
		}
	}

	private void OnPanelEndDrag(ULGUIPointerEventData? eventData)
	{
		if (!DragState)
		{
			return;
		}
		DragState = false;
		if (!CurUndocked && CurAttachedIndex >= 0)
		{
			StartEase(DockedScrollX, null);
			return;
		}
		int num = FindNearestIndex();
		if (num >= 0)
		{
			SnapToIndex(num, fireSnapped: true, animate: true, trackCandidate: true);
		}
	}

	private void ApplyLayout()
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < ElementItems.Count; i++)
		{
			float num = BaseXList[i] + ScrollX;
			ElementItems[i].SetAnchorOffsetX(num);
			if (TrajectoryCurve != null)
			{
				ElementItems[i].SetAnchorOffsetY(TrajectoryCurve.GetFloatValue(num));
			}
			if (AlphaCurve != null)
			{
				OnItemAlphaChange?.Invoke(i, AlphaCurve.GetFloatValue(num));
			}
			if (ScaleCurve != null)
			{
				ElementItems[i].SetUIItemScale(new FVector(ScaleCurve.GetFloatValue(num)));
			}
		}
	}

	private float ItemX(int index)
	{
		return BaseXList[index] + ScrollX;
	}

	private void UpdateThresholdState()
	{
		if (!CurUndocked)
		{
			if (IsAttachedInThreshold())
			{
				return;
			}
			CurUndocked = true;
			OnCurrentItemUndock?.Invoke(CurAttachedIndex);
		}
		UpdateCandidateState();
	}

	private void UpdateCandidateState()
	{
		int num = FindNearestInThreshold();
		if (num != CandidateIndex)
		{
			if (CandidateIndex >= 0)
			{
				OnCandidateExit?.Invoke(CandidateIndex);
			}
			CandidateIndex = num;
			if (CandidateIndex >= 0)
			{
				OnCandidateEnter?.Invoke(CandidateIndex);
			}
		}
	}

	private bool IsAttachedInThreshold()
	{
		if (CurAttachedIndex < 0 || CurAttachedIndex >= ElementItems.Count)
		{
			return false;
		}
		return MathF.Abs(ItemX(CurAttachedIndex) - AttachX) < AttachThreshold;
	}

	private int FindNearestInThreshold()
	{
		int result = -1;
		float num = float.MaxValue;
		for (int i = 0; i < ElementItems.Count; i++)
		{
			float num2 = MathF.Abs(ItemX(i) - AttachX);
			if (num2 < AttachThreshold && num2 < num)
			{
				num = num2;
				result = i;
			}
		}
		return result;
	}

	private int FindNearestIndex()
	{
		int result = -1;
		float num = float.MaxValue;
		for (int i = 0; i < ElementItems.Count; i++)
		{
			float num2 = MathF.Abs(ItemX(i) - AttachX);
			if (num2 < num)
			{
				num = num2;
				result = i;
			}
		}
		return result;
	}

	private void SnapToIndex(int index, bool fireSnapped, bool animate = true, bool trackCandidate = false)
	{
		if (index < 0 || index >= ElementItems.Count)
		{
			return;
		}
		float num = AttachX - BaseXList[index];
		CurAttachedIndex = index;
		DockedScrollX = num;
		if (!animate)
		{
			RemoveEaseTick();
			ScrollX = num;
			ApplyLayout();
			if (fireSnapped)
			{
				FinishSnap(index);
			}
			return;
		}
		StartEase(num, () =>
		{
			if (fireSnapped)
			{
				FinishSnap(index);
			}
		}, trackCandidate);
	}

	private void FinishSnap(int index)
	{
		CurUndocked = false;
		CandidateIndex = -1;
		OnSnapped?.Invoke(index);
	}

	private void StartEase(float targetScroll, Action? onDone, bool trackCandidate = false)
	{
		RemoveEaseTick();
		EaseStartScroll = ScrollX;
		EaseTargetScroll = targetScroll;
		EaseElapsed = 0f;
		EaseDoneCallback = onDone;
		EaseTrackCandidate = trackCandidate;
		EaseTickId = TickSystem.Instance.Add((Action<float>)OnEaseTick, "RoleElementEaseTick", (ETickingGroup)0, true, 0, true).Id;
	}

	private void OnEaseTick(float _)
	{
		EaseElapsed += Time.Instance.DeltaTime;
		float num = ((EaseDuration <= 0f) ? 1f : Math.Clamp(EaseElapsed / EaseDuration, 0f, 1f));
		float num2 = 1f - num;
		float num3 = 1f - num2 * num2 * num2;
		ScrollX = EaseStartScroll + (EaseTargetScroll - EaseStartScroll) * num3;
		ApplyLayout();
		if (EaseTrackCandidate)
		{
			UpdateCandidateState();
		}
		if (num >= 1f)
		{
			RemoveEaseTick();
			Action? easeDoneCallback = EaseDoneCallback;
			EaseDoneCallback = null;
			easeDoneCallback?.Invoke();
		}
	}

	private void RemoveEaseTick()
	{
		if (EaseTickId != -1)
		{
			TickSystem.Instance.Remove(EaseTickId);
			EaseTickId = -1;
		}
	}

	private (double, double) GetPointerLguiPos()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		Nullable pointerEventDataPosition = LguiEventSystemManager.Instance.GetPointerEventDataPosition(0);
		Vector2D val = Vector2D.Create((double)pointerEventDataPosition.Value.X, (double)pointerEventDataPosition.Value.Y);
		ULGUICanvasScaler canvasScaler = UiLayer.Instance.UiRootItem.GetCanvasScaler();
		FVector2D val2 = val.ToUeVector2D(false);
		val.FromUeVector2D((IVector2D)(object)canvasScaler.ConvertPositionFromViewportToLGUICanvas(ref val2));
		return (val.X, val.Y);
	}

	public void Dispose()
	{
		RemoveEaseTick();
		DragState = false;
		CandidateIndex = -1;
		((FScriptDelegate)DragComponent.OnPointerBeginDragCallBack).Unbind();
		((FScriptDelegate)DragComponent.OnPointerDragCallBack).Unbind();
		((FScriptDelegate)DragComponent.OnPointerEndDragCallBack).Unbind();
		((FScriptDelegate)DragComponent.NavigateToPrevDelegate).Unbind();
		((FScriptDelegate)DragComponent.NavigateToNextDelegate).Unbind();
	}
}

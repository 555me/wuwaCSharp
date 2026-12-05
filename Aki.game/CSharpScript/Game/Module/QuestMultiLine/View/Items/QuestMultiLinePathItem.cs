using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.QuestMultiLine.QuestMultiLineData;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuestMultiLine.View.Items;

public class QuestMultiLinePathItem : UiPanelBase
{
	private TimerHandle? DrawTimerHandle;

	private CatmullRomCurve? FollowCurve;

	private List<Vector>? FollowPresampled;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUI2DLineRaw)),
			(1, typeof(UUISprite))
		};
	}

	public void DrawPath(QuestMultiLineComponentData componentData)
	{
		DrawPathByPoints(componentData.AnimMovePoint);
	}

	public void DrawPathByPoints(IntVector2D[] points)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (points != null && points.Length >= 2)
		{
			List<Vector> list = new List<Vector>(points.Length);
			for (int i = 0; i < points.Length; i++)
			{
				IntVector2D val = points[i];
				list.Add(Vector.Create((double)val.X, (double)val.Y, 0.0));
			}
			DrawPathByPoints(list);
		}
	}

	public void DrawPathByPoints(IReadOnlyList<Vector> points)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		if (points != null && points.Count >= 2)
		{
			RootItem.SetUIActive(true);
			RootItem.SetAnchorOffset(new FVector2D(0f, 0f));
			CatmullRomCurve catmullRomCurve = new CatmullRomCurve(points);
			List<Vector> points2 = catmullRomCurve.GetPoints();
			FollowCurve = catmullRomCurve;
			FollowPresampled = points2;
			TArray<FVector2D> val = QuestMultiLineUtils.PointArrayToVectorArray(points2);
			UUI2DLineRaw uiLineRaw = GetUiLineRaw(0);
			if (uiLineRaw != null)
			{
				((UUI2DLineRendererBase)uiLineRaw).SetEndType((EUI2DLineRenderer_EndType)0);
				uiLineRaw.SetPoints(ref val, false);
			}
			Vector derivative = catmullRomCurve.GetDerivative(1.0);
			UUISprite? sprite = GetSprite(1);
			Rotator val2 = Rotator.Create();
			val2.Yaw = (float)(Math.Atan2(derivative.Y, derivative.X) * 180.0 / Math.PI);
			FRotator val3 = val2.ToUeRotator();
			((UUIItem)sprite).SetUIRelativeRotation(ref val3);
			((UUIItem)sprite).SetAnchorOffset(val.Get(val.Num() - 1));
		}
	}

	public void SetVisibleForAnim(bool visible)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(visible);
		}
		if (visible)
		{
			UUIItem? rootItem2 = RootItem;
			if (rootItem2 != null)
			{
				rootItem2.SetAlpha(1f);
			}
		}
	}

	public void SetVisibleProgress(float t)
	{
		if (FollowCurve == null || FollowPresampled == null)
		{
			return;
		}
		UUI2DLineRaw uiLineRaw = GetUiLineRaw(0);
		if (uiLineRaw == null)
		{
			return;
		}
		if (t >= 1f)
		{
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetUIActive(false);
			}
			return;
		}
		float num = Math.Max(0f, t);
		Vector point = FollowCurve.GetPoint(num);
		int num2 = Math.Min(FollowPresampled.Count, (int)Math.Ceiling(num * 100f));
		List<Vector> list = new List<Vector> { Vector.Create(point.X, point.Y, 0.0) };
		for (int i = num2; i < FollowPresampled.Count; i++)
		{
			list.Add(FollowPresampled[i]);
		}
		if (list.Count < 2)
		{
			Vector val = FollowPresampled[FollowPresampled.Count - 1];
			list.Add(Vector.Create(val.X, val.Y, 0.0));
		}
		TArray<FVector2D> val2 = QuestMultiLineUtils.PointArrayToVectorArray(list);
		uiLineRaw.SetPoints(ref val2, false);
	}

	public void PlayDrawProgressively(QuestMultiLineComponentData componentData, float? speedUiPxPerSec = null, Action? onComplete = null)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Expected Obj, but got Unknown
		StopDraw();
		IntVector2D[] animMovePoint = componentData.AnimMovePoint;
		if (animMovePoint == null || animMovePoint.Length < 2)
		{
			onComplete?.Invoke();
			return;
		}
		RootItem.SetUIActive(true);
		RootItem.SetAnchorOffset(new FVector2D(0f, 0f));
		UUI2DLineRaw lineRaw = GetUiLineRaw(0);
		if (lineRaw == null)
		{
			onComplete?.Invoke();
			return;
		}
		((UUI2DLineRendererBase)lineRaw).SetEndType((EUI2DLineRenderer_EndType)0);
		CatmullRomCurve curve = new CatmullRomCurve(animMovePoint);
		List<Vector> presampled = curve.GetPoints();
		FollowCurve = curve;
		FollowPresampled = presampled;
		UUISprite arrowSprite = GetSprite(1);
		float num = speedUiPxPerSec ?? ((float)componentData.PathSpeed);
		if (num <= 0f)
		{
			ApplyFullPath(lineRaw, arrowSprite, curve, presampled);
			onComplete?.Invoke();
			return;
		}
		ICatmullRomArcLengthLookup arcLengthLookup = CatmullRomCurve.CreateArcLengthLookup(curve, 100);
		double totalArcLength = arcLengthLookup.TotalLength;
		if (totalArcLength <= 0.0)
		{
			ApplyFullPath(lineRaw, arrowSprite, curve, presampled);
			onComplete?.Invoke();
			return;
		}
		ApplyProgress(lineRaw, arrowSprite, curve, presampled, 0f);
		float speedAlongCurvePxPerMs = num / 1000f;
		double traveledArcLength = 0.0;
		TimerHandle val = TimerSystem.Instance.Forever((TTimerAction)((float delta) =>
		{
			traveledArcLength = Math.Min(totalArcLength, traveledArcLength + (double)(speedAlongCurvePxPerMs * delta));
			double parameterByArcLength = CatmullRomCurve.GetParameterByArcLength(arcLengthLookup, traveledArcLength);
			ApplyProgress(lineRaw, arrowSprite, curve, presampled, (float)parameterByArcLength);
			if (traveledArcLength >= totalArcLength)
			{
				ApplyFullPath(lineRaw, arrowSprite, curve, presampled);
				TimerHandle? drawTimerHandle = DrawTimerHandle;
				if (drawTimerHandle != null)
				{
					drawTimerHandle.Remove();
				}
				DrawTimerHandle = null;
				onComplete?.Invoke();
			}
		}), 20f, 1f, (Stat)null, "QuestMultiLinePathItem.PlayDrawProgressively", true);
		if (val != null)
		{
			DrawTimerHandle = val;
		}
	}

	public void StopDraw()
	{
		if (DrawTimerHandle != null)
		{
			DrawTimerHandle.Remove();
			DrawTimerHandle = null;
		}
	}

	protected override void OnBeforeDestroy()
	{
		StopDraw();
	}

	private void ApplyProgress(UUI2DLineRaw lineRaw, UUISprite arrowSprite, CatmullRomCurve curve, IReadOnlyList<Vector> presampled, float t)
	{
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		float num = Math.Min(1f, Math.Max(0f, t));
		int num2 = Math.Max(1, (int)Math.Floor(num * 100f));
		List<Vector> list = new List<Vector>();
		for (int i = 0; i < num2 && i < presampled.Count; i++)
		{
			list.Add(presampled[i]);
		}
		Vector point = curve.GetPoint(num);
		if (list.Count == 0)
		{
			list.Add(presampled[0]);
		}
		list.Add(Vector.Create(point.X, point.Y, 0.0));
		TArray<FVector2D> val = QuestMultiLineUtils.PointArrayToVectorArray(list);
		lineRaw.SetPoints(ref val, false);
		Vector derivative = curve.GetDerivative(num);
		Rotator val2 = Rotator.Create();
		val2.Yaw = (float)(Math.Atan2(derivative.Y, derivative.X) * 180.0 / Math.PI);
		FRotator val3 = val2.ToUeRotator();
		((UUIItem)arrowSprite).SetUIRelativeRotation(ref val3);
		((UUIItem)arrowSprite).SetAnchorOffset(new FVector2D((float)point.X, (float)point.Y));
	}

	private void ApplyFullPath(UUI2DLineRaw lineRaw, UUISprite arrowSprite, CatmullRomCurve curve, IReadOnlyList<Vector> presampled)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		TArray<FVector2D> val = QuestMultiLineUtils.PointArrayToVectorArray(presampled);
		lineRaw.SetPoints(ref val, false);
		Vector derivative = curve.GetDerivative(1.0);
		Rotator val2 = Rotator.Create();
		val2.Yaw = (float)(Math.Atan2(derivative.Y, derivative.X) * 180.0 / Math.PI);
		FRotator val3 = val2.ToUeRotator();
		((UUIItem)arrowSprite).SetUIRelativeRotation(ref val3);
		((UUIItem)arrowSprite).SetAnchorOffset(val.Get(val.Num() - 1));
	}
}

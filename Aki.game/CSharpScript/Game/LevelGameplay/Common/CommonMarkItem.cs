using System;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.Common;

public class CommonMarkItem : UiPanelBase
{
	protected FVector2D ScreenPositionRef = new FVector2D(0f, 0f);

	protected readonly Vector2D ScreenPosition = Vector2D.Create();

	protected readonly Vector2D LastScreenPosition = Vector2D.Create();

	private readonly Vector2D ScreenPositionWithoutClamp = Vector2D.Create();

	protected readonly Vector2D PointTransport = Vector2D.Create(1.0, -1.0);

	private bool LastInRange;

	protected bool InRange;

	private readonly float LimitA;

	private readonly float LimitB;

	protected FVectorDouble TargetPosition;

	protected readonly Vector2D Center;

	public CommonMarkItem(in FVectorDouble targetPosition, Vector2D? center = null)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		TargetPosition = targetPosition;
		Center = center ?? Vector2D.Create(0.0, 0.0);
		UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
		LimitA = Math.Min(1176f, (((uiRootItem != null) ? uiRootItem.GetWidth() : 0f) - 1008f) / 2f);
		LimitB = Math.Min(712.5f, (((uiRootItem != null) ? uiRootItem.GetHeight() : 0f) - 495f) / 2f);
	}

	public Vector2D GetScreenPositionWithoutClamp(Vector2D? inVector = null)
	{
		if (inVector != null)
		{
			inVector.DeepCopy(ScreenPositionWithoutClamp);
			return inVector;
		}
		return ScreenPositionWithoutClamp;
	}

	protected bool IsInRange()
	{
		return InRange;
	}

	protected virtual void InRangeStateChanged(bool bInRange, bool bFirst = false)
	{
	}

	protected virtual void OnScreenPositionChanged(bool bInRange)
	{
	}

	public virtual void OnTick(float delta)
	{
		UpdatePositionAndRotation();
	}

	protected void UpdatePositionAndRotation()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		_ = TargetPosition;
		TsCharacterController characterController = Global.CharacterController;
		if (characterController == null)
		{
			return;
		}
		bool flag = UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref TargetPosition, ref ScreenPositionRef, false);
		if (!flag)
		{
			FTransformDouble value = CameraModel.Instance.MainModel.CameraTransform.Value;
			FVectorDouble val = value.InverseTransformPositionNoScale(ref TargetPosition);
			val.X = 0.0 - val.X;
			FVectorDouble val2 = value.TransformPositionNoScale(ref val);
			UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val2, ref ScreenPositionRef, false);
		}
		ScreenPosition.Set((double)ScreenPositionRef.X, (double)ScreenPositionRef.Y);
		if (!LastScreenPosition.Equals(ScreenPosition, 1.0))
		{
			LastScreenPosition.DeepCopy(ScreenPosition);
			BattleUiModel instance = BattleUiModel.Instance;
			ScreenPosition.MultiplyEqual((double)instance.ScreenPositionScale).AdditionEqual(instance.ScreenPositionOffset).MultiplyEqual(PointTransport);
			ScreenPositionWithoutClamp.DeepCopy(ScreenPosition);
			InRange = ClampToEllipse(ScreenPosition, flag);
			if (InRange != LastInRange)
			{
				InRangeStateChanged(InRange);
			}
			LastInRange = InRange;
			Vector2D val3 = ScreenPosition.AdditionEqual(Center);
			RootItem.SetAnchorOffset(val3.ToUeVector2D(false));
			OnScreenPositionChanged(InRange);
		}
	}

	protected virtual bool ClampToEllipse(Vector2D vector, bool inFront)
	{
		double x = vector.X;
		double y = vector.Y;
		float limitA = LimitA;
		float limitB = LimitB;
		if (inFront && x * x / (double)(limitA * limitA) + y * y / (double)(limitB * limitB) <= 1.0)
		{
			return true;
		}
		double num = (double)(limitA * limitB) / Math.Sqrt((double)(limitB * limitB) * x * x + (double)(limitA * limitA) * y * y);
		vector.MultiplyEqual(num);
		return false;
	}
}

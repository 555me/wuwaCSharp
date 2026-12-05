using System;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AngleCalculator : IStaticVariableResetter
{
	public static double[] AngleList;

	static AngleCalculator()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		AngleList = new double[10] { -180.0, -157.5, -112.5, -67.5, -22.5, 22.5, 67.5, 112.5, 157.5, 180.0 };
	}

	public static void ResetStaticDefaultValue()
	{
		AngleList = null;
	}

	public static float GetVectorAngle(Vector aVector, Vector bVector)
	{
		Vector val = Vector.Create();
		Vector.CrossProduct(aVector, bVector, val);
		float num = UKismetMathLibrary.DegAcos((float)(MathUtils.Instance.DotProduct((IVector)(object)aVector, (IVector)(object)bVector) / (aVector.Size() * bVector.Size())));
		if (val.Z > 0.0)
		{
			return num * -1f;
		}
		return num;
	}

	public static int AngleToAreaIndex(double angle)
	{
		int num = AngleList.Length - 2;
		for (int i = 0; i < AngleList.Length - 1; i++)
		{
			if (AngleList[i] <= angle && angle < AngleList[i + 1])
			{
				int num2 = num - i;
				if (num2 != 0)
				{
					return num2;
				}
				return num;
			}
		}
		return num;
	}

	public static Vector2D ConvertLguiPosToScreenPos(double x, double y)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
		Vector2D val = Vector2D.Create(x, y);
		ULGUICanvasScaler canvasScaler = UiLayer.Instance.UiRootItem.GetCanvasScaler();
		FVector2D val2 = val.ToUeVector2D(false);
		FVector2D val3 = canvasScaler.ConvertPositionFromLGUICanvasToViewport(ref val2);
		val3.X = MathCommon.Clamp(val3.X, 0f, uiRootItem.GetWidth());
		val3.Y = MathCommon.Clamp(val3.Y, 0f, uiRootItem.GetHeight());
		return new Vector2D((double)val3.X, (double)val3.Y);
	}
}

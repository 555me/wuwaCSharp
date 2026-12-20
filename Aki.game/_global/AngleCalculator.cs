using System;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AngleCalculator : IStaticVariableResetter
{
	private static double[] AngleList;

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

	public static int AngleToAreaIndex(ERouletteType rouletteType, double angle)
	{
		return RouletteModel.Instance.GetRouletteComponentType(rouletteType) switch
		{
			ERouletteComponentType.EightDirections => AngleToAreaIndex_8Directions(angle), 
			ERouletteComponentType.FourDirections => AngleToAreaIndex_4Directions(angle), 
			_ => 0, 
		};
	}

	public static Vector2D ConvertLguiPosToScreenPos(double x, double y)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
		FVector2D val = new FVector2D((float)x, (float)y);
		FVector2D val2 = uiRootItem.GetCanvasScaler().ConvertPositionFromLGUICanvasToViewport(ref val);
		val2.X = MathCommon.Clamp(val2.X, 0f, uiRootItem.GetWidth());
		val2.Y = MathCommon.Clamp(val2.Y, 0f, uiRootItem.GetHeight());
		return new Vector2D((double)val2.X, (double)val2.Y);
	}

	private static int AngleToAreaIndex_8Directions(double angle)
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

	private static int AngleToAreaIndex_4Directions(double angle)
	{
		if (!(angle < -135.0))
		{
			if (!(angle < -45.0))
			{
				if (!(angle < 45.0))
				{
					if (angle < 135.0)
					{
						return 1;
					}
					return 4;
				}
				return 2;
			}
			return 3;
		}
		return 4;
	}
}

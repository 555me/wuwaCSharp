using System.Globalization;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MotorcycleSpeedColorMachine
{
	private const int COLOR_NUM = 4;

	private const int DURATION = 350;

	private readonly double[] CurrentColorValues = new double[4];

	private readonly double[] TargetColorValues = new double[4];

	private readonly double[] Speed = new double[4];

	private string TargetColor = string.Empty;

	private FLinearColor Color;

	private bool IsLerpFinish;

	public int Duration = 350;

	public void Init(string color, int? duration = null)
	{
		TargetColor = color;
		ParseColorValues(color, TargetColorValues);
		for (int i = 0; i < 4; i++)
		{
			CurrentColorValues[i] = TargetColorValues[i];
		}
		if (duration.HasValue)
		{
			Duration = duration.Value;
			for (int j = 0; j < 4; j++)
			{
				Speed[j] = 0.0;
			}
		}
		IsLerpFinish = true;
		UpdateColorByCurrentColor();
	}

	private void UpdateColorByCurrentColor()
	{
		Color.R = (float)(CurrentColorValues[0] / 255.0);
		Color.G = (float)(CurrentColorValues[1] / 255.0);
		Color.B = (float)(CurrentColorValues[2] / 255.0);
		Color.A = (float)(CurrentColorValues[3] / 255.0);
	}

	private void ParseColorValues(string color, double[] outValues)
	{
		for (int i = 0; i < 4; i++)
		{
			int num = i * 2;
			if (num + 2 <= color.Length)
			{
				outValues[i] = int.Parse(color.Substring(num, 2), NumberStyles.HexNumber);
			}
			else
			{
				outValues[i] = 255.0;
			}
		}
	}

	public void SetTargetColor(string color)
	{
		if (!(color == TargetColor))
		{
			TargetColor = color;
			ParseColorValues(color, TargetColorValues);
			for (int i = 0; i < 4; i++)
			{
				Speed[i] = (TargetColorValues[i] - CurrentColorValues[i]) / (double)Duration;
			}
			IsLerpFinish = false;
		}
	}

	public bool Update(double delta)
	{
		if (IsLerpFinish)
		{
			return false;
		}
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			double num2 = Speed[i];
			if (num2 == 0.0)
			{
				num++;
				continue;
			}
			CurrentColorValues[i] += num2 * delta;
			if (num2 > 0.0)
			{
				if (CurrentColorValues[i] >= TargetColorValues[i])
				{
					CurrentColorValues[i] = TargetColorValues[i];
					Speed[i] = 0.0;
					num++;
				}
			}
			else if (CurrentColorValues[i] <= TargetColorValues[i])
			{
				CurrentColorValues[i] = TargetColorValues[i];
				Speed[i] = 0.0;
				num++;
			}
		}
		UpdateColorByCurrentColor();
		if (num == 4)
		{
			IsLerpFinish = true;
		}
		return true;
	}

	public FLinearColor GetColor()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return Color;
	}
}

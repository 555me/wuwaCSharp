using System;

public class EasingLibrary
{
	public static double EaseInSine(float x)
	{
		return 1.0 - Math.Cos((double)x * Math.PI / 2.0);
	}

	public static double EaseOutSine(float x)
	{
		return Math.Sin((double)x * Math.PI / 2.0);
	}

	public static double EaseInOutSine(float x)
	{
		return (0.0 - (Math.Cos(Math.PI * (double)x) - 1.0)) / 2.0;
	}

	public static float EaseInQuad(float x)
	{
		return x * x;
	}

	public static float EaseOutQuad(float x)
	{
		return 1f - (1f - x) * (1f - x);
	}

	public static double EaseInOutQuad(float x)
	{
		if (!(x < 0.5f))
		{
			return 1.0 - Math.Pow(-2f * x + 2f, 2.0) / 2.0;
		}
		return 2f * x * x;
	}

	public static float EaseInCubic(float x)
	{
		return x * x * x;
	}

	public static double EaseOutCubic(float x)
	{
		return 1.0 - Math.Pow(1f - x, 3.0);
	}

	public static double EaseInOutCubic(float x)
	{
		if (!(x < 0.5f))
		{
			return 1.0 - Math.Pow(-2f * x + 2f, 3.0) / 2.0;
		}
		return 4f * x * x * x;
	}

	public static float EaseInQuart(float x)
	{
		return x * x * x * x;
	}

	public static double EaseOutQuart(float x)
	{
		return 1.0 - Math.Pow(1f - x, 4.0);
	}

	public static double EaseInOutQuart(float x)
	{
		if (!(x < 0.5f))
		{
			return 1.0 - Math.Pow(-2f * x + 2f, 4.0) / 2.0;
		}
		return 8f * x * x * x * x;
	}

	public static float EaseInQuint(float x)
	{
		return x * x * x * x * x;
	}

	public static double EaseOutQuint(float x)
	{
		return 1.0 - Math.Pow(1f - x, 5.0);
	}

	public static double EaseInOutQuint(float x)
	{
		if (!(x < 0.5f))
		{
			return 1.0 - Math.Pow(-2f * x + 2f, 5.0) / 2.0;
		}
		return 16f * x * x * x * x * x;
	}

	public static double EaseInExpo(float x)
	{
		if (x != 0f)
		{
			return Math.Pow(2.0, 10f * x - 10f);
		}
		return 0.0;
	}

	public static double EaseOutExpo(float x)
	{
		if (x != 1f)
		{
			return 1.0 - Math.Pow(2.0, -10f * x);
		}
		return 1.0;
	}

	public static double EaseInOutExpo(float x)
	{
		if (x != 0f)
		{
			if (x != 1f)
			{
				if (!(x < 0.5f))
				{
					return (2.0 - Math.Pow(2.0, -20f * x + 10f)) / 2.0;
				}
				return Math.Pow(2.0, 20f * x - 10f) / 2.0;
			}
			return 1.0;
		}
		return 0.0;
	}

	public static double EaseInCirc(float x)
	{
		return 1.0 - Math.Sqrt(1.0 - Math.Pow(x, 2.0));
	}

	public static double EaseOutCirc(float x)
	{
		return Math.Sqrt(1.0 - Math.Pow(x - 1f, 2.0));
	}

	public static double EaseInOutCirc(float x)
	{
		if (!(x < 0.5f))
		{
			return (Math.Sqrt(1.0 - Math.Pow(-2f * x + 2f, 2.0)) + 1.0) / 2.0;
		}
		return (1.0 - Math.Sqrt(1.0 - Math.Pow(2f * x, 2.0))) / 2.0;
	}

	public static float EaseInBack(float x)
	{
		float num = 1.70158f;
		return (num + 1f) * x * x * x - num * x * x;
	}

	public static double EaseOutBack(float x)
	{
		float num = 1.70158f;
		float num2 = num + 1f;
		return 1.0 + (double)num2 * Math.Pow(x - 1f, 3.0) + (double)num * Math.Pow(x - 1f, 2.0);
	}

	public static double EaseInOutBack(float x)
	{
		float num = 1.70158f * 1.525f;
		if (!(x < 0.5f))
		{
			return (Math.Pow(2f * x - 2f, 2.0) * (double)((num + 1f) * (x * 2f - 2f) + num) + 2.0) / 2.0;
		}
		return Math.Pow(2f * x, 2.0) * (double)((num + 1f) * 2f * x - num) / 2.0;
	}

	public static double EaseInElastic(float x)
	{
		double num = Math.PI * 2.0 / 3.0;
		if (x != 0f)
		{
			if (x != 1f)
			{
				return (0.0 - Math.Pow(2.0, 10f * x - 10f)) * Math.Sin((double)(x * 10f - 10.75f) * num);
			}
			return 1.0;
		}
		return 0.0;
	}

	public static double EaseOutElastic(float x)
	{
		double num = Math.PI * 2.0 / 3.0;
		if (x != 0f)
		{
			if (x != 1f)
			{
				return Math.Pow(2.0, -10f * x) * Math.Sin((double)(x * 10f - 0.75f) * num) + 1.0;
			}
			return 1.0;
		}
		return 0.0;
	}

	public static double EaseInOutElastic(float x)
	{
		double num = Math.PI * 4.0 / 9.0;
		if (x != 0f)
		{
			if (x != 1f)
			{
				if (!(x < 0.5f))
				{
					return Math.Pow(2.0, -20f * x + 10f) * Math.Sin((double)(20f * x - 11.125f) * num) / 2.0 + 1.0;
				}
				return (0.0 - Math.Pow(2.0, 20f * x - 10f) * Math.Sin((double)(20f * x - 11.125f) * num)) / 2.0;
			}
			return 1.0;
		}
		return 0.0;
	}

	public static float EaseInBounce(float x)
	{
		return 1f - EaseOutBounce(1f - x);
	}

	public static float EaseOutBounce(float x)
	{
		float num = 7.5625f;
		float num2 = 2.75f;
		if (x < 1f / num2)
		{
			return num * x * x;
		}
		if (x < 2f / num2)
		{
			float num3 = x - 1.5f / num2;
			return num * num3 * num3 + 0.75f;
		}
		if (x < 2.5f / num2)
		{
			float num4 = x - 2.25f / num2;
			return num * num4 * num4 + 0.9375f;
		}
		float num5 = x - 2.625f / num2;
		return num * num5 * num5 + 63f / 64f;
	}

	public static float EaseInOutBounce(float x)
	{
		if (!(x < 0.5f))
		{
			return (1f + EaseOutBounce(2f * x - 1f)) / 2f;
		}
		return (1f - EaseOutBounce(1f - 2f * x)) / 2f;
	}
}

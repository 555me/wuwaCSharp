using System;

namespace UnrealEngine.Utils;

public class Parse
{
	public static bool Value(string[] splitString, string match, ref byte value)
	{
		foreach (string text in splitString)
		{
			int num = text.IndexOf(match, StringComparison.OrdinalIgnoreCase);
			if (num >= 0 && byte.TryParse(text.AsSpan(num + match.Length), out value))
			{
				return true;
			}
		}
		return false;
	}

	public static bool Value(string[] splitString, string match, ref float value)
	{
		foreach (string text in splitString)
		{
			int num = text.IndexOf(match, StringComparison.OrdinalIgnoreCase);
			if (num >= 0 && float.TryParse(text.AsSpan(num + match.Length), out value))
			{
				return true;
			}
		}
		return false;
	}

	public static bool Value(string[] splitString, string match, ref double value)
	{
		foreach (string text in splitString)
		{
			int num = text.IndexOf(match, StringComparison.OrdinalIgnoreCase);
			if (num >= 0 && double.TryParse(text.AsSpan(num + match.Length), out value))
			{
				return true;
			}
		}
		return false;
	}

	public static bool ParseVector(string str, out float x, out float y, out float z)
	{
		x = (y = (z = 0f));
		string[] array = str.Split(',');
		if (array.Length < 3)
		{
			return false;
		}
		if (float.TryParse(array[0], out x) && float.TryParse(array[1], out y))
		{
			return float.TryParse(array[2], out z);
		}
		return false;
	}
}

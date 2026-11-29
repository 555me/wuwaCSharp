using System;
using System.Text;

namespace CSharpScript.Core.Utils;

public class RomanNumeralUtils : IStaticVariableResetter
{
	private static StringBuilder? StaticBuilder;

	private static (int Value, string Symbol)[] RomanNumerals;

	private static int MaxRomanNumeral;

	static RomanNumeralUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		MaxRomanNumeral = 3999;
		StaticBuilder = new StringBuilder();
		RomanNumerals = new (int, string)[13]
		{
			(1000, "M"),
			(900, "CM"),
			(500, "D"),
			(400, "CD"),
			(100, "C"),
			(90, "XC"),
			(50, "L"),
			(40, "XL"),
			(10, "X"),
			(9, "IX"),
			(5, "V"),
			(4, "IV"),
			(1, "I")
		};
	}

	public static void ResetStaticDefaultValue()
	{
		MaxRomanNumeral = 0;
		RomanNumerals = null;
		StaticBuilder = null;
	}

	public static string ConvertToRoman(int number)
	{
		if (!IsValidInput(number))
		{
			return string.Empty;
		}
		StringBuilder staticBuilder = StaticBuilder;
		staticBuilder.Clear();
		int num = number;
		(int, string)[] romanNumerals = RomanNumerals;
		for (int i = 0; i < romanNumerals.Length; i++)
		{
			(int, string) tuple = romanNumerals[i];
			int num2 = num / tuple.Item1;
			if (num2 > 0)
			{
				for (int j = 0; j < num2; j++)
				{
					staticBuilder.Append(tuple.Item2);
				}
				num -= tuple.Item1 * num2;
			}
		}
		return staticBuilder.ToString();
	}

	private static bool IsValidInput(int number)
	{
		if (number > 0)
		{
			return number <= MaxRomanNumeral;
		}
		return false;
	}

	public static bool IsValidRange(int number)
	{
		return IsValidInput(number);
	}
}

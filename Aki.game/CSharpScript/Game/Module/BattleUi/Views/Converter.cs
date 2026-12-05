using System;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class Converter
{
	private static readonly string CodeTable = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

	public static string Convert(string inputStr, int baseNum, int to)
	{
		if (baseNum == to)
		{
			return inputStr;
		}
		if (to < 2 || to > 62 || baseNum < 2 || baseNum > 62)
		{
			return "";
		}
		double num = ConvertToDecimal(inputStr, baseNum);
		string text = "";
		while (num > 0.0)
		{
			text = CodeTable[(int)num % to] + text;
			num = Math.Floor(num / (double)to);
		}
		return text;
	}

	private static double ConvertToDecimal(string inputStr, int baseNum)
	{
		double num = 0.0;
		for (int i = 0; i < inputStr.Length; i++)
		{
			num += (double)CodeTable.IndexOf(inputStr[i]) * Math.Pow(baseNum, inputStr.Length - i - 1);
		}
		return num;
	}
}

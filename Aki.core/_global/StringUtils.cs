using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.RegularExpressions;

public static class StringUtils
{
	public const string ZERO_STRING = "0";

	public const string ONE_STRING = "1";

	public const string EMPTY_STRING = "";

	public const string LINE_BREAK_STRING = "\n";

	public const string TAB_STRING = "\t";

	public const string SLASH_STRING = "/";

	public const string SPEED_STRING = "/s";

	public const string NONE_STRING = "None";

	public const string EQUAL = "=";

	public const string NOT_EQUAL = "!=";

	public const string LESS_THAN = "<";

	public const string LESS_EQUAL_THAN = "<=";

	public const string GRATHER_THAN = ">";

	public const string GRATHER_EQUAL_THAN = ">=";

	private const string REG_PATTERN = "{[0-9]+}";

	private const string REG_FLAGS = "g";

	private const string UTF8_BOM_HEAD = "\ufeff";

	[StaticVariableRuleIgnore]
	private static readonly Regex FormatRegex = new Regex("{[0-9]+}", RegexOptions.None);

	[StaticVariableRuleIgnore]
	private static readonly StringBuilder StaticBuilder = new StringBuilder();

	[StaticVariableRuleIgnore]
	private static readonly Regex FormatRegexNew = new Regex("\\{(\\d+)\\}", RegexOptions.None);

	public static string Format(string inString, params string?[] args)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		foreach (Match item in FormatRegexNew.Matches(inString))
		{
			int num2 = int.Parse(item.Groups[1].Value);
			stringBuilder.Append(inString.Substring(num, item.Index - num));
			stringBuilder.Append((num2 < args.Length) ? (args[num2] ?? $"{{{num2}}}") : $"{{{num2}}}");
			num = item.Index + item.Length;
		}
		stringBuilder.Append(inString.Substring(num));
		return stringBuilder.ToString();
	}

	public static string FormatStaticBuilder(string inString, params object[] args)
	{
		string[] array = FormatRegex.Split(inString);
		StringBuilder staticBuilder = StaticBuilder;
		staticBuilder.Clear();
		int i = 0;
		for (int num = array.Length; i < num; i++)
		{
			staticBuilder.Append(array[i]);
			if (i != array.Length - 1)
			{
				staticBuilder.Append((i >= args.Length) ? $"{{{i}}}" : args[i]?.ToString());
			}
		}
		return staticBuilder.ToString();
	}

	public static string Uint8ArrayToString(byte[] array)
	{
		byte b = 0;
		byte b2 = 0;
		byte b3 = 0;
		List<string> list = new List<string>();
		int num = array.Length;
		int num2 = 0;
		while (num2 < num)
		{
			b = array[num2++];
			switch (b >> 4)
			{
			case 0:
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
			{
				char c = (char)b;
				list.Add(c.ToString());
				break;
			}
			case 12:
			case 13:
				b2 = array[num2++];
				list.Add(((char)(((b & 0x1F) << 6) | (b2 & 0x3F))).ToString());
				break;
			case 14:
				b2 = array[num2++];
				b3 = array[num2++];
				list.Add(((char)(((b & 0xF) << 12) | ((b2 & 0x3F) << 6) | (b3 & 0x3F))).ToString());
				break;
			}
		}
		return string.Join("", list);
	}

	public static int GetStringRealCount(string src)
	{
		int num = 0;
		int length = src.Length;
		int num2 = -1;
		for (int i = 0; i < length; i++)
		{
			num2 = src[i];
			num = ((num2 < 0 || num2 > 128) ? (num + 2) : (num + 1));
		}
		return num;
	}

	public static bool IsEmpty([NotNullWhen(false)] string? content)
	{
		return string.IsNullOrEmpty(content);
	}

	public static string ParseTabAndLine(string content)
	{
		return content.Replace("\\n", "\n").Replace("\\r", "").Replace("\\t", "\t");
	}

	public static bool IsIpAddress(string serverIp)
	{
		string pattern = "((\\d|[1-9]\\d|1\\d\\d|2[0-4]\\d|25[0-5])\\.){3}(\\d|[1-9]\\d|1\\d\\d|2[0-4]\\d|25[0-5])";
		return Regex.IsMatch(serverIp, pattern);
	}

	public static bool IsBlank(string? content)
	{
		return string.IsNullOrWhiteSpace(content);
	}

	public static bool IsNothing(string content)
	{
		if (IsEmpty(content))
		{
			return true;
		}
		return content == "None";
	}

	public static List<List<string>> ParseCsvContent(string content)
	{
		string text = "";
		List<string> list = new List<string> { "" };
		List<List<string>> list2 = new List<List<string>>();
		list2.Add(list);
		int num = 0;
		int num2 = 0;
		bool flag = true;
		string text2 = (content.StartsWith("\ufeff") ? content.Replace("\ufeff", "") : content);
		for (int i = 0; i < text2.Length; i++)
		{
			char c = text2[i];
			if (c == '"')
			{
				if (flag && c.ToString() == text)
				{
					list[num] += c;
				}
				flag = !flag;
			}
			else if ((c == ',') & flag)
			{
				list.Add("");
				num++;
				c = '\0';
			}
			else if ((c == '\n') & flag)
			{
				if (text == "\r")
				{
					list[num] = list[num].Substring(0, list[num].Length - 1);
				}
				List<string> list3 = new List<string>();
				char c2 = (c = '\0');
				list3.Add(c2.ToString());
				list = list3;
				list2.Add(list);
				num2++;
				num = 0;
			}
			else
			{
				list[num] += c;
			}
			text = c.ToString();
		}
		List<string> list4 = list2[list2.Count - 1];
		if (list4.Count == 1 && list4[0] == "")
		{
			list2.RemoveAt(list2.Count - 1);
		}
		return list2;
	}

	public static bool CheckIsOnlyLettersAndNumbers(string content)
	{
		return Regex.IsMatch(content, "^[A-Za-z0-9]*$");
	}

	public static bool CheckIsOnlyBlank(string content)
	{
		return Regex.IsMatch(content, "^\\s*$");
	}

	public static Dictionary<string, string> ParseCSVStringToMap(string content)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string[] array = content.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			if (array2.Length == 2)
			{
				string text = array2[0];
				string value = array2[1];
				if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(value))
				{
					dictionary[text] = value;
				}
			}
		}
		return dictionary;
	}
}

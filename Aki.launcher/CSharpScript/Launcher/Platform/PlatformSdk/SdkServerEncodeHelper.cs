using System.Collections.Generic;
using System.Text.Json;
using UnrealEngine;

namespace CSharpScript.Launcher.Platform.PlatformSdk;

public static class SdkServerEncodeHelper
{
	public static string MarkData(params object[] keyValPairs)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		for (int i = 0; i < keyValPairs.Length; i += 2)
		{
			if (i + 1 < keyValPairs.Length && keyValPairs[i] != null && keyValPairs[i + 1] != null)
			{
				dictionary[keyValPairs[i].ToString()] = keyValPairs[i + 1];
			}
		}
		return MarkDataFlag(dictionary);
	}

	private static string MarkDataFlag(Dictionary<string, object> paramsMap)
	{
		string text = UKuroStaticLibrary.Base64EncodeWithConvertToUTF8(JsonSerializer.Serialize(paramsMap));
		if (text.Length > 42)
		{
			char[] array = text.ToCharArray();
			ChangeArray(array, 1, 33, 10, 42, 18, 50, 19, 51);
			return new string(array);
		}
		return text;
	}

	private static void ChangeArray(char[] chars, params int[] index)
	{
		for (int i = 0; i < index.Length; i += 2)
		{
			int num = index[i];
			int num2 = index[i + 1];
			if (num >= 0 && num < chars.Length && num2 >= 0 && num2 < chars.Length)
			{
				char c = chars[num];
				chars[num] = chars[num2];
				chars[num2] = c;
			}
		}
	}

	public static string MarkSign(string appKey, params string[] keyVal)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		for (int i = 0; i < keyVal.Length; i += 2)
		{
			if (i + 1 < keyVal.Length && keyVal[i] != null && keyVal[i + 1] != null)
			{
				dictionary[keyVal[i]] = keyVal[i + 1];
			}
		}
		return MarkSignFlag(appKey, dictionary);
	}

	private static string MarkSignFlag(string appKey, Dictionary<string, string> paramsMap)
	{
		List<string> list = new List<string>();
		foreach (string key in paramsMap.Keys)
		{
			if (key != "sign")
			{
				list.Add(key);
			}
		}
		list.Sort();
		string text = "";
		for (int i = 0; i < list.Count; i++)
		{
			string text2 = list[i];
			string text3 = paramsMap[text2];
			if (text2.Length > 0)
			{
				text = text + text2 + "=" + text3 + "&";
			}
		}
		text += appKey;
		return UKuroStaticLibrary.Md5HashAnsiString(text);
	}
}

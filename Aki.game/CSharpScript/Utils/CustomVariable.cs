using System;
using System.Collections.Generic;

namespace CSharpScript.Utils;

public class CustomVariable
{
	private readonly Dictionary<string, string> _customVariableStr = new Dictionary<string, string>();

	public readonly Dictionary<string, IVariable> VariableMap = new Dictionary<string, IVariable>();

	private readonly List<string> _logInfo = new List<string>();

	private CustomVariable(Dictionary<string, string> customVariableStr)
	{
		foreach (KeyValuePair<string, string> item in customVariableStr)
		{
			_customVariableStr[item.Key] = item.Value;
		}
		_logInfo.Clear();
		VariableMap.Clear();
	}

	public static CustomVariable Create(Dictionary<string, string> customVariable, string reason)
	{
		CustomVariable customVariable2 = new CustomVariable(customVariable);
		foreach (KeyValuePair<string, string> item in customVariable)
		{
			customVariable2.ParseCustomVariables(item.Key, item.Value);
		}
		if (customVariable2._logInfo.Count > 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("reason", reason);
			buffer[1] = ("ErrorInfo", customVariable2._logInfo);
			buffer[2] = ("CustomVariableStr", customVariable2._customVariableStr);
			instance.Error((ELogModule)10, (ELogAuthor)86, "解析表达式自定义变量异常", (ReadOnlySpan<(string, object)>)buffer);
			customVariable2._logInfo.Clear();
		}
		return customVariable2;
	}

	private void ParseCustomVariables(string variableName, string variableStr)
	{
		string[] array = variableStr.Replace(" ", string.Empty).Split('#');
		if (array.Length < 2)
		{
			AddDebugInfo(variableStr + "解析自定义变量格式错误:字符串数量小于2");
			return;
		}
		switch (array[0])
		{
		case "Long":
		{
			if (!double.TryParse(array[1], out var result2))
			{
				AddDebugInfo(variableStr + "解析自定义变量格式错误: 数字不合法");
				break;
			}
			VariableMap[variableName] = new Variable
			{
				Type = EVariableType.Number,
				Value = result2
			};
			break;
		}
		case "LongArray":
		{
			List<double> list = new List<double>();
			for (int j = 1; j < array.Length; j++)
			{
				if (!double.TryParse(array[j], out var result))
				{
					AddDebugInfo(variableStr + "解析自定义变量格式错误: 数组不合法");
					return;
				}
				list.Add(result);
			}
			VariableMap[variableName] = new Variable
			{
				Type = EVariableType.NumberArray,
				Value = list.ToArray()
			};
			break;
		}
		case "Tag":
		{
			int tagIdByName2 = GameplayTagUtils.GetTagIdByName(array[1]);
			if (tagIdByName2 == 0)
			{
				AddDebugInfo(variableStr + "解析自定义变量格式错误: Tag不合法");
				break;
			}
			VariableMap[variableName] = new Variable
			{
				Type = EVariableType.Tag,
				Value = tagIdByName2
			};
			break;
		}
		case "TagContainer":
		{
			TagContainer tagContainer = new TagContainer();
			for (int i = 1; i < array.Length; i++)
			{
				int tagIdByName = GameplayTagUtils.GetTagIdByName(array[i]);
				if (tagIdByName == 0)
				{
					AddDebugInfo(variableStr + "解析自定义变量格式错误: Tag不合法, 异常tagName" + array[i]);
					return;
				}
				tagContainer.AddExactTag(ETagChannel.Common, tagIdByName);
			}
			VariableMap[variableName] = new Variable
			{
				Type = EVariableType.TagContainer,
				Value = tagContainer
			};
			break;
		}
		case "String":
			VariableMap[variableName] = new Variable
			{
				Type = EVariableType.String,
				Value = array[1]
			};
			break;
		}
	}

	public bool HasVariable(string variableName)
	{
		return VariableMap.ContainsKey(variableName);
	}

	public TFormulaValue GetVariable(string variableName)
	{
		if (VariableMap.TryGetValue(variableName, out IVariable value))
		{
			return value.Value;
		}
		return default;
	}

	private void AddDebugInfo(string debugStr)
	{
		_logInfo.Add(debugStr);
	}
}

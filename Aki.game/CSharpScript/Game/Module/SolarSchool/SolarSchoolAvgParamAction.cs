using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.ActivityAction;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolAvgParamAction : SolarSchoolActionBase
{
	private readonly List<(string Key, bool Value)> Assignments = new List<(string, bool)>();

	protected override void OnParse(IReadOnlyDictionary<string, string> parameters)
	{
		Assignments.Clear();
		string paramString = ActivityActionBase.GetParamString(parameters, "Params");
		if (string.IsNullOrEmpty(paramString))
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] AvgParamAction 缺少 Params 参数", default(ReadOnlySpan<(string, object)>));
			return;
		}
		string[] array = paramString.Split('|');
		foreach (string text in array)
		{
			string[] array2 = text.Split('=');
			if (array2.Length != 2)
			{
				Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] AvgParamAction 参数格式错误，应为 Key=true|Key2=false", new ReadOnlySpan<(string, object)>(("part", (object)text)));
				continue;
			}
			string text2 = array2[0].Trim();
			if (string.IsNullOrEmpty(text2) || !bool.TryParse(array2[1].Trim(), out var result))
			{
				Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] AvgParamAction 参数键或布尔值非法", new ReadOnlySpan<(string, object)>(("part", (object)text)));
			}
			else
			{
				Assignments.Add((text2, result));
			}
		}
	}

	protected override void OnStart()
	{
		if (Assignments.Count == 0)
		{
			MarkFailed();
			return;
		}
		foreach (var (key, value) in Assignments)
		{
			SolarSchoolGamePlayModel.Instance.AvgParamData.SetParam(key, value);
		}
		MarkDone();
	}
}

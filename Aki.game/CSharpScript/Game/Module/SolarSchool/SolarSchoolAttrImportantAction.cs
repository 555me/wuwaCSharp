using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.ActivityAction;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolAttrImportantAction : SolarSchoolActionBase
{
	private readonly List<ESolarSchoolSecondAttr> Attrs = new List<ESolarSchoolSecondAttr>();

	protected override void OnParse(IReadOnlyDictionary<string, string> parameters)
	{
		string[] array = ActivityActionBase.GetParamString(parameters, "AttrType").Split('|', StringSplitOptions.RemoveEmptyEntries);
		foreach (string text in array)
		{
			if (!int.TryParse(text.Trim(), out var result) || result == 0 || !Enum.IsDefined(typeof(ESolarSchoolSecondAttr), result))
			{
				Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 属性重要性 Action 的 AttrType 非法，已跳过", new ReadOnlySpan<(string, object)>(("attrType", (object)text)));
			}
			else
			{
				Attrs.Add((ESolarSchoolSecondAttr)result);
			}
		}
	}

	protected override void OnStart()
	{
		SolarSchoolGamePlayModel.Instance.PlayerData.ReplaceImportantAttrs(Attrs);
		MarkDone();
	}
}

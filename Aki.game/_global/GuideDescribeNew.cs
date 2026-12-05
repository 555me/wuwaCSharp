using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Aki.Config;
using CSharpScript.Game.InputSetting;
using UnrealEngine;

public class GuideDescribeNew
{
	private const string LINKER = "+";

	private readonly UUIText? GuideDescribe;

	private readonly float Factor = 1.6f;

	private readonly InputKeyDisplayData KeyDisplayDataBuffer = new InputKeyDisplayData();

	public GuideDescribeNew(UUIText uiText)
	{
		GuideDescribe = uiText;
		GuideDescribe.SetRichText(true);
	}

	public void SetUpText(string descTextId, params string[] actionNames)
	{
		UUIText guideDescribe = GuideDescribe;
		string guideText = GuideConfig.Instance.GetGuideText(descTextId);
		if (actionNames.Length == 0)
		{
			int num = guideText.Split('\n').Length - 1;
			((UUIItem)guideDescribe).SetHeight(((UUIItem)guideDescribe).Height + guideDescribe.size * (float)num);
			LguiUtil.Instance.SetLocalTextNew(guideDescribe, descTextId);
			return;
		}
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(descTextId, (string)null);
		int count = new Regex("\\{[0-9]+\\}").Matches(localTextNew).Count;
		if (count != actionNames.Length)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("出错的文本", localTextNew);
			buffer[1] = ("通配符数量", count);
			buffer[2] = ("按钮数量", actionNames.Length);
			instance.Error((ELogModule)50, (ELogAuthor)16, "按钮的数量与通配符的数量不一致！", (ReadOnlySpan<(string, object)>)buffer);
			LguiUtil.Instance.SetLocalTextNew(guideDescribe, descTextId);
			return;
		}
		List<string> list = new List<string>();
		foreach (string text in actionNames)
		{
			string text2 = "";
			int index = 0;
			if (text.IndexOf('#') >= 0)
			{
				string[] array = text.Split('#');
				index = int.Parse(array[0]);
				text2 = array[1];
			}
			else
			{
				text2 = text;
			}
			string item = "";
			string[] array2 = null;
			string[] array3 = null;
			if (InputSettingsManager.Instance.GetActionKeyDisplayData(KeyDisplayDataBuffer, text2))
			{
				array2 = KeyDisplayDataBuffer.GetDisplayKeyNameList(index);
				array3 = KeyDisplayDataBuffer.GetDisplayKeyIconPathList(index);
			}
			else if (InputSettingsManager.Instance.GetAxisKeyDisplayData(KeyDisplayDataBuffer, text2))
			{
				array2 = KeyDisplayDataBuffer.GetDisplayKeyNameList(index);
				array3 = KeyDisplayDataBuffer.GetDisplayKeyIconPathList(index);
			}
			if (array2 == null || array3 == null)
			{
				return;
			}
			if (array2.Length == 1)
			{
				item = ParseKeyContent(array2[0], array3[0]);
			}
			else if (array2.Length == 2)
			{
				item = ParseKeyContent(array2[0], array3[0]) + "+" + ParseKeyContent(array2[1], array3[1]);
			}
			list.Add(item);
		}
		int num2 = guideText.Split('\n').Length - 1;
		float num3 = ((list.Count > 0) ? Factor : 1f);
		((UUIItem)guideDescribe).SetHeight(((UUIItem)guideDescribe).Height + guideDescribe.size * (float)num2 * num3);
		LguiUtil.Instance.SetLocalTextNew(guideDescribe, descTextId, list.ToArray());
	}

	private string ParseKeyContent(string keyName, string keyIconPath)
	{
		if (!StringUtils.IsEmpty(keyIconPath))
		{
			return "<texture=" + keyIconPath + "/>";
		}
		return "(" + keyName + ")";
	}
}

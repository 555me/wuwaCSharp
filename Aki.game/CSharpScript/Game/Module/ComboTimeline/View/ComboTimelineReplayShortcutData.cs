using Aki.Config;

namespace CSharpScript.Game.Module.ComboTimeline.View;

public class ComboTimelineReplayShortcutData
{
	public int SegmentIndex;

	public int CheckpointId;

	public int RoleId;

	public string RoleNameTextId = "";

	public string RoundTextId = "";

	public string GetDisplayText(bool useRichText = true)
	{
		string text = ConfigMultiTextLang.GetLocalTextNew(RoleNameTextId, (string)null) ?? "";
		if (string.IsNullOrEmpty(RoundTextId))
		{
			if (useRichText)
			{
				return "<color=#fff5b0>" + text + "</color>";
			}
			return text;
		}
		string text2 = ConfigMultiTextLang.GetLocalTextNew(RoundTextId, (string)null) ?? "";
		if (useRichText)
		{
			return $"<color=#fff5b0>{text}-</color><color=#5ac1a7>{text2}</color>";
		}
		return text + "-" + text2;
	}
}

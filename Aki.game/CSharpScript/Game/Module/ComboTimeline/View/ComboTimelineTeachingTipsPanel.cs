using System;
using Aki.Config;
using CSharpScript.Game.Module.GenericPrompt.View;

namespace CSharpScript.Game.Module.ComboTimeline.View;

public class ComboTimelineTeachingTipsPanel : TeachingTipsPanel
{
	private const string INTRO_DURATION_KEY = "ComboTimelineReplayIntroDurationMs";

	public void Show(EComboTimelineTeachingTipsScene scene, Action onFinished, string rollbackRoleNameTextId = "")
	{
		string textId = scene switch
		{
			EComboTimelineTeachingTipsScene.ReplayStart => "TeachAutoShow_Tips_1", 
			EComboTimelineTeachingTipsScene.Rollback => "TeachAutoShow_Tips_2", 
			EComboTimelineTeachingTipsScene.ReplayComplete => "TeachAutoShow_Tips_3", 
			_ => throw new ArgumentOutOfRangeException("scene", scene, null), 
		};
		int value = ConfigCommonParamById.GetIntConfig("ComboTimelineReplayIntroDurationMs").Value;
		if (scene == EComboTimelineTeachingTipsScene.Rollback)
		{
			string text = ConfigMultiTextLang.GetLocalTextNew(rollbackRoleNameTextId, (string)null) ?? "";
			Show(textId, value, onFinished, text);
		}
		else
		{
			Show(textId, value, onFinished);
		}
	}
}

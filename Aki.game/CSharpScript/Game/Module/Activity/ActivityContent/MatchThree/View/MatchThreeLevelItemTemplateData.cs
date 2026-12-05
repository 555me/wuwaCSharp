using System;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.View;

public class MatchThreeLevelItemTemplateData : MultiTemplateGridDataBase<MatchThreeChapterSelectData, MatchThreeLevelItem>
{
	public Action<MatchThreeChapterSelectData>? OnSelected;

	public override int GetTemplateIndex()
	{
		return Data.IsEndless ? 1 : 0;
	}

	public override MatchThreeLevelItem CreateProxy()
	{
		return new MatchThreeLevelItem
		{
			OnSelected = OnSelected
		};
	}
}

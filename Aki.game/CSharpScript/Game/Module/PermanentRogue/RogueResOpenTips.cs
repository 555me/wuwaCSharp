using System.Collections.Generic;
using CSharpScript.Game.Module.GenericPrompt.View;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueResOpenTips : GenericPromptFloatTipsBase
{
	public RogueResOpenTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void SetMainText(params IReadOnlyList<object?> param)
	{
	}

	protected override void SetExtraText(params IReadOnlyList<object?> param)
	{
	}
}

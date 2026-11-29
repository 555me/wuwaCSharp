using System.Collections.Generic;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.GenericPrompt.View;

public class ChallengeFailedFloatTips : GenericPromptFloatTipsBase
{
	public ChallengeFailedFloatTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void SetExtraText(params IReadOnlyList<object?> param)
	{
	}
}

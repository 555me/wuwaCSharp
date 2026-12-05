using System.Collections.Generic;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.GenericPrompt.View;

public class ChallengeSuccessFloatTips : GenericPromptFloatTipsBase
{
	public ChallengeSuccessFloatTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void SetExtraText(params IReadOnlyList<object?> parameters)
	{
	}
}

using System;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorGuessJokerHandle : SpringManorGameHandleBase
{
	public override int GetCurrentProgress()
	{
		return SpringManorModel.Instance?.ActivityData.GetGuessJokerCurrentProgress() ?? 0;
	}

	public override int GetTotalProgress()
	{
		return SpringManorModel.Instance?.ActivityData.GetGuessJokerTotalProgress() ?? 0;
	}

	public override void EnterGame()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith(GuessJokerGamePlayModel.Instance.OpenSelectRoleView(), (Action)(() =>
		{
			UiManager.Instance.CloseView(EUiViewName.SpringManorGameplayEntryView);
		}));
	}

	public override ERedDotName? GetRedDotName()
	{
		return ERedDotName.GuessJokerUnlockLevel;
	}
}

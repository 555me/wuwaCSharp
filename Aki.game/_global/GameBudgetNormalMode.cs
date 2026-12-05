using CSharpScript.Game;
using UnrealEngine;

public class GameBudgetNormalMode : GameBudgetMode
{
	public GameBudgetNormalMode()
		: base("EGameBudgetMode.Normal", (EGameBudgetMode)1)
	{
		Active("centerRole", () =>
		{
			GameBudgetController.Instance.ApplyCenterRole((AActor?)(object)Global.BaseCharacter);
		}, () =>
		{
		});
	}
}

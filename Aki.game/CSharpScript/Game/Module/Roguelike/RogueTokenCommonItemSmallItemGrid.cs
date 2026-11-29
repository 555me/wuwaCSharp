using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Roguelike;

internal class RogueTokenCommonItemSmallItemGrid : CommonItemSmallItemGrid
{
	protected override void OnExtendToggleClicked()
	{
		EventSystem.Instance.Emit(EEventName.RoguelikeGetTokenReward);
	}
}

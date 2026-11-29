using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.GameMainView.DangoBrawl;
using CSharpScript.Game.Module.GameMainView.PinballBattle;
using CSharpScript.Game.Ui;

public class GameMainViewRegisterCenter
{
	public static void Init()
	{
		GameMainViewStorage.RegisterOtherMainViewInfo(EDungeonSubType.DiceGame, EUiViewName.DiceGameBattleMainView);
		GameMainViewStorage.RegisterMainViewInfo(EDungeonSubType.TowerDefenseEvent, typeof(TrapDefenseMainViewProxy));
		GameMainViewStorage.RegisterMainViewInfo(EDungeonSubType.Survivors, typeof(SurvivorsRogueMainViewProxy));
		GameMainViewStorage.RegisterMainViewInfo(EDungeonSubType.DangoBrawl, typeof(DangoBrawlMainViewProxy));
		GameMainViewStorage.RegisterMainViewInfo(EDungeonSubType.MotorcycleArrow, typeof(MotorcycleArrowMainViewProxy));
		GameMainViewStorage.RegisterMainViewInfo(EDungeonSubType.Kurotato, typeof(KurotatoMainViewProxy));
		GameMainViewStorage.RegisterMainViewInfo(EDungeonSubType.PinballBattle, typeof(PinballBattleMainViewProxy));
		GameMainViewStorage.RegisterMainViewInfoWorldInstance(EWorldDungeonSubType.SpringManorWorld, typeof(SpringManorMainViewProxy));
	}
}

using System;

namespace CSharpScript.Game.Ui;

public static class InputDistributeSetupDefine
{
	[StaticVariableRuleIgnore]
	public static readonly Type[] inputDistributeSetups = new Type[16]
	{
		typeof(BlockInputDistribute),
		typeof(ReconnectInputDistribute),
		typeof(PlotInputDistribute),
		typeof(GuideInputDistributeSetup),
		typeof(CreateCharacterInputDistribute),
		typeof(LoginInputDistribute),
		typeof(PhotoCameraInputDistribute),
		typeof(UiProhibitFightInputDistribute),
		typeof(ExploreInputDistribute),
		typeof(RoleMorphInputDistribute),
		typeof(LevelEventInputDistribute),
		typeof(InteractionInputDistribute),
		typeof(AutoPilotInputDistribute),
		typeof(MusicalInstrumentInputDistribute),
		typeof(FightInputDistribute),
		typeof(UiInputDistribute)
	};
}

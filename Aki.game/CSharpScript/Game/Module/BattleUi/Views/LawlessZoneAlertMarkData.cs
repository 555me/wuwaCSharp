namespace CSharpScript.Game.Module.BattleUi.Views;

public readonly record struct LawlessZoneAlertMarkData(ELawlessZoneAlertState State) : IAlertMarkData
{
	public EAlertnessType AlertnessType => EAlertnessType.LawlessZone;
}

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBattleSettlementT
{
	public EDynamicSettlementType Type { get; set; }

	public int GamePlayCue { get; set; }

	public EBattleSettlementBgmType BgmType { get; set; }

	public byte NullMask { get; set; }

	public IBattleSettlementT()
	{
		Type = EDynamicSettlementType.Battle;
		GamePlayCue = 0;
		BgmType = EBattleSettlementBgmType.BattleSoundWave;
		NullMask = 0;
	}
}

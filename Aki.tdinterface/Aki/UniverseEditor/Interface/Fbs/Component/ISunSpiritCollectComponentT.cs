namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISunSpiritCollectComponentT
{
	public bool Disabled { get; set; }

	public int AreaId { get; set; }

	public float SunSpiritScale { get; set; }

	public ISunSpiritPlayerBattleConfigT PlayerBattleConfig { get; set; }

	public byte NullMask { get; set; }

	public ISunSpiritCollectComponentT()
	{
		Disabled = false;
		AreaId = 0;
		SunSpiritScale = 0f;
		PlayerBattleConfig = null;
		NullMask = 0;
	}
}

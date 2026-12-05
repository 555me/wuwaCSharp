namespace CSharpScript.Game.Module.Kurotato;

public class KurotatoSaveData : IKurotatoSaveData
{
	public long SaveTimestamp { get; set; }

	public int RoleLevel { get; set; }

	public int WaveNum { get; set; }
}

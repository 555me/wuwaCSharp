namespace CSharpScript.Game.Module.Kurotato;

public interface IKurotatoSaveData
{
	long SaveTimestamp { get; set; }

	int RoleLevel { get; set; }

	int WaveNum { get; set; }
}

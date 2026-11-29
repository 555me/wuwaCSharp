namespace CSharpScript.Game.Module.CiacconaGal;

public interface ICiacconaGalConfigQuery
{
	void Init();

	object GetConfig(int id, bool useCache);
}

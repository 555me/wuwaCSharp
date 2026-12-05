namespace CSharpScript.Game.Module.BattleUi;

public class LevelUpCacheData(int configId, int exp, int level)
{
	public readonly int ConfigId = configId;

	public readonly int Exp = exp;

	public readonly int Level = level;
}

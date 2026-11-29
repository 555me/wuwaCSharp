namespace CSharpScript.Game.Module.TrapDefense;

public interface ITrapDefenseLevelModeData<out TLevelData> where TLevelData : TrapDefenseLevelModeDataBase
{
	int ActivityId { get; set; }
}

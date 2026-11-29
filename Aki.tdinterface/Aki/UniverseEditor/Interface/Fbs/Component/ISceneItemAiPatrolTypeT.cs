namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneItemAiPatrolTypeT
{
	public ESceneItemAiPatrolType Type { get; set; }

	public ISceneItemAiPatrolTypeT()
	{
		Type = ESceneItemAiPatrolType.ByGameTime;
	}
}

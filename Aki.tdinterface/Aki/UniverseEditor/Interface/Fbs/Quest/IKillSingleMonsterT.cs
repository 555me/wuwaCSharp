namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IKillSingleMonsterT
{
	public int EntityId { get; set; }

	public int AddTime { get; set; }

	public IKillSingleMonsterT()
	{
		EntityId = 0;
		AddTime = 0;
	}
}

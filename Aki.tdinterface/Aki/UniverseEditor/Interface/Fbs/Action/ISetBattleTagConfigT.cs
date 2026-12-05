namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetBattleTagConfigT
{
	public int EntityId { get; set; }

	public int TagConfigId { get; set; }

	public int DelayTime { get; set; }

	public byte NullMask { get; set; }

	public ISetBattleTagConfigT()
	{
		EntityId = 0;
		TagConfigId = 0;
		DelayTime = 0;
		NullMask = 0;
	}
}

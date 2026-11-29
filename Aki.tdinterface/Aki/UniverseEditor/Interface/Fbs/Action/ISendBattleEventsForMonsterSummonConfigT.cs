namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISendBattleEventsForMonsterSummonConfigT
{
	public int TagConfigId { get; set; }

	public int DelayTime { get; set; }

	public byte NullMask { get; set; }

	public ISendBattleEventsForMonsterSummonConfigT()
	{
		TagConfigId = 0;
		DelayTime = 0;
		NullMask = 0;
	}
}

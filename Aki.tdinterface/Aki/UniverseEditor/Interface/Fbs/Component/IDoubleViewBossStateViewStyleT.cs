namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDoubleViewBossStateViewStyleT
{
	public EBossStateViewStyle Type { get; set; }

	public EDoubleViewSlot Slot { get; set; }

	public IMarkMainStateTextTargetT MainStateTextTarget { get; set; }

	public int BindMonsterEntityId { get; set; }

	public byte NullMask { get; set; }

	public IDoubleViewBossStateViewStyleT()
	{
		Type = EBossStateViewStyle.DoubleView;
		Slot = EDoubleViewSlot.Left;
		MainStateTextTarget = null;
		BindMonsterEntityId = 0;
		NullMask = 0;
	}
}

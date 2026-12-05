namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBossStateViewStyleT
{
	public EBossStateViewStyle Type { get; set; }

	public IBossStateViewStyleT()
	{
		Type = EBossStateViewStyle.DoubleView;
	}
}

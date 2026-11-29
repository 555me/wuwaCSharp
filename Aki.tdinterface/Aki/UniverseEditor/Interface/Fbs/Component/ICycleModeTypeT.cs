namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICycleModeTypeT
{
	public EPatrolCycleMode Type { get; set; }

	public ICycleModeTypeT()
	{
		Type = EPatrolCycleMode.Loop;
	}
}

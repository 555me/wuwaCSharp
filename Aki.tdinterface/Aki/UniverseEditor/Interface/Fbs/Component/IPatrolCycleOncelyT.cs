namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPatrolCycleOncelyT
{
	public EPatrolCycleMode Type { get; set; }

	public IPatrolCycleOncelyT()
	{
		Type = EPatrolCycleMode.Loop;
	}
}

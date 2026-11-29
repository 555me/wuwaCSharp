namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPatrolCycleLooplyT
{
	public EPatrolCycleMode Type { get; set; }

	public bool IsCircle { get; set; }

	public IPatrolCycleLooplyT()
	{
		Type = EPatrolCycleMode.Loop;
		IsCircle = false;
	}
}

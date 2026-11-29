namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILifeStageConfigT
{
	public float PerformDuration { get; set; }

	public byte NullMask { get; set; }

	public ILifeStageConfigT()
	{
		PerformDuration = 0f;
		NullMask = 0;
	}
}

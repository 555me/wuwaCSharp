namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWindDirectionalStateGradeT
{
	public string State { get; set; }

	public float Speed { get; set; }

	public float Strength { get; set; }

	public IWindDirectionalStateGradeT()
	{
		State = null;
		Speed = 0f;
		Strength = 0f;
	}
}

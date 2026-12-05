namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IUniformMotionT
{
	public EMoveMotion Type { get; set; }

	public float Time { get; set; }

	public IUniformMotionT()
	{
		Type = EMoveMotion.UniformMotion;
		Time = 0f;
	}
}

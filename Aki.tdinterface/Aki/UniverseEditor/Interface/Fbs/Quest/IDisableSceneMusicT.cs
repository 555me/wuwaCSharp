namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IDisableSceneMusicT
{
	public float EndDelayTime { get; set; }

	public byte NullMask { get; set; }

	public IDisableSceneMusicT()
	{
		EndDelayTime = 0f;
		NullMask = 0;
	}
}

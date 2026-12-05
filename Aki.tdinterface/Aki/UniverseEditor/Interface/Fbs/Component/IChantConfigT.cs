namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IChantConfigT
{
	public int ChantTime { get; set; }

	public string ChantCameraShake { get; set; }

	public string ChantCameraStateTag { get; set; }

	public IChantConfigT()
	{
		ChantTime = 0;
		ChantCameraShake = null;
		ChantCameraStateTag = null;
	}
}

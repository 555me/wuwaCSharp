namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICastConfigT
{
	public int CastAngularVelocity { get; set; }

	public string CastCameraShake { get; set; }

	public int CastVelocity { get; set; }

	public ICastConfigT()
	{
		CastAngularVelocity = 0;
		CastCameraShake = null;
		CastVelocity = 0;
	}
}

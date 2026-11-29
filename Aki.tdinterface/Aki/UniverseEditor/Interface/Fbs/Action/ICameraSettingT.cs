namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICameraSettingT
{
	public float Aperture { get; set; }

	public float FocalLength { get; set; }

	public float FocusDistance { get; set; }

	public float FocalRegion { get; set; }

	public float Fov { get; set; }

	public byte NullMask { get; set; }

	public ICameraSettingT()
	{
		Aperture = 0f;
		FocalLength = 0f;
		FocusDistance = 0f;
		FocalRegion = 0f;
		Fov = 0f;
		NullMask = 0;
	}
}

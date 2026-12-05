namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICameraDepthOfFieldT
{
	public float Fstop { get; set; }

	public float Distance { get; set; }

	public float BlurAmount { get; set; }

	public float BlurRadius { get; set; }

	public byte NullMask { get; set; }

	public ICameraDepthOfFieldT()
	{
		Fstop = 0f;
		Distance = 0f;
		BlurAmount = 0f;
		BlurRadius = 0f;
		NullMask = 0;
	}
}

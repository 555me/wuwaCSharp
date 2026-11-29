namespace CSharpScript.Game.Module.Plot;

public class CameraParam
{
	public double? Aperture;

	public double? FocalLength = 0.0;

	public double? FocusDistance = 0.0;

	public double? FocalRegion = 0.0;

	public bool ApertureEnable => Aperture.HasValue;

	public bool FocalLengthEnable
	{
		get
		{
			if (FocalLength.HasValue)
			{
				return FocalLength != 0.0;
			}
			return false;
		}
	}

	public bool FocusDistanceEnable => FocusDistance.HasValue;

	public bool FocalRegionEnable => FocalRegion.HasValue;
}

using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IIconNearbyTrackingT
{
	public ENearbyTrackingType Type { get; set; }

	public int ShowRange { get; set; }

	public int HideRange { get; set; }

	public ENearbyTrackingTexture TexturePath { get; set; }

	public IVectorInfoT UiOffset { get; set; }

	public float Duration { get; set; }

	public byte NullMask { get; set; }

	public IIconNearbyTrackingT()
	{
		Type = ENearbyTrackingType.Icon;
		ShowRange = 0;
		HideRange = 0;
		TexturePath = ENearbyTrackingTexture.BigTeleporter;
		UiOffset = null;
		Duration = 0f;
		NullMask = 0;
	}
}

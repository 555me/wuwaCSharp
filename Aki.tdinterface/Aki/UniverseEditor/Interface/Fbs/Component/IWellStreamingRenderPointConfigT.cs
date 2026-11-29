namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWellStreamingRenderPointConfigT
{
	public IPortalRenderConfigT TargetConfig { get; set; }

	public IRtSizeT RtSize { get; set; }

	public bool IsRenderStreamingPointEntity { get; set; }

	public string RtRenderRefPosActorKey { get; set; }

	public string FallbackCubeMapTexturePath { get; set; }

	public byte NullMask { get; set; }

	public IWellStreamingRenderPointConfigT()
	{
		TargetConfig = null;
		RtSize = null;
		IsRenderStreamingPointEntity = false;
		RtRenderRefPosActorKey = null;
		FallbackCubeMapTexturePath = null;
		NullMask = 0;
	}
}

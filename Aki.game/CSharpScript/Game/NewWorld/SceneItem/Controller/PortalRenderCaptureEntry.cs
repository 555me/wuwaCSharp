using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Controller;

public class PortalRenderCaptureEntry(PortalRenderCaptureParams @params, int handle, int ownerEntityId, UTextureRenderTarget2D rt, bool isDynamicRt, EPortalCaptureLevel? currentLevel, float maxViewDistance, bool enabled)
{
	public PortalRenderCaptureParams Params = @params;

	public int Handle = handle;

	public int OwnerEntityId = ownerEntityId;

	public UTextureRenderTarget2D? Rt = rt;

	public bool IsDynamicRt = isDynamicRt;

	public EPortalCaptureLevel? CurrentLevel = currentLevel;

	public float MaxViewDistance = maxViewDistance;

	public bool Enabled = enabled;
}

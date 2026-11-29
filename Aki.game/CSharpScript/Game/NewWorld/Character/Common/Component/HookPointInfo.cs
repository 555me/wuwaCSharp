using CSharpScript.Game.NewWorld.Character.Custom.Components;

namespace CSharpScript.Game.NewWorld.Character.Common.Component;

public class HookPointInfo
{
	public GrapplingHookPointComponent Point;

	public long PortalPairId;

	public bool PortalA2B = true;

	public HookPointInfo(GrapplingHookPointComponent point, long portalPairId = 0L, bool portalA2B = true)
	{
		Point = point;
		PortalPairId = portalPairId;
		PortalA2B = portalA2B;
	}
}

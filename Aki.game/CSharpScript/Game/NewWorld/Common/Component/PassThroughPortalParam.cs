using CSharpScript.Game.NewWorld.Character.Common.Component;

namespace CSharpScript.Game.NewWorld.Common.Component;

public class PassThroughPortalParam
{
	public CharacterManipulateComponent.EPassThroughPortalType Type;

	public long PortalPairId;

	public float Distance;

	public PassThroughPortalParam()
	{
	}

	public PassThroughPortalParam(CharacterManipulateComponent.EPassThroughPortalType type, long portalPairId, float distance)
	{
		Type = type;
		PortalPairId = portalPairId;
		Distance = distance;
	}
}

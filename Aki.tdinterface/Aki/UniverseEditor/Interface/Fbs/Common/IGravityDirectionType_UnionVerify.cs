using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class IGravityDirectionType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IGravityDirectionType_Union)typeId switch
		{
			IGravityDirectionType_Union.IGravityDirectionType => IGravityDirectionTypeVerify.Verify(verifier, tablePos), 
			IGravityDirectionType_Union.IGravityDirectionSelfRotation => IGravityDirectionSelfRotationVerify.Verify(verifier, tablePos), 
			IGravityDirectionType_Union.IGravityDirectionVectorInfo => IGravityDirectionVectorInfoVerify.Verify(verifier, tablePos), 
			IGravityDirectionType_Union.IGravityDirectionWorldAxis => IGravityDirectionWorldAxisVerify.Verify(verifier, tablePos), 
			IGravityDirectionType_Union.IGravityDirectionByEntityGravity => IGravityDirectionByEntityGravityVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class TGravityDirectionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TGravityDirection)typeId switch
		{
			TGravityDirection.IGravityDirectionByEntityGravity => IGravityDirectionByEntityGravityVerify.Verify(verifier, tablePos), 
			TGravityDirection.IGravityDirectionSelfRotation => IGravityDirectionSelfRotationVerify.Verify(verifier, tablePos), 
			TGravityDirection.IGravityDirectionVectorInfo => IGravityDirectionVectorInfoVerify.Verify(verifier, tablePos), 
			TGravityDirection.IGravityDirectionWorldAxis => IGravityDirectionWorldAxisVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

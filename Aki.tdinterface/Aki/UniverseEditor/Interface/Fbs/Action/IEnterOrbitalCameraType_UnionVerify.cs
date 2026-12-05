using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IEnterOrbitalCameraType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IEnterOrbitalCameraType_Union)typeId switch
		{
			IEnterOrbitalCameraType_Union.IEnterOrbitalCameraType => IEnterOrbitalCameraTypeVerify.Verify(verifier, tablePos), 
			IEnterOrbitalCameraType_Union.IEnterOrbitalCameraControlByMove => IEnterOrbitalCameraControlByMoveVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

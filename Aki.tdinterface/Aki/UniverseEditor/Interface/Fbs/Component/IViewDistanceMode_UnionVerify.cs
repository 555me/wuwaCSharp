using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IViewDistanceMode_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IViewDistanceMode_Union)typeId switch
		{
			IViewDistanceMode_Union.IViewDistanceMode => IViewDistanceModeVerify.Verify(verifier, tablePos), 
			IViewDistanceMode_Union.ILowViewDistance => ILowViewDistanceVerify.Verify(verifier, tablePos), 
			IViewDistanceMode_Union.IMidViewDistance => IMidViewDistanceVerify.Verify(verifier, tablePos), 
			IViewDistanceMode_Union.IHighViewDistance => IHighViewDistanceVerify.Verify(verifier, tablePos), 
			IViewDistanceMode_Union.ICustomViewDistance => ICustomViewDistanceVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

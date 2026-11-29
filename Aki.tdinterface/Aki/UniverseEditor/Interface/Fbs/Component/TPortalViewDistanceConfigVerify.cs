using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TPortalViewDistanceConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TPortalViewDistanceConfig)typeId switch
		{
			TPortalViewDistanceConfig.ICustomViewDistance => ICustomViewDistanceVerify.Verify(verifier, tablePos), 
			TPortalViewDistanceConfig.IHighViewDistance => IHighViewDistanceVerify.Verify(verifier, tablePos), 
			TPortalViewDistanceConfig.ILowViewDistance => ILowViewDistanceVerify.Verify(verifier, tablePos), 
			TPortalViewDistanceConfig.IMidViewDistance => IMidViewDistanceVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

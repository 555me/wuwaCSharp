using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class INoRenderPortalMode_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (INoRenderPortalMode_Union)typeId switch
		{
			INoRenderPortalMode_Union.INoRenderPortalMode => INoRenderPortalModeVerify.Verify(verifier, tablePos), 
			INoRenderPortalMode_Union.IStaticNoRenderPortal => IStaticNoRenderPortalVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

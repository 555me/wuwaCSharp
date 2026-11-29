using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IPortalMode_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPortalMode_Union)typeId switch
		{
			IPortalMode_Union.IPortalMode => IPortalModeVerify.Verify(verifier, tablePos), 
			IPortalMode_Union.IStaticPortal => IStaticPortalVerify.Verify(verifier, tablePos), 
			IPortalMode_Union.IDynamicPortal => IDynamicPortalVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

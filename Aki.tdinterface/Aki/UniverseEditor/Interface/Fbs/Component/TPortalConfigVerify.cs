using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TPortalConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TPortalConfig)typeId switch
		{
			TPortalConfig.IDynamicPortal => IDynamicPortalVerify.Verify(verifier, tablePos), 
			TPortalConfig.IStaticPortal => IStaticPortalVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

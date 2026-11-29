using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IDynamicPortalCreateMode_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IDynamicPortalCreateMode_Union)typeId switch
		{
			IDynamicPortalCreateMode_Union.IDynamicPortalCreateMode => IDynamicPortalCreateModeVerify.Verify(verifier, tablePos), 
			IDynamicPortalCreateMode_Union.IDynamicPortalByBullet => IDynamicPortalByBulletVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

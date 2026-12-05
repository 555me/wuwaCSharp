using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IExhibitItemType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IExhibitItemType_Union)typeId switch
		{
			IExhibitItemType_Union.IExhibitItemType => IExhibitItemTypeVerify.Verify(verifier, tablePos), 
			IExhibitItemType_Union.IPhantomExhibitConfig => IPhantomExhibitConfigVerify.Verify(verifier, tablePos), 
			IExhibitItemType_Union.IWeaponExhibitConfig => IWeaponExhibitConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

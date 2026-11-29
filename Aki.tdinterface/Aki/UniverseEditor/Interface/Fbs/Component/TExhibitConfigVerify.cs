using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TExhibitConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TExhibitConfig)typeId switch
		{
			TExhibitConfig.IPhantomExhibitConfig => IPhantomExhibitConfigVerify.Verify(verifier, tablePos), 
			TExhibitConfig.IWeaponExhibitConfig => IWeaponExhibitConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

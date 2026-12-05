using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IModifyMediaConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IModifyMediaConfig_Union)typeId switch
		{
			IModifyMediaConfig_Union.IModifyMediaConfig => IModifyMediaConfigVerify.Verify(verifier, tablePos), 
			IModifyMediaConfig_Union.IChangeMediaPlayDa => IChangeMediaPlayDaVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

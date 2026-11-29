using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IAddBuffMode_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IAddBuffMode_Union)typeId switch
		{
			IAddBuffMode_Union.IAddBuffMode => IAddBuffModeVerify.Verify(verifier, tablePos), 
			IAddBuffMode_Union.IImmediateAddBuff => IImmediateAddBuffVerify.Verify(verifier, tablePos), 
			IAddBuffMode_Union.IAdsorbAddBuff => IAdsorbAddBuffVerify.Verify(verifier, tablePos), 
			IAddBuffMode_Union.IFireBulletAddBuff => IFireBulletAddBuffVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

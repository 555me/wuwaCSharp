using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TAddBuffModeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TAddBuffMode)typeId switch
		{
			TAddBuffMode.IAdsorbAddBuff => IAdsorbAddBuffVerify.Verify(verifier, tablePos), 
			TAddBuffMode.IFireBulletAddBuff => IFireBulletAddBuffVerify.Verify(verifier, tablePos), 
			TAddBuffMode.IImmediateAddBuff => IImmediateAddBuffVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

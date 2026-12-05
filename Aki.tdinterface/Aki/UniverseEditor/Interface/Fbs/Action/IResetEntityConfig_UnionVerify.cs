using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IResetEntityConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IResetEntityConfig_Union)typeId switch
		{
			IResetEntityConfig_Union.IResetEntityConfig => IResetEntityConfigVerify.Verify(verifier, tablePos), 
			IResetEntityConfig_Union.IResetTeleControlEntity => IResetTeleControlEntityVerify.Verify(verifier, tablePos), 
			IResetEntityConfig_Union.IJigsawItemEntity => IJigsawItemEntityVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

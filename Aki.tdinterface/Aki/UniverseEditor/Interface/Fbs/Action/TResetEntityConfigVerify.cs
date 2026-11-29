using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TResetEntityConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TResetEntityConfig)typeId switch
		{
			TResetEntityConfig.IJigsawItemEntity => IJigsawItemEntityVerify.Verify(verifier, tablePos), 
			TResetEntityConfig.IResetTeleControlEntity => IResetTeleControlEntityVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

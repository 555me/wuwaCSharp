using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IResetPosType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IResetPosType_Union)typeId switch
		{
			IResetPosType_Union.IResetPosType => IResetPosTypeVerify.Verify(verifier, tablePos), 
			IResetPosType_Union.IResetPosByPosEntity => IResetPosByPosEntityVerify.Verify(verifier, tablePos), 
			IResetPosType_Union.IResetPosByResetPoint => IResetPosByResetPointVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

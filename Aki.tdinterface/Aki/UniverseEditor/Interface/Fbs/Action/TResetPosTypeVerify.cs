using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TResetPosTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TResetPosType)typeId switch
		{
			TResetPosType.IResetPosByPosEntity => IResetPosByPosEntityVerify.Verify(verifier, tablePos), 
			TResetPosType.IResetPosByResetPoint => IResetPosByResetPointVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

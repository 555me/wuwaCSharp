using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IFastReturnPosBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IFastReturnPosBase_Union)typeId switch
		{
			IFastReturnPosBase_Union.IFastReturnPosBase => IFastReturnPosBaseVerify.Verify(verifier, tablePos), 
			IFastReturnPosBase_Union.IFastReturnEntityPos => IFastReturnEntityPosVerify.Verify(verifier, tablePos), 
			IFastReturnPosBase_Union.IFastReturnGravityEntityPos => IFastReturnGravityEntityPosVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

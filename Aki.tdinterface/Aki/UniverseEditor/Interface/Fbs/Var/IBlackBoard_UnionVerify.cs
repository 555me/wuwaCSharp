using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public static class IBlackBoard_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IBlackBoard_Union)typeId switch
		{
			IBlackBoard_Union.IBlackBoard => IBlackBoardVerify.Verify(verifier, tablePos), 
			IBlackBoard_Union.IBlackBoardBoolean => IBlackBoardBooleanVerify.Verify(verifier, tablePos), 
			IBlackBoard_Union.IBlackBoardInt => IBlackBoardIntVerify.Verify(verifier, tablePos), 
			IBlackBoard_Union.IBlackBoardEntityId => IBlackBoardEntityIdVerify.Verify(verifier, tablePos), 
			IBlackBoard_Union.IBlackBoardFloat => IBlackBoardFloatVerify.Verify(verifier, tablePos), 
			IBlackBoard_Union.IBlackBoardString => IBlackBoardStringVerify.Verify(verifier, tablePos), 
			IBlackBoard_Union.IBlackBoardVector => IBlackBoardVectorVerify.Verify(verifier, tablePos), 
			IBlackBoard_Union.IBlackBoardEntityPos => IBlackBoardEntityPosVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public static class TBlackBoardVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TBlackBoard)typeId switch
		{
			TBlackBoard.IBlackBoardBoolean => IBlackBoardBooleanVerify.Verify(verifier, tablePos), 
			TBlackBoard.IBlackBoardEntityId => IBlackBoardEntityIdVerify.Verify(verifier, tablePos), 
			TBlackBoard.IBlackBoardEntityPos => IBlackBoardEntityPosVerify.Verify(verifier, tablePos), 
			TBlackBoard.IBlackBoardFloat => IBlackBoardFloatVerify.Verify(verifier, tablePos), 
			TBlackBoard.IBlackBoardInt => IBlackBoardIntVerify.Verify(verifier, tablePos), 
			TBlackBoard.IBlackBoardString => IBlackBoardStringVerify.Verify(verifier, tablePos), 
			TBlackBoard.IBlackBoardVector => IBlackBoardVectorVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

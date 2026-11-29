using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IInformationBoardType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IInformationBoardType_Union)typeId switch
		{
			IInformationBoardType_Union.IInformationBoardType => IInformationBoardTypeVerify.Verify(verifier, tablePos), 
			IInformationBoardType_Union.IDangoAbyssInformationBoard => IDangoAbyssInformationBoardVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

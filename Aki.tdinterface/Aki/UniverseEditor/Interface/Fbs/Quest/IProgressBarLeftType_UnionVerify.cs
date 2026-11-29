using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IProgressBarLeftType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IProgressBarLeftType_Union)typeId switch
		{
			IProgressBarLeftType_Union.IProgressBarLeftType => IProgressBarLeftTypeVerify.Verify(verifier, tablePos), 
			IProgressBarLeftType_Union.IUseCount => IUseCountVerify.Verify(verifier, tablePos), 
			IProgressBarLeftType_Union.IUseVar => IUseVarVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

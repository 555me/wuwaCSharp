using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TProgressBarLeftTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TProgressBarLeftType)typeId switch
		{
			TProgressBarLeftType.IUseCount => IUseCountVerify.Verify(verifier, tablePos), 
			TProgressBarLeftType.IUseVar => IUseVarVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

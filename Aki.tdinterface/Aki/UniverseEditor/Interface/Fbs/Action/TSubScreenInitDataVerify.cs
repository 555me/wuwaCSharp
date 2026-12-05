using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TSubScreenInitDataVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSubScreenInitData)typeId switch
		{
			TSubScreenInitData.ISubScreenCustomInitData => ISubScreenCustomInitDataVerify.Verify(verifier, tablePos), 
			TSubScreenInitData.ISubScreenPresetInitData => ISubScreenPresetInitDataVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

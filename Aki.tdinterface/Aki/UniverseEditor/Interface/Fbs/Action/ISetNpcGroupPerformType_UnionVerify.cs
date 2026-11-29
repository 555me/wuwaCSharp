using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISetNpcGroupPerformType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISetNpcGroupPerformType_Union)typeId switch
		{
			ISetNpcGroupPerformType_Union.ISetNpcGroupPerformType => ISetNpcGroupPerformTypeVerify.Verify(verifier, tablePos), 
			ISetNpcGroupPerformType_Union.ISetNpcHandInHandPerform => ISetNpcHandInHandPerformVerify.Verify(verifier, tablePos), 
			ISetNpcGroupPerformType_Union.ISetNpcHighFivePerform => ISetNpcHighFivePerformVerify.Verify(verifier, tablePos), 
			ISetNpcGroupPerformType_Union.ISetNpcHuggingBearPerform => ISetNpcHuggingBearPerformVerify.Verify(verifier, tablePos), 
			ISetNpcGroupPerformType_Union.ISetNpcTwoPersonPerform => ISetNpcTwoPersonPerformVerify.Verify(verifier, tablePos), 
			ISetNpcGroupPerformType_Union.ISetNpcSupportedWalkingPerform => ISetNpcSupportedWalkingPerformVerify.Verify(verifier, tablePos), 
			ISetNpcGroupPerformType_Union.ISetNpcSequencePerform => ISetNpcSequencePerformVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

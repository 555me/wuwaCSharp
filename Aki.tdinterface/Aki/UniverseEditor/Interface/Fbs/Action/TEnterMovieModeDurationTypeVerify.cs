using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TEnterMovieModeDurationTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TEnterMovieModeDurationType)typeId switch
		{
			TEnterMovieModeDurationType.IWaitMovieModeBorderAnimFinished => IWaitMovieModeBorderAnimFinishedVerify.Verify(verifier, tablePos), 
			TEnterMovieModeDurationType.IWaitMovieModeFixedTime => IWaitMovieModeFixedTimeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

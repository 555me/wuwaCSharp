using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IEnterMovieCameraType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IEnterMovieCameraType_Union)typeId switch
		{
			IEnterMovieCameraType_Union.IEnterMovieCameraType => IEnterMovieCameraTypeVerify.Verify(verifier, tablePos), 
			IEnterMovieCameraType_Union.IEnterCommonMovieCamera => IEnterCommonMovieCameraVerify.Verify(verifier, tablePos), 
			IEnterMovieCameraType_Union.IEnterSpecMovieCamera => IEnterSpecMovieCameraVerify.Verify(verifier, tablePos), 
			IEnterMovieCameraType_Union.IEnterRandomMovieCamera => IEnterRandomMovieCameraVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

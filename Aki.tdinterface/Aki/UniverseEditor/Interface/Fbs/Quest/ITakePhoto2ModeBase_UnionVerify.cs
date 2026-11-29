using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class ITakePhoto2ModeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITakePhoto2ModeBase_Union)typeId switch
		{
			ITakePhoto2ModeBase_Union.ITakePhoto2ModeBase => ITakePhoto2ModeBaseVerify.Verify(verifier, tablePos), 
			ITakePhoto2ModeBase_Union.ITakePhoto2BeforeYourEyesMode => ITakePhoto2BeforeYourEyesModeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

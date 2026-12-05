using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IMpcEffectParamBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IMpcEffectParamBase_Union)typeId switch
		{
			IMpcEffectParamBase_Union.IMpcEffectParamBase => IMpcEffectParamBaseVerify.Verify(verifier, tablePos), 
			IMpcEffectParamBase_Union.IPostProcessVolumeCenterPosition => IPostProcessVolumeCenterPositionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class TGiantAnimDataVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TGiantAnimData)typeId switch
		{
			TGiantAnimData.IGiantIdleAnimData => IGiantIdleAnimDataVerify.Verify(verifier, tablePos), 
			TGiantAnimData.IGiantSpecialAnimData => IGiantSpecialAnimDataVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

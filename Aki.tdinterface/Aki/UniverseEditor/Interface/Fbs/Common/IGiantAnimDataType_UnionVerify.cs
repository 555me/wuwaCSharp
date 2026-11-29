using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class IGiantAnimDataType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IGiantAnimDataType_Union)typeId switch
		{
			IGiantAnimDataType_Union.IGiantAnimDataType => IGiantAnimDataTypeVerify.Verify(verifier, tablePos), 
			IGiantAnimDataType_Union.IGiantIdleAnimData => IGiantIdleAnimDataVerify.Verify(verifier, tablePos), 
			IGiantAnimDataType_Union.IGiantSpecialAnimData => IGiantSpecialAnimDataVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IAwakePosType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IAwakePosType_Union)typeId switch
		{
			IAwakePosType_Union.IAwakePosType => IAwakePosTypeVerify.Verify(verifier, tablePos), 
			IAwakePosType_Union.IAwakeWithTransformVar => IAwakeWithTransformVarVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

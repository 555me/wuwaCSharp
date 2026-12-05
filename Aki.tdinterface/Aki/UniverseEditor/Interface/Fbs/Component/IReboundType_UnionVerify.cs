using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IReboundType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IReboundType_Union)typeId switch
		{
			IReboundType_Union.IReboundType => IReboundTypeVerify.Verify(verifier, tablePos), 
			IReboundType_Union.IForwardFrontRebound => IForwardFrontReboundVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

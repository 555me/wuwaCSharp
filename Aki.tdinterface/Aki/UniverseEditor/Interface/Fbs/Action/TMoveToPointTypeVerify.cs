using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TMoveToPointTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TMoveToPointType)typeId switch
		{
			TMoveToPointType.IUniformMotion => IUniformMotionVerify.Verify(verifier, tablePos), 
			TMoveToPointType.IVariableMotion => IVariableMotionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

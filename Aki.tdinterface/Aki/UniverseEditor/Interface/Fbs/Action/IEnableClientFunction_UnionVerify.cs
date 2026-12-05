using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IEnableClientFunction_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IEnableClientFunction_Union)typeId switch
		{
			IEnableClientFunction_Union.IEnableClientFunction => IEnableClientFunctionVerify.Verify(verifier, tablePos), 
			IEnableClientFunction_Union.IHealthBarDisplayClientFunction => IHealthBarDisplayClientFunctionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

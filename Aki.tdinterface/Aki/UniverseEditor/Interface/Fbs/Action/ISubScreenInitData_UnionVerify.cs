using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISubScreenInitData_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISubScreenInitData_Union)typeId switch
		{
			ISubScreenInitData_Union.ISubScreenInitData => ISubScreenInitDataVerify.Verify(verifier, tablePos), 
			ISubScreenInitData_Union.ISubScreenPresetInitData => ISubScreenPresetInitDataVerify.Verify(verifier, tablePos), 
			ISubScreenInitData_Union.ISubScreenCustomInitData => ISubScreenCustomInitDataVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

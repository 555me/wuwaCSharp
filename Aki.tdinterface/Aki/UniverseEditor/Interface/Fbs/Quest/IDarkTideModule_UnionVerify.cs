using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IDarkTideModule_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IDarkTideModule_Union)typeId switch
		{
			IDarkTideModule_Union.IDarkTideModule => IDarkTideModuleVerify.Verify(verifier, tablePos), 
			IDarkTideModule_Union.IDarkTideBossEventModule => IDarkTideBossEventModuleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

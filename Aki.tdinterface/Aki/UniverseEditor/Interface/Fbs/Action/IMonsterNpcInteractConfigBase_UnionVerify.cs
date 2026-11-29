using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IMonsterNpcInteractConfigBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IMonsterNpcInteractConfigBase_Union)typeId switch
		{
			IMonsterNpcInteractConfigBase_Union.IMonsterNpcInteractConfigBase => IMonsterNpcInteractConfigBaseVerify.Verify(verifier, tablePos), 
			IMonsterNpcInteractConfigBase_Union.IMonsterNpcInteractTriggerHook => IMonsterNpcInteractTriggerHookVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

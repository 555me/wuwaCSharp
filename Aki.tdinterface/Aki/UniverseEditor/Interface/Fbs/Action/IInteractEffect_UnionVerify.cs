using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IInteractEffect_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IInteractEffect_Union)typeId switch
		{
			IInteractEffect_Union.IInteractEffect => IInteractEffectVerify.Verify(verifier, tablePos), 
			IInteractEffect_Union.IModifyTipText => IModifyTipTextVerify.Verify(verifier, tablePos), 
			IInteractEffect_Union.IExecuteTag => IExecuteTagVerify.Verify(verifier, tablePos), 
			IInteractEffect_Union.ITriggerDialogues => ITriggerDialoguesVerify.Verify(verifier, tablePos), 
			IInteractEffect_Union.ITriggerVoiceDialogues => ITriggerVoiceDialoguesVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

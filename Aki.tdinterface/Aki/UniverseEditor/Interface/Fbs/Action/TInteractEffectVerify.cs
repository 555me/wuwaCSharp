using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TInteractEffectVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TInteractEffect)typeId switch
		{
			TInteractEffect.IExecuteTag => IExecuteTagVerify.Verify(verifier, tablePos), 
			TInteractEffect.IModifyTipText => IModifyTipTextVerify.Verify(verifier, tablePos), 
			TInteractEffect.ITriggerDialogues => ITriggerDialoguesVerify.Verify(verifier, tablePos), 
			TInteractEffect.ITriggerVoiceDialogues => ITriggerVoiceDialoguesVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISkillBtnEffectBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISkillBtnEffectBase_Union)typeId switch
		{
			ISkillBtnEffectBase_Union.ISkillBtnEffectBase => ISkillBtnEffectBaseVerify.Verify(verifier, tablePos), 
			ISkillBtnEffectBase_Union.IMusicBattleBtnEffect => IMusicBattleBtnEffectVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

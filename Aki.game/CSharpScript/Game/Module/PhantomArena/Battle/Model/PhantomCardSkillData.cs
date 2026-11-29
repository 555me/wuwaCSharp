using Aki.Protocol;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Model;

public class PhantomCardSkillData
{
	public int CardId;

	public bool Unlock;

	public int TargetNum;

	public int CurNum;

	public void RefreshData(PhantomBattleCardSkillUnlockInfo skillInfo)
	{
		CardId = skillInfo.CardId;
		Unlock = skillInfo.Unlock;
		TargetNum = skillInfo.TargetNum;
		CurNum = skillInfo.CurNum;
	}
}

using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventDrinksRollRoleRequirement : LevelEventBase
{
	public LevelEventDrinksRollRoleRequirement(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (inParams == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)43, "LevelEventDrinksRollRoleRequirement 参数配置错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		DrinksRollRoleRequirement val = (DrinksRollRoleRequirement)(object)((inParams is DrinksRollRoleRequirement) ? inParams : null);
		DrinksController.Instance.SelectRoleAndPlaySeq(val.RoleId, EDrinksGameplayOpenWay.FromEntityNPC, val.RequirementId);
	}
}

using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Battle;

public class LinkCooperationHandler : ICooperationHandler
{
	private readonly Dictionary<int, long> TriggerCd = new Dictionary<int, long>();

	public bool Trigger(SceneTeamItem goDownRole, SceneTeamItem goBattleRole, ICooperationParams? @params = null)
	{
		if (!goBattleRole.IsAutoRole())
		{
			return false;
		}
		WorldEntity entity = goBattleRole.EntityHandle.Entity;
		if (entity == null)
		{
			return false;
		}
		if (!BattleLinkModel.Instance.CanUseLinkSkill(((ObjectBase)entity).Id))
		{
			return false;
		}
		if (TriggerCd.TryGetValue(((ObjectBase)entity).Id, out var value) && (float)(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - value) < 200f)
		{
			return false;
		}
		TriggerCd[((ObjectBase)entity).Id] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		BattleLinkController.Instance.UseLinkSkill((Entity?)(object)entity);
		return true;
	}

	public void Clear()
	{
		TriggerCd.Clear();
	}
}

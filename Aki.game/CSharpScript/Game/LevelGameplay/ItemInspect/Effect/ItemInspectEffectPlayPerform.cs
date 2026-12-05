using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Render;

namespace CSharpScript.Game.LevelGamePlay.ItemInspect.Effect;

public class ItemInspectEffectPlayPerform : ItemInspectEffectBase
{
	protected override void Execute(IInteractEffect @params)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		int curItemId = ItemInspectModel.Instance.CurItemId;
		foreach (int tag in ((IExecuteTag)@params).Tags)
		{
			Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(tag);
			if (gameplayTagById.HasValue)
			{
				SceneInteractionManager.Get().PlayExtraEffectByTag(curItemId, gameplayTagById.Value, jumpToEnd: false);
			}
		}
		FinishExecute(result: true);
	}
}

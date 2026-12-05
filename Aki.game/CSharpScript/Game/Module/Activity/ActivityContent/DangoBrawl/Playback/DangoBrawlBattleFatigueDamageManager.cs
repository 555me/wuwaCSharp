using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Playback;

public class DangoBrawlBattleFatigueDamageManager
{
	public void Init()
	{
	}

	public void OnActivateGroup(IBattleActionGroup group)
	{
		DangoBrawlDamageReporter dangoBrawlDamageReporter = DangoBrawlModel.Instance.GetBattleManager()?.Damage;
		if (dangoBrawlDamageReporter == null)
		{
			return;
		}
		foreach (IDangoBrawlBattleAction action in group.Actions)
		{
			DangoBrawlFightActionFatigueDamageInfo fatigueDamage = action.FatigueDamage;
			if (fatigueDamage != null)
			{
				dangoBrawlDamageReporter.Report(new DangoBrawlDamageEvent
				{
					Source = EDangoBrawlDamageSource.Fatigue,
					SourceConfigId = 0,
					SourceFighterUid = 0,
					TargetFighterUid = fatigueDamage.TargetFighterUId,
					Value = fatigueDamage.Damage,
					IsCrit = false
				});
			}
		}
	}

	public void Destroy()
	{
	}
}

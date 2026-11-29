using System;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;

public class RoleTowerMonsterPreviewGridItem : LoopScrollMediumItemGrid<RoleTowerMonsterInfoData>
{
	protected override void OnRefresh(RoleTowerMonsterInfoData data, bool isSelected, int gridIndex)
	{
		int monsterInfoId = data.MonsterInfoId;
		Nullable monsterInfoConfig = MonsterInfoConfig.Instance.GetMonsterInfoConfig(monsterInfoId);
		Apply(new PhantomMediumItemGrid
		{
			MonsterId = monsterInfoId,
			BottomText = ((!monsterInfoConfig.HasValue) ? string.Empty : MonsterInfoConfig.Instance.GetMonsterName(monsterInfoId)),
			RoleTowerEnemyLevel = RoleTowerModel.Instance.GetCurLevelEntityLevel(),
			RoleTowerElementId = GetMonsterElementId(monsterInfoConfig),
			Data = data
		});
	}

	private static int? GetMonsterElementId(Nullable monsterCfg)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (monsterCfg.HasValue)
		{
			MonsterInfo value = monsterCfg.Value;
			if (value.ElementIdArrayLength > 0)
			{
				value = monsterCfg.Value;
				return value.ElementIdArray(0);
			}
		}
		return null;
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	public override object GetKey(RoleTowerMonsterInfoData data, int displayIndex)
	{
		return displayIndex;
	}
}

using System;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.RedNameMonster;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class RedNameMonsterMarkItem : ConfigMarkItem
{
	private int? CachedLevelPlayId;

	private bool IsActivityMap => MapModel.Instance.IsExtraUiMarkType(MapType, MarkType);

	public int LevelPlayId
	{
		get
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			int valueOrDefault = CachedLevelPlayId.GetValueOrDefault();
			if (!CachedLevelPlayId.HasValue)
			{
				Nullable monsterConfigByMarkId = RedNameMonsterConfig.Instance.GetMonsterConfigByMarkId(MarkId);
				int num;
				if (!monsterConfigByMarkId.HasValue)
				{
					num = 0;
				}
				else
				{
					RedNameMonster valueOrDefault2 = monsterConfigByMarkId.GetValueOrDefault();
					num = valueOrDefault2.PlayId;
				}
				valueOrDefault = num;
				CachedLevelPlayId = valueOrDefault;
				return valueOrDefault;
			}
			return valueOrDefault;
		}
	}

	public bool IsFinished
	{
		get
		{
			if (LevelPlayId != 0)
			{
				return RedNameMonsterUtil.RedNameMonsterState(LevelPlayId) == ERedNameMonsterState.Checked;
			}
			return false;
		}
	}

	public override bool IsFogUnlock
	{
		get
		{
			if (!IsActivityMap)
			{
				return base.IsFogUnlock;
			}
			return true;
		}
	}

	public RedNameMonsterMarkItem(int markId, MapMark markConfig, UUIItem parent, EMapType mapType, float markScale, ETrackSource trackSource = ETrackSource.MapMark)
		: base(markId, markConfig, parent, mapType, markScale, trackSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override bool IsGamePlayFinishRaw()
	{
		return IsFinished;
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.RedNameMonsterMarkItemView;
	}

	protected override RedNameMonsterMarkItemView CreateView()
	{
		return new RedNameMonsterMarkItemView(this);
	}

	public override bool CheckCanShowView()
	{
		if (IsActivityMap)
		{
			ConditionShouldShow = true;
			IsServerSaveShowState = false;
			return true;
		}
		return base.CheckCanShowView();
	}
}

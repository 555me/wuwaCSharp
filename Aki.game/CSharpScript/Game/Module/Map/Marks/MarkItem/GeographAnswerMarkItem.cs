using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Geograph;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class GeographAnswerMarkItem : ConfigMarkItem
{
	public override bool IsGamePlayFinishWithReward => IsGamePlayFinishRaw();

	public GeographAnswerMarkItem(int markId, MapMark markConfig, UUIItem parent, EMapType mapType, float markScale, ETrackSource trackSource = ETrackSource.MapMark)
		: base(markId, markConfig, parent, mapType, markScale, trackSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.GeographAnswerMarkItemView;
	}

	protected override GeographAnswerMarkItemView CreateView()
	{
		return new GeographAnswerMarkItemView(this);
	}

	public override bool CheckCanShowViewInExtraUi()
	{
		ActivityGeographModel instance = ActivityGeographModel.Instance;
		int levelIdByAnswerMarkId = instance.GetLevelIdByAnswerMarkId(MarkId);
		if (levelIdByAnswerMarkId == 0 || !instance.IsGuessCompleted(levelIdByAnswerMarkId))
		{
			return false;
		}
		return !instance.IsGeographMapOpen;
	}

	protected override bool IsGamePlayFinishRaw()
	{
		ActivityGeographModel instance = ActivityGeographModel.Instance;
		int levelIdByAnswerMarkId = instance.GetLevelIdByAnswerMarkId(MarkId);
		if (levelIdByAnswerMarkId != 0)
		{
			return instance.IsPhotoCompleted(levelIdByAnswerMarkId);
		}
		return false;
	}
}

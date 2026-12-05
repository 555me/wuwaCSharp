using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using CSharpScript.Game.Module.WorldMap;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class SceneGameplayMarkItem : ConfigMarkItem
{
	public SceneGameplayMarkItem(int markId, MapMark markConfig, UUIItem parent, EMapType mapType, float markScale, ETrackSource? trackSource = null)
		: base(markId, markConfig, parent, mapType, markScale, trackSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.SceneGameplayMarkItemView;
	}

	protected override CSharpScript.Game.Module.Map.Marks.MarkItemView.MarkItemView CreateView()
	{
		return new SceneGameplayMarkItemView(this);
	}

	public override bool CheckCanShowView()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		LevelPlayModel instance = LevelPlayModel.Instance;
		MapMark value = MarkConfig.Value;
		LevelPlayInfo levelPlayInfo = instance.GetLevelPlayInfo(value.RelativeId);
		if (levelPlayInfo == null || levelPlayInfo.IsClose)
		{
			return false;
		}
		return base.CheckCanShowView();
	}

	protected override void InitIcon()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		LevelPlayModel instance = LevelPlayModel.Instance;
		MapMark value = MarkConfig.Value;
		LevelPlayInfo levelPlayInfo = instance.GetLevelPlayInfo(value.RelativeId);
		if (levelPlayInfo == null || levelPlayInfo.IsClose)
		{
			value = MarkConfig.Value;
			IconPath = value.LockMarkPic;
		}
		value = MarkConfig.Value;
		IconPath = value.UnlockMarkPic;
	}

	public override ESecondaryPanel GetSecondaryUiType()
	{
		if (MarkType == EMarkType.CorniceMeeting)
		{
			return ESecondaryPanel.CorniceMeetingPanel;
		}
		if (IsLordGym() || IsNewLordGym())
		{
			return ESecondaryPanel.LordGymPanel;
		}
		return ESecondaryPanel.SceneGameplayPanel;
	}
}

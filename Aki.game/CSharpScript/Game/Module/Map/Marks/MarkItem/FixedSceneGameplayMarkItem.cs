using System;
using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using CSharpScript.Game.Module.WorldMap;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class FixedSceneGameplayMarkItem : ConfigMarkItem
{
	public override bool IsGamePlayFinishWithReward => false;

	public FixedSceneGameplayMarkItem(int markId, MapMark markConfig, UUIItem parent, EMapType mapType, float markScale, ETrackSource trackSource = ETrackSource.MapMark)
		: base(markId, markConfig, parent, mapType, markScale, trackSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.FixedSceneGamePlayMarkItemView;
	}

	protected override FixedSceneGamePlayMarkItemView CreateView()
	{
		return new FixedSceneGamePlayMarkItemView(this);
	}

	protected override void OnInitialize()
	{
		base.OnInitialize();
		UpdateMultiMapFloorSelectedState();
	}

	protected override void InitIcon()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		LevelPlayModel instance = LevelPlayModel.Instance;
		Nullable markConfig = MarkConfig;
		int id;
		MapMark valueOrDefault;
		if (!markConfig.HasValue)
		{
			id = 0;
		}
		else
		{
			valueOrDefault = markConfig.GetValueOrDefault();
			id = valueOrDefault.RelativeId;
		}
		LevelPlayInfo levelPlayInfo = instance.GetLevelPlayInfo(id);
		if (levelPlayInfo == null || levelPlayInfo.IsClose)
		{
			markConfig = MarkConfig;
			object obj;
			if (!markConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = markConfig.GetValueOrDefault();
				obj = valueOrDefault.LockMarkPic;
			}
			if (obj == null)
			{
				obj = "";
			}
			IconPath = (string)obj;
		}
		else
		{
			markConfig = MarkConfig;
			object obj2;
			if (!markConfig.HasValue)
			{
				obj2 = null;
			}
			else
			{
				valueOrDefault = markConfig.GetValueOrDefault();
				obj2 = valueOrDefault.UnlockMarkPic;
			}
			if (obj2 == null)
			{
				obj2 = "";
			}
			IconPath = (string)obj2;
		}
	}

	protected override bool IsGamePlayFinish()
	{
		return base.IsGamePlayFinishWithReward;
	}

	public override bool IsMultiMap()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable markConfig = MarkConfig;
		if (!markConfig.HasValue)
		{
			return true;
		}
		MapMark valueOrDefault = markConfig.GetValueOrDefault();
		return valueOrDefault.MultiMapFloorId != 0;
	}

	public override int GetMultiMapId()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable markConfig = MarkConfig;
		if (!markConfig.HasValue)
		{
			return 0;
		}
		MapMark valueOrDefault = markConfig.GetValueOrDefault();
		return valueOrDefault.MultiMapFloorId;
	}

	protected override void OnUpdate(Vector playerLocation)
	{
		base.OnUpdate(playerLocation);
		if (MapType == EMapType.MiniMap)
		{
			UpdateMultiMapFloorSelectedState();
		}
	}

	private void UpdateMultiMapFloorSelectedState()
	{
		bool isSelectThisFloor = IsSelectThisFloor;
		IsSelectThisFloor = GetIsSelectThisFloor();
		if (isSelectThisFloor != IsSelectThisFloor)
		{
			UpdateViewIcon();
		}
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

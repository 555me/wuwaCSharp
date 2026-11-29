using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using CSharpScript.Game.Module.MingSu;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class MingSuNpcMarkItem : ConfigMarkItem
{
	public bool IsTowerEntrance => InstanceDungeonEntranceConfig.Instance.CheckMarkIdIsTowerEntrance(MarkConfigId);

	public MingSuNpcMarkItem(int markId, MapMark markConfig, UUIItem parent, EMapType mapType, float markScale, ETrackSource trackSource = ETrackSource.MapMark)
		: base(markId, markConfig, parent, mapType, markScale, trackSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.MingSuNpcMarkItemView;
	}

	protected override MingSuNpcMarkItemView CreateView()
	{
		return new MingSuNpcMarkItemView(this);
	}

	protected override bool IsGamePlayFinish()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		MapMark value = MarkConfig.Value;
		if (value.RelativeType == 1)
		{
			MapMark value2 = MarkConfig.Value;
			if (value2.RelativeSubType == 5)
			{
				int relativeId = value.RelativeId;
				return MingSuModel.Instance.GetDarkCoastDeliveryDataByLevelPlayId(relativeId).GetDarkCoastDeliveryGuardState() == MingSuDefine.EDarkCoastDeliveryLevelDataState.Received;
			}
		}
		return false;
	}

	protected override void InitIcon()
	{
		UpdateIconPath();
	}

	public override void UpdateIconPath()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		MapMark value = MarkConfig.Value;
		if (value.RelativeSubType != 11)
		{
			value = MarkConfig.Value;
			IconPath = value.LockMarkPic;
		}
		else if (PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male)
		{
			IconPath = UiResourceConfig.Instance.GetResourcePath("SP_IconMapNpc009");
		}
		else
		{
			IconPath = UiResourceConfig.Instance.GetResourcePath("SP_IconMapNpc010");
		}
	}
}

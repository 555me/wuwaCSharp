using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeBlessingSlotItem : GridProxyAbstract<IRoverlikeBlessingSlotItemData>
{
	private class EComponents
	{
		public const int BlessSlotQuality = 0;

		public const int TexIcon = 1;

		public const int ItemSelectOn = 2;

		public const int SpriteIcon = 3;
	}

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
	}

	public void PlaySelectAnim()
	{
		LevelSequencePlayer?.PlayOrReplaySequenceByName("Select");
	}

	public override void Refresh(IRoverlikeBlessingSlotItemData data, bool isSelected, int gridIndex)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(1);
		UUISprite sprite = GetSprite(3);
		UUISprite sprite2 = GetSprite(0);
		if (data.Id <= 0)
		{
			((UUIItem)sprite2).SetUIActive(false);
			string slotEmptyIconPath = GetSlotEmptyIconPath(data.SlotId);
			if (string.IsNullOrEmpty(slotEmptyIconPath))
			{
				((UUIItem)texture).SetUIActive(false);
				((UUIItem)sprite).SetUIActive(false);
			}
			else
			{
				SetIconByPath(slotEmptyIconPath, texture, sprite);
			}
			return;
		}
		Nullable blessConfig = RoverlikeConfig.Instance.GetBlessConfig(data.Id);
		if (blessConfig.HasValue)
		{
			RoverlikeConfig instance = RoverlikeConfig.Instance;
			RoverRogueBless value = blessConfig.Value;
			Nullable blessRoleConfig = instance.GetBlessRoleConfig(value.BlessRoleId);
			if (blessRoleConfig.HasValue)
			{
				RoverRogueBlessRole value2 = blessRoleConfig.Value;
				SetIconByPath(value2.IconPath, texture, sprite);
			}
			RoverlikeConfig instance2 = RoverlikeConfig.Instance;
			value = blessConfig.Value;
			Nullable qualityConfig = instance2.GetQualityConfig(value.Quality);
			if (qualityConfig.HasValue)
			{
				RoverRogueQuality value3 = qualityConfig.Value;
				SetSpriteByPath(value3.BlessSlotQuality, sprite2, setSize: false);
				((UUIItem)sprite2).SetUIActive(true);
			}
		}
	}

	private string? GetSlotEmptyIconPath(int slotId)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = RoverlikeActivityController.Instance?.GetCurrentActivityData()?.GetParamConfig();
		if (!val.HasValue)
		{
			return null;
		}
		RoverRogueActivity value = val.Value;
		for (int i = 0; i < value.SlotEmptyIconLength; i++)
		{
			Nullable val2 = value.SlotEmptyIcon(i);
			if (val2.HasValue)
			{
				DicIntString val3 = val2.GetValueOrDefault();
				if (val3.Key == slotId)
				{
					val3 = val2.Value;
					return val3.Value;
				}
			}
		}
		return null;
	}

	private void SetIconByPath(string iconPath, UUITexture iconTexture, UUISprite iconSprite)
	{
		bool flag = iconPath.Contains("Atlas");
		((UUIItem)iconTexture).SetUIActive(!flag);
		((UUIItem)iconSprite).SetUIActive(flag);
		if (flag)
		{
			SetSpriteByPath(iconPath, iconSprite, setSize: false);
		}
		else
		{
			SetTextureShowUntilLoaded(iconPath, iconTexture);
		}
	}

	public void SetSelectOn(bool bSelectOn)
	{
		GetItem(2).SetUIActive(bSelectOn);
	}

	public override object GetKey(IRoverlikeBlessingSlotItemData data, int displayIndex)
	{
		return data.SlotId;
	}
}

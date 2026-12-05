using CSharpScript.Game.Module.RacingBets.Data;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Anniversary;

public class AnniversarySubActivityDangoRunUiItem : AnniversaryActivityEnterItem
{
	private string? CachedDangoIconPath;

	public override void ChildUpdateStateInfo()
	{
		if (Data != null)
		{
			SetDangoIcon();
		}
	}

	public override void ChildUpdateTips()
	{
		SetDangoIcon();
		UUIText text = GetText(1);
		if (text == null)
		{
			return;
		}
		((UUIItem)text).SetUIActive(false);
		if (Data?.GetCurrentState() == EAnniversaryActivityState.Unlock && Data is AnniversarySubActivityDangoRun anniversarySubActivityDangoRun)
		{
			string matchStateDisplayTextForEntranceActivityId = RacingBetsSeasonData.GetMatchStateDisplayTextForEntranceActivityId(anniversarySubActivityDangoRun.GetActivityId());
			if (matchStateDisplayTextForEntranceActivityId.Length != 0)
			{
				((UUIItem)text).SetUIActive(true);
				text.SetText(matchStateDisplayTextForEntranceActivityId, true);
			}
		}
	}

	private void SetDangoIcon()
	{
		if (Data != null && Data is AnniversarySubActivityDangoRun anniversarySubActivityDangoRun)
		{
			string currentDangoIconStr = anniversarySubActivityDangoRun.GetCurrentDangoIconStr();
			bool uIActive = !string.IsNullOrEmpty(currentDangoIconStr);
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(uIActive);
			}
			UUITexture? texture = GetTexture(5);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(uIActive);
			}
			if (!(CachedDangoIconPath == currentDangoIconStr))
			{
				CachedDangoIconPath = currentDangoIconStr;
				TrySetTextureByPath(currentDangoIconStr, GetTexture(5));
			}
		}
	}
}

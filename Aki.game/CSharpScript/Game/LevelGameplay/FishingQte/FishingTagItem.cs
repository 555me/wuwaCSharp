using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.FishingQte;

public class FishingTagItem : UiPanelBase
{
	private class EComponents
	{
		public const int TxtTag = 0;

		public const int SpriteBg = 1;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public void Refresh(int id)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (id == 0)
		{
			SetActive(visibility: false);
			return;
		}
		Nullable fishingPointConfigById = FishingConfig.Instance.GetFishingPointConfigById(id);
		FishingConfig instance = FishingConfig.Instance;
		FishingPoint value = fishingPointConfigById.Value;
		Nullable fishingTagConfig = instance.GetFishingTagConfig(value.UnlockTech);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text = GetText(0);
		FishingTag value2 = fishingTagConfig.Value;
		instance2.SetLocalTextNew(text, value2.Name);
		value2 = fishingTagConfig.Value;
		FColor color = FColor.FromHex(value2.Color);
		((UUIItem)GetSprite(1)).SetColor(color);
		SetActive(visibility: true);
	}
}

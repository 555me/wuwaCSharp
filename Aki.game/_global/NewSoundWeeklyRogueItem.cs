using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.AdventureGuide.Views;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class NewSoundWeeklyRogueItem : UiPanelBase, INewSoundItem
{
	private enum EComponentsDefine
	{
		TxtName,
		TextureIcon,
		TxtTips,
		SpriteIcon
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public void Update(NewSoundDetectItemData data)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Nullable cycleConfig = WeeklyRogueModel.Instance.ActivityData.GetCycleConfig();
		int score = WeeklyRogueModel.Instance.ActivityData.Score;
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		object[] array = new object[2] { score, null };
		RogueWeeklyCycle value = cycleConfig.Value;
		array[1] = value.MaxScore;
		instance.SetLocalTextNew(text, "PrefabTextItem_1382682910_Text", new _003C_003Ez__ReadOnlyArray<object>(array));
	}
}

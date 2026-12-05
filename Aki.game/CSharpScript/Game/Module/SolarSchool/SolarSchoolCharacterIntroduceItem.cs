using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolCharacterIntroduceItem : UiPanelBase
{
	private static class EComponents
	{
		public const int CharacterNameText = 0;

		public const int TagItem = 1;

		public const int TagBackgroundSprite = 2;

		public const int TagText = 3;

		public const int DescriptionText = 4;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Show(string characterNameTextKey, string influenceTextKey, string influenceColor, string introductionTextKey)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.SetLocalTextNew(GetText(0), characterNameTextKey);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), influenceTextKey);
		if (!string.IsNullOrEmpty(influenceColor))
		{
			((UUIItem)GetSprite(2)).SetColor(FColor.FromHex(influenceColor));
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(4), introductionTextKey);
		SetUiActive(visibility: true);
	}

	public void Hide()
	{
		SetUiActive(visibility: false);
	}
}

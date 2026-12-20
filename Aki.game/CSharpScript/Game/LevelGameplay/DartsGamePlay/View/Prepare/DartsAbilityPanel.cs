using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Prepare;

internal class DartsAbilityPanel : UiPanelBase
{
	private const int MaxFillSegmentCount = 5;

	private const float AbilityPerFillSegment = 2f;

	private readonly List<UUISprite> FillSprites = new List<UUISprite>();

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public void Refresh(DartsDisplayAbility? ability)
	{
		SetUiActive(ability != null);
		if (ability != null)
		{
			RefreshFillSegments(GetFillValue(ability));
		}
	}

	private static float GetFillValue(DartsDisplayAbility ability)
	{
		return Math.Max(0f, Math.Min(ability.Value, Math.Min(ability.MaxValue, 10f)));
	}

	private void RefreshFillSegments(float fillValue)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		foreach (UUISprite fillSprite in FillSprites)
		{
			((UUIItem)fillSprite).SetUIActive(false);
		}
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		AActor obj = ((sprite != null) ? ((UActorComponent)sprite).GetOwner() : null);
		AUIBaseActor val = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		UUIItem item = GetItem(1);
		if (val == null || item == null)
		{
			return;
		}
		int num = Math.Min(5, (int)Math.Ceiling(fillValue / 2f));
		for (int i = 0; i < num; i++)
		{
			UUISprite val2 = ((i < FillSprites.Count) ? FillSprites[i] : null);
			if (val2 == null || !((UnrealObject)val2).IsValid())
			{
				AActor? val3 = LguiUtil.Instance.DuplicateActor((AActor)(object)val, (USceneComponent?)(object)item);
				UActorComponent obj2 = ((val3 != null) ? val3.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISprite.StaticClass())) : null);
				val2 = (UUISprite)(object)((obj2 is UUISprite) ? obj2 : null);
				if (val2 == null)
				{
					continue;
				}
				if (i < FillSprites.Count)
				{
					FillSprites[i] = val2;
				}
				else
				{
					FillSprites.Add(val2);
				}
			}
			float fillAmount = Math.Min(1f, (fillValue - (float)i * 2f) / 2f);
			val2.SetFillAmount(fillAmount);
			((UUIItem)val2).SetUIActive(true);
		}
	}
}

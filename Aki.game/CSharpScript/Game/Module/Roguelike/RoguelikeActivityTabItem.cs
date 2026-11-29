using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeActivityTabItem : UiPanelBase
{
	private class ERoguelikeActivityTabItemDefine
	{
		public const int Toggle = 0;

		public const int TxtName = 1;

		public const int SpriteIcon = 2;
	}

	public int SeasonId;

	public int Index;

	public RoguelikeActivityTabItem(int seasonId, int index)
	{
		SeasonId = seasonId;
		Index = index;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		Update(SeasonId);
	}

	protected void OnClickToggle(EToggleState _)
	{
		EventSystem.Instance.Emit(EEventName.RoguelikeSelectSeason, SeasonId, Index);
	}

	public void SetToggleState(EToggleState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState(state, false, false, false);
	}

	protected void Update(int seasonId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		SeasonId = seasonId;
		Nullable rogueSeasonConfigById = RoguelikeConfig.Instance.GetRogueSeasonConfigById(seasonId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		RogueSeason value = rogueSeasonConfigById.Value;
		instance.SetLocalTextNew(text, value.SeasonName);
		value = rogueSeasonConfigById.Value;
		SetSpriteByPath(value.TabIcon, GetSprite(2), setSize: false);
	}
}

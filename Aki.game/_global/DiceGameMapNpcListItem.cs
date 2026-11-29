using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal sealed class DiceGameMapNpcListItem : DiceGameEntryGrid<DiceGameMapNpcData>
{
	private class EComponents
	{
		public const int Toggle = 0;

		public const int Portrait = 1;

		public const int Number = 2;

		public const int Name = 3;

		public const int BossName = 4;

		public const int MarkerLayout = 5;

		public const int MarkerTemplate = 6;

		public const int RedDot = 7;

		public const int NormalBackground = 8;

		public const int BossBackground = 9;

		public const int PnlRecommend = 10;
	}

	private readonly Action<int> Click;

	private readonly Func<int, bool> IsNpcSelected;

	private GenericLayout<DiceGameNpcChallengeMarker, DiceGameChallengeStatus>? Markers;

	private int NpcId;

	internal DiceGameMapNpcListItem(Action<int> click, Func<int, bool> isNpcSelected)
	{
		Click = click;
		IsNpcSelected = isNpcSelected;
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(5);
		Func<DiceGameNpcChallengeMarker> gridProxyCreateFunction = () => new DiceGameNpcChallengeMarker();
		AActor owner = ((UActorComponent)GetItem(6)).GetOwner();
		Markers = new GenericLayout<DiceGameNpcChallengeMarker, DiceGameChallengeStatus>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	public override void Refresh(DiceGameMapNpcData data, bool isSelected, int gridIndex)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		NpcId = data.NpcId;
		DiceGameNpc config = data.Config;
		bool isBoss = config.IsBoss;
		config = data.Config;
		string npcName = config.NpcName;
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		config = data.Config;
		instance.SetLocalTextNew(text, "Level_Text_New", new _003C_003Ez__ReadOnlySingleElementList<object>(config.SortIndex));
		LguiUtil.Instance.SetLocalTextNew(GetText(3), npcName);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), npcName);
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(!isBoss);
		}
		UUIText? text3 = GetText(4);
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive(isBoss);
		}
		UUISprite? sprite = GetSprite(8);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!isBoss);
		}
		UUISprite? sprite2 = GetSprite(9);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(isBoss);
		}
		config = data.Config;
		if (DiceGamePresentationConfig.IsValidAssetPath(config.NpcHeadIcon))
		{
			config = data.Config;
			SetTextureShowUntilLoaded(config.NpcHeadIcon, GetTexture(1));
		}
		List<DiceGameChallengeStatus> list = new List<DiceGameChallengeStatus>();
		if (data.Snapshot != null)
		{
			foreach (DiceGameNpcDungeonSnapshot item2 in data.Snapshot.DungeonInfo)
			{
				list.Add(item2.ChallengeStatus);
			}
		}
		Markers?.RefreshByData(list);
		bool hasRedDot = data.HasRedDot;
		UUISprite? sprite3 = GetSprite(7);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(hasRedDot);
		}
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			int uIActive;
			if (!hasRedDot)
			{
				config = data.Config;
				uIActive = (config.Recommend ? 1 : 0);
			}
			else
			{
				uIActive = 0;
			}
			item.SetUIActive((byte)uIActive != 0);
		}
		DiceGameEntryGrid<DiceGameMapNpcData>.SetToggleChecked(GetExtendToggle(0), IsNpcSelected(data.NpcId));
	}

	public override void OnSelected(bool fireEvent)
	{
		DiceGameEntryGrid<DiceGameMapNpcData>.SetToggleChecked(GetExtendToggle(0), isChecked: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		DiceGameEntryGrid<DiceGameMapNpcData>.SetToggleChecked(GetExtendToggle(0), isChecked: false);
	}

	public override object GetKey(DiceGameMapNpcData data, int gridIndex)
	{
		return data.NpcId;
	}

	public override void Clear()
	{
		Markers?.RefreshByData(Array.Empty<DiceGameChallengeStatus>());
	}

	private void OnToggle(EToggleState state)
	{
		Click(NpcId);
	}
}

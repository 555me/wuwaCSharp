using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal sealed class DiceGameNpcSelectItem : DiceGameEntryGrid<DiceGameNpcSelectData>
{
	private enum EComponents
	{
		Toggle,
		Portrait,
		Number,
		NormalName,
		BossName,
		MarkerLayout,
		MarkerTemplate,
		SelectedFrame,
		NormalStyle,
		BossStyle
	}

	private Action? Click;

	private GenericLayout<DiceGameNpcChallengeMarker, DiceGameChallengeStatus>? Markers;

	private Action? Reselect;

	protected override void OnRegisterComponent()
	{
		int num = 10;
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
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleChanged));
		BtnBindInfo = list2;
	}

	private void OnToggleChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 1)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)0, false, false, false);
			}
			Click?.Invoke();
		}
	}

	protected override void OnStart()
	{
		Reselect = OnReselected;
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.OnUndeterminedClicked.Add(Reselect);
		}
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(5);
		Func<DiceGameNpcChallengeMarker> gridProxyCreateFunction = () => new DiceGameNpcChallengeMarker();
		AActor owner = ((UActorComponent)GetItem(6)).GetOwner();
		Markers = new GenericLayout<DiceGameNpcChallengeMarker, DiceGameChallengeStatus>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	protected override void OnBeforeDestroy()
	{
		if (Reselect != null)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.OnUndeterminedClicked.Remove(Reselect);
			}
		}
		Reselect = null;
		Click = null;
	}

	private void OnReselected()
	{
		Click?.Invoke();
	}

	public override void Refresh(DiceGameNpcSelectData data, bool isSelected, int gridIndex)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		Click = data.OnClick;
		Nullable npc = DiceGameConfig.Instance.GetNpc(data.Npc.NpcId);
		int num;
		DiceGameNpc valueOrDefault;
		if (!npc.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = npc.GetValueOrDefault();
			num = (valueOrDefault.IsBoss ? 1 : 0);
		}
		bool flag = (byte)num != 0;
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "Level_Text_New", new _003C_003Ez__ReadOnlySingleElementList<object>(gridIndex + 1));
		object obj;
		if (!npc.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = npc.GetValueOrDefault();
			obj = valueOrDefault.NpcName;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		string textStringId = (string)obj;
		LguiUtil.Instance.SetLocalTextNew(GetText(3), textStringId);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), textStringId);
		UUIText? text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(!flag);
		}
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(flag);
		}
		UUISprite? sprite = GetSprite(8);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!flag);
		}
		UUISprite? sprite2 = GetSprite(9);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(flag);
		}
		UUISprite? sprite3 = GetSprite(7);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(false);
		}
		object obj2;
		if (!npc.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = npc.GetValueOrDefault();
			obj2 = valueOrDefault.NpcHeadIcon;
		}
		string text3 = (string)obj2;
		bool flag2 = !string.IsNullOrEmpty(text3) && text3 != "0";
		UUITexture? texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag2);
		}
		if (flag2)
		{
			SetTextureShowUntilLoaded(text3, GetTexture(1));
		}
		List<DiceGameChallengeStatus> list = new List<DiceGameChallengeStatus>();
		foreach (DiceGameNpcDungeonSnapshot item in data.Npc.DungeonInfo)
		{
			list.Add(DiceGameMapData.GetDisplayStatus(item));
		}
		Markers?.RefreshByData(list);
		EToggleState val = (EToggleState)0;
		if (data.Selected)
		{
			val = (EToggleState)1;
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
	}

	public override object GetKey(DiceGameNpcSelectData data, int gridIndex)
	{
		return data.Npc.NpcId;
	}

	public override void Clear()
	{
		Click = null;
		Markers?.RefreshByData(Array.Empty<DiceGameChallengeStatus>());
	}
}

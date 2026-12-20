using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleQuestChangeZoneItem : UiPanelBase
{
	private enum EChildType
	{
		Button,
		Icon,
		Name
	}

	public Action? OnClick;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickButton));
		BtnBindInfo = list2;
	}

	public void Refresh(ChronicleZoneData zoneData)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(1);
		WanderingTrailsZone zoneConfig = zoneData.ZoneConfig;
		SetSpriteByPath(zoneConfig.ZoneSmallIcon, sprite, setSize: false, null, (bool success) =>
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			if (success)
			{
				UActorComponent componentByClass = ((UActorComponent)sprite).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISpriteTransition.StaticClass()));
				UActorComponent obj = ((componentByClass is UUISpriteTransition) ? componentByClass : null);
				if (obj != null)
				{
					((UUISpriteTransition)obj).SetAllTransitionSprite(((UUISpriteBase)sprite).GetSprite());
				}
			}
		});
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		zoneConfig = zoneData.ZoneConfig;
		instance.SetLocalTextNew(text, zoneConfig.Name);
	}

	private void OnClickButton()
	{
		OnClick?.Invoke();
	}
}

using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MechaDiyPartItem : UiPanelBase
{
	private enum EComponent
	{
		PartButton,
		PartIcon,
		PartName,
		EquipPartName,
		RedDot
	}

	private EMechaPartType PartType = EMechaPartType.Head;

	private Action<EMechaPartType>? ClickCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickPart)) };
	}

	protected override void OnBeforeDestroy()
	{
		ClickCallback = null;
	}

	public void SetClickCallback(Action<EMechaPartType> callback)
	{
		ClickCallback = callback;
	}

	public void RefreshByData(EMechaPartType partType, int partId, bool hasRedDot)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		PartType = partType;
		Nullable partTypeConfig = MechaSystemConfig.Instance.GetPartTypeConfig((int)partType);
		object path;
		MechaPartType valueOrDefault;
		if (!partTypeConfig.HasValue)
		{
			path = null;
		}
		else
		{
			valueOrDefault = partTypeConfig.GetValueOrDefault();
			path = valueOrDefault.Icon;
		}
		TrySetSpriteByPath((string?)path, GetSprite(1), setSize: false);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		object obj;
		if (!partTypeConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = partTypeConfig.GetValueOrDefault();
			obj = valueOrDefault.Name;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		instance.SetLocalTextNew(text, (string?)obj);
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(3);
		object obj2;
		if (!partConfig.HasValue)
		{
			obj2 = null;
		}
		else
		{
			MechaPart valueOrDefault2 = partConfig.GetValueOrDefault();
			obj2 = valueOrDefault2.Name;
		}
		if (obj2 == null)
		{
			obj2 = string.Empty;
		}
		instance2.SetLocalTextNew(text2, (string?)obj2);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(hasRedDot);
		}
	}

	public void SetClickable(bool clickable)
	{
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(clickable);
		}
	}

	private void OnClickPart()
	{
		ClickCallback?.Invoke(PartType);
	}
}

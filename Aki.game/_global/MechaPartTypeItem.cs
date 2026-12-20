using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MechaPartTypeItem : GridProxyAbstract<MechaPartTypeItemData>
{
	private enum EComponent
	{
		Toggle,
		IconTexture,
		LineSprite,
		PreviewTagPnl,
		RedDot,
		EditTagPnl
	}

	private EMechaPartType PartType = EMechaPartType.Head;

	private Action<EMechaPartType>? ClickCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((FMulticastScriptDelegate)extendToggle.OnStateChange).Clear();
		}
		ClickCallback = null;
	}

	public void SetClickCallback(Action<EMechaPartType> callback)
	{
		ClickCallback = callback;
	}

	public override void Refresh(MechaPartTypeItemData data, bool isSelected, int gridIndex)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		PartType = data.PartType;
		Nullable partTypeConfig = MechaSystemConfig.Instance.GetPartTypeConfig((int)data.PartType);
		object path;
		if (!partTypeConfig.HasValue)
		{
			path = null;
		}
		else
		{
			MechaPartType valueOrDefault = partTypeConfig.GetValueOrDefault();
			path = valueOrDefault.IconTexture;
		}
		TrySetTextureByPath((string?)path, GetTexture(1));
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!data.IsLast);
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(!data.HasRedDot && data.EditTagState == EMechaEditTagState.Preview);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(!data.HasRedDot && data.EditTagState == EMechaEditTagState.Edit);
		}
		UUIItem? item3 = GetItem(4);
		if (item3 != null)
		{
			item3.SetUIActive(data.HasRedDot);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(data.IsSelected ? 1 : 0), false, false, false);
		}
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ClickCallback?.Invoke(PartType);
		}
	}
}

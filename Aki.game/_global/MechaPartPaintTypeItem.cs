using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MechaPartPaintTypeItem : GridProxyAbstract<MechaPartPaintTypeItemData>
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

	private bool SupportPaint;

	private bool IsSelected;

	private bool Interactive = true;

	private Action<EMechaPartType>? ClickCallback;

	private Action? UnsupportedCallback;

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
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
			extendToggle.CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((FMulticastScriptDelegate)extendToggle.OnStateChange).Clear();
		}
		if (extendToggle != null)
		{
			((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		}
		ClickCallback = null;
		UnsupportedCallback = null;
	}

	public void SetClickCallback(Action<EMechaPartType> callback)
	{
		ClickCallback = callback;
	}

	public void SetUnsupportedCallback(Action callback)
	{
		UnsupportedCallback = callback;
	}

	public override void Refresh(MechaPartPaintTypeItemData data, bool isSelected, int gridIndex)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		PartType = data.PartType;
		SupportPaint = data.SupportPaint;
		IsSelected = data.IsSelected;
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (Interactive != data.IsInteractive)
		{
			Interactive = data.IsInteractive;
			if (extendToggle != null)
			{
				((UUISelectableComponent)extendToggle).SetSelfInteractive(Interactive);
			}
		}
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
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(data.IsSelected ? 1 : 0), false, false, false);
		}
	}

	private bool CanExecuteChange()
	{
		if (!Interactive)
		{
			return false;
		}
		if (IsSelected)
		{
			return false;
		}
		if (!SupportPaint)
		{
			UnsupportedCallback?.Invoke();
			return false;
		}
		return true;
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

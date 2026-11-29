using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MechaPartPaintFilterItem : GridProxyAbstract<MechaPartPaintFilterItemData>
{
	private enum EComponent
	{
		OptionText,
		OptionToggle,
		OptionTexture
	}

	private int PartTypeId;

	private bool Selectable;

	private bool IsSelected;

	private bool CanDeselect;

	private Action<int, bool>? ToggleCallback;

	private Action? UnsupportedCallback;

	private UUITextureTransitionComponent? OptionTextureTransition;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUITexture))
		};
	}

	protected override void OnStart()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		UUITexture? texture = GetTexture(2);
		object obj;
		if (texture == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)texture).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUITextureTransitionComponent.StaticClass())) : null);
		}
		OptionTextureTransition = (UUITextureTransitionComponent?)((obj is UUITextureTransitionComponent) ? obj : null);
		UUIExtendToggle extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.bLockStateOnSelect = false;
			extendToggle.OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
			extendToggle.CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			((FMulticastScriptDelegate)extendToggle.OnStateChange).Clear();
		}
		if (extendToggle != null)
		{
			((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		}
		ToggleCallback = null;
		UnsupportedCallback = null;
		OptionTextureTransition = null;
	}

	public void SetToggleCallback(Action<int, bool> callback)
	{
		ToggleCallback = callback;
	}

	public void SetUnsupportedCallback(Action callback)
	{
		UnsupportedCallback = callback;
	}

	public override void Refresh(MechaPartPaintFilterItemData data, bool isSelected, int gridIndex)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		PartTypeId = data.PartTypeId;
		Selectable = data.Selectable;
		IsSelected = data.IsSelected;
		CanDeselect = data.CanDeselect;
		bool flag = data.PartTypeId == 0;
		Nullable val = (flag ? ((Nullable)null) : MechaSystemConfig.Instance.GetPartTypeConfig(data.PartTypeId));
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		object obj;
		MechaPartType valueOrDefault;
		if (!flag)
		{
			if (!val.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = val.GetValueOrDefault();
				obj = valueOrDefault.Name;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
		}
		else
		{
			obj = "MechaDiy_PaintFilterAll";
		}
		instance.SetLocalTextNew(text, (string?)obj);
		object path;
		if (!flag)
		{
			if (!val.HasValue)
			{
				path = null;
			}
			else
			{
				valueOrDefault = val.GetValueOrDefault();
				path = valueOrDefault.IconTexture;
			}
		}
		else
		{
			path = ConfigCommonParamById.GetStringConfig("MechaPaintFilterAllIconPath");
		}
		UUITexture? texture = GetTexture(2);
		Action<bool> callback = OnOptionTextureLoaded;
		TrySetTextureByPath((string?)path, texture, null, callback);
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(data.IsSelected ? 1 : 0), false, false, false);
		}
	}

	private void OnOptionTextureLoaded(bool isSuccess)
	{
		UUITexture? texture = GetTexture(2);
		UTexture val = ((texture != null) ? ((UUITextureBase)texture).GetTexture() : null);
		if (isSuccess && val != null && OptionTextureTransition != null && ((UnrealObject)OptionTextureTransition).IsValid())
		{
			OptionTextureTransition.SetAllStateTexture(val);
		}
	}

	private bool CanExecuteChange()
	{
		if (!Selectable)
		{
			UnsupportedCallback?.Invoke();
			return false;
		}
		if (IsSelected)
		{
			return CanDeselect;
		}
		return true;
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		ToggleCallback?.Invoke(PartTypeId, (int)state == 1);
	}
}

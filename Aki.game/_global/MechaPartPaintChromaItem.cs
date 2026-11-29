using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MechaPartPaintChromaItem : GridProxyAbstract<MechaPartPaintChromaItemData>
{
	private enum EComponent
	{
		Toggle,
		ChromaText,
		ChromaTexture,
		NiagaraItem,
		NormalPnl,
		LockPnl,
		BanPnl,
		NotSupportPnl
	}

	private int ChromaId;

	private bool Selectable;

	private bool IsSelected;

	private Action<int>? ClickCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.bLockStateOnSelect = true;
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
	}

	public void SetClickCallback(Action<int> callback)
	{
		ClickCallback = callback;
	}

	public override void Refresh(MechaPartPaintChromaItemData data, bool isSelected, int gridIndex)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		ChromaId = data.ChromaId;
		IsSelected = data.IsSelected;
		Selectable = !data.IsBanned;
		if (data.IsReset)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "MechaDiy_PaintChromaReset");
		}
		else
		{
			Nullable chromaConfig = MechaSystemConfig.Instance.GetChromaConfig(data.ChromaId);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			object obj;
			MechaChroma valueOrDefault;
			if (!chromaConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = chromaConfig.GetValueOrDefault();
				obj = valueOrDefault.Name;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			instance.SetLocalTextNew(text, (string?)obj);
			object path;
			if (!chromaConfig.HasValue)
			{
				path = null;
			}
			else
			{
				valueOrDefault = chromaConfig.GetValueOrDefault();
				path = valueOrDefault.IconTexture;
			}
			TrySetTextureByPath((string?)path, GetTexture(2));
		}
		bool isBanned = data.IsBanned;
		bool flag = !isBanned && !data.IsOwned;
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(isBanned);
		}
		UUIItem? item3 = GetItem(5);
		if (item3 != null)
		{
			item3.SetUIActive(flag);
		}
		UUIItem? item4 = GetItem(4);
		if (item4 != null)
		{
			item4.SetUIActive(!isBanned && !flag);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(data.IsSelected ? 1 : 0), false, false, false);
		}
	}

	private bool CanExecuteChange()
	{
		if (Selectable)
		{
			return !IsSelected;
		}
		return false;
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ClickCallback?.Invoke(ChromaId);
		}
	}
}

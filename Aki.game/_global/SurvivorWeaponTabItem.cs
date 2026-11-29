using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class SurvivorWeaponTabItem : GridProxyAbstract<SurvivorsHandbookWeaponData>
{
	public Func<SurvivorsHandbookWeaponData, bool, EToggleState, bool>? OnCanToggleClicked;

	public Action<SurvivorsHandbookWeaponData, SurvivorWeaponTabItem>? OnClickToggleCallBack;

	private SurvivorsHandbookWeaponData? Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)CanToggleExecuteChange);
	}

	private bool CanToggleExecuteChange()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (OnCanToggleClicked != null)
		{
			return OnCanToggleClicked(Data, arg2: false, GetExtendToggle(0).ToggleState);
		}
		return true;
	}

	public override void OnSelected(bool fireEvent)
	{
		if (fireEvent)
		{
			OnClickToggle((EToggleState)1);
		}
		GetExtendToggle(0).SetToggleStateForce((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)0, false, false, false);
	}

	private void OnClickToggle(EToggleState state)
	{
		OnClickToggleCallBack?.Invoke(Data, this);
	}

	public override void Refresh(SurvivorsHandbookWeaponData data, bool isSelected, int gridIndex)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		SurvivorsWeapon value = SurvivorsRogueConfig.Instance.GetSurvivorsWeapon(data.Id).Value;
		if (isSelected)
		{
			OnSelected(fireEvent: false);
		}
		else
		{
			OnDeselected(fireEvent: false);
		}
		if (data.LockState == true)
		{
			UUIText? text = GetText(3);
			if (text != null)
			{
				text.ShowTextNew("Text_Unknown_Text");
			}
			SetTextureByPath(value.Icon, GetTexture(2));
			UUITexture? texture = GetTexture(2);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(true);
			}
		}
		else
		{
			UUIText? text2 = GetText(3);
			if (text2 != null)
			{
				text2.ShowTextNew(value.Name);
			}
			UUITexture? texture2 = GetTexture(2);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(false);
			}
		}
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(data.IsNew == true);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(data.LockState == true);
		}
		SetTextureByPath(value.Icon, GetTexture(1));
	}

	public override object GetKey(SurvivorsHandbookWeaponData data, int displayIndex)
	{
		return data.Id;
	}
}

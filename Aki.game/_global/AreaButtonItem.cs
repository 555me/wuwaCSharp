using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class AreaButtonItem : UiPanelBase
{
	private enum EAreaButtonItem
	{
		Texture,
		Toggle,
		Lock,
		RedDot
	}

	private TAreaToggleFunction? ToggleFunction;

	private TAreaCanExecuteChange? CanExecuteChangeFunction;

	private int CountryId;

	public AreaButtonItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(ToggleClick));
		BtnBindInfo = list2;
	}

	private void ToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ToggleFunction(CountryId);
		}
	}

	protected override void OnStart()
	{
		GetExtendToggle(1).CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)GetExtendToggle(1).CanExecuteChange).Unbind();
	}

	private bool CanExecuteChange()
	{
		if (CanExecuteChangeFunction != null)
		{
			return CanExecuteChangeFunction(CountryId);
		}
		return true;
	}

	private void SetRedDot(bool isUnlock)
	{
		bool flag = InfluenceReputationModel.Instance.HasRedDotInCurrentCountry(CountryId);
		GetItem(3).SetUIActive(flag & isUnlock);
	}

	public void UpdateItem(int countryId)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		CountryId = countryId;
		Nullable countryConfig = InfluenceConfig.Instance.GetCountryConfig(countryId);
		bool flag = InfluenceReputationModel.Instance.IsCountryUnLock(countryId);
		UUITexture texture = GetTexture(0);
		UUIItem? item = GetItem(2);
		((UUIItem)texture).SetUIActive(flag);
		item.SetUIActive(!flag);
		if (flag && countryConfig.HasValue)
		{
			Country value = countryConfig.Value;
			SetTextureByPath(value.Logo, texture);
		}
		SetRedDot(flag);
	}

	public void SetToggleFunction(TAreaToggleFunction callback)
	{
		ToggleFunction = callback;
	}

	public void SetCanExecuteChange(TAreaCanExecuteChange callback)
	{
		CanExecuteChangeFunction = callback;
	}

	public void SetToggleState(EToggleState state, bool bFire)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(1).SetToggleStateForce(state, bFire, false, false);
	}
}

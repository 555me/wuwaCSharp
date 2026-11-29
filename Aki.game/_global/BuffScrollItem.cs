using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class BuffScrollItem : UiPanelBase
{
	private BuffScrollItemData? CurrentData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
		int num = 1;
		List<(int, Delegate)> list = new List<(int, Delegate)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Delegate)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list;
	}

	protected override void OnStart()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		((FScriptDelegate)GetExtendToggle(0).CanExecuteChange).Unbind();
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)CanClickLikeToggle);
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}

	private bool CanClickLikeToggle()
	{
		if (CurrentData == null)
		{
			return false;
		}
		if (CurrentData.CheckClickAble != null)
		{
			return CurrentData.CheckClickAble(CurrentData);
		}
		return false;
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		CurrentData.OnClickToggle(CurrentData);
	}

	public void SetToggleActiveState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetExtendToggle(0)).RootUIComp.Get().SetUIActive(state);
	}

	public void Refresh(BuffScrollItemData data, bool isSelected, int gridIndex)
	{
		CurrentData = data;
		RefreshLockState();
		RefreshToggleState();
		RefreshName();
		RefreshDesc();
		RefreshBuffTexture();
		RefreshSelectedTag();
	}

	private void RefreshSelectedTag()
	{
		GetItem(5).SetUIActive(CurrentData.SelectedAtStart);
	}

	private void RefreshToggleState()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(CurrentData.Selected ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}

	private void RefreshLockState()
	{
		GetItem(4).SetUIActive(false);
	}

	private void RefreshName()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Nullable mowingTowerBuffById = MowingTowerConfig.Instance.GetMowingTowerBuffById(CurrentData.BuffId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		MowTowerBuffRe value = mowingTowerBuffById.Value;
		instance.SetLocalTextNew(text, value.Name);
	}

	private void RefreshDesc()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		Nullable mowingTowerBuffById = MowingTowerConfig.Instance.GetMowingTowerBuffById(CurrentData.BuffId);
		List<string> list = new List<string>();
		MowTowerBuffRe value = mowingTowerBuffById.Value;
		int descriptionParamLength = value.DescriptionParamLength;
		for (int i = 0; i < descriptionParamLength; i++)
		{
			value = mowingTowerBuffById.Value;
			string text = value.DescriptionParam(i);
			Match match = new Regex("\\[(.*?)\\]").Match(text ?? "");
			if (match.Success && match.Groups.Count > 1)
			{
				string[] array = match.Groups[1].Value.Split(',');
				for (int j = 0; j < array.Length; j++)
				{
					list.Add(array[j]);
				}
			}
		}
		object[] array2 = new object[list.Count];
		for (int k = 0; k < list.Count; k++)
		{
			array2[k] = list[k];
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text2 = GetText(3);
		value = mowingTowerBuffById.Value;
		instance.SetLocalTextNew(text2, value.Description, array2);
	}

	private void RefreshBuffTexture()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		MowTowerBuffRe value = MowingTowerConfig.Instance.GetMowingTowerBuffById(CurrentData.BuffId).Value;
		string texture = value.Texture;
		SetTextureByPath(texture, GetTexture(1));
	}
}

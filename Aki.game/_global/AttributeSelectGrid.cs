using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class AttributeSelectGrid : GridProxyAbstract<IRefineAttrItemData>
{
	private enum EItemComponent
	{
		Name,
		Toggle,
		Icon,
		Suggest
	}

	private IRefineAttrItemData? AttrData;

	public Action<IRefineAttrItemData, int>? OnClickToggleCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnStart()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		GetItem(3).SetUIActive(false);
		((FScriptDelegate)GetExtendToggle(1).CanExecuteChange).Unbind();
		GetExtendToggle(1).SetToggleState((EToggleState)2, false, false, false);
		GetExtendToggle(1).CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
	}

	public override void Refresh(IRefineAttrItemData data, bool bSelected, int gridIndex)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		AttrData = data;
		Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(data.PropIndexId);
		UUIText? text = GetText(0);
		PropertyIndex value = propertyIndexInfo.Value;
		text.ShowTextNew(value.Name);
		UUITexture texture = GetTexture(2);
		value = propertyIndexInfo.Value;
		SetTextureShowUntilLoaded(value.Icon, texture);
		Nullable val = ((UUIItem)texture).changeColor;
		((UUIItem)texture).SetChangeColor(true, ref val);
		GetItem(3).SetUIActive(data.IsRecommend);
		EToggleState val2 = (EToggleState)(bSelected ? 1 : 0);
		GetExtendToggle(1).SetToggleState(val2, false, false, false);
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		OnClickToggleCallBack?.Invoke(AttrData, GridIndex);
	}

	private bool CanExecuteChange()
	{
		if (AttrData == null || AttrData.IsDisable)
		{
			return false;
		}
		return true;
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(1).SetToggleState((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(1).SetToggleState((EToggleState)0, false, false, false);
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)GetExtendToggle(1).CanExecuteChange).Unbind();
	}
}

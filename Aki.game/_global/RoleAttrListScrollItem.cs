using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleAttrListScrollItem : UiPanelBase
{
	private readonly CommonComponentDefine.EAttributeType Type;

	private LevelSequencePlayer? LevelSequencePlayer;

	private AttrListScrollData? Data;

	public RoleAttrListScrollItem(UUIItem uiItem, CommonComponentDefine.EAttributeType type)
	{
		Type = type;
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(ToggleEvent)) };
	}

	protected override void OnStart()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(true);
		((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		extendToggle.CanExecuteChange.Bind((Func<bool>)CanClickLikeToggle);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		GetItem(7).SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		if (LevelSequencePlayer != null)
		{
			LevelSequencePlayer.Clear();
			LevelSequencePlayer = null;
		}
	}

	public void ShowTemp(AttrListScrollData data, int index)
	{
		((UUIItem)GetSprite(1)).SetUIActive(index % 2 == 1);
		GetItem(9).SetUIActive(index % 2 == 0);
		AttrListScrollData attrListScrollData = (Data = data);
		SetAttrValue(attrListScrollData);
		GetText(3).ShowTextNew(attrListScrollData.GetName());
		SetTextureByPath(attrListScrollData.GetIcon(), GetTexture(2));
		string desc = attrListScrollData.GetDesc();
		if (!string.IsNullOrEmpty(desc))
		{
			GetItem(6).SetUIActive(true);
			GetText(8).ShowTextNew(desc);
		}
		else
		{
			GetItem(6).SetUIActive(false);
		}
	}

	protected void SetAttrValue(AttrListScrollData attrData)
	{
		double? num = null;
		double? num2 = null;
		if (attrData.Id != 2 && attrData.Id != 7 && attrData.Id != 10)
		{
			num = ((attrData.Id != 69) ? new double?(attrData.BaseValue + attrData.AddValue) : new double?((attrData.BaseValue + attrData.AddValue) / 100.0));
		}
		else
		{
			num = attrData.BaseValue;
			num2 = attrData.AddValue;
		}
		if (Type == CommonComponentDefine.EAttributeType.PhantomType)
		{
			double num3 = attrData.BaseValue + attrData.AddValue;
			num2 = ((attrData.Id != 69) ? new double?(num3) : new double?(num3 / 100.0));
			GetText(4).SetText(AttributeModel.Instance.GetFormatAttributeValueString(attrData.Id, num2.Value), true);
			((UUIItem)GetText(5)).SetUIActive(false);
			return;
		}
		GetText(4).SetText(AttributeModel.Instance.GetFormatAttributeValueString(attrData.Id, num.Value, attrData.IsRatio), true);
		UUIText text = GetText(5);
		if (num2.HasValue && num2.Value != 0.0)
		{
			string text2 = ((num2.Value >= 0.0) ? "+" : "");
			text.SetText(text2 + AttributeModel.Instance.GetFormatAttributeValueString(attrData.Id, attrData.AddValue, attrData.IsRatio), true);
			((UUIItem)text).SetUIActive(true);
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	private bool CanClickLikeToggle()
	{
		if (!string.IsNullOrEmpty(Data?.GetDesc()))
		{
			return true;
		}
		return false;
	}

	protected void ToggleEvent(EToggleState bState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		bool flag = (int)bState == 1;
		((UUIItem)GetText(8)).SetUIActive(flag);
		GetItem(7).SetUIActive(flag);
		string sequenceName = (flag ? "Show" : "Hide");
		if (LevelSequencePlayer != null)
		{
			LevelSequencePlayer.StopCurrentSequence();
			LevelSequencePlayer.PlayLevelSequenceByName(sequenceName);
		}
	}
}

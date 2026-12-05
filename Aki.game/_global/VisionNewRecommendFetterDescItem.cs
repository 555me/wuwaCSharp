using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class VisionNewRecommendFetterDescItem : GridProxyAbstract<VisionNewRecommendFetterDescItemData>
{
	private enum EComp
	{
		Icon,
		Name,
		Desc,
		Line
	}

	private bool IsSimple;

	private VisionNewRecommendFetterDescItemData? Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem))
		};
	}

	public override void Refresh(VisionNewRecommendFetterDescItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		RefreshIcon();
		RefreshName();
		RefreshDesc();
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(data.IsNeedLine);
		}
	}

	public void SetSimpleMode(bool isSimple)
	{
		if (IsSimple != isSimple)
		{
			IsSimple = isSimple;
			RefreshDesc();
		}
	}

	private void RefreshIcon()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(Data.FetterData.GroupId);
		TrySetTextureByPath(fetterGroupById.FetterElementPath, GetTexture(0));
	}

	private void RefreshName()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		PhantomFetter phantomFetterById = PhantomBattleConfig.Instance.GetPhantomFetterById(Data.FetterData.FetterId);
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(phantomFetterById.Name, (string)null);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "VisionFetterDetailViewName", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			localTextNew,
			Data.FetterData.Count.ToString()
		}));
	}

	private void RefreshDesc()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			return;
		}
		PhantomFetter phantomFetterById = PhantomBattleConfig.Instance.GetPhantomFetterById(Data.FetterData.FetterId);
		if (IsSimple)
		{
			if (StringUtils.IsEmpty(phantomFetterById.SimplyEffectDesc))
			{
				UUIText? text = GetText(2);
				if (text != null)
				{
					text.SetText("", true);
				}
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(2), phantomFetterById.SimplyEffectDesc);
			}
		}
		else
		{
			int effectDescriptionParamLength = phantomFetterById.EffectDescriptionParamLength;
			object[] array = new object[effectDescriptionParamLength];
			for (int i = 0; i < effectDescriptionParamLength; i++)
			{
				array[i] = phantomFetterById.EffectDescriptionParam(i);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(2), phantomFetterById.EffectDescription, array);
		}
	}
}

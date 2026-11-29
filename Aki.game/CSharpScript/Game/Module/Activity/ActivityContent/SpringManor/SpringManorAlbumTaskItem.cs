using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorAlbumTaskItem : GridProxyAbstract<AlbumTaskData>
{
	private Action<AlbumTaskData, int>? OnToggleCallBack;

	private AlbumTaskData? Data;

	private EBrochureType CurTaskType = EBrochureType.Brochure;

	private int Index;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUISprite)),
			(5, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClick)) };
	}

	private void OnClick(EToggleState state)
	{
		if (OnToggleCallBack != null && Data != null)
		{
			OnToggleCallBack(Data, Index);
		}
	}

	public void SetToggleCallBack(Action<AlbumTaskData, int> callBack)
	{
		OnToggleCallBack = callBack;
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelectedState(isSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelectedState(isSelected: false);
	}

	public override void Refresh(AlbumTaskData data, bool isSelected, int gridIndex)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Index = gridIndex;
		Nullable val = SpringManorConfig.Instance?.GetSpringManorBookItemById(data.ConfigId);
		if (!val.HasValue)
		{
			return;
		}
		CurTaskType = data.Type;
		SetSelectedState(isSelected);
		bool flag = data.State == EBrochureState.Unlock;
		bool flag2 = data.State == EBrochureState.Rewarded;
		BookItem value;
		if (flag | flag2)
		{
			UUIText? text = GetText(1);
			if (text != null)
			{
				value = val.Value;
				text.ShowTextNew(value.DescriptionTitle);
			}
		}
		else
		{
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				value = val.Value;
				string text3;
				if (string.IsNullOrEmpty(value.GuideTitle))
				{
					value = val.Value;
					text3 = value.DescriptionTitle;
				}
				else
				{
					value = val.Value;
					text3 = value.GuideTitle;
				}
				text2.ShowTextNew(text3);
			}
		}
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(data.IsFollowing);
		}
		if (data.IsFollowing)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(data.IsMainQuest ? "SP_IconTaskZhuXian" : "SP_IconTaskYaoYue");
			SetSpriteByPath(resourcePath, GetSprite(4), setSize: false);
		}
		UUISprite? sprite2 = GetSprite(5);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(flag | flag2);
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
	}

	public void SetSelectedState(bool isSelected)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
		SetSelectedIcon(isSelected);
	}

	private void SetSelectedIcon(bool isSelected)
	{
		string text = null;
		if (CurTaskType == EBrochureType.Character)
		{
			text = UiResourceConfig.Instance?.GetResourcePath(isSelected ? "SP_AlbumTabBIconASel" : "SP_AlbumTabBIconANml");
		}
		else if (CurTaskType == EBrochureType.EasterEggBook)
		{
			text = UiResourceConfig.Instance?.GetResourcePath(isSelected ? "SP_AlbumTabBIconBNml" : "SP_AlbumTabBIconBSel");
		}
		if (!string.IsNullOrEmpty(text))
		{
			SetSpriteByPath(text, GetSprite(2), setSize: false, null, (bool _) =>
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				UActorComponent componentByClass = ((UActorComponent)GetSprite(2)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggleSpriteTransition.StaticClass()));
				((UUIExtendToggleSpriteTransition)((componentByClass is UUIExtendToggleSpriteTransition) ? componentByClass : null)).SetAllStateSprite(((UUISpriteBase)GetSprite(2)).GetSprite());
			});
		}
	}
}

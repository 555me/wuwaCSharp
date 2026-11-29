using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleLangCustomModel.View.Item;

public class RoleLangCustomFilterTabItem : GridProxyAbstract<int>
{
	private enum EToggle
	{
		ToggleItem,
		TxtName,
		PanelCheckState,
		BtnDownloadProgress,
		SpriteDownloadFill,
		SpritePauseIcon,
		SpritePlayIcon,
		BtnDownload
	}

	public Func<int, bool>? CheckIsSelected;

	public Action<int>? OnClickedCallback;

	protected int ItemData;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIButtonComponent? button = GetButton(7);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		GetExtendToggle(0).OnStateChange.Add((Action<EToggleState>)OnToggleStateChanged);
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		ItemData = data;
		if (data < 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "Btn_VoiceDIY_Filter_All");
		}
		else
		{
			Nullable roleLangCustomConfigById = MenuBaseConfig.Instance.GetRoleLangCustomConfigById(data);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			RoleVoiceLanguage value = roleLangCustomConfigById.Value;
			instance.SetLocalTextNew(text, value.Text);
		}
		if (CheckIsSelected != null)
		{
			EToggleState val = (EToggleState)(CheckIsSelected(data) ? 1 : 0);
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState(val, false, false, false);
			}
		}
	}

	private void OnToggleStateChanged(EToggleState state)
	{
		OnClickedCallback?.Invoke(ItemData);
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleLangCustomModel.View.Item;

public class RoleLangCustomElementTabItem : GridProxyAbstract<int>
{
	private enum EDefine
	{
		SpriteIcon,
		TogItem,
		RedDot,
		SpriteIcon2,
		SpriteSubIcon
	}

	private const int FILTER_ALL_ID = 0;

	protected int CurElementId;

	public Action<int> OnToggleStateChangedCallback;

	public Func<int, bool> OnToggleSelectedCheck;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggleSpriteTransition));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GetExtendToggle(1).OnStateChange.Add((Action<EToggleState>)OnToggleStateChanged);
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		CurElementId = data;
		if (data == 0)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_TutorialIconAll");
			SetSpriteByPath(resourcePath, GetSprite(0), setSize: false, null, RefreshTransition);
		}
		else
		{
			ElementInfo value = ElementInfoConfig.Instance.GetElementInfo(data).Value;
			string spriteIcon = value.SpriteIcon1;
			SetSpriteByPath(spriteIcon, GetSprite(0), setSize: false, null, RefreshTransition);
		}
		if (OnToggleSelectedCheck != null)
		{
			SetSelected(OnToggleSelectedCheck(data));
		}
	}

	protected void RefreshTransition(bool _)
	{
		UUIExtendToggleSpriteTransition uiExtendToggleSpriteTransition = GetUiExtendToggleSpriteTransition(3);
		if (uiExtendToggleSpriteTransition != null)
		{
			uiExtendToggleSpriteTransition.SetAllStateSprite(((UUISpriteBase)GetSprite(0)).GetSprite());
		}
	}

	public void RefreshSelected()
	{
		if (OnToggleSelectedCheck != null)
		{
			SetSelected(OnToggleSelectedCheck(CurElementId));
		}
	}

	public void SetSelected(bool isSelected, bool fireEvent = false)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(1).SetToggleState((EToggleState)(isSelected ? 1 : 0), fireEvent, false, false);
	}

	private void OnToggleStateChanged(EToggleState state)
	{
		OnToggleStateChangedCallback?.Invoke(CurElementId);
	}
}

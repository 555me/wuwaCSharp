using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class GridEventChoiceToggle : GridProxyAbstract<IToggleItemData>
{
	private int OptionId;

	public Action<EToggleState, int>? OnExtendToggleStateChanged;

	public Func<EToggleState, int, bool>? OnCanExecuteChangeFunc;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIExtendToggleSpriteTransition)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleClick)) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)GetExtendToggle(0).CanExecuteChange).Unbind();
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		OnExtendToggleStateChanged?.Invoke(GetExtendToggle(0).GetToggleState(), OptionId);
	}

	private bool CanExecuteChange()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (OnCanExecuteChangeFunc != null)
		{
			return OnCanExecuteChangeFunc(GetExtendToggle(0).GetToggleState(), OptionId);
		}
		return true;
	}

	public override void Refresh(IToggleItemData data, bool isSelected, int gridIndex)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		OptionId = data.Id;
		UUIText text = GetText(5);
		UUIText text2 = GetText(3);
		UUIText text3 = GetText(4);
		EToggleState val = (EToggleState)(data.IsDisabled ? 2 : 0);
		GetExtendToggle(0).SetToggleStateForce(val, false, false, false);
		UUISprite spriteIcon = GetSprite(1);
		SetSpriteByPath(data.Icon, spriteIcon, setSize: false, null, (bool _) =>
		{
			GetUiExtendToggleSpriteTransition(2).SetAllStateSprite(((UUISpriteBase)spriteIcon).GetSprite());
		});
		LguiUtil.Instance.SetLocalTextNew(text2, data.TitleId);
		((UUIItem)text3).SetUIActive(!StringUtils.IsEmpty(data.DescId));
		if (!StringUtils.IsEmpty(data.DescId))
		{
			if (data.DescParams != null)
			{
				LguiUtil.Instance.SetLocalTextNew(text3, data.DescId, data.DescParams);
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(text3, data.DescId);
			}
		}
		((UUIItem)text).SetUIActive(!StringUtils.IsEmpty(data.ProgressId));
		if (!StringUtils.IsEmpty(data.ProgressId))
		{
			if (data.ProgressParams != null)
			{
				LguiUtil.Instance.SetLocalTextNew(text, data.ProgressId, data.ProgressParams);
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(text, data.ProgressId);
			}
		}
		bool uIActive = !StringUtils.IsEmpty(data.DescId) || !StringUtils.IsEmpty(data.ProgressId);
		GetItem(6).SetUIActive(uIActive);
	}
}

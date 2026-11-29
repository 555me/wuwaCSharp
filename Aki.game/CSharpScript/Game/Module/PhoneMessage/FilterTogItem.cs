using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhoneMessage;

internal class FilterTogItem : GridProxyAbstract<int>
{
	private int? Id;

	private Action<int, bool>? OnFilterTogItemClick;

	private Func<int, bool>? IsFilterSelected;

	public void SetOnFilterTogItemClick(Action<int, bool>? callback)
	{
		OnFilterTogItemClick = callback;
	}

	public void SetIsFilterSelected(Func<int, bool>? callback)
	{
		IsFilterSelected = callback;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action<EToggleState>(OnTogItemClick)) };
	}

	public override void Refresh(int filterId, bool isSelected, int gridIndex)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		Id = filterId;
		Nullable chatPartnerFilterConfig = PhoneMsgConfig.Instance.GetChatPartnerFilterConfig(filterId);
		if (chatPartnerFilterConfig.HasValue)
		{
			UUIText text = GetText(0);
			ChatPartnerFilter value;
			if (text != null)
			{
				LguiUtil instance = LguiUtil.Instance;
				value = chatPartnerFilterConfig.Value;
				instance.SetLocalTextNew(text, value.Name);
			}
			value = chatPartnerFilterConfig.Value;
			SetTextureByPath(value.Icon, GetTexture(2));
			bool flag = IsFilterSelected != null && Id.HasValue && IsFilterSelected(Id.Value);
			UUIExtendToggle extendToggle = GetExtendToggle(1);
			if (extendToggle != null)
			{
				extendToggle.SetToggleStateForce((EToggleState)(flag ? 1 : 0), false, false, false);
			}
		}
	}

	private void OnTogItemClick(EToggleState state)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if (Id.HasValue)
		{
			bool arg = (int)state == 1;
			OnFilterTogItemClick?.Invoke(Id.Value, arg);
		}
	}

	public override void Clear()
	{
	}
}

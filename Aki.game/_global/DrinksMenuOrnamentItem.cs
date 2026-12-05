using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class DrinksMenuOrnamentItem : GridProxyAbstract<int>
{
	private static class EDefine
	{
		public const int Toggle = 0;

		public const int Icon = 1;

		public const int Name = 2;
	}

	protected int Id;

	public Func<int, bool>? IsSelectOnCb;

	public Action<int>? OnToggleStateChangeFunction;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
	}

	public override void OnSelected(bool fireEvent)
	{
		if (IsSelectOnCb != null && Id != 0)
		{
			SetSelected(IsSelectOnCb(Id));
		}
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Id = data;
		Nullable ornament = DrinksConfig.Instance.GetOrnament(data);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		DrinksOrnament value = ornament.Value;
		instance.SetLocalTextNew(text, value.Name);
		value = ornament.Value;
		SetTextureByPath(value.Icon, GetTexture(1));
		if (IsSelectOnCb != null)
		{
			SetSelected(IsSelectOnCb(data));
		}
	}

	private void SetSelected(bool bSelectOn, bool bFireEvent = false)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)(bSelectOn ? 1 : 0), bFireEvent, false, false);
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && OnToggleStateChangeFunction != null)
		{
			OnToggleStateChangeFunction(Id);
		}
	}
}

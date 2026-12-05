using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class DelegationRoleModuleRoleItem : UiPanelBase
{
	private static class ERoleItemDefine
	{
		public const int Button = 0;

		public const int Texture = 1;

		public const int EmptyItem = 2;
	}

	private Action? ClickFunction;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClick)) };
	}

	private void OnClick()
	{
		ClickFunction?.Invoke();
	}

	public void Refresh(int? roleId)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		bool hasValue = roleId.HasValue;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(!hasValue);
		}
		UUITexture? texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(hasValue);
		}
		if (hasValue)
		{
			EntrustRole entrustRoleById = BusinessConfig.Instance.GetEntrustRoleById(roleId.Value);
			SetTextureByPath(entrustRoleById.Icon, GetTexture(1));
		}
	}

	public void BindClickFunction(Action clickFunction)
	{
		ClickFunction = clickFunction;
	}
}

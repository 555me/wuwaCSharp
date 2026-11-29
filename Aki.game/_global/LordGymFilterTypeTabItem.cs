using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class LordGymFilterTypeTabItem : GridProxyAbstract<LordGymFilterType>
{
	private class ETabComponents
	{
		public const int Toggle = 0;

		public const int SprIcon = 1;

		public const int TxtTitle = 2;

		public const int SprIconR = 3;
	}

	private int FilterTypeId;

	private readonly Action<int> OnSelect;

	public LordGymFilterTypeTabItem(Action<int> onSelect)
	{
		OnSelect = onSelect;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText)),
			(3, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleClick)) };
	}

	public override void Refresh(LordGymFilterType data, bool isSelected, int gridIndex)
	{
		FilterTypeId = data.Id;
		LguiUtil.Instance.SetLocalTextNew(GetText(2), data.Name);
	}

	public int GetFilterTypeId()
	{
		return FilterTypeId;
	}

	public void SetToggleActive(bool selected)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(selected ? 1 : 0), false, false, false);
		}
	}

	public override object GetKey(LordGymFilterType data, int gridIndex)
	{
		return data.Id;
	}

	private void OnToggleClick(EToggleState toggleState)
	{
		OnSelect(FilterTypeId);
	}
}

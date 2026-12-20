using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.MechaSystem.View.Item;

public class MechaDynamicStuntItem(int dynamicStuntType, Action<EToggleState> onToggleStateChange) : UiPanelBase
{
	private static class EComponents
	{
		public const int TogSkillC = 0;

		public const int SprIcon = 1;

		public const int TxtSkillName = 2;
	}

	private UUIExtendToggle TogSkillC => GetExtendToggle(0);

	private UUISprite SprIcon => GetSprite(1);

	private UUIText TxtSkillName => GetText(2);

	public int DynamicStuntType { get; init; } = dynamicStuntType;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, onToggleStateChange);
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Nullable dynamicStuntTypeConfig = MechaSystemConfig.Instance.GetDynamicStuntTypeConfig(DynamicStuntType);
		if (dynamicStuntTypeConfig.HasValue)
		{
			MechaDynamicStuntType valueOrDefault = dynamicStuntTypeConfig.GetValueOrDefault();
			LguiUtil.Instance.SetLocalTextNew(TxtSkillName, valueOrDefault.Name);
		}
	}

	public void Refresh(int stuntId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable dynamicStuntConfig = MechaSystemConfig.Instance.GetDynamicStuntConfig(stuntId);
		if (dynamicStuntConfig.HasValue)
		{
			MechaDynamicStunt valueOrDefault = dynamicStuntConfig.GetValueOrDefault();
			((UUIItem)SprIcon).SetUIActive(false);
			string icon = valueOrDefault.Icon;
			UUISprite sprIcon = SprIcon;
			Action<bool> callback = OnSprIconSet;
			SetSpriteByPath(icon, sprIcon, setSize: false, null, callback);
		}
	}

	private void OnSprIconSet(bool success)
	{
		if (!WaitToDestroy && !IsDestroyOrDestroying && !IsPendingDestroy && success)
		{
			((UUIItem)SprIcon).SetUIActive(true);
		}
	}

	public void SetSelected(bool isSelected)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		TogSkillC.SetToggleState((EToggleState)(isSelected ? 1 : 0), true, false, false);
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Weapon;

public class PinballWeaponTipsTopView : UiPanelBase
{
	private enum EComponent
	{
		TexQuality,
		TexWeaponIcon,
		TextName,
		TextType,
		LockToggle
	}

	private PinballWeaponData Data;

	private bool LockToggleShowState = true;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action<EToggleState>(OnClickLockToggle));
		BtnBindInfo = list2;
	}

	public void Refresh(PinballWeaponData data)
	{
		Data = data;
		RefreshUi();
	}

	public void SetLockToggleShowState(bool bShow)
	{
		LockToggleShowState = bShow;
	}

	private void RefreshUi()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null)
		{
			RefreshLockToggleShowState();
			Nullable pinballWeaponQualityConfigById = PinballConfig.Instance.GetPinballWeaponQualityConfigById(Data.Quality);
			object path;
			if (!pinballWeaponQualityConfigById.HasValue)
			{
				path = null;
			}
			else
			{
				PinballWeaponQuality valueOrDefault = pinballWeaponQualityConfigById.GetValueOrDefault();
				path = valueOrDefault.TexQuality;
			}
			TrySetTextureByPath((string?)path, GetTexture(0));
			TrySetTextureByPath(Data.Icon, GetTexture(1));
			LguiUtil.Instance.TrySetLocalTextNew(GetText(2), Data.Name);
			LguiUtil.Instance.TrySetLocalTextNew(GetText(3), PinballConfig.Instance.GetPinballWeaponTypeName(Data.Type));
			UUIExtendToggle? extendToggle = GetExtendToggle(4);
			if (extendToggle != null)
			{
				extendToggle.SetToggleStateForce((EToggleState)(!Data.GetIsLock()), false, false, false);
			}
		}
	}

	public void RefreshLockToggleShowState()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		if (extendToggle != null)
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(LockToggleShowState);
		}
	}

	private void OnClickLockToggle(EToggleState state)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		if (Data == null)
		{
			Log.Instance.Error((ELogModule)335, (ELogAuthor)88, "锁定武器失败，武器数据为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		PinballController obj = ActivityManager.GetActivityController((ActivityType)94) as PinballController;
		bool bLock = (int)state == 0;
		obj.RequestWeaponLock(Data.IncId, bLock);
	}
}

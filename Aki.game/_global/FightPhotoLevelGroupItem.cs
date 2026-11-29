using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AutoAttach;
using UnrealEngine;

public class FightPhotoLevelGroupItem : AutoAttachItem<FightPhotoLevelGroupData>
{
	private enum EComponentDefine
	{
		ToggleRoot,
		TextureRole,
		ItemFinished,
		ItemLock,
		TextureNum,
		TextureNum2,
		TextName,
		ItemRedDot
	}

	private FightPhotoLevelGroupData? Data;

	private TimerHandle? TimerHandle;

	public Action<int, FightPhotoLevelGroupData>? OnToggleClickCallback;

	public Action<int, FightPhotoLevelGroupData>? OnSelectCallback;

	public Func<bool>? CheckToggleCanClick;

	public FightPhotoLevelGroupItem(AActor? uiItem = null)
		: base((AActor?)null)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUITexture)),
			(5, typeof(UUITexture)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem))
		};
		int num = 1;
		List<(int, Delegate)> list = new List<(int, Delegate)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Delegate)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list;
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)CheckCanClick);
		}
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshFightPhotoLevelRedDot, (Action)OnRefreshFightPhotoLevelRedDot);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshFightPhotoLevelRedDot, (Action)OnRefreshFightPhotoLevelRedDot);
	}

	public override void OnSelect()
	{
		if (Data != null && OnSelectCallback != null)
		{
			OnSelectCallback(GetItemIndex(), Data);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		}
	}

	protected override void OnUnSelect()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
	}

	protected override void OnRefreshItem(FightPhotoLevelGroupData? data)
	{
		Data = data;
		bool flag = data != null;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(flag && data.IsFinished);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(flag && !data.IsUnLock);
		}
		UUITexture? texture = GetTexture(4);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		UUITexture? texture2 = GetTexture(5);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(flag);
		}
		UUIText? text = GetText(6);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		RefreshRedDot();
		if (!flag)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_BattlePhotoRoleEmpty");
			SetTextureByPath(resourcePath, GetTexture(1));
			((UUISelectableComponent)GetExtendToggle(0)).SetSelfInteractive(false);
		}
		else
		{
			((UUISelectableComponent)GetExtendToggle(0)).SetSelfInteractive(true);
			string path = (Data.IsUnLock ? Data.RoleTextureLight : Data.RoleTextureDark);
			SetTextureByPath(path, GetTexture(1));
			SetTextureByPath(Data.NumTexture, GetTexture(4));
			SetTextureByPath(Data.NumTexture2, GetTexture(5));
		}
		if (Data != null && !Data.IsUnLock)
		{
			AddTimer();
		}
		else
		{
			RemoveTimer();
		}
	}

	private void UpdateUnlock(float delta)
	{
		if (Data != null && Data.IsUnLock)
		{
			OnRefreshItem(Data);
		}
	}

	private void AddTimer()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		RemoveTimer();
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)UpdateUnlock, (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
	}

	private void RemoveTimer()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		RemoveTimer();
	}

	public void RefreshRedDot()
	{
		bool uIActive = Data != null && Data.HasRedDot;
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void OnRefreshFightPhotoLevelRedDot()
	{
		RefreshRedDot();
	}

	protected override void OnMoveItem()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
	}

	private void OnToggleClick(EToggleState toggleState)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		}
		OnToggleClickCallback?.Invoke(GetItemIndex(), Data);
	}

	private bool CheckCanClick()
	{
		if (CheckToggleCanClick != null)
		{
			return CheckToggleCanClick();
		}
		return true;
	}
}

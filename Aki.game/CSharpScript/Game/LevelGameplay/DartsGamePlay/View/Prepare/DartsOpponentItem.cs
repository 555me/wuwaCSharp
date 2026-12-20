using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Prepare;

public class DartsOpponentItem : GridProxyAbstract<DartsOpponentDisplayData>
{
	private enum EComponent
	{
		Icon,
		Lock,
		Finish,
		Name,
		Level,
		Toggle
	}

	private DartsOpponentDisplayData? Data;

	private UUIExtendToggle? Toggle;

	private bool IsSelected;

	public Action<string>? SelectCallback;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action<EToggleState>(OnToggleChange));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		Toggle = GetExtendToggle(5);
	}

	protected override void OnBeforeDestroy()
	{
		Toggle = null;
		Data = null;
	}

	public override void Refresh(DartsOpponentDisplayData data, bool isSelected, int gridIndex)
	{
		Data = data;
		IsSelected = isSelected;
		LguiUtil.Instance.SetLocalTextNew(GetText(3), data.NameTextId);
		if (!data.IsIdentityHidden && !string.IsNullOrEmpty(data.LevelTextId))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), data.LevelTextId);
			UUIText? text = GetText(4);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "Dart_UnkonwEnemy");
			UUIText? text2 = GetText(4);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(true);
			}
		}
		if (!string.IsNullOrEmpty(data.IconPath))
		{
			SetTextureByPath(data.IconPath, GetTexture(0));
		}
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(data.CanChallenge);
		}
		UUITexture? texture2 = GetTexture(1);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(!data.CanChallenge);
		}
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(data.IsCompleted);
		}
		SetSelected(isSelected, fireEvent: false);
	}

	public override void OnSelected(bool fireEvent)
	{
		IsSelected = true;
		SetSelected(selected: true, fireEvent);
	}

	public override void OnDeselected(bool fireEvent)
	{
		IsSelected = false;
		SetSelected(selected: false, fireEvent);
	}

	public override object GetKey(DartsOpponentDisplayData data, int displayIndex)
	{
		return data.OpponentId;
	}

	private void SetSelected(bool selected, bool fireEvent)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(selected ? 1 : 0);
		UUIExtendToggle? toggle = Toggle;
		if (toggle == null || toggle.ToggleState != val)
		{
			UUIExtendToggle? toggle2 = Toggle;
			if (toggle2 != null)
			{
				toggle2.SetToggleStateForce(val, fireEvent, false, false);
			}
		}
	}

	private void OnToggleChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && Data != null)
		{
			SelectCallback?.Invoke(Data.OpponentId);
		}
	}
}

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
		Level
	}

	private DartsOpponentDisplayData? Data;

	private UUIExtendToggle? Toggle;

	private bool IsSelected;

	public Action<string>? SelectCallback;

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
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		AUIBaseActor? rootActor = RootActor;
		UActorComponent obj = ((rootActor != null) ? ((AActor)rootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggle.StaticClass())) : null);
		Toggle = (UUIExtendToggle?)(object)((obj is UUIExtendToggle) ? obj : null);
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null)
		{
			toggle.OnPointUpCallBack.Bind((Action<EToggleState>)OnPointUp);
		}
		UUIExtendToggle? toggle2 = Toggle;
		if (toggle2 != null)
		{
			toggle2.CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null)
		{
			((FScriptDelegate)toggle.OnPointUpCallBack).Unbind();
		}
		UUIExtendToggle? toggle2 = Toggle;
		if (toggle2 != null)
		{
			((FScriptDelegate)toggle2.CanExecuteChange).Unbind();
		}
		Toggle = null;
		Data = null;
	}

	public override void Refresh(DartsOpponentDisplayData data, bool isSelected, int gridIndex)
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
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
		UUITexture texture = GetTexture(0);
		if (texture != null)
		{
			bool isIdentityHidden = data.IsIdentityHidden;
			Nullable val = ((UUIItem)texture).changeColor;
			((UUIItem)texture).SetChangeColor(isIdentityHidden, ref val);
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
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null)
		{
			toggle.SetToggleStateForce((EToggleState)(selected ? 1 : 0), fireEvent, false, false);
		}
	}

	private bool CanExecuteChange()
	{
		return false;
	}

	private void OnPointUp(EToggleState state)
	{
		if (!IsSelected && Data != null)
		{
			SelectCallback?.Invoke(Data.OpponentId);
		}
	}
}

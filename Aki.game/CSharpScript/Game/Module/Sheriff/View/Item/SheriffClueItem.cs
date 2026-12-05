using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Sheriff.View.Item;

public class SheriffClueItem : GridProxyAbstract<int>
{
	private static class EClueItem
	{
		public const int Tog = 0;

		public const int TxtName = 1;

		public const int TxtIcon = 2;

		public const int PanelLock = 3;

		public const int BtnCommon = 4;

		public const int PanelHint = 5;
	}

	protected int CurId;

	protected SheriffMainProxy Proxy;

	public Action<int, bool>? OnToggleStateChangedCallback;

	public Func<int, EToggleState, bool>? CheckCanChangeCallback;

	public Func<int, EToggleState>? CheckSelectCallback;

	public Func<bool>? CheckToggleEnable;

	public SheriffClueItem(SheriffMainProxy proxy)
	{
		Proxy = proxy;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickBtnCommon));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).OnStateChange.Add((Action<EToggleState>)OnToggleStateChanged);
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)OnCanExecuteChange);
		GetExtendToggle(0).OnHover.Add((Action)OnHoverItem);
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Remove((Action<EToggleState>)OnToggleStateChanged);
			((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
			extendToggle.OnHover.Remove((Action)OnHoverItem);
		}
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Invalid comparison between Unknown and I4
		CurId = data;
		GetItem(3).SetUIActive(data <= 0);
		if (data <= 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "Inference_Desc_6");
			UUITexture? texture = GetTexture(2);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
		}
		else
		{
			Nullable clueConfigById = SheriffConfig.Instance.GetClueConfigById(data);
			if (!clueConfigById.HasValue)
			{
				return;
			}
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			SheriffClue value = clueConfigById.Value;
			instance.SetLocalTextNew(text, value.Name);
			UUITexture? texture2 = GetTexture(2);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(true);
			}
			value = clueConfigById.Value;
			SetTextureByPath(value.Icon, GetTexture(2));
		}
		bool flag = true;
		if (CheckSelectCallback != null)
		{
			EToggleState val = CheckSelectCallback(gridIndex);
			SetSelected(val);
			flag = (int)val != 2;
		}
		GetItem(5).SetUIActive(flag && Proxy.CheckIsHinting(CurId));
	}

	public void RefreshSelected()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (CheckSelectCallback != null)
		{
			SetSelected(CheckSelectCallback(GridIndex), jumpToLastFrame: false);
		}
	}

	protected void SetSelected(EToggleState state, bool jumpToLastFrame = true)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		((UActorComponent)GetExtendToggle(0)).SetActive((int)state != 2, false);
		GetExtendToggle(0).SetToggleState(state, false, false, jumpToLastFrame);
	}

	private void OnToggleStateChanged(EToggleState state)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		OnToggleStateChangedCallback?.Invoke(CurId, (int)state == 1);
	}

	private bool OnCanExecuteChange()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		EToggleState toggleState = GetExtendToggle(0).GetToggleState();
		return CheckCanChangeCallback?.Invoke(CurId, toggleState) ?? true;
	}

	private void OnHoverItem()
	{
		if (Info.Instance.IsInGamepad())
		{
			Proxy.OnHoverClue(GridIndex);
		}
	}

	private void OnClickBtnCommon()
	{
		Proxy.ClickClueDetail(GridIndex);
	}

	public UUIItem? GetGuideMagnifierItem()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(4);
		Nullable val = ((button != null) ? new Nullable(((ULGUIBehaviour)button).RootUIComp) : ((Nullable)null));
		if (!val.HasValue)
		{
			return null;
		}
		return TWeakObjectPtr<UUIItem>.op_Implicit(val.GetValueOrDefault());
	}
}

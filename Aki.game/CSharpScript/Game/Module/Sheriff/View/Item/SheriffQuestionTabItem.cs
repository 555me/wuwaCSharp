using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Sheriff.View.Item;

public class SheriffQuestionTabItem : GridProxyAbstract<int>
{
	private static class EQuestionTab
	{
		public const int TogClueTab = 0;

		public const int TxtName = 1;

		public const int PanelDone = 2;

		public const int PanelLock = 3;
	}

	protected int CurId;

	protected SheriffMainProxy Proxy;

	public Action<int>? OnToggleStateChangedCallback;

	public Func<int, bool>? CheckSelectCallback;

	public SheriffQuestionTabItem(SheriffMainProxy proxy)
	{
		Proxy = proxy;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).OnStateChange.Add((Action<EToggleState>)OnToggleStateChanged);
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Remove((Action<EToggleState>)OnToggleStateChanged);
		}
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		int curQuestionIndex = Proxy.GetCurQuestionIndex();
		GetItem(2).SetUIActive(gridIndex < curQuestionIndex);
		GetItem(3).SetUIActive(gridIndex > curQuestionIndex);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), $"Inference_Desc_{2 + gridIndex}");
		if (CheckSelectCallback != null)
		{
			SetSelected(CheckSelectCallback(gridIndex));
		}
	}

	public void SetSelected(bool isSelected, bool fireEvent = false)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)(isSelected ? 1 : 0), fireEvent, false, false);
	}

	private void OnToggleStateChanged(EToggleState state)
	{
		OnToggleStateChangedCallback?.Invoke(GridIndex);
	}
}

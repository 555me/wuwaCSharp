using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

internal class VersionPreheatToggleItem : UiPanelBase
{
	private class EToggleComponent
	{
		public const int RootToggle = 0;

		public const int ContentText = 1;
	}

	private VersionPreheatVoteToggleData PassData;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(HandleOnClick));
		BtnBindInfo = list2;
	}

	private void HandleOnClick(EToggleState toggleState)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.Emit(EEventName.VersionPreheatOnClickVote, PassData.ClickPassData);
		VersionPreheatVoteToggleData passData = PassData;
		UniTaskExtensions.Forget(passData.ClickFunc(passData.Id, passData.ClickPassData));
	}

	public void RefreshExternal(VersionPreheatVoteToggleData data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		PassData = data;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.ContentTextId);
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}

	public void RefreshToggle(bool isChosen)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		extendToggle.SetToggleState((EToggleState)(isChosen ? 1 : 0), false, false, false);
		((UUISelectableComponent)extendToggle).IsSelfInteractive = false;
	}

	public void RefreshToggleDirectly(bool isChosen)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)(isChosen ? 1 : 0), false, false, false);
	}
}

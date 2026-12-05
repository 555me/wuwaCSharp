using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FlySkinChildTabItem : UiPanelBase
{
	private enum EComponent
	{
		NameText,
		ItemToggle,
		RedDotItem
	}

	private EFlySkinType SkinType = EFlySkinType.Paragliding;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeDestroy()
	{
		UnBindRedDot();
	}

	public void Update(EFlySkinType skinType)
	{
		SkinType = skinType;
		string flySkinTabName = SkinConfig.Instance.GetFlySkinTabName(skinType);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), flySkinTabName);
		UnBindRedDot();
		BindRedDot();
	}

	private void BindRedDot()
	{
		UUIItem item = GetItem(2);
		RedDotController.Instance.BindRedDot(ERedDotName.FlySkinChildTab, item, null, (int)SkinType);
	}

	private void UnBindRedDot()
	{
		UUIItem item = GetItem(2);
		RedDotController.Instance.UnBindGivenUi(ERedDotName.FlySkinChildTab, item, (int)SkinType);
	}

	public void SetItemToggleState(EToggleState state, bool? bFireEvent = null)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(1).SetToggleState(state, bFireEvent.HasValue && bFireEvent.Value, false, false);
	}

	public void AddItemToggleStateChange(Action<EToggleState> stateChangeCallback)
	{
		GetExtendToggle(1).OnStateChange.Add(stateChangeCallback);
	}

	public void SetCanItemToggleStateChange(Func<bool> canChangeCallBack)
	{
		GetExtendToggle(1).CanExecuteChange.Bind(canChangeCallBack);
	}
}

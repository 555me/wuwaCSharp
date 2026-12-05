using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class VisionDetailUnderComponent : UiPanelBase
{
	private enum EComponent
	{
		RightButton,
		LeftButton,
		AttributePanel
	}

	private EquipRoleAttribute? EquipRoleAttribute;

	private ButtonItem? RightButtonItem;

	private ButtonItem? LeftButtonItem;

	private Action? OnClickRightButton;

	private Action? OnClickLeftButton;

	public VisionDetailUnderComponent(UUIItem actor)
	{
		CreateThenShowByActor(((UActorComponent)actor).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		RightButtonItem = new ButtonItem(GetItem(0));
		RightButtonItem.SetFunction(OnRightButton);
		LeftButtonItem = new ButtonItem(GetItem(1));
		LeftButtonItem.SetFunction(OnLeftButton);
		EquipRoleAttribute = new EquipRoleAttribute(GetItem(2));
	}

	public void RefreshRightButtonText(string textId)
	{
		RightButtonItem.SetLocalText(textId);
	}

	public void RefreshLeftButtonText(string textId)
	{
		LeftButtonItem.SetLocalText(textId);
	}

	private void OnRightButton(int _)
	{
		OnClickRightButton?.Invoke();
	}

	private void OnLeftButton(int _)
	{
		OnClickLeftButton?.Invoke();
	}

	public void SetRightButtonClick(Action call)
	{
		OnClickRightButton = call;
	}

	public void SetLeftButtonClick(Action call)
	{
		OnClickLeftButton = call;
	}

	public void RefreshViewByCompareState(bool ifCompare)
	{
		LeftButtonItem.SetActive(!ifCompare);
		RightButtonItem.SetActive(!ifCompare);
	}

	public void Update(PhantomBattleData data)
	{
		EquipRoleAttribute.SetActive(PhantomBattleController.Instance.CheckIsEquip(data.GetUniqueId()));
		EquipRoleAttribute.Update(data);
	}
}

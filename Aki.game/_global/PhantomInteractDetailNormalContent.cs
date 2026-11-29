using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhantomInteractDetailNormalContent : UiPanelBase, IDetailContent
{
	private enum EComponent
	{
		TxtName,
		TxtDesc
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "PhantomDisplay_GeneralSkillTitle");
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "PhantomDisplay_GeneralDesc");
	}

	public void Refresh(PhantomInteractDetailViewModel viewModel)
	{
		TableTextArgNew item = new TableTextArgNew(viewModel.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "PhantomDisplay_GeneralDesc", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
	}

	public void SetScrollListenerActive(bool active)
	{
	}
}

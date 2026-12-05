using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GreatSwordGoalItem : UiPanelBase, IGridProxy<TrialSubChallenge>
{
	private IGridProxy<TrialSubChallenge> GridProxyImplementation;

	public IScrollViewDelegate<IGridProxy<TrialSubChallenge>, TrialSubChallenge>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite))
		};
	}

	public void Refresh(TrialSubChallenge data, bool isSelected, int gridIndex)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		BlackSwordGameplay config = data.Config;
		instance.SetLocalTextNew(text, config.GoalText);
		((UUIItem)GetSprite(1)).SetUIActive(!data.Completed);
		((UUIItem)GetSprite(2)).SetUIActive(data.Completed);
	}

	public void Clear()
	{
	}

	public void OnSelected(bool isSelected)
	{
	}

	public void OnDeselected(bool isSelected)
	{
	}

	public object GetKey(TrialSubChallenge data, int index)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		BlackSwordGameplay config = data.Config;
		return config.Id;
	}
}

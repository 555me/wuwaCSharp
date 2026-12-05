using CSharpScript.Game.Module.BattleUi.Views;
using UnrealEngine;

public class QuestViewChildStep : StepWithStatusItem
{
	private class EChildComponent
	{
		public const int StepProcess = 5;
	}

	public QuestViewChildStep(EMissionItemView viewId, int stepId)
		: base(viewId, stepId)
	{
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((5, typeof(UUISprite)));
	}

	protected override void OnStart()
	{
		base.OnStart();
	}

	protected override void UpdateStepInfo()
	{
		base.UpdateStepInfo();
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!IsDescribeTextVisible || !StatusNodeVisible);
		}
	}

	protected override bool CheckCanShowStatusRoot()
	{
		return true;
	}
}

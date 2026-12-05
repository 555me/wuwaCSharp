using System.Collections.Generic;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Module.InstanceDungeon;

namespace CSharpScript.Game.Module.InstanceDungeon.Define;

public class InstanceDungeonEntranceFlowRoguelike : InstanceDungeonEntranceFlowBase
{
	protected override void OnCreate()
	{
		AddStep(() =>
		{
			RoguelikeController.Instance.OpenRoguelikeInstanceView();
		});
		AddStep(() =>
		{
			RoguelikeController.Instance.OpenRoguelikeSelectRoleView(InstanceDungeonEntranceModel.Instance.InstanceId);
		});
		AddStep(() =>
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			List<int> list = new List<int>();
			foreach (int formationId in RoguelikeModel.Instance.GetEntranceViewModel().FormationIdList)
			{
				if (formationId != 0)
				{
					list.Add(formationId);
				}
			}
			RoguelikeController.Instance.RoguelikeStartRequest(isContinue: false, InstanceDungeonEntranceModel.Instance.InstanceId, list, RoguelikeModel.Instance.GetEntranceViewModel().CurrentEntriesGroupData.Id);
		});
	}
}

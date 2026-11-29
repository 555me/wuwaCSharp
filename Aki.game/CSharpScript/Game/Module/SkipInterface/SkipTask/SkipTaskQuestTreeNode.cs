using System;
using Aki.Config;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipTaskQuestTreeNode : global::SkipTask
{
	private const string DEFAULT_PARAM = "0";

	protected override void OnRun(params object?[] data)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		object obj = data[0];
		string text = (string)data[1];
		int nodeId = 0;
		if (obj is int num)
		{
			nodeId = num;
		}
		else if (obj is string text2)
		{
			nodeId = ((!string.IsNullOrEmpty(text2)) ? int.Parse(text2) : 0);
		}
		bool flag = false;
		int num2 = 0;
		QuestTreeNodeData nodeDataFromNodeId = QuestTreeModel.Instance.GetNodeDataFromNodeId(nodeId);
		if (nodeDataFromNodeId != null)
		{
			QuestTreeNode config = nodeDataFromNodeId.Config;
			Span<int> questArrayBytes = config.GetQuestArrayBytes();
			for (int num3 = questArrayBytes.Length - 1; num3 >= 0; num3--)
			{
				int num4 = questArrayBytes[num3];
				Quest quest = QuestNewModel.Instance.GetQuest(num4);
				if (quest != null && quest.CanShowInUiPanel())
				{
					flag = true;
					num2 = num4;
					break;
				}
			}
		}
		UiManager.Instance.OpenView(EUiViewName.QuestView, num2);
		if (!flag && text != "0")
		{
			ScrollingTipsController.Instance.ShowTipsByTextId(text);
		}
		Finish();
	}
}

using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public interface IQuestTreeNodeItemLoader
{
	UniTask<IQuestTreeNodeItem?> LoadNodeItem(QuestTreeNodeData nodeData, UUIItem parent);

	UniTask<IQuestTreeNodeItem?> LoadNodeContainer(List<QuestTreeNodeData> nodeDataList, UUIItem parent);

	QuestTreeNodeItemBase<TData>? CreateLogicalNodeItem<TData>(EQuestTreeNodeType type);
}

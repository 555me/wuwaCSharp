using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public interface IQuestTreeNodeItem
{
	EQuestTreeNodeType Type { get; }

	bool IsNodeTreeReady { get; }

	int HierarchyIndex { get; set; }

	void Init(IQuestTreeNodeItemLoader loader);

	UniTask CreateSelf(UUIItem parent);

	void UpdateData(QuestTreeNodeData data);

	float GetAdditionalHeight();

	void UpdateDataList(List<QuestTreeNodeData> data);
}

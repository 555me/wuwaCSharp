using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public abstract class QuestTreeNodeItemBase<TData> : GridProxyAbstract<TData>, IQuestTreeNodeItem
{
	protected bool HasRefreshedData;

	protected int PendingDataUpdates;

	public abstract EQuestTreeNodeType Type { get; }

	public int HierarchyIndex { get; set; }

	protected IQuestTreeNodeItemLoader Loader { get; private set; }

	public virtual bool IsNodeTreeReady
	{
		get
		{
			if (!IsDestroyOrDestroying && HasRefreshedData)
			{
				return PendingDataUpdates == 0;
			}
			return false;
		}
	}

	public static bool AreLayoutNodesReady<TNodeData>(GenericLayout<QuestTreeNodeItemBase<TNodeData>, TNodeData>? layout)
	{
		if (layout != null && !layout.IsLock && layout.GetDisplayGridNum() == layout.GetDatas().Count)
		{
			return NoLinq.All<QuestTreeNodeItemBase<TNodeData>>((IEnumerable<QuestTreeNodeItemBase<TNodeData>>)layout.GetLayoutItemList(), (Func<QuestTreeNodeItemBase<TNodeData>, bool>)((QuestTreeNodeItemBase<TNodeData> item) => item.IsNodeTreeReady));
		}
		return false;
	}

	public void Init(IQuestTreeNodeItemLoader loader)
	{
		Loader = loader;
	}

	public abstract UniTask CreateSelf(UUIItem parent);

	public abstract void UpdateData(QuestTreeNodeData data);

	public virtual float GetAdditionalHeight()
	{
		return 0f;
	}

	public virtual void UpdateDataList(List<QuestTreeNodeData> data)
	{
	}

	protected virtual void LocateSelf(bool tween = true)
	{
		QuestTreeModel.Instance.ViewModelChapter.LocatingHelper?.LocateToNode(GetRootItem(), tween);
	}

	public virtual UUIItem? GetGuideFocusUiItem()
	{
		return GetRootItem();
	}
}

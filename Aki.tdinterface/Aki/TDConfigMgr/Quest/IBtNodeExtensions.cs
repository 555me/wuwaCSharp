using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Quest;

public static class IBtNodeExtensions
{
	public static IReadOnlyList<ActionInfo> GetFinishActions(this IBtNode p)
	{
		if (!(p is IQuestSucceedBtNode questSucceedBtNode))
		{
			if (!(p is IQuestFailedBtNode questFailedBtNode))
			{
				if (p is IChildQuestBtNode childQuestBtNode)
				{
					return childQuestBtNode.FinishActions;
				}
				throw new NotImplementedException("获取类型:" + p.GetType().Name + "的FinishActions的字段失败");
			}
			return questFailedBtNode.FinishActions;
		}
		return questSucceedBtNode.FinishActions;
	}
}

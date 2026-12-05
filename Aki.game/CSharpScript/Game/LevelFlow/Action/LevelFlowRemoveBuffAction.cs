using System;
using System.Collections.Generic;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowRemoveBuffAction : LevelFlowActionBase
{
	private int EntityId;

	private List<long> BuffIds = new List<long>();

	public LevelFlowRemoveBuffAction Init(int entityId, List<long> buffIds)
	{
		EntityId = entityId;
		BuffIds = buffIds;
		return this;
	}

	protected override void OnExecute()
	{
		LevelFlowController.Instance.LevelFlowRemoveBuffRequest(BuffIds);
		FinishExecute(isSuccess: true);
	}

	protected override void LogExecuteInfo()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("ActionId", ActionId);
		buffer[1] = ("ActionName", GetType().Name);
		buffer[2] = ("EntityId", EntityId);
		buffer[3] = ("BuffIds", string.Join(",", BuffIds));
		instance.Info((ELogModule)275, (ELogAuthor)59, "执行行为", (ReadOnlySpan<(string, object)>)buffer);
	}
}

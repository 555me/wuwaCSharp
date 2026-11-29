using System;

public interface IRoleSlotView
{
	void Refresh(IRoleSlotDisplayData data);

	void ResetRole();

	void BindOnSelectRole(Action<int> cb);

	int? GetPlayer();

	int? GetConfigId();

	int? GetOnlineIndex();
}

using System;

public interface IExtraItemIdProxy
{
	int GetExtraItemId();

	int? GetExtraItemIdReplaceOverride();

	void SetExtraItemId(int itemId, Action<bool>? callback = null);

	void ApplyServerSnapshot(int itemId);
}

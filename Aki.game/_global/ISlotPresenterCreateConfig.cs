using System;
using System.Collections.Generic;
using UnrealEngine;

public class ISlotPresenterCreateConfig
{
	public Func<int, UUIItem?> GetItem;

	public IReadOnlyList<int> SlotKeys = new List<int>();

	public int DragRoleItemKey;

	public Action<int> OnAddRole;

	public Action<int, int, int, int> ExchangeCallback;

	public IFormationProvider Provider;
}

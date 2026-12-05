using System.Collections.Generic;

public class PhantomInteractEditGridViewModel(IPhantomInteractGridData data) : IPhantomInteractGridViewModel, IPhantomInteractGridData
{
	private readonly IPhantomInteractGridData? Data = data;

	public int MonsterId => Data?.MonsterId ?? 0;

	public int MonsterInfoId => Data?.MonsterInfoId ?? 0;

	public List<int> SkinIds => Data?.SkinIds ?? new List<int>();

	public int EquippedSkin => Data?.EquippedSkin ?? 0;

	public bool IsSpecial => Data?.IsSpecial ?? false;

	public string? Name => Data?.Name ?? null;

	public int Cost => Data?.Cost ?? 0;

	public bool IsUnlocked => Data?.IsUnlocked ?? false;

	public List<int> InteractAreaList => Data?.InteractAreaList ?? new List<int>();

	public int InSlotIndex => Data?.InSlotIndex ?? (-1);

	public string? IconPath => Data?.IconPath ?? null;

	public bool HasSkin => Data?.HasSkin ?? false;

	public int GetWayConfigId => Data?.GetWayConfigId ?? 0;

	public int SortId => Data?.SortId ?? 0;

	public bool IsSelected { get; set; }

	public int GridIndex { get; set; } = -1;

	public bool IsInArea { get; set; }
}

using Aki.Protocol;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolSaveSlotData
{
	public int ActivityId { get; init; }

	public int SlotId { get; init; }

	public ESolarSchoolSaveViewMode Mode { get; init; }

	public SolarSchoolSavePreviewPb? Preview { get; init; }

	public bool IsLastSaved { get; init; }

	public bool IsAutoSlot => SlotId == 0;

	public bool IsEmpty => Preview == null;

	public bool CanClick
	{
		get
		{
			if (Mode != ESolarSchoolSaveViewMode.Save)
			{
				return !IsEmpty;
			}
			return !IsAutoSlot;
		}
	}
}

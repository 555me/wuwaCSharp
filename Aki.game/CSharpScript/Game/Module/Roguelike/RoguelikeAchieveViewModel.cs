using System.Collections.Generic;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeAchieveViewModel
{
	public int InstId;

	public List<RoguelikeAchieveSlotData> ArchiveSlotList = new List<RoguelikeAchieveSlotData>();

	private bool IsTempRecordSavedInternal;

	private IRoguelikeAchieveViewInfo ViewStateInternal;

	private int SelectedRecordGridIndexInternal = -1;

	private bool IsTempRecordSelectedInternal;

	public ERoguelikeAchieveViewMode Mode
	{
		get
		{
			return ViewStateInternal.Mode;
		}
		set
		{
			ViewStateInternal.Mode = value;
		}
	}

	public bool IsArchiveMode => Mode == ERoguelikeAchieveViewMode.Archive;

	public bool IsUseArchiveMode => Mode == ERoguelikeAchieveViewMode.UseArchive;

	public RogueArchiveInfoData? TempRecordInfo
	{
		get
		{
			return ViewStateInternal.TempRecordInfo;
		}
		set
		{
			ViewStateInternal.TempRecordInfo = value;
		}
	}

	public bool IsTempRecordSaved
	{
		get
		{
			return IsTempRecordSavedInternal;
		}
		set
		{
			IsTempRecordSavedInternal = value;
		}
	}

	public bool ShouldShowTempRecord
	{
		get
		{
			if (IsArchiveMode)
			{
				return TempRecordInfo != null;
			}
			return false;
		}
	}

	public int SelectedRecordGridIndex
	{
		get
		{
			return SelectedRecordGridIndexInternal;
		}
		set
		{
			SelectedRecordGridIndexInternal = value;
		}
	}

	public bool IsTempRecordSelected
	{
		get
		{
			return IsTempRecordSelectedInternal;
		}
		set
		{
			IsTempRecordSelectedInternal = value;
		}
	}

	public RogueArchiveInfoData? SelectedArchiveInfoData
	{
		get
		{
			if (IsTempRecordSelectedInternal)
			{
				return TempRecordInfo;
			}
			return SelectedSlotData?.ArchiveInfoData;
		}
	}

	public RoguelikeAchieveSlotData? SelectedSlotData
	{
		get
		{
			if (SelectedRecordGridIndexInternal < 0)
			{
				return null;
			}
			if (SelectedRecordGridIndexInternal >= ArchiveSlotList.Count)
			{
				return null;
			}
			return ArchiveSlotList[SelectedRecordGridIndexInternal];
		}
	}

	public void Init(IRoguelikeAchieveViewInfo viewState)
	{
		ViewStateInternal = viewState;
	}

	public void SetViewState(IRoguelikeAchieveViewInfo viewState)
	{
		ViewStateInternal = viewState;
	}

	public void TempArchiveSaved(int slotId)
	{
		IsTempRecordSaved = true;
		RoguelikeAchieveSlotData archiveBySlotId = GetArchiveBySlotId(slotId);
		if (archiveBySlotId != null)
		{
			int slotId2 = archiveBySlotId.ArchiveInfoData.SlotId;
			int index = archiveBySlotId.ArchiveInfoData.Index;
			archiveBySlotId.ArchiveInfoData = TempRecordInfo;
			archiveBySlotId.ArchiveInfoData.SlotId = slotId2;
			archiveBySlotId.ArchiveInfoData.Index = index;
		}
	}

	public RoguelikeAchieveSlotData? GetArchiveBySlotId(int slotId)
	{
		return ArchiveSlotList.Find((RoguelikeAchieveSlotData data) =>
		{
			RogueArchiveInfoData? archiveInfoData = data.ArchiveInfoData;
			return archiveInfoData != null && archiveInfoData.SlotId == slotId;
		});
	}

	public RoguelikeAchieveSlotData? GetArchiveSlot(int slotIndex)
	{
		return ArchiveSlotList.Find((RoguelikeAchieveSlotData slotData) => slotData.SlotIndex == slotIndex);
	}

	public RogueArchiveInfoData? GetArchiveInfo(int slotIndex)
	{
		return GetArchiveSlot(slotIndex)?.ArchiveInfoData;
	}
}

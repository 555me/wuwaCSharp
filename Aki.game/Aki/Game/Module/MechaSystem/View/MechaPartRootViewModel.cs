using System;
using System.Collections.Generic;
using Aki.Config;

namespace Aki.Game.Module.MechaSystem.View;

public class MechaPartRootViewModel
{
	internal SkeletalObserverHandle? UiModelHandle;

	public EMechaPartType PartType;

	public int MechaId;

	public bool IsSaving;

	public MechaCameraComponent CameraComponent = new MechaCameraComponent();

	private MechaSuitData? DraftSuitData;

	private MechaSuitData? SavedSuitData;

	private bool HasSavedChange;

	private readonly Dictionary<int, int[]> LastAppliedDyes = new Dictionary<int, int[]>();

	public MechaSuitData GetSuitData()
	{
		return DraftSuitData ?? (DraftSuitData = GetServerSuitData().Clone());
	}

	public MechaSuitData GetSavedSuitData()
	{
		return SavedSuitData ?? (SavedSuitData = GetServerSuitData().Clone());
	}

	private MechaSuitData GetServerSuitData()
	{
		return MechaSystemModel.Instance.GetMechaData(MechaId).GetSuitData();
	}

	public void RecordAppliedDye(int partId, IReadOnlyList<int> zoneColors)
	{
		int[] array = new int[zoneColors.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = zoneColors[i];
		}
		LastAppliedDyes[partId] = array;
	}

	public int[]? GetLastAppliedDye(int partId)
	{
		if (!LastAppliedDyes.TryGetValue(partId, out int[] value))
		{
			return null;
		}
		return value;
	}

	public void ResetEditState()
	{
		SavedSuitData = GetServerSuitData().Clone();
		DraftSuitData = SavedSuitData.Clone();
		HasSavedChange = false;
		IsSaving = false;
		LastAppliedDyes.Clear();
	}

	public void RefreshSavedState()
	{
		SavedSuitData = GetServerSuitData().Clone();
	}

	public void MarkSaved(MechaSuitData suitData)
	{
		MechaSuitData savedSuitData = GetSavedSuitData();
		for (int i = 1; i <= 5; i++)
		{
			int partId = suitData.GetPartId(i);
			savedSuitData.GetParts()[i - 1] = partId;
			MechaPartPaintData partPaint = suitData.GetPartPaint(partId);
			if (partPaint != null)
			{
				savedSuitData.GetPartPaintMap()[partId] = partPaint.Clone();
			}
		}
		HasSavedChange = true;
	}

	public bool HasSavedModification()
	{
		return HasSavedChange;
	}

	public MechaPartPaintSnapshot? GetSavedPaint(EMechaPartType partType)
	{
		int partId = GetSuitData().GetPartId((int)partType);
		if (!MechaSystemConfig.Instance.GetPartConfig(partId).HasValue)
		{
			return null;
		}
		return SnapshotPaint(GetSavedSuitData(), partType, partId);
	}

	public bool IsPartTypeChanged(EMechaPartType partType)
	{
		return GetSavedSuitData().GetPartId((int)partType) != GetSuitData().GetPartId((int)partType);
	}

	public bool IsPartTypePaintChanged(EMechaPartType partType)
	{
		return !IsPaintSame(partType);
	}

	public bool IsPartTypeOwned(EMechaPartType partType)
	{
		int partId = GetSuitData().GetPartId((int)partType);
		if (partId != 0)
		{
			return MechaSystemModel.Instance.GetDiyData().IsPartOwned(partId);
		}
		return true;
	}

	public bool CanPaintPartType(EMechaPartType partType)
	{
		if (IsPartTypeOwned(partType))
		{
			return MechaSystemUtil.CanPaintPart(MechaId, GetSuitData().GetPartId((int)partType));
		}
		return false;
	}

	public EMechaEditTagState GetPartTypePartEditTagState(EMechaPartType partType)
	{
		if (HasUnownedContent(partType))
		{
			return EMechaEditTagState.Preview;
		}
		if (!IsPartTypeChanged(partType) && !IsPartTypePaintChanged(partType))
		{
			return EMechaEditTagState.None;
		}
		return EMechaEditTagState.Edit;
	}

	public EMechaEditTagState GetPartTypePaintEditTagState(EMechaPartType partType)
	{
		if (!IsPartTypePaintChanged(partType))
		{
			return EMechaEditTagState.None;
		}
		if (!HasUnownedPaint(partType))
		{
			return EMechaEditTagState.Edit;
		}
		return EMechaEditTagState.Preview;
	}

	public bool HasModified()
	{
		for (int i = 1; i <= 5; i++)
		{
			EMechaPartType partType = (EMechaPartType)i;
			if (IsPartTypeChanged(partType) || IsPartTypePaintChanged(partType))
			{
				return true;
			}
		}
		return false;
	}

	public List<int> GetPaintChangedPartIds()
	{
		MechaSuitData suitData = GetSuitData();
		List<int> list = new List<int>();
		for (int i = 1; i <= 5; i++)
		{
			int partId = suitData.GetPartId(i);
			if (partId != 0 && MechaSystemModel.Instance.GetDiyData().IsPartOwned(partId) && suitData.GetPartPaint(partId) != null && IsPartPaintChanged(partId))
			{
				list.Add(partId);
			}
		}
		return list;
	}

	public bool HasUnownedContent()
	{
		for (int i = 1; i <= 5; i++)
		{
			if (HasUnownedContent((EMechaPartType)i))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsPartPaintChanged(int partId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		if (partConfig.HasValue)
		{
			MechaPart valueOrDefault = partConfig.GetValueOrDefault();
			EMechaPartType partTypeId = (EMechaPartType)valueOrDefault.PartTypeId;
			return !IsSnapshotSame(SnapshotPaint(GetSavedSuitData(), partTypeId, partId), SnapshotPaint(GetSuitData(), partTypeId, partId), valueOrDefault);
		}
		return false;
	}

	public bool HasUnownedContent(EMechaPartType partType)
	{
		if (IsPartTypeOwned(partType))
		{
			return HasUnownedPaint(partType);
		}
		return true;
	}

	private bool HasUnownedPaint(EMechaPartType partType)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		MechaSuitData suitData = GetSuitData();
		int partId = suitData.GetPartId((int)partType);
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		if (partConfig.HasValue)
		{
			MechaPart valueOrDefault = partConfig.GetValueOrDefault();
			MechaDiyData diyData = MechaSystemModel.Instance.GetDiyData();
			MechaPartPaintData partPaint = suitData.GetPartPaint(partId);
			int num = partPaint?.GetChromaId() ?? 0;
			if (num != 0)
			{
				return !MechaSystemUtil.IsChromaOwned(num);
			}
			int dyeZoneCount = MechaSystemUtil.GetDyeZoneCount();
			for (int i = 1; i <= dyeZoneCount; i++)
			{
				int effectiveZoneColorId = GetEffectiveZoneColorId(partPaint?.GetZoneColor(i) ?? 0, valueOrDefault, i);
				if (effectiveZoneColorId != 0 && !diyData.IsDyeColorOwned(effectiveZoneColorId))
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	public void StripUnownedContent()
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		MechaSuitData suitData = GetSuitData();
		MechaSuitData savedSuitData = GetSavedSuitData();
		MechaDiyData diyData = MechaSystemModel.Instance.GetDiyData();
		for (int i = 1; i <= 5; i++)
		{
			EMechaPartType partType = (EMechaPartType)i;
			if (!IsPartTypeOwned(partType))
			{
				int partId = savedSuitData.GetPartId(i);
				suitData.SetPartId(i, partId);
				CopySavedPaint(suitData, savedSuitData, partType, partId);
				ApplyPartToModel(partType, suitData.GetPartId(i));
				continue;
			}
			int partId2 = suitData.GetPartId(i);
			Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId2);
			MechaPartPaintData partPaint = suitData.GetPartPaint(partId2);
			if (!partConfig.HasValue || partPaint == null || !HasUnownedPaint(partType))
			{
				continue;
			}
			MechaPartPaintSnapshot savedPaint = SnapshotPaint(savedSuitData, partType, partId2);
			if (partPaint.GetChromaId() != 0)
			{
				CopySavedPaint(suitData, savedSuitData, partType, partId2);
			}
			else
			{
				int[] zoneColors = partPaint.GetZoneColors();
				int[] array = new int[zoneColors.Length];
				for (int j = 0; j < zoneColors.Length; j++)
				{
					int effectiveZoneColorId = GetEffectiveZoneColorId(zoneColors[j], partConfig.Value, j + 1);
					array[j] = ((effectiveZoneColorId == 0 || diyData.IsDyeColorOwned(effectiveZoneColorId)) ? zoneColors[j] : GetSavedZoneColorId(savedPaint, partConfig.Value, j + 1));
				}
				partPaint.SetZoneColors(array);
			}
			ApplyPartToModel(partType, partId2);
		}
	}

	private static int GetSavedZoneColorId(MechaPartPaintSnapshot savedPaint, MechaPart partConfig, int zoneId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		int num = ((savedPaint.ChromaId == 0 && zoneId <= savedPaint.ZoneColors.Length) ? savedPaint.ZoneColors[zoneId - 1] : 0);
		if (num == 0)
		{
			return MechaSystemUtil.GetDefaultZoneColorId(partConfig, zoneId);
		}
		return num;
	}

	private void CopySavedPaint(MechaSuitData draft, MechaSuitData saved, EMechaPartType partType, int partId)
	{
		MechaPartPaintSnapshot mechaPartPaintSnapshot = SnapshotPaint(saved, partType, partId);
		MechaPartPaintData orCreatePartPaint = draft.GetOrCreatePartPaint(partId);
		if (mechaPartPaintSnapshot.ChromaId != 0)
		{
			orCreatePartPaint.SetChromaId(mechaPartPaintSnapshot.ChromaId);
			return;
		}
		orCreatePartPaint.SetChromaId(0);
		orCreatePartPaint.SetZoneColors(mechaPartPaintSnapshot.ZoneColors);
	}

	public void DiscardDraft()
	{
		if (DraftSuitData != null)
		{
			bool flag = HasModified();
			DraftSuitData = GetSavedSuitData().Clone();
			if (flag)
			{
				MechaSystemUtil.LoadMechaByData(UiModelHandle, DraftSuitData);
			}
		}
	}

	public void SetPart(EMechaPartType partType, int partId)
	{
		GetSuitData().SetPartId((int)partType, partId);
		ApplyPartToModel(partType, GetSuitData().GetPartId((int)partType));
	}

	public void ApplyPartToModel(EMechaPartType partType, int partId)
	{
		MechaPartPaintData partPaint = GetSuitData().GetPartPaint(partId);
		MechaSystemUtil.ReplaceMechaPart(UiModelHandle, new MechaPartLoadParam
		{
			PartTypeId = (int)partType,
			PartId = partId,
			ChromaId = (partPaint?.GetChromaId() ?? 0),
			ZoneColors = partPaint?.GetZoneColors()
		});
	}

	private bool IsPaintSame(EMechaPartType partType)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		int partId = GetSuitData().GetPartId((int)partType);
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		if (partConfig.HasValue)
		{
			MechaPart valueOrDefault = partConfig.GetValueOrDefault();
			MechaPartPaintSnapshot savedPaint = SnapshotPaint(GetSavedSuitData(), partType, partId);
			MechaPartPaintSnapshot currentPaint = SnapshotPaint(GetSuitData(), partType, partId);
			return IsSnapshotSame(savedPaint, currentPaint, valueOrDefault);
		}
		return true;
	}

	private static bool IsSnapshotSame(MechaPartPaintSnapshot savedPaint, MechaPartPaintSnapshot currentPaint, MechaPart partConfig)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (savedPaint.ChromaId != currentPaint.ChromaId)
		{
			return false;
		}
		if (currentPaint.ChromaId != 0)
		{
			return true;
		}
		for (int i = 1; i <= currentPaint.ZoneColors.Length; i++)
		{
			if (GetEffectiveZoneColorId(savedPaint.ZoneColors[i - 1], partConfig, i) != GetEffectiveZoneColorId(currentPaint.ZoneColors[i - 1], partConfig, i))
			{
				return false;
			}
		}
		return true;
	}

	private MechaPartPaintSnapshot SnapshotPaint(MechaSuitData suitData, EMechaPartType partType, int partId)
	{
		MechaPartPaintSnapshot mechaPartPaintSnapshot = new MechaPartPaintSnapshot
		{
			PartId = partId,
			ZoneColors = new int[MechaSystemUtil.GetDyeZoneCount()]
		};
		MechaPartPaintData partPaint = suitData.GetPartPaint(partId);
		int chromaId;
		int[] array;
		if (partPaint != null)
		{
			chromaId = partPaint.GetChromaId();
			array = partPaint.GetZoneColors();
		}
		else
		{
			MechaPartLoadParam? mechaPartLoadParam = MechaSystemUtil.NormalizePartLoadParam(MechaId, (int)partType, new MechaPartLoadParam
			{
				PartTypeId = (int)partType,
				PartId = partId
			});
			chromaId = mechaPartLoadParam?.ChromaId ?? 0;
			array = mechaPartLoadParam?.ZoneColors;
		}
		mechaPartPaintSnapshot.ChromaId = chromaId;
		if (array != null)
		{
			Array.Copy(array, mechaPartPaintSnapshot.ZoneColors, Math.Min(array.Length, mechaPartPaintSnapshot.ZoneColors.Length));
		}
		return mechaPartPaintSnapshot;
	}

	private static int GetEffectiveZoneColorId(int dyeColorId, MechaPart partConfig, int zoneId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (dyeColorId != MechaSystemUtil.GetDefaultZoneColorId(partConfig, zoneId))
		{
			return dyeColorId;
		}
		return 0;
	}
}

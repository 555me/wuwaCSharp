using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Game.Module.MechaSystem.View;

public class MechaDiyPresetEditViewModel
{
	public EMechaPartType PartType = EMechaPartType.Head;

	public MechaCameraComponent CameraComponent = new MechaCameraComponent();

	public SkeletalObserverHandle? UiModelHandle;

	public bool IsSaving;

	private MechaSuitData SavedSuitData;

	private readonly Dictionary<int, int[]> LastAppliedDyes = new Dictionary<int, int[]>();

	public int PresetId { get; }

	public MechaSuitData SuitData { get; }

	public int ModelId => SuitData.GetModelId();

	public MechaDiyPresetEditViewModel(int presetId, MechaSuitData suitData)
	{
		PresetId = presetId;
		SuitData = suitData;
		SavedSuitData = suitData.Clone();
	}

	public MechaSuitData GetSuitData()
	{
		return SuitData;
	}

	public void MarkSaved(MechaSuitData suitData)
	{
		SavedSuitData = suitData;
	}

	public bool HasUnsavedChange()
	{
		for (int i = 1; i <= 5; i++)
		{
			if (SavedSuitData.GetPartId(i) != SuitData.GetPartId(i) || !IsPaintSame(SavedSuitData, (EMechaPartType)i))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsPartTypePartChanged(EMechaPartType partType)
	{
		return SavedSuitData.GetPartId((int)partType) != SuitData.GetPartId((int)partType);
	}

	public bool IsPartTypePaintChanged(EMechaPartType partType)
	{
		return !IsPaintSame(SavedSuitData, partType);
	}

	public EMechaEditTagState GetPartTypePartEditTagState(EMechaPartType partType)
	{
		if (!IsPartTypePartChanged(partType) && !IsPartTypePaintChanged(partType))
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
		return EMechaEditTagState.Edit;
	}

	public MechaPartPaintSnapshot? GetSavedPaint(EMechaPartType partType)
	{
		int partId = SuitData.GetPartId((int)partType);
		if (!MechaSystemConfig.Instance.GetPartConfig(partId).HasValue)
		{
			return null;
		}
		return SnapshotPaint(SavedSuitData, partType, partId);
	}

	public bool CanPaintPartType(EMechaPartType partType)
	{
		int partId = SuitData.GetPartId((int)partType);
		if (MechaSystemUtil.CanPaintPart(ModelId, partId))
		{
			return MechaSystemModel.Instance.GetDiyData().IsPartOwned(partId);
		}
		return false;
	}

	public void SetPart(EMechaPartType partType, int partId)
	{
		SuitData.SetPartId((int)partType, partId);
		ApplyPartToModel(partType);
	}

	public void ApplyPartToModel(EMechaPartType partType)
	{
		int partId = SuitData.GetPartId((int)partType);
		MechaPartPaintData partPaint = SuitData.GetPartPaint(partId);
		MechaSystemUtil.ReplaceMechaPart(UiModelHandle, new MechaPartLoadParam
		{
			PartTypeId = (int)partType,
			PartId = partId,
			ChromaId = (partPaint?.GetChromaId() ?? 0),
			ZoneColors = partPaint?.GetZoneColors()
		});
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

	public bool IsPartPaintChanged(int partId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		if (partConfig.HasValue)
		{
			MechaPart valueOrDefault = partConfig.GetValueOrDefault();
			EMechaPartType partTypeId = (EMechaPartType)valueOrDefault.PartTypeId;
			MechaPartPaintSnapshot mechaPartPaintSnapshot = SnapshotPaint(SavedSuitData, partTypeId, partId);
			MechaPartPaintSnapshot mechaPartPaintSnapshot2 = SnapshotPaint(SuitData, partTypeId, partId);
			if (mechaPartPaintSnapshot.ChromaId != mechaPartPaintSnapshot2.ChromaId)
			{
				return true;
			}
			if (mechaPartPaintSnapshot2.ChromaId != 0)
			{
				return false;
			}
			for (int i = 1; i <= mechaPartPaintSnapshot2.ZoneColors.Length; i++)
			{
				if (GetEffectiveZoneColorId(mechaPartPaintSnapshot.ZoneColors[i - 1], valueOrDefault, i) != GetEffectiveZoneColorId(mechaPartPaintSnapshot2.ZoneColors[i - 1], valueOrDefault, i))
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	private bool IsPaintSame(MechaSuitData baseSuitData, EMechaPartType partType)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		int partId = SuitData.GetPartId((int)partType);
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		if (partConfig.HasValue)
		{
			MechaPart valueOrDefault = partConfig.GetValueOrDefault();
			MechaPartPaintSnapshot mechaPartPaintSnapshot = SnapshotPaint(baseSuitData, partType, partId);
			MechaPartPaintSnapshot mechaPartPaintSnapshot2 = SnapshotPaint(SuitData, partType, partId);
			if (mechaPartPaintSnapshot.ChromaId != mechaPartPaintSnapshot2.ChromaId)
			{
				return false;
			}
			if (mechaPartPaintSnapshot2.ChromaId != 0)
			{
				return true;
			}
			for (int i = 1; i <= mechaPartPaintSnapshot2.ZoneColors.Length; i++)
			{
				if (GetEffectiveZoneColorId(mechaPartPaintSnapshot.ZoneColors[i - 1], valueOrDefault, i) != GetEffectiveZoneColorId(mechaPartPaintSnapshot2.ZoneColors[i - 1], valueOrDefault, i))
				{
					return false;
				}
			}
			return true;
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
			MechaPartLoadParam? mechaPartLoadParam = MechaSystemUtil.NormalizePartLoadParam(ModelId, (int)partType, new MechaPartLoadParam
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

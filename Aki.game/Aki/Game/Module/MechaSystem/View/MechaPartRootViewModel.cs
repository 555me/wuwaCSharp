using System;
using System.Collections.Generic;
using Aki.Config;

namespace Aki.Game.Module.MechaSystem.View;

public class MechaPartRootViewModel
{
	public EMechaPartType PartType;

	public int MechaId;

	public MechaCameraComponent CameraComponent = new MechaCameraComponent();

	private readonly Dictionary<EMechaPartType, int> InitialPartIds = new Dictionary<EMechaPartType, int>();

	private readonly Dictionary<EMechaPartType, MechaPartPaintSnapshot> InitialPaints = new Dictionary<EMechaPartType, MechaPartPaintSnapshot>();

	private readonly Dictionary<int, MechaPartPaintSnapshot> InitialPartPaints = new Dictionary<int, MechaPartPaintSnapshot>();

	private readonly Dictionary<EMechaPartType, int> PreviewedPartTypes = new Dictionary<EMechaPartType, int>();

	private readonly Dictionary<int, int[]> LastAppliedDyes = new Dictionary<int, int[]>();

	public MechaSuitData GetSuitData()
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
		InitialPartIds.Clear();
		InitialPaints.Clear();
		MechaSuitData suitData = GetSuitData();
		for (int i = 1; i <= 5; i++)
		{
			EMechaPartType key = (EMechaPartType)i;
			int partId = suitData.GetPartId(i);
			InitialPartIds[key] = partId;
			InitialPaints[key] = SnapshotPaint(partId);
		}
		InitialPartPaints.Clear();
		foreach (int key2 in suitData.GetPartPaintMap().Keys)
		{
			InitialPartPaints[key2] = SnapshotPaint(key2);
		}
		PreviewedPartTypes.Clear();
		LastAppliedDyes.Clear();
	}

	public MechaPartPaintSnapshot? GetInitialPaint(EMechaPartType partType)
	{
		if (!InitialPaints.TryGetValue(partType, out MechaPartPaintSnapshot value) || value.PartId != GetSuitData().GetPartId((int)partType))
		{
			return null;
		}
		return value;
	}

	private MechaPartPaintSnapshot SnapshotPaint(int partId)
	{
		MechaPartPaintSnapshot mechaPartPaintSnapshot = new MechaPartPaintSnapshot
		{
			PartId = partId,
			ZoneColors = new int[MechaSystemUtil.GetDyeZoneCount()]
		};
		MechaPartPaintData partPaint = GetSuitData().GetPartPaint(partId);
		if (partPaint == null)
		{
			return mechaPartPaintSnapshot;
		}
		int[] zoneColors = partPaint.GetZoneColors();
		mechaPartPaintSnapshot.ChromaId = partPaint.GetChromaId();
		Array.Copy(zoneColors, mechaPartPaintSnapshot.ZoneColors, Math.Min(zoneColors.Length, mechaPartPaintSnapshot.ZoneColors.Length));
		return mechaPartPaintSnapshot;
	}

	public bool IsPartTypeChanged(EMechaPartType partType)
	{
		if (InitialPartIds.TryGetValue(partType, out var value))
		{
			return value != GetSuitData().GetPartId((int)partType);
		}
		return false;
	}

	public bool HasPreviewedPart()
	{
		return PreviewedPartTypes.Count > 0;
	}

	public int GetPreviewedPartId(EMechaPartType partType)
	{
		return PreviewedPartTypes.GetValueOrDefault(partType, 0);
	}

	public IReadOnlyDictionary<EMechaPartType, int> GetPreviewedPartIds()
	{
		return PreviewedPartTypes;
	}

	public bool CanPaintPartType(EMechaPartType partType)
	{
		if (!PreviewedPartTypes.ContainsKey(partType))
		{
			return MechaSystemUtil.CanPaintPart(MechaId, GetSuitData().GetPartId((int)partType));
		}
		return false;
	}

	public bool IsPartTypePaintChanged(EMechaPartType partType)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		MechaPartPaintSnapshot initialPaint = GetInitialPaint(partType);
		if (initialPaint == null)
		{
			return false;
		}
		MechaSuitData suitData = GetSuitData();
		int partId = suitData.GetPartId((int)partType);
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		if (partConfig.HasValue)
		{
			MechaPart valueOrDefault = partConfig.GetValueOrDefault();
			MechaPartPaintData partPaint = suitData.GetPartPaint(partId);
			if ((partPaint?.GetChromaId() ?? 0) != initialPaint.ChromaId)
			{
				return true;
			}
			int dyeZoneCount = MechaSystemUtil.GetDyeZoneCount();
			for (int i = 1; i <= dyeZoneCount; i++)
			{
				int dyeColorId = partPaint?.GetZoneColor(i) ?? 0;
				int dyeColorId2 = ((i <= initialPaint.ZoneColors.Length) ? initialPaint.ZoneColors[i - 1] : 0);
				if (GetEffectiveZoneColorId(dyeColorId, valueOrDefault, i) != GetEffectiveZoneColorId(dyeColorId2, valueOrDefault, i))
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	public EMechaEditTagState GetPartTypePartEditTagState(EMechaPartType partType)
	{
		if (!InitialPartIds.TryGetValue(partType, out var value))
		{
			return EMechaEditTagState.None;
		}
		int num = (PreviewedPartTypes.TryGetValue(partType, out var value2) ? value2 : GetSuitData().GetPartId((int)partType));
		if (num == value)
		{
			return EMechaEditTagState.None;
		}
		if (num != 0 && !MechaSystemModel.Instance.GetDiyData().IsPartOwned(num))
		{
			return EMechaEditTagState.Preview;
		}
		return EMechaEditTagState.Edit;
	}

	public EMechaEditTagState GetPartTypePaintEditTagState(EMechaPartType partType, int[]? previewZoneColors = null, int? previewChromaId = null)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		MechaSuitData suitData = GetSuitData();
		int num = (PreviewedPartTypes.TryGetValue(partType, out var value) ? value : suitData.GetPartId((int)partType));
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(num);
		if (partConfig.HasValue)
		{
			MechaPart valueOrDefault = partConfig.GetValueOrDefault();
			MechaDiyData diyData = MechaSystemModel.Instance.GetDiyData();
			bool flag = false;
			MechaPartPaintSnapshot mechaPartPaintSnapshot = (InitialPartPaints.TryGetValue(num, out MechaPartPaintSnapshot value2) ? value2 : null);
			MechaPartPaintData partPaint = suitData.GetPartPaint(num);
			int num2 = previewChromaId ?? ((previewZoneColors == null) ? (partPaint?.GetChromaId() ?? 0) : 0);
			if (num2 != (mechaPartPaintSnapshot?.ChromaId ?? 0))
			{
				if (num2 == 0 || diyData.IsChromaOwned(num2))
				{
					return EMechaEditTagState.Edit;
				}
				flag = true;
			}
			int dyeZoneCount = MechaSystemUtil.GetDyeZoneCount();
			for (int i = 1; i <= dyeZoneCount; i++)
			{
				int dyeColorId = ((previewZoneColors == null) ? (partPaint?.GetZoneColor(i) ?? 0) : ((i <= previewZoneColors.Length) ? previewZoneColors[i - 1] : 0));
				int dyeColorId2 = ((mechaPartPaintSnapshot != null && i <= mechaPartPaintSnapshot.ZoneColors.Length) ? mechaPartPaintSnapshot.ZoneColors[i - 1] : 0);
				int effectiveZoneColorId = GetEffectiveZoneColorId(dyeColorId, valueOrDefault, i);
				if (effectiveZoneColorId != GetEffectiveZoneColorId(dyeColorId2, valueOrDefault, i))
				{
					if (effectiveZoneColorId == 0 || diyData.IsDyeColorOwned(effectiveZoneColorId))
					{
						return EMechaEditTagState.Edit;
					}
					flag = true;
				}
			}
			if (!flag)
			{
				return EMechaEditTagState.None;
			}
			return EMechaEditTagState.Preview;
		}
		return EMechaEditTagState.None;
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

	private static int GetEffectiveZoneColorId(int dyeColorId, MechaPart partConfig, int zoneId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (dyeColorId != MechaSystemUtil.GetDefaultZoneColorId(partConfig, zoneId))
		{
			return dyeColorId;
		}
		return 0;
	}

	public void RestoreModelPerformance()
	{
		foreach (EMechaPartType key in PreviewedPartTypes.Keys)
		{
			ApplyPartToModel(key, GetSuitData().GetPartId((int)key));
		}
		PreviewedPartTypes.Clear();
	}

	public void PreviewPart(EMechaPartType partType, int partId)
	{
		PreviewedPartTypes[partType] = partId;
		ApplyPartToModel(partType, partId);
	}

	public void EquipPart(EMechaPartType partType, int partId)
	{
		MechaSuitData suitData = GetSuitData();
		suitData.SetPartId((int)partType, partId);
		PreviewedPartTypes.Remove(partType);
		ApplyPartToModel(partType, suitData.GetPartId((int)partType));
	}

	public void ApplyPartToModel(EMechaPartType partType, int partId)
	{
		MechaPartPaintData partPaint = GetSuitData().GetPartPaint(partId);
		MechaSystemUtil.ReplaceMechaPart(new MechaPartLoadParam
		{
			PartTypeId = (int)partType,
			PartId = partId,
			ChromaId = (partPaint?.GetChromaId() ?? 0),
			ZoneColors = partPaint?.GetZoneColors()
		});
	}

	public void PreviewPartPaint(EMechaPartType partType, int partId, int[]? zoneColors)
	{
		MechaSystemUtil.ReplaceMechaPart(new MechaPartLoadParam
		{
			PartTypeId = (int)partType,
			PartId = partId,
			ChromaId = 0,
			ZoneColors = zoneColors
		});
	}

	public void PreviewPartChroma(EMechaPartType partType, int partId, int chromaId)
	{
		MechaSystemUtil.ReplaceMechaPart(new MechaPartLoadParam
		{
			PartTypeId = (int)partType,
			PartId = partId,
			ChromaId = chromaId,
			ZoneColors = null
		});
	}
}

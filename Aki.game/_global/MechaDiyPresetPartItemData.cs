using System;
using Aki.Config;

public class MechaDiyPresetPartItemData
{
	public int ModelId { get; init; }

	public int PartTypeId { get; init; }

	public int PartId { get; init; }

	public int ChromaId { get; init; }

	public int[] ZoneColors { get; init; } = Array.Empty<int>();

	public bool IsPaintLimited
	{
		get
		{
			if (ZoneColors.Length == 0)
			{
				return ChromaId == 0;
			}
			return false;
		}
	}

	public EMechaPaintFunc PaintFunc
	{
		get
		{
			if (ChromaId == 0)
			{
				return EMechaPaintFunc.Dye;
			}
			return EMechaPaintFunc.Chroma;
		}
	}

	public bool IsPartOwned()
	{
		return MechaSystemModel.Instance.GetDiyData().IsPartOwned(PartId);
	}

	public bool IsChromaOwned()
	{
		return MechaSystemModel.Instance.GetDiyData().IsChromaOwned(ChromaId);
	}

	public bool[] IsZoneColorsOwned()
	{
		MechaDiyData diyData = MechaSystemModel.Instance.GetDiyData();
		bool[] array = new bool[ZoneColors.Length];
		for (int i = 0; i < ZoneColors.Length; i++)
		{
			array[i] = diyData.IsDyeColorOwned(ZoneColors[i]);
		}
		return array;
	}

	public bool[] IsZoneColorDefault()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		bool[] array = new bool[ZoneColors.Length];
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(PartId);
		if (partConfig.HasValue)
		{
			MechaPart valueOrDefault = partConfig.GetValueOrDefault();
			for (int i = 0; i < ZoneColors.Length; i++)
			{
				int defaultZoneColorId = MechaSystemUtil.GetDefaultZoneColorId(valueOrDefault, i + 1);
				array[i] = ZoneColors[i] == defaultZoneColorId;
			}
			return array;
		}
		return array;
	}
}

using System;
using System.Collections.Generic;
using Aki.Config;

public class MechaDiyPresetPartItemData
{
	private readonly Nullable PartTypeTable;

	private readonly Nullable PartTable;

	public int ModelId { get; }

	public int PartTypeId { get; }

	public int PartId { get; }

	public int ChromaId { get; }

	public int[] ZoneColors { get; }

	public bool HasPart => PartId != 0;

	public MechaPart PartConfig
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return PartTable.Value;
		}
	}

	public string PartTypeNameId
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			MechaPartType value = PartTypeTable.Value;
			return value.Name;
		}
	}

	public string? PartTypeIconPath
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			MechaPartType value = PartTypeTable.Value;
			return value.Icon;
		}
	}

	public bool IsPaintLimited
	{
		get
		{
			if (ChromaId == 0)
			{
				return !HasAnyZoneColor();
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

	public MechaDiyPresetPartItemData(int modelId, int partTypeId, int partId, int chromaId, int[] zoneColors)
	{
		ModelId = modelId;
		PartTypeId = partTypeId;
		PartId = partId;
		ChromaId = chromaId;
		ZoneColors = NoLinq.ToArray<int>((IEnumerable<int>)zoneColors);
		PartTypeTable = MechaSystemConfig.Instance.GetPartTypeConfig(partTypeId);
		if (!PartTypeTable.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("部位Id", partTypeId);
			buffer[1] = ("机体Id", modelId);
			instance.Error((ELogModule)357, (ELogAuthor)113, "机甲部位配置不存在", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (PartId != 0)
		{
			PartTable = MechaSystemConfig.Instance.GetPartConfig(PartId);
			if (!PartTable.HasValue)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("部件Id", PartId);
				buffer2[1] = ("部位Id", partTypeId);
				instance2.Error((ELogModule)357, (ELogAuthor)113, "机甲部件配置不存在", (ReadOnlySpan<(string, object)>)buffer2);
			}
		}
	}

	public bool IsPartOwned()
	{
		return MechaSystemModel.Instance.GetDiyData().IsPartOwned(PartId);
	}

	private bool HasAnyZoneColor()
	{
		int[] zoneColors = ZoneColors;
		for (int i = 0; i < zoneColors.Length; i++)
		{
			if (zoneColors[i] != 0)
			{
				return true;
			}
		}
		return false;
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
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		bool[] array = new bool[ZoneColors.Length];
		if (!HasPart)
		{
			return array;
		}
		for (int i = 0; i < ZoneColors.Length; i++)
		{
			int defaultZoneColorId = MechaSystemUtil.GetDefaultZoneColorId(PartConfig, i + 1);
			array[i] = ZoneColors[i] == defaultZoneColorId;
		}
		return array;
	}
}

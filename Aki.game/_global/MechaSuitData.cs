using System;
using System.Collections.Generic;
using Aki.Config;

public class MechaSuitData
{
	private readonly int ModelId;

	private readonly int[] Parts = new int[5];

	private readonly Dictionary<int, MechaPartPaintData> PartPaintMap = new Dictionary<int, MechaPartPaintData>();

	public MechaSuitData(int modelId)
	{
		ModelId = modelId;
	}

	public int GetModelId()
	{
		return ModelId;
	}

	public int[] GetParts()
	{
		return Parts;
	}

	public int GetPartId(int partTypeId)
	{
		int num = partTypeId - 1;
		if (num < 0 || num >= Parts.Length)
		{
			return 0;
		}
		return Parts[num];
	}

	public MechaPartPaintData? GetPartPaint(int partId)
	{
		if (!PartPaintMap.TryGetValue(partId, out MechaPartPaintData value))
		{
			return null;
		}
		return value;
	}

	public MechaPartPaintData GetOrCreatePartPaint(int partId)
	{
		if (!PartPaintMap.TryGetValue(partId, out MechaPartPaintData value))
		{
			value = new MechaPartPaintData(partId);
			PartPaintMap[partId] = value;
		}
		return value;
	}

	public Dictionary<int, MechaPartPaintData> GetPartPaintMap()
	{
		return PartPaintMap;
	}

	public MechaSuitData Clone()
	{
		MechaSuitData mechaSuitData = new MechaSuitData(ModelId);
		Array.Copy(Parts, mechaSuitData.Parts, Parts.Length);
		foreach (KeyValuePair<int, MechaPartPaintData> item in PartPaintMap)
		{
			mechaSuitData.PartPaintMap[item.Key] = item.Value.Clone();
		}
		return mechaSuitData;
	}

	public void CopyFrom(MechaSuitData other)
	{
		if (this == other)
		{
			return;
		}
		Array.Copy(other.Parts, Parts, Parts.Length);
		PartPaintMap.Clear();
		foreach (KeyValuePair<int, MechaPartPaintData> item in other.PartPaintMap)
		{
			PartPaintMap[item.Key] = item.Value.Clone();
		}
	}

	public void Clear()
	{
		Array.Clear(Parts, 0, Parts.Length);
		PartPaintMap.Clear();
	}

	public void SetPartId(int partTypeId, int partId)
	{
		MechaPartPaintData partPaint = GetPartPaint(partId);
		SetAppearance(partTypeId, partId, partPaint?.GetChromaId() ?? 0, partPaint?.GetZoneColors());
	}

	public void SetAppearance(int partTypeId, int partId, int chromaId = 0, IReadOnlyList<int>? zoneColors = null)
	{
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		int num = partTypeId - 1;
		if (num < 0 || num >= Parts.Length)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("机体Id", ModelId);
			buffer[1] = ("部位Id", partTypeId);
			buffer[2] = ("部件Id", partId);
			instance.Error((ELogModule)357, (ELogAuthor)98, "机甲装配的部位Id越界，该部位已丢弃", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		(int, int, int[])? tuple = NormalizeSlot(partTypeId, partId, chromaId, zoneColors);
		if (!tuple.HasValue)
		{
			Parts[num] = 0;
			return;
		}
		int item = tuple.Value.Item1;
		int num2 = tuple.Value.Item2;
		IReadOnlyList<int> readOnlyList = tuple.Value.Item3;
		if (MechaSystemUtil.GetConflictPartId(this, partTypeId, item) != 0)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("机体Id", ModelId);
			buffer2[1] = ("部位Id", partTypeId);
			buffer2[2] = ("部件Id", item);
			instance2.Error((ELogModule)357, (ELogAuthor)98, "机甲装配有互斥部件，回落该部位默认部件", (ReadOnlySpan<(string, object)>)buffer2);
			Nullable defaultPart = MechaSystemUtil.GetDefaultPart(ModelId, partTypeId);
			int num3;
			if (!defaultPart.HasValue)
			{
				num3 = 0;
			}
			else
			{
				MechaPart valueOrDefault = defaultPart.GetValueOrDefault();
				num3 = valueOrDefault.Id;
			}
			int partId2 = num3;
			(int, int, int[])? tuple2 = NormalizeSlot(partTypeId, partId2, 0, null);
			if (!tuple2.HasValue || MechaSystemUtil.GetConflictPartId(this, partTypeId, tuple2.Value.Item1) != 0)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("机体Id", ModelId);
				buffer3[1] = ("部位Id", partTypeId);
				instance3.Error((ELogModule)357, (ELogAuthor)98, "机甲该部位没有能用的部件，已留空", (ReadOnlySpan<(string, object)>)buffer3);
				Parts[num] = 0;
				return;
			}
			item = tuple2.Value.Item1;
			num2 = tuple2.Value.Item2;
			readOnlyList = tuple2.Value.Item3;
		}
		Parts[num] = item;
		if (num2 != 0 && !MechaSystemUtil.CanPaintChroma(this, item, num2))
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer4 = default;
			buffer4[0] = ("机体Id", ModelId);
			buffer4[1] = ("部位Id", partTypeId);
			buffer4[2] = ("部件Id", item);
			buffer4[3] = ("炫彩Id", num2);
			instance4.Error((ELogModule)357, (ELogAuthor)98, "机甲装配有互斥炫彩，该部件回落默认涂装", (ReadOnlySpan<(string, object)>)buffer4);
			(int, int, int[])? tuple3 = NormalizeSlot(partTypeId, item, 0, null);
			num2 = tuple3?.Item2 ?? 0;
			readOnlyList = tuple3?.Item3;
			if (num2 != 0 && !MechaSystemUtil.CanPaintChroma(this, item, num2))
			{
				Log instance5 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer5 = default;
				buffer5[0] = ("机体Id", ModelId);
				buffer5[1] = ("部位Id", partTypeId);
				buffer5[2] = ("部件Id", item);
				instance5.Error((ELogModule)357, (ELogAuthor)98, "机甲该部件没有能用的涂装，已不上涂装", (ReadOnlySpan<(string, object)>)buffer5);
				num2 = 0;
				readOnlyList = null;
			}
		}
		if (num2 != 0)
		{
			GetOrCreatePartPaint(item).SetChromaId(num2);
		}
		else if (readOnlyList != null)
		{
			GetOrCreatePartPaint(item).SetZoneColors(readOnlyList);
		}
	}

	private (int PartId, int ChromaId, int[]? ZoneColors)? NormalizeSlot(int partTypeId, int partId, int chromaId, IReadOnlyList<int>? zoneColors)
	{
		int[] zoneColors2 = ((zoneColors == null) ? null : NoLinq.ToArray<int>((IEnumerable<int>)zoneColors));
		MechaPartLoadParam mechaPartLoadParam = MechaSystemUtil.NormalizePartLoadParam(ModelId, partTypeId, new MechaPartLoadParam
		{
			PartTypeId = partTypeId,
			PartId = partId,
			ChromaId = chromaId,
			ZoneColors = zoneColors2
		});
		if (!(mechaPartLoadParam == null))
		{
			return (mechaPartLoadParam.PartId, mechaPartLoadParam.ChromaId, mechaPartLoadParam.ZoneColors);
		}
		return null;
	}
}

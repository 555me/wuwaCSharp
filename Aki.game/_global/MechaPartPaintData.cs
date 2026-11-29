using System;
using System.Collections.Generic;

public class MechaPartPaintData
{
	private int PartId;

	private readonly int[] ZoneColors;

	private int ChromaId;

	public MechaPartPaintData(int partId)
	{
		PartId = partId;
		ZoneColors = new int[MechaSystemUtil.GetDyeZoneCount()];
	}

	public int GetPartId()
	{
		return PartId;
	}

	public int GetChromaId()
	{
		return ChromaId;
	}

	public int[] GetZoneColors()
	{
		return ZoneColors;
	}

	public int GetZoneColor(int zoneId)
	{
		int num = zoneId - 1;
		if (num < 0 || num >= ZoneColors.Length)
		{
			return 0;
		}
		return ZoneColors[num];
	}

	public MechaPartPaintData Clone()
	{
		MechaPartPaintData mechaPartPaintData = new MechaPartPaintData(PartId)
		{
			ChromaId = ChromaId
		};
		Array.Copy(ZoneColors, mechaPartPaintData.ZoneColors, ZoneColors.Length);
		return mechaPartPaintData;
	}

	public void SetZoneColor(int zoneId, int dyeColorId)
	{
		int num = zoneId - 1;
		if (num >= 0 && num < ZoneColors.Length)
		{
			ZoneColors[num] = dyeColorId;
			ChromaId = 0;
		}
	}

	public void SetChromaId(int chromaId)
	{
		ChromaId = chromaId;
		if (chromaId != 0)
		{
			Array.Clear(ZoneColors, 0, ZoneColors.Length);
		}
	}

	public void SetZoneColors(IReadOnlyList<int>? zoneColors)
	{
		Array.Clear(ZoneColors, 0, ZoneColors.Length);
		if (zoneColors != null)
		{
			int num = Math.Min(zoneColors.Count, ZoneColors.Length);
			for (int i = 0; i < num; i++)
			{
				ZoneColors[i] = zoneColors[i];
			}
		}
	}
}

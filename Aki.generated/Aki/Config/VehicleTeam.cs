using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct VehicleTeam : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TemplateListLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PositionListLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static VehicleTeam GetRootAsVehicleTeam(ByteBuffer _bb)
	{
		return GetRootAsVehicleTeam(_bb, default);
	}

	public static VehicleTeam GetRootAsVehicleTeam(ByteBuffer _bb, VehicleTeam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public VehicleTeam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int TemplateList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTemplateListBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetTemplateListArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public Vector? PositionList(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(Vector).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Vector[] PositionList()
	{
		return PositionListIter().ToArray();
	}

	public IEnumerable<Vector> PositionListIter()
	{
		int length = PositionListLength;
		for (int i = 0; i < length; i++)
		{
			Vector? vector = PositionList(i);
			if (vector.HasValue)
			{
				yield return vector.Value;
			}
		}
	}

	public int[] TemplateList()
	{
		return GetTemplateListArray();
	}

	public IEnumerable<int> TemplateListIter()
	{
		int length = TemplateListLength;
		for (int i = 0; i < length; i++)
		{
			yield return TemplateList(i);
		}
	}
}

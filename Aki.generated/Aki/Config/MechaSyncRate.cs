using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MechaSyncRate : IFlatbufferObject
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

	public int LinkId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SyncLevel
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RoleBuffIdsLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int MechaBuffIdsLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ScoreWindowMs
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MechaSyncRate GetRootAsMechaSyncRate(ByteBuffer _bb)
	{
		return GetRootAsMechaSyncRate(_bb, default);
	}

	public static MechaSyncRate GetRootAsMechaSyncRate(ByteBuffer _bb, MechaSyncRate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MechaSyncRate __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public long RoleBuffIds(int j)
	{
		int num = __p.__offset(10);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetRoleBuffIdsBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(10, 8));
	}

	public long[] GetRoleBuffIdsArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(10) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public long MechaBuffIds(int j)
	{
		int num = __p.__offset(12);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetMechaBuffIdsBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(12, 8));
	}

	public long[] GetMechaBuffIdsArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(12) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public long[] MechaBuffIds()
	{
		return GetMechaBuffIdsArray();
	}

	public IEnumerable<long> MechaBuffIdsIter()
	{
		int length = MechaBuffIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return MechaBuffIds(i);
		}
	}

	public long[] RoleBuffIds()
	{
		return GetRoleBuffIdsArray();
	}

	public IEnumerable<long> RoleBuffIdsIter()
	{
		int length = RoleBuffIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return RoleBuffIds(i);
		}
	}
}

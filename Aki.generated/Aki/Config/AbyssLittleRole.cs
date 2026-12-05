using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct AbyssLittleRole : IFlatbufferObject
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

	public int ActivityId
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

	public int CastType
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

	public int LevelGroupId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string SkillDesc
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int AbyssRoleBuffLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int AbyssRolePhantomBuffLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int TagListLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string FormationIcon
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Icon
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string UnlockDesc
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Name
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int Quality
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PhantomItemId
	{
		get
		{
			int num = __p.__offset(30);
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

	public static AbyssLittleRole GetRootAsAbyssLittleRole(ByteBuffer _bb)
	{
		return GetRootAsAbyssLittleRole(_bb, default);
	}

	public static AbyssLittleRole GetRootAsAbyssLittleRole(ByteBuffer _bb, AbyssLittleRole obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public AbyssLittleRole __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSkillDescBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetSkillDescArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public long AbyssRoleBuff(int j)
	{
		int num = __p.__offset(14);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetAbyssRoleBuffBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(14, 8));
	}

	public long[] GetAbyssRoleBuffArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(14) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public long AbyssRolePhantomBuff(int j)
	{
		int num = __p.__offset(16);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetAbyssRolePhantomBuffBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(16, 8));
	}

	public long[] GetAbyssRolePhantomBuffArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(16) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public int TagList(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTagListBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetTagListArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public Span<byte> GetFormationIconBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetFormationIconArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUnlockDescBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetUnlockDescArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public long[] AbyssRoleBuff()
	{
		return GetAbyssRoleBuffArray();
	}

	public IEnumerable<long> AbyssRoleBuffIter()
	{
		int length = AbyssRoleBuffLength;
		for (int i = 0; i < length; i++)
		{
			yield return AbyssRoleBuff(i);
		}
	}

	public long[] AbyssRolePhantomBuff()
	{
		return GetAbyssRolePhantomBuffArray();
	}

	public IEnumerable<long> AbyssRolePhantomBuffIter()
	{
		int length = AbyssRolePhantomBuffLength;
		for (int i = 0; i < length; i++)
		{
			yield return AbyssRolePhantomBuff(i);
		}
	}

	public int[] TagList()
	{
		return GetTagListArray();
	}

	public IEnumerable<int> TagListIter()
	{
		int length = TagListLength;
		for (int i = 0; i < length; i++)
		{
			yield return TagList(i);
		}
	}
}

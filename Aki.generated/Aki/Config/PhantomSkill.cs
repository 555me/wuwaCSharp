using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PhantomSkill : IFlatbufferObject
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

	public int PhantomSkillId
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

	public int BuffIdsLength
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

	public int SettleIdsLength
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

	public int BuffEffectsLength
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

	public int ChargeEfficiency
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

	public int SkillGroupId
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float SkillCD
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string DescriptionEx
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

	public string SimplyDescription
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

	public bool IfCounterSkill
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int CurLevelDescriptionExLength
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int LevelDescStrArrayLength
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string BattleViewIcon
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SpecialBattleViewIcon
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static PhantomSkill GetRootAsPhantomSkill(ByteBuffer _bb)
	{
		return GetRootAsPhantomSkill(_bb, default);
	}

	public static PhantomSkill GetRootAsPhantomSkill(ByteBuffer _bb, PhantomSkill obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PhantomSkill __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public long BuffIds(int j)
	{
		int num = __p.__offset(8);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetBuffIdsBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(8, 8));
	}

	public long[] GetBuffIdsArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(8) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public long SettleIds(int j)
	{
		int num = __p.__offset(10);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetSettleIdsBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(10, 8));
	}

	public long[] GetSettleIdsArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(10) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public long BuffEffects(int j)
	{
		int num = __p.__offset(12);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetBuffEffectsBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(12, 8));
	}

	public long[] GetBuffEffectsArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(12) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public Span<byte> GetDescriptionExBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetDescriptionExArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSimplyDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetSimplyDescriptionArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public string CurLevelDescriptionEx(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public StringArray? LevelDescStrArray(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return default(StringArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetBattleViewIconBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetBattleViewIconArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSpecialBattleViewIconBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetSpecialBattleViewIconArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public long[] BuffEffects()
	{
		return GetBuffEffectsArray();
	}

	public IEnumerable<long> BuffEffectsIter()
	{
		int length = BuffEffectsLength;
		for (int i = 0; i < length; i++)
		{
			yield return BuffEffects(i);
		}
	}

	public long[] BuffIds()
	{
		return GetBuffIdsArray();
	}

	public IEnumerable<long> BuffIdsIter()
	{
		int length = BuffIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return BuffIds(i);
		}
	}

	public string[] CurLevelDescriptionEx()
	{
		return CurLevelDescriptionExIter().ToArray();
	}

	public IEnumerable<string> CurLevelDescriptionExIter()
	{
		int length = CurLevelDescriptionExLength;
		for (int i = 0; i < length; i++)
		{
			string text = CurLevelDescriptionEx(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public StringArray[] LevelDescStrArray()
	{
		return LevelDescStrArrayIter().ToArray();
	}

	public IEnumerable<StringArray> LevelDescStrArrayIter()
	{
		int length = LevelDescStrArrayLength;
		for (int i = 0; i < length; i++)
		{
			StringArray? stringArray = LevelDescStrArray(i);
			if (stringArray.HasValue)
			{
				yield return stringArray.Value;
			}
		}
	}

	public long[] SettleIds()
	{
		return GetSettleIdsArray();
	}

	public IEnumerable<long> SettleIdsIter()
	{
		int length = SettleIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return SettleIds(i);
		}
	}
}

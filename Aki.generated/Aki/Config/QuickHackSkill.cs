using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct QuickHackSkill : IFlatbufferObject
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

	public string SkillName
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SkillDescribe
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SkillTag
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int TargetType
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

	public int RamCost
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

	public int SelfBuffIdsLength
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

	public int TargetBuffIdsLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int UsageCount
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return -1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Duration
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ExtraEffectListLength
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

	public string ExtraConditionType
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ExtraConditionParamsLength
	{
		get
		{
			int num = __p.__offset(30);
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

	public static QuickHackSkill GetRootAsQuickHackSkill(ByteBuffer _bb)
	{
		return GetRootAsQuickHackSkill(_bb, default);
	}

	public static QuickHackSkill GetRootAsQuickHackSkill(ByteBuffer _bb, QuickHackSkill obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public QuickHackSkill __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSkillNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSkillNameArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkillDescribeBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetSkillDescribeArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkillTagBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetSkillTagArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public long SelfBuffIds(int j)
	{
		int num = __p.__offset(18);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetSelfBuffIdsBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(18, 8));
	}

	public long[] GetSelfBuffIdsArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(18) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public long TargetBuffIds(int j)
	{
		int num = __p.__offset(20);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetTargetBuffIdsBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(20, 8));
	}

	public long[] GetTargetBuffIdsArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(20) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public int ExtraEffectList(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetExtraEffectListBytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetExtraEffectListArray()
	{
		return __p.__vector_as_array<int>(26) ?? Array.Empty<int>();
	}

	public Span<byte> GetExtraConditionTypeBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetExtraConditionTypeArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public string ExtraConditionParams(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] ExtraConditionParams()
	{
		return ExtraConditionParamsIter().ToArray();
	}

	public IEnumerable<string> ExtraConditionParamsIter()
	{
		int length = ExtraConditionParamsLength;
		for (int i = 0; i < length; i++)
		{
			string text = ExtraConditionParams(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] ExtraEffectList()
	{
		return GetExtraEffectListArray();
	}

	public IEnumerable<int> ExtraEffectListIter()
	{
		int length = ExtraEffectListLength;
		for (int i = 0; i < length; i++)
		{
			yield return ExtraEffectList(i);
		}
	}

	public long[] SelfBuffIds()
	{
		return GetSelfBuffIdsArray();
	}

	public IEnumerable<long> SelfBuffIdsIter()
	{
		int length = SelfBuffIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return SelfBuffIds(i);
		}
	}

	public long[] TargetBuffIds()
	{
		return GetTargetBuffIdsArray();
	}

	public IEnumerable<long> TargetBuffIdsIter()
	{
		int length = TargetBuffIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return TargetBuffIds(i);
		}
	}
}

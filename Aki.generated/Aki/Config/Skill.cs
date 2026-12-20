using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct Skill : IFlatbufferObject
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

	public int SkillGroupId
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

	public int SkillType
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

	public int UpgradeCondition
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

	public int UpgradeSkillId
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SkillLevelGroupId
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

	public int LeftSkillEffect
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MaxSkillLevel
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SkillInfoListLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int BuffListLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int DamageListLength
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

	public string Icon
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

	public string EffectSkillPath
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

	public int SortIndex
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string SkillDescribe
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SkillResume
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SkillTagListLength
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SkillDetailNumLength
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SkillResumeNumLength
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string MultiSkillDescribe
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int MultiSkillDetailNumLength
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SkillShowTagType
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string SkillVideo
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SkillVideoFemale
	{
		get
		{
			int num = __p.__offset(52);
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

	public static Skill GetRootAsSkill(ByteBuffer _bb)
	{
		return GetRootAsSkill(_bb, default);
	}

	public static Skill GetRootAsSkill(ByteBuffer _bb, Skill obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Skill __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSkillNameBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetSkillNameArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public int SkillInfoList(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSkillInfoListBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetSkillInfoListArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public long BuffList(int j)
	{
		int num = __p.__offset(24);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetBuffListBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(24, 8));
	}

	public long[] GetBuffListArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(24) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public long DamageList(int j)
	{
		int num = __p.__offset(26);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetDamageListBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(26, 8));
	}

	public long[] GetDamageListArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(26) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetEffectSkillPathBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetEffectSkillPathArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkillDescribeBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetSkillDescribeArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkillResumeBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetSkillResumeArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public int SkillTagList(int j)
	{
		int num = __p.__offset(38);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSkillTagListBytes()
	{
		return __p.__vector_as_span<int>(38, 4);
	}

	public int[] GetSkillTagListArray()
	{
		return __p.__vector_as_array<int>(38) ?? Array.Empty<int>();
	}

	public string SkillDetailNum(int j)
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string SkillResumeNum(int j)
	{
		int num = __p.__offset(42);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetMultiSkillDescribeBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetMultiSkillDescribeArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public string MultiSkillDetailNum(int j)
	{
		int num = __p.__offset(46);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetSkillVideoBytes()
	{
		return __p.__vector_as_span<byte>(50, 1);
	}

	public byte[] GetSkillVideoArray()
	{
		return __p.__vector_as_array<byte>(50) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkillVideoFemaleBytes()
	{
		return __p.__vector_as_span<byte>(52, 1);
	}

	public byte[] GetSkillVideoFemaleArray()
	{
		return __p.__vector_as_array<byte>(52) ?? Array.Empty<byte>();
	}

	public long[] BuffList()
	{
		return GetBuffListArray();
	}

	public IEnumerable<long> BuffListIter()
	{
		int length = BuffListLength;
		for (int i = 0; i < length; i++)
		{
			yield return BuffList(i);
		}
	}

	public long[] DamageList()
	{
		return GetDamageListArray();
	}

	public IEnumerable<long> DamageListIter()
	{
		int length = DamageListLength;
		for (int i = 0; i < length; i++)
		{
			yield return DamageList(i);
		}
	}

	public string[] MultiSkillDetailNum()
	{
		return MultiSkillDetailNumIter().ToArray();
	}

	public IEnumerable<string> MultiSkillDetailNumIter()
	{
		int length = MultiSkillDetailNumLength;
		for (int i = 0; i < length; i++)
		{
			string text = MultiSkillDetailNum(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] SkillDetailNum()
	{
		return SkillDetailNumIter().ToArray();
	}

	public IEnumerable<string> SkillDetailNumIter()
	{
		int length = SkillDetailNumLength;
		for (int i = 0; i < length; i++)
		{
			string text = SkillDetailNum(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] SkillInfoList()
	{
		return GetSkillInfoListArray();
	}

	public IEnumerable<int> SkillInfoListIter()
	{
		int length = SkillInfoListLength;
		for (int i = 0; i < length; i++)
		{
			yield return SkillInfoList(i);
		}
	}

	public string[] SkillResumeNum()
	{
		return SkillResumeNumIter().ToArray();
	}

	public IEnumerable<string> SkillResumeNumIter()
	{
		int length = SkillResumeNumLength;
		for (int i = 0; i < length; i++)
		{
			string text = SkillResumeNum(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] SkillTagList()
	{
		return GetSkillTagListArray();
	}

	public IEnumerable<int> SkillTagListIter()
	{
		int length = SkillTagListLength;
		for (int i = 0; i < length; i++)
		{
			yield return SkillTagList(i);
		}
	}
}

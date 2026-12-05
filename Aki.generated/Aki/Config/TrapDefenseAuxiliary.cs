using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct TrapDefenseAuxiliary : IFlatbufferObject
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

	public string Desc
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

	public int DescArgsLength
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

	public string DescDetail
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

	public int DescDetailArgsLength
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

	public int AuxiliaryType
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

	public int SimpleCombatSubtypeId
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

	public int InitBuffsLength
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

	public int Level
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

	public int Branch
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string BranchDesc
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

	public int BranchDescArgsLength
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

	public float CoolDown
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int UpgradeCost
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

	public int ConstructDefaultCost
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

	public int InitSkillsLength
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int InitProperty
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CDSkill
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CueIdsLength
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

	public int CDCueIdLength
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

	public int ReadyCueIdLength
	{
		get
		{
			int num = __p.__offset(44);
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

	public static TrapDefenseAuxiliary GetRootAsTrapDefenseAuxiliary(ByteBuffer _bb)
	{
		return GetRootAsTrapDefenseAuxiliary(_bb, default);
	}

	public static TrapDefenseAuxiliary GetRootAsTrapDefenseAuxiliary(ByteBuffer _bb, TrapDefenseAuxiliary obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TrapDefenseAuxiliary __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public string DescArgs(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetDescDetailBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetDescDetailArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public string DescDetailArgs(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int InitBuffs(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetInitBuffsBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetInitBuffsArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public Span<byte> GetBranchDescBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetBranchDescArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public string BranchDescArgs(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int InitSkills(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetInitSkillsBytes()
	{
		return __p.__vector_as_span<int>(34, 4);
	}

	public int[] GetInitSkillsArray()
	{
		return __p.__vector_as_array<int>(34) ?? Array.Empty<int>();
	}

	public int CueIds(int j)
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetCueIdsBytes()
	{
		return __p.__vector_as_span<int>(40, 4);
	}

	public int[] GetCueIdsArray()
	{
		return __p.__vector_as_array<int>(40) ?? Array.Empty<int>();
	}

	public int CDCueId(int j)
	{
		int num = __p.__offset(42);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetCDCueIdBytes()
	{
		return __p.__vector_as_span<int>(42, 4);
	}

	public int[] GetCDCueIdArray()
	{
		return __p.__vector_as_array<int>(42) ?? Array.Empty<int>();
	}

	public int ReadyCueId(int j)
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetReadyCueIdBytes()
	{
		return __p.__vector_as_span<int>(44, 4);
	}

	public int[] GetReadyCueIdArray()
	{
		return __p.__vector_as_array<int>(44) ?? Array.Empty<int>();
	}

	public string[] BranchDescArgs()
	{
		return BranchDescArgsIter().ToArray();
	}

	public IEnumerable<string> BranchDescArgsIter()
	{
		int length = BranchDescArgsLength;
		for (int i = 0; i < length; i++)
		{
			string text = BranchDescArgs(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] CDCueId()
	{
		return GetCDCueIdArray();
	}

	public IEnumerable<int> CDCueIdIter()
	{
		int length = CDCueIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return CDCueId(i);
		}
	}

	public int[] CueIds()
	{
		return GetCueIdsArray();
	}

	public IEnumerable<int> CueIdsIter()
	{
		int length = CueIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return CueIds(i);
		}
	}

	public string[] DescArgs()
	{
		return DescArgsIter().ToArray();
	}

	public IEnumerable<string> DescArgsIter()
	{
		int length = DescArgsLength;
		for (int i = 0; i < length; i++)
		{
			string text = DescArgs(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] DescDetailArgs()
	{
		return DescDetailArgsIter().ToArray();
	}

	public IEnumerable<string> DescDetailArgsIter()
	{
		int length = DescDetailArgsLength;
		for (int i = 0; i < length; i++)
		{
			string text = DescDetailArgs(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] InitBuffs()
	{
		return GetInitBuffsArray();
	}

	public IEnumerable<int> InitBuffsIter()
	{
		int length = InitBuffsLength;
		for (int i = 0; i < length; i++)
		{
			yield return InitBuffs(i);
		}
	}

	public int[] InitSkills()
	{
		return GetInitSkillsArray();
	}

	public IEnumerable<int> InitSkillsIter()
	{
		int length = InitSkillsLength;
		for (int i = 0; i < length; i++)
		{
			yield return InitSkills(i);
		}
	}

	public int[] ReadyCueId()
	{
		return GetReadyCueIdArray();
	}

	public IEnumerable<int> ReadyCueIdIter()
	{
		int length = ReadyCueIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return ReadyCueId(i);
		}
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct BossRushBuff : IFlatbufferObject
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

	public int BuffIdLength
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

	public int PassiveSkillLength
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

	public string Texture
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

	public string Name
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

	public int PopDescIdListLength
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

	public string BuffTitle
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BuffDesc
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int BuffDescParamLength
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

	public string Description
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

	public int DescriptionParamLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static BossRushBuff GetRootAsBossRushBuff(ByteBuffer _bb)
	{
		return GetRootAsBossRushBuff(_bb, default);
	}

	public static BossRushBuff GetRootAsBossRushBuff(ByteBuffer _bb, BossRushBuff obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public BossRushBuff __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public long BuffId(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0L;
		}
		return __p.bb.GetLong(__p.__vector(num) + j * 8);
	}

	public Span<long> GetBuffIdBytes()
	{
		return __p.__vector_as_span<long>(6, 8);
	}

	public long[] GetBuffIdArray()
	{
		return __p.__vector_as_array<long>(6) ?? Array.Empty<long>();
	}

	public long PassiveSkill(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0L;
		}
		return __p.bb.GetLong(__p.__vector(num) + j * 8);
	}

	public Span<long> GetPassiveSkillBytes()
	{
		return __p.__vector_as_span<long>(8, 8);
	}

	public long[] GetPassiveSkillArray()
	{
		return __p.__vector_as_array<long>(8) ?? Array.Empty<long>();
	}

	public Span<byte> GetTextureBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetTextureArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public int PopDescIdList(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPopDescIdListBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetPopDescIdListArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public Span<byte> GetBuffTitleBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetBuffTitleArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBuffDescBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetBuffDescArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public string BuffDescParam(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetDescriptionArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public string DescriptionParam(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] BuffDescParam()
	{
		return BuffDescParamIter().ToArray();
	}

	public IEnumerable<string> BuffDescParamIter()
	{
		int length = BuffDescParamLength;
		for (int i = 0; i < length; i++)
		{
			string text = BuffDescParam(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public long[] BuffId()
	{
		return GetBuffIdArray();
	}

	public IEnumerable<long> BuffIdIter()
	{
		int length = BuffIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return BuffId(i);
		}
	}

	public string[] DescriptionParam()
	{
		return DescriptionParamIter().ToArray();
	}

	public IEnumerable<string> DescriptionParamIter()
	{
		int length = DescriptionParamLength;
		for (int i = 0; i < length; i++)
		{
			string text = DescriptionParam(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public long[] PassiveSkill()
	{
		return GetPassiveSkillArray();
	}

	public IEnumerable<long> PassiveSkillIter()
	{
		int length = PassiveSkillLength;
		for (int i = 0; i < length; i++)
		{
			yield return PassiveSkill(i);
		}
	}

	public int[] PopDescIdList()
	{
		return GetPopDescIdListArray();
	}

	public IEnumerable<int> PopDescIdListIter()
	{
		int length = PopDescIdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return PopDescIdList(i);
		}
	}
}

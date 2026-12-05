using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct FightFormation : IFlatbufferObject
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

	public int LimitRoleLength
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

	public int LimitCountLength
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

	public int LitmitElementLength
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

	public string Content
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

	public int RecommendFormationLength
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

	public int TrialRoleLength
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

	public int AutoRoleLength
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

	public bool ChooseRole
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static FightFormation GetRootAsFightFormation(ByteBuffer _bb)
	{
		return GetRootAsFightFormation(_bb, default);
	}

	public static FightFormation GetRootAsFightFormation(ByteBuffer _bb, FightFormation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public FightFormation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int LimitRole(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLimitRoleBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetLimitRoleArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int LimitCount(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLimitCountBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetLimitCountArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int LitmitElement(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLitmitElementBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetLitmitElementArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public Span<byte> GetContentBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetContentArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public int RecommendFormation(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommendFormationBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetRecommendFormationArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public int TrialRole(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTrialRoleBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetTrialRoleArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public int AutoRole(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAutoRoleBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetAutoRoleArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public int[] AutoRole()
	{
		return GetAutoRoleArray();
	}

	public IEnumerable<int> AutoRoleIter()
	{
		int length = AutoRoleLength;
		for (int i = 0; i < length; i++)
		{
			yield return AutoRole(i);
		}
	}

	public int[] LimitCount()
	{
		return GetLimitCountArray();
	}

	public IEnumerable<int> LimitCountIter()
	{
		int length = LimitCountLength;
		for (int i = 0; i < length; i++)
		{
			yield return LimitCount(i);
		}
	}

	public int[] LimitRole()
	{
		return GetLimitRoleArray();
	}

	public IEnumerable<int> LimitRoleIter()
	{
		int length = LimitRoleLength;
		for (int i = 0; i < length; i++)
		{
			yield return LimitRole(i);
		}
	}

	public int[] LitmitElement()
	{
		return GetLitmitElementArray();
	}

	public IEnumerable<int> LitmitElementIter()
	{
		int length = LitmitElementLength;
		for (int i = 0; i < length; i++)
		{
			yield return LitmitElement(i);
		}
	}

	public int[] RecommendFormation()
	{
		return GetRecommendFormationArray();
	}

	public IEnumerable<int> RecommendFormationIter()
	{
		int length = RecommendFormationLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecommendFormation(i);
		}
	}

	public int[] TrialRole()
	{
		return GetTrialRoleArray();
	}

	public IEnumerable<int> TrialRoleIter()
	{
		int length = TrialRoleLength;
		for (int i = 0; i < length; i++)
		{
			yield return TrialRole(i);
		}
	}
}

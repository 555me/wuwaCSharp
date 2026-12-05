using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PhantomRecommend : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int RoleId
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

	public int PhantomPlanParamIdLength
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

	public int RecommendFetterGroupsLength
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

	public static PhantomRecommend GetRootAsPhantomRecommend(ByteBuffer _bb)
	{
		return GetRootAsPhantomRecommend(_bb, default);
	}

	public static PhantomRecommend GetRootAsPhantomRecommend(ByteBuffer _bb, PhantomRecommend obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PhantomRecommend __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int PhantomPlanParamId(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPhantomPlanParamIdBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetPhantomPlanParamIdArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int RecommendFetterGroups(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommendFetterGroupsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetRecommendFetterGroupsArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int[] PhantomPlanParamId()
	{
		return GetPhantomPlanParamIdArray();
	}

	public IEnumerable<int> PhantomPlanParamIdIter()
	{
		int length = PhantomPlanParamIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return PhantomPlanParamId(i);
		}
	}

	public int[] RecommendFetterGroups()
	{
		return GetRecommendFetterGroupsArray();
	}

	public IEnumerable<int> RecommendFetterGroupsIter()
	{
		int length = RecommendFetterGroupsLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecommendFetterGroups(i);
		}
	}
}

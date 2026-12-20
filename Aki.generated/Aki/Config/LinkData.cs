using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct LinkData : IFlatbufferObject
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

	public int BattleScoreId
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

	public int BattleScoreIdsLength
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

	public int BuffIdsInAccumulateLength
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

	public int BulletIdsInAccumulateLength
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

	public int BuffIdsInReadyLength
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

	public int BulletIdsInReadyLength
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

	public int BuffIdsInBrustLength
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

	public int BulletIdsInBrustLength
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

	public float BrustDuration
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int IsEnableOneRoleBurst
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

	public int OneRoleBurstTeammateId
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int HighLightButtonsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static LinkData GetRootAsLinkData(ByteBuffer _bb)
	{
		return GetRootAsLinkData(_bb, default);
	}

	public static LinkData GetRootAsLinkData(ByteBuffer _bb, LinkData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public LinkData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int BattleScoreIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBattleScoreIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetBattleScoreIdsArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public long BuffIdsInAccumulate(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0L;
		}
		return __p.bb.GetLong(__p.__vector(num) + j * 8);
	}

	public Span<long> GetBuffIdsInAccumulateBytes()
	{
		return __p.__vector_as_span<long>(10, 8);
	}

	public long[] GetBuffIdsInAccumulateArray()
	{
		return __p.__vector_as_array<long>(10) ?? Array.Empty<long>();
	}

	public long BulletIdsInAccumulate(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0L;
		}
		return __p.bb.GetLong(__p.__vector(num) + j * 8);
	}

	public Span<long> GetBulletIdsInAccumulateBytes()
	{
		return __p.__vector_as_span<long>(12, 8);
	}

	public long[] GetBulletIdsInAccumulateArray()
	{
		return __p.__vector_as_array<long>(12) ?? Array.Empty<long>();
	}

	public long BuffIdsInReady(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0L;
		}
		return __p.bb.GetLong(__p.__vector(num) + j * 8);
	}

	public Span<long> GetBuffIdsInReadyBytes()
	{
		return __p.__vector_as_span<long>(14, 8);
	}

	public long[] GetBuffIdsInReadyArray()
	{
		return __p.__vector_as_array<long>(14) ?? Array.Empty<long>();
	}

	public long BulletIdsInReady(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0L;
		}
		return __p.bb.GetLong(__p.__vector(num) + j * 8);
	}

	public Span<long> GetBulletIdsInReadyBytes()
	{
		return __p.__vector_as_span<long>(16, 8);
	}

	public long[] GetBulletIdsInReadyArray()
	{
		return __p.__vector_as_array<long>(16) ?? Array.Empty<long>();
	}

	public long BuffIdsInBrust(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0L;
		}
		return __p.bb.GetLong(__p.__vector(num) + j * 8);
	}

	public Span<long> GetBuffIdsInBrustBytes()
	{
		return __p.__vector_as_span<long>(18, 8);
	}

	public long[] GetBuffIdsInBrustArray()
	{
		return __p.__vector_as_array<long>(18) ?? Array.Empty<long>();
	}

	public long BulletIdsInBrust(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0L;
		}
		return __p.bb.GetLong(__p.__vector(num) + j * 8);
	}

	public Span<long> GetBulletIdsInBrustBytes()
	{
		return __p.__vector_as_span<long>(20, 8);
	}

	public long[] GetBulletIdsInBrustArray()
	{
		return __p.__vector_as_array<long>(20) ?? Array.Empty<long>();
	}

	public int HighLightButtons(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetHighLightButtonsBytes()
	{
		return __p.__vector_as_span<int>(28, 4);
	}

	public int[] GetHighLightButtonsArray()
	{
		return __p.__vector_as_array<int>(28) ?? Array.Empty<int>();
	}

	public int[] BattleScoreIds()
	{
		return GetBattleScoreIdsArray();
	}

	public IEnumerable<int> BattleScoreIdsIter()
	{
		int length = BattleScoreIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return BattleScoreIds(i);
		}
	}

	public long[] BuffIdsInAccumulate()
	{
		return GetBuffIdsInAccumulateArray();
	}

	public IEnumerable<long> BuffIdsInAccumulateIter()
	{
		int length = BuffIdsInAccumulateLength;
		for (int i = 0; i < length; i++)
		{
			yield return BuffIdsInAccumulate(i);
		}
	}

	public long[] BuffIdsInBrust()
	{
		return GetBuffIdsInBrustArray();
	}

	public IEnumerable<long> BuffIdsInBrustIter()
	{
		int length = BuffIdsInBrustLength;
		for (int i = 0; i < length; i++)
		{
			yield return BuffIdsInBrust(i);
		}
	}

	public long[] BuffIdsInReady()
	{
		return GetBuffIdsInReadyArray();
	}

	public IEnumerable<long> BuffIdsInReadyIter()
	{
		int length = BuffIdsInReadyLength;
		for (int i = 0; i < length; i++)
		{
			yield return BuffIdsInReady(i);
		}
	}

	public long[] BulletIdsInAccumulate()
	{
		return GetBulletIdsInAccumulateArray();
	}

	public IEnumerable<long> BulletIdsInAccumulateIter()
	{
		int length = BulletIdsInAccumulateLength;
		for (int i = 0; i < length; i++)
		{
			yield return BulletIdsInAccumulate(i);
		}
	}

	public long[] BulletIdsInBrust()
	{
		return GetBulletIdsInBrustArray();
	}

	public IEnumerable<long> BulletIdsInBrustIter()
	{
		int length = BulletIdsInBrustLength;
		for (int i = 0; i < length; i++)
		{
			yield return BulletIdsInBrust(i);
		}
	}

	public long[] BulletIdsInReady()
	{
		return GetBulletIdsInReadyArray();
	}

	public IEnumerable<long> BulletIdsInReadyIter()
	{
		int length = BulletIdsInReadyLength;
		for (int i = 0; i < length; i++)
		{
			yield return BulletIdsInReady(i);
		}
	}

	public int[] HighLightButtons()
	{
		return GetHighLightButtonsArray();
	}

	public IEnumerable<int> HighLightButtonsIter()
	{
		int length = HighLightButtonsLength;
		for (int i = 0; i < length; i++)
		{
			yield return HighLightButtons(i);
		}
	}
}

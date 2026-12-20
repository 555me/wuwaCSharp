using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MechaSyncLevels : IFlatbufferObject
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

	public int InstId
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

	public int PreLevelId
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

	public int TargetScore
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

	public int NormalWaveCount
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

	public string WarningDesc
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

	public int SyncBuffDescLength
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

	public int SyncBuffSimpleDescLength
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

	public int SyncBuffDescInLevelDetailLength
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

	public int DetailDescLength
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

	public int DetailSimpleDescLength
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

	public int DetailDescInLevelDetailLength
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

	public int LevelType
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

	public int TrialMechaIdsLength
	{
		get
		{
			int num = __p.__offset(32);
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

	public static MechaSyncLevels GetRootAsMechaSyncLevels(ByteBuffer _bb)
	{
		return GetRootAsMechaSyncLevels(_bb, default);
	}

	public static MechaSyncLevels GetRootAsMechaSyncLevels(ByteBuffer _bb, MechaSyncLevels obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MechaSyncLevels __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetWarningDescBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetWarningDescArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public string SyncBuffDesc(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string SyncBuffSimpleDesc(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string SyncBuffDescInLevelDetail(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string DetailDesc(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string DetailSimpleDesc(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string DetailDescInLevelDetail(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int TrialMechaIds(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTrialMechaIdsBytes()
	{
		return __p.__vector_as_span<int>(32, 4);
	}

	public int[] GetTrialMechaIdsArray()
	{
		return __p.__vector_as_array<int>(32) ?? Array.Empty<int>();
	}

	public string[] DetailDesc()
	{
		return DetailDescIter().ToArray();
	}

	public IEnumerable<string> DetailDescIter()
	{
		int length = DetailDescLength;
		for (int i = 0; i < length; i++)
		{
			string text = DetailDesc(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] DetailDescInLevelDetail()
	{
		return DetailDescInLevelDetailIter().ToArray();
	}

	public IEnumerable<string> DetailDescInLevelDetailIter()
	{
		int length = DetailDescInLevelDetailLength;
		for (int i = 0; i < length; i++)
		{
			string text = DetailDescInLevelDetail(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] DetailSimpleDesc()
	{
		return DetailSimpleDescIter().ToArray();
	}

	public IEnumerable<string> DetailSimpleDescIter()
	{
		int length = DetailSimpleDescLength;
		for (int i = 0; i < length; i++)
		{
			string text = DetailSimpleDesc(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] SyncBuffDesc()
	{
		return SyncBuffDescIter().ToArray();
	}

	public IEnumerable<string> SyncBuffDescIter()
	{
		int length = SyncBuffDescLength;
		for (int i = 0; i < length; i++)
		{
			string text = SyncBuffDesc(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] SyncBuffDescInLevelDetail()
	{
		return SyncBuffDescInLevelDetailIter().ToArray();
	}

	public IEnumerable<string> SyncBuffDescInLevelDetailIter()
	{
		int length = SyncBuffDescInLevelDetailLength;
		for (int i = 0; i < length; i++)
		{
			string text = SyncBuffDescInLevelDetail(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] SyncBuffSimpleDesc()
	{
		return SyncBuffSimpleDescIter().ToArray();
	}

	public IEnumerable<string> SyncBuffSimpleDescIter()
	{
		int length = SyncBuffSimpleDescLength;
		for (int i = 0; i < length; i++)
		{
			string text = SyncBuffSimpleDesc(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] TrialMechaIds()
	{
		return GetTrialMechaIdsArray();
	}

	public IEnumerable<int> TrialMechaIdsIter()
	{
		int length = TrialMechaIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return TrialMechaIds(i);
		}
	}
}

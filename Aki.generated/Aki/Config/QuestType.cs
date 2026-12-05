using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct QuestType : IFlatbufferObject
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

	public int MainId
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

	public string QuestTypeName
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

	public bool IsShowInQuestPanel
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string TypeColor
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

	public string TextColor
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

	public bool NeedRedDot
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int MapIdLength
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

	public int IsHide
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static QuestType GetRootAsQuestType(ByteBuffer _bb)
	{
		return GetRootAsQuestType(_bb, default);
	}

	public static QuestType GetRootAsQuestType(ByteBuffer _bb, QuestType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public QuestType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetQuestTypeNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetQuestTypeNameArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTypeColorBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetTypeColorArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTextColorBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetTextColorArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public int MapId(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMapIdBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetMapIdArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public int[] MapId()
	{
		return GetMapIdArray();
	}

	public IEnumerable<int> MapIdIter()
	{
		int length = MapIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return MapId(i);
		}
	}
}

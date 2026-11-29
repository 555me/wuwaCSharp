using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RogueResRoomPool : IFlatbufferObject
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

	public int BehaviorTree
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

	public string RoomsMusicState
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

	public int MonsterDescLength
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

	public int MonsterDescParamsLength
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

	public int MonsterFigLength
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

	public int EnvDescLength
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

	public int EnvFigLength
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

	public int EnvDescParamsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RogueResRoomPool GetRootAsRogueResRoomPool(ByteBuffer _bb)
	{
		return GetRootAsRogueResRoomPool(_bb, default);
	}

	public static RogueResRoomPool GetRootAsRogueResRoomPool(ByteBuffer _bb, RogueResRoomPool obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RogueResRoomPool __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetRoomsMusicStateBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetRoomsMusicStateArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public string MonsterDesc(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string MonsterDescParams(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string MonsterFig(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string EnvDesc(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string EnvFig(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string EnvDescParams(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] EnvDesc()
	{
		return EnvDescIter().ToArray();
	}

	public IEnumerable<string> EnvDescIter()
	{
		int length = EnvDescLength;
		for (int i = 0; i < length; i++)
		{
			string text = EnvDesc(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] EnvDescParams()
	{
		return EnvDescParamsIter().ToArray();
	}

	public IEnumerable<string> EnvDescParamsIter()
	{
		int length = EnvDescParamsLength;
		for (int i = 0; i < length; i++)
		{
			string text = EnvDescParams(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] EnvFig()
	{
		return EnvFigIter().ToArray();
	}

	public IEnumerable<string> EnvFigIter()
	{
		int length = EnvFigLength;
		for (int i = 0; i < length; i++)
		{
			string text = EnvFig(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] MonsterDesc()
	{
		return MonsterDescIter().ToArray();
	}

	public IEnumerable<string> MonsterDescIter()
	{
		int length = MonsterDescLength;
		for (int i = 0; i < length; i++)
		{
			string text = MonsterDesc(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] MonsterDescParams()
	{
		return MonsterDescParamsIter().ToArray();
	}

	public IEnumerable<string> MonsterDescParamsIter()
	{
		int length = MonsterDescParamsLength;
		for (int i = 0; i < length; i++)
		{
			string text = MonsterDescParams(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] MonsterFig()
	{
		return MonsterFigIter().ToArray();
	}

	public IEnumerable<string> MonsterFigIter()
	{
		int length = MonsterFigLength;
		for (int i = 0; i < length; i++)
		{
			string text = MonsterFig(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}

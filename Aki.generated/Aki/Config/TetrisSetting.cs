using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct TetrisSetting : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Key
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int BasicScoreLength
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

	public int ComboAddationLength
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

	public int AllClear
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

	public int BombScoreLength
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

	public float RotationLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static TetrisSetting GetRootAsTetrisSetting(ByteBuffer _bb)
	{
		return GetRootAsTetrisSetting(_bb, default);
	}

	public static TetrisSetting GetRootAsTetrisSetting(ByteBuffer _bb, TetrisSetting obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TetrisSetting __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetKeyBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetKeyArray()
	{
		return __p.__vector_as_array<byte>(4) ?? Array.Empty<byte>();
	}

	public int BasicScore(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBasicScoreBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetBasicScoreArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int ComboAddation(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetComboAddationBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetComboAddationArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int BombScore(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBombScoreBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetBombScoreArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public int[] BasicScore()
	{
		return GetBasicScoreArray();
	}

	public IEnumerable<int> BasicScoreIter()
	{
		int length = BasicScoreLength;
		for (int i = 0; i < length; i++)
		{
			yield return BasicScore(i);
		}
	}

	public int[] BombScore()
	{
		return GetBombScoreArray();
	}

	public IEnumerable<int> BombScoreIter()
	{
		int length = BombScoreLength;
		for (int i = 0; i < length; i++)
		{
			yield return BombScore(i);
		}
	}

	public int[] ComboAddation()
	{
		return GetComboAddationArray();
	}

	public IEnumerable<int> ComboAddationIter()
	{
		int length = ComboAddationLength;
		for (int i = 0; i < length; i++)
		{
			yield return ComboAddation(i);
		}
	}
}

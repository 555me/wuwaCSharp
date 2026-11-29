using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct EmotionBubbleMonsterConfig : IFlatbufferObject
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

	public string MonsterBp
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

	public int StateTagListLength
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

	public string EmotionName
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

	public string AttachPoint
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

	public int OffsetLength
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

	public string Remark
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static EmotionBubbleMonsterConfig GetRootAsEmotionBubbleMonsterConfig(ByteBuffer _bb)
	{
		return GetRootAsEmotionBubbleMonsterConfig(_bb, default);
	}

	public static EmotionBubbleMonsterConfig GetRootAsEmotionBubbleMonsterConfig(ByteBuffer _bb, EmotionBubbleMonsterConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public EmotionBubbleMonsterConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMonsterBpBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMonsterBpArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public string StateTagList(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetEmotionNameBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetEmotionNameArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAttachPointBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetAttachPointArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public float Offset(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetOffsetBytes()
	{
		return __p.__vector_as_span<float>(14, 4);
	}

	public float[] GetOffsetArray()
	{
		return __p.__vector_as_array<float>(14) ?? Array.Empty<float>();
	}

	public Span<byte> GetRemarkBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetRemarkArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public float[] Offset()
	{
		return GetOffsetArray();
	}

	public IEnumerable<float> OffsetIter()
	{
		int length = OffsetLength;
		for (int i = 0; i < length; i++)
		{
			yield return Offset(i);
		}
	}

	public string[] StateTagList()
	{
		return StateTagListIter().ToArray();
	}

	public IEnumerable<string> StateTagListIter()
	{
		int length = StateTagListLength;
		for (int i = 0; i < length; i++)
		{
			string text = StateTagList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}

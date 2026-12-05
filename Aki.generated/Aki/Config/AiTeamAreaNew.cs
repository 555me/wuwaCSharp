using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct AiTeamAreaNew : IFlatbufferObject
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

	public int MaxCharacter
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public FloatRange? ReactionTime
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(FloatRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int CharTypesLength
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

	public float AreaAngle
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 75f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public FloatRange? AreaDistance
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(FloatRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int AttackWeightId
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static AiTeamAreaNew GetRootAsAiTeamAreaNew(ByteBuffer _bb)
	{
		return GetRootAsAiTeamAreaNew(_bb, default);
	}

	public static AiTeamAreaNew GetRootAsAiTeamAreaNew(ByteBuffer _bb, AiTeamAreaNew obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public AiTeamAreaNew __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public float CharTypes(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetCharTypesBytes()
	{
		return __p.__vector_as_span<float>(10, 4);
	}

	public float[] GetCharTypesArray()
	{
		return __p.__vector_as_array<float>(10) ?? Array.Empty<float>();
	}

	public float[] CharTypes()
	{
		return GetCharTypesArray();
	}

	public IEnumerable<float> CharTypesIter()
	{
		int length = CharTypesLength;
		for (int i = 0; i < length; i++)
		{
			yield return CharTypes(i);
		}
	}
}

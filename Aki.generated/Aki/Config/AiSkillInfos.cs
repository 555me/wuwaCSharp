using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct AiSkillInfos : IFlatbufferObject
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

	public int SkillWeight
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

	public int SkillPreconditionId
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

	public string SkillId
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

	public FloatRange? SkillCdRange
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(FloatRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int SkillType
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return -1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static AiSkillInfos GetRootAsAiSkillInfos(ByteBuffer _bb)
	{
		return GetRootAsAiSkillInfos(_bb, default);
	}

	public static AiSkillInfos GetRootAsAiSkillInfos(ByteBuffer _bb, AiSkillInfos obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public AiSkillInfos __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSkillIdBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetSkillIdArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}
}

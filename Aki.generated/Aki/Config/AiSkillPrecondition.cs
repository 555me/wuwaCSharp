using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct AiSkillPrecondition : IFlatbufferObject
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

	public FloatRange? DistanceRange
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(FloatRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public FloatRange? AngleRange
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

	public FloatRange? TargetAngleRange
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(FloatRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public FloatRange? HeightRange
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

	public string NeedTag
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

	public bool NeedTarget
	{
		get
		{
			int num = __p.__offset(16);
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

	public static AiSkillPrecondition GetRootAsAiSkillPrecondition(ByteBuffer _bb)
	{
		return GetRootAsAiSkillPrecondition(_bb, default);
	}

	public static AiSkillPrecondition GetRootAsAiSkillPrecondition(ByteBuffer _bb, AiSkillPrecondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public AiSkillPrecondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNeedTagBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetNeedTagArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}
}

using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct AvgSolarSchoolRoleAnimation : IFlatbufferObject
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

	public int AvgTalkerId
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

	public string AnimationName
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

	public string BodyAnimation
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

	public string MouthAnimation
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

	public string MouthOpenSmallAnimation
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

	public string MouthOpenLargeAnimation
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

	public string EyeAnimation
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BlinkAnimation
	{
		get
		{
			int num = __p.__offset(20);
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

	public static AvgSolarSchoolRoleAnimation GetRootAsAvgSolarSchoolRoleAnimation(ByteBuffer _bb)
	{
		return GetRootAsAvgSolarSchoolRoleAnimation(_bb, default);
	}

	public static AvgSolarSchoolRoleAnimation GetRootAsAvgSolarSchoolRoleAnimation(ByteBuffer _bb, AvgSolarSchoolRoleAnimation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public AvgSolarSchoolRoleAnimation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetAnimationNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetAnimationNameArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBodyAnimationBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetBodyAnimationArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMouthAnimationBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetMouthAnimationArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMouthOpenSmallAnimationBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetMouthOpenSmallAnimationArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMouthOpenLargeAnimationBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetMouthOpenLargeAnimationArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetEyeAnimationBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetEyeAnimationArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBlinkAnimationBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetBlinkAnimationArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}
}

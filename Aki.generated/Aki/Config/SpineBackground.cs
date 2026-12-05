using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SpineBackground : IFlatbufferObject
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

	public string Remark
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

	public string UiPrefabId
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

	public string AnimationName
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

	public string UiPrefabIdMaleVariant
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

	public string AnimationNameMaleVariant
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static SpineBackground GetRootAsSpineBackground(ByteBuffer _bb)
	{
		return GetRootAsSpineBackground(_bb, default);
	}

	public static SpineBackground GetRootAsSpineBackground(ByteBuffer _bb, SpineBackground obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SpineBackground __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetRemarkBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetRemarkArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUiPrefabIdBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetUiPrefabIdArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAnimationNameBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetAnimationNameArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUiPrefabIdMaleVariantBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetUiPrefabIdMaleVariantArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAnimationNameMaleVariantBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetAnimationNameMaleVariantArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}
}

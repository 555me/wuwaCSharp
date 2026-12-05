using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ExternalSourceSetting : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Id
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

	public string AudioEventPath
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

	public string ExternalSrcName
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

	public string SubtitleEvent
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

	public string SubtitleSrc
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

	public string BubbleEvent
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

	public string BubbleSrc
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

	public static ExternalSourceSetting GetRootAsExternalSourceSetting(ByteBuffer _bb)
	{
		return GetRootAsExternalSourceSetting(_bb, default);
	}

	public static ExternalSourceSetting GetRootAsExternalSourceSetting(ByteBuffer _bb, ExternalSourceSetting obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ExternalSourceSetting __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetIdBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetIdArray()
	{
		return __p.__vector_as_array<byte>(4) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAudioEventPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetAudioEventPathArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetExternalSrcNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetExternalSrcNameArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSubtitleEventBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetSubtitleEventArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSubtitleSrcBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetSubtitleSrcArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBubbleEventBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetBubbleEventArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBubbleSrcBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetBubbleSrcArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}
}

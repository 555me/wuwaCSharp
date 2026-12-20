using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct H5JumpActivity : IFlatbufferObject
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

	public string CNRootUrl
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

	public string OverseaRootUrl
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

	public bool WebViewTransparent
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

	public string BgPath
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static H5JumpActivity GetRootAsH5JumpActivity(ByteBuffer _bb)
	{
		return GetRootAsH5JumpActivity(_bb, default);
	}

	public static H5JumpActivity GetRootAsH5JumpActivity(ByteBuffer _bb, H5JumpActivity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public H5JumpActivity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCNRootUrlBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetCNRootUrlArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetOverseaRootUrlBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetOverseaRootUrlArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgPathBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetBgPathArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}
}

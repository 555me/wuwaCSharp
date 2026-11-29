using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ExploreRewardDisplay : IFlatbufferObject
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

	public string Title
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

	public string TitleHexColor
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

	public string TitleIconPath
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

	public string TitleIconHexColor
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

	public bool IsRecordVisible
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsItemVisible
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

	public bool IsExploreProgressVisible
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string ExploreBarTipsTextId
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

	public bool IsDescription
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string Description
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsSuccess
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string AudioId
	{
		get
		{
			int num = __p.__offset(28);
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

	public static ExploreRewardDisplay GetRootAsExploreRewardDisplay(ByteBuffer _bb)
	{
		return GetRootAsExploreRewardDisplay(_bb, default);
	}

	public static ExploreRewardDisplay GetRootAsExploreRewardDisplay(ByteBuffer _bb, ExploreRewardDisplay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ExploreRewardDisplay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTitleBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTitleArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTitleHexColorBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTitleHexColorArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTitleIconPathBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetTitleIconPathArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTitleIconHexColorBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetTitleIconHexColorArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetExploreBarTipsTextIdBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetExploreBarTipsTextIdArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetDescriptionArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAudioIdBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetAudioIdArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}
}

using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RacingBetsOrgan : IFlatbufferObject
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

	public string Name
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

	public string Description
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

	public string ActivateDesc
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

	public string IconPath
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

	public string DefaultSceneEffectPath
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

	public string DynamicSceneEffectPath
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

	public string ActiveSceneEffectPath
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RacingBetsOrgan GetRootAsRacingBetsOrgan(ByteBuffer _bb)
	{
		return GetRootAsRacingBetsOrgan(_bb, default);
	}

	public static RacingBetsOrgan GetRootAsRacingBetsOrgan(ByteBuffer _bb, RacingBetsOrgan obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RacingBetsOrgan __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetDescriptionArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetActivateDescBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetActivateDescArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconPathBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetIconPathArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDefaultSceneEffectPathBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetDefaultSceneEffectPathArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDynamicSceneEffectPathBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetDynamicSceneEffectPathArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetActiveSceneEffectPathBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetActiveSceneEffectPathArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}
}

using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct TotalTopUpRoleViewConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ItemId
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

	public string SpinePrefabResource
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

	public string TexturePath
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

	public string RoleBackgroundPath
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static TotalTopUpRoleViewConfig GetRootAsTotalTopUpRoleViewConfig(ByteBuffer _bb)
	{
		return GetRootAsTotalTopUpRoleViewConfig(_bb, default);
	}

	public static TotalTopUpRoleViewConfig GetRootAsTotalTopUpRoleViewConfig(ByteBuffer _bb, TotalTopUpRoleViewConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TotalTopUpRoleViewConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSpinePrefabResourceBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSpinePrefabResourceArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTexturePathBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTexturePathArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleBackgroundPathBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetRoleBackgroundPathArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}
}

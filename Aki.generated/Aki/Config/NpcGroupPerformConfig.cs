using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct NpcGroupPerformConfig : IFlatbufferObject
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

	public string PerformMark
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

	public int PerformType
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

	public int RoleId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string NpcType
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

	public string RoleMontage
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

	public string MaleVariantMontage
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

	public string NpcAbp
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

	public int NpcAbpMontageId
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string NpcMontage
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int RelativeOffsetLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public float RelativeZRotation
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 180f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static NpcGroupPerformConfig GetRootAsNpcGroupPerformConfig(ByteBuffer _bb)
	{
		return GetRootAsNpcGroupPerformConfig(_bb, default);
	}

	public static NpcGroupPerformConfig GetRootAsNpcGroupPerformConfig(ByteBuffer _bb, NpcGroupPerformConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public NpcGroupPerformConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPerformMarkBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetPerformMarkArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNpcTypeBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetNpcTypeArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleMontageBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetRoleMontageArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMaleVariantMontageBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetMaleVariantMontageArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNpcAbpBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetNpcAbpArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNpcMontageBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetNpcMontageArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public float RelativeOffset(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetRelativeOffsetBytes()
	{
		return __p.__vector_as_span<float>(24, 4);
	}

	public float[] GetRelativeOffsetArray()
	{
		return __p.__vector_as_array<float>(24) ?? Array.Empty<float>();
	}

	public float[] RelativeOffset()
	{
		return GetRelativeOffsetArray();
	}

	public IEnumerable<float> RelativeOffsetIter()
	{
		int length = RelativeOffsetLength;
		for (int i = 0; i < length; i++)
		{
			yield return RelativeOffset(i);
		}
	}
}

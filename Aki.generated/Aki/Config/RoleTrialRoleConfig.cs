using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RoleTrialRoleConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int RoleId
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

	public string RoleStand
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

	public string RoleStand2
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

	public string RoleIcon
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

	public int UiConfigId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string Introduction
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

	public string FormationSpineSkeletonData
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

	public string FormationSpineAtlas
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

	public int SpineParamLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RoleTrialRoleConfig GetRootAsRoleTrialRoleConfig(ByteBuffer _bb)
	{
		return GetRootAsRoleTrialRoleConfig(_bb, default);
	}

	public static RoleTrialRoleConfig GetRootAsRoleTrialRoleConfig(ByteBuffer _bb, RoleTrialRoleConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RoleTrialRoleConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetRoleStandBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetRoleStandArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleStand2Bytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetRoleStand2Array()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleIconBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetRoleIconArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIntroductionBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetIntroductionArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFormationSpineSkeletonDataBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetFormationSpineSkeletonDataArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFormationSpineAtlasBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetFormationSpineAtlasArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public float SpineParam(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetSpineParamBytes()
	{
		return __p.__vector_as_span<float>(20, 4);
	}

	public float[] GetSpineParamArray()
	{
		return __p.__vector_as_array<float>(20) ?? Array.Empty<float>();
	}

	public float[] SpineParam()
	{
		return GetSpineParamArray();
	}

	public IEnumerable<float> SpineParamIter()
	{
		int length = SpineParamLength;
		for (int i = 0; i < length; i++)
		{
			yield return SpineParam(i);
		}
	}
}

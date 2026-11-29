using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct EntityGravityConfig : IFlatbufferObject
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

	public int MapId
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

	public int EntityId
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

	public int GravityDirectionLength
	{
		get
		{
			int num = __p.__offset(10);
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

	public static EntityGravityConfig GetRootAsEntityGravityConfig(ByteBuffer _bb)
	{
		return GetRootAsEntityGravityConfig(_bb, default);
	}

	public static EntityGravityConfig GetRootAsEntityGravityConfig(ByteBuffer _bb, EntityGravityConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public EntityGravityConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public float GravityDirection(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetGravityDirectionBytes()
	{
		return __p.__vector_as_span<float>(10, 4);
	}

	public float[] GetGravityDirectionArray()
	{
		return __p.__vector_as_array<float>(10) ?? Array.Empty<float>();
	}

	public float[] GravityDirection()
	{
		return GetGravityDirectionArray();
	}

	public IEnumerable<float> GravityDirectionIter()
	{
		int length = GravityDirectionLength;
		for (int i = 0; i < length; i++)
		{
			yield return GravityDirection(i);
		}
	}
}

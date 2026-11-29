using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RoleTeachingTab : IFlatbufferObject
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

	public int ConditionGroupId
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

	public int SortNumber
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

	public int DungeonDetectionIdsLength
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

	public string PortraitPath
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

	public int PortraitOffsetLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public float PortraitScale
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0.55f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RoleTeachingTab GetRootAsRoleTeachingTab(ByteBuffer _bb)
	{
		return GetRootAsRoleTeachingTab(_bb, default);
	}

	public static RoleTeachingTab GetRootAsRoleTeachingTab(ByteBuffer _bb, RoleTeachingTab obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RoleTeachingTab __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int DungeonDetectionIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDungeonDetectionIdsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetDungeonDetectionIdsArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public Span<byte> GetPortraitPathBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetPortraitPathArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public float PortraitOffset(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetPortraitOffsetBytes()
	{
		return __p.__vector_as_span<float>(14, 4);
	}

	public float[] GetPortraitOffsetArray()
	{
		return __p.__vector_as_array<float>(14) ?? Array.Empty<float>();
	}

	public int[] DungeonDetectionIds()
	{
		return GetDungeonDetectionIdsArray();
	}

	public IEnumerable<int> DungeonDetectionIdsIter()
	{
		int length = DungeonDetectionIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return DungeonDetectionIds(i);
		}
	}

	public float[] PortraitOffset()
	{
		return GetPortraitOffsetArray();
	}

	public IEnumerable<float> PortraitOffsetIter()
	{
		int length = PortraitOffsetLength;
		for (int i = 0; i < length; i++)
		{
			yield return PortraitOffset(i);
		}
	}
}

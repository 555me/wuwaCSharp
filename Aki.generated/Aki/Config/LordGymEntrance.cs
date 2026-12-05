using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct LordGymEntrance : IFlatbufferObject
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

	public int MarkId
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

	public int LordGymListLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string EntranceTitle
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

	public string EntranceDescription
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

	public int MeshId
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ZoomLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int LocationLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RotatorLength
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

	public string LordChangeMaterialController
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

	public string LordStartMaterialController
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

	public string LordIdleMaterialController
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsGroup
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string LordUISceneEffect
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string StandAnim
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsDebug
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static LordGymEntrance GetRootAsLordGymEntrance(ByteBuffer _bb)
	{
		return GetRootAsLordGymEntrance(_bb, default);
	}

	public static LordGymEntrance GetRootAsLordGymEntrance(ByteBuffer _bb, LordGymEntrance obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public LordGymEntrance __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int LordGymList(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLordGymListBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetLordGymListArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public Span<byte> GetEntranceTitleBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetEntranceTitleArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetEntranceDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetEntranceDescriptionArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public float Zoom(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetZoomBytes()
	{
		return __p.__vector_as_span<float>(16, 4);
	}

	public float[] GetZoomArray()
	{
		return __p.__vector_as_array<float>(16) ?? Array.Empty<float>();
	}

	public float Location(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetLocationBytes()
	{
		return __p.__vector_as_span<float>(18, 4);
	}

	public float[] GetLocationArray()
	{
		return __p.__vector_as_array<float>(18) ?? Array.Empty<float>();
	}

	public float Rotator(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetRotatorBytes()
	{
		return __p.__vector_as_span<float>(20, 4);
	}

	public float[] GetRotatorArray()
	{
		return __p.__vector_as_array<float>(20) ?? Array.Empty<float>();
	}

	public Span<byte> GetLordChangeMaterialControllerBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetLordChangeMaterialControllerArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLordStartMaterialControllerBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetLordStartMaterialControllerArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLordIdleMaterialControllerBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetLordIdleMaterialControllerArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLordUISceneEffectBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetLordUISceneEffectArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetStandAnimBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetStandAnimArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public float[] Location()
	{
		return GetLocationArray();
	}

	public IEnumerable<float> LocationIter()
	{
		int length = LocationLength;
		for (int i = 0; i < length; i++)
		{
			yield return Location(i);
		}
	}

	public int[] LordGymList()
	{
		return GetLordGymListArray();
	}

	public IEnumerable<int> LordGymListIter()
	{
		int length = LordGymListLength;
		for (int i = 0; i < length; i++)
		{
			yield return LordGymList(i);
		}
	}

	public float[] Rotator()
	{
		return GetRotatorArray();
	}

	public IEnumerable<float> RotatorIter()
	{
		int length = RotatorLength;
		for (int i = 0; i < length; i++)
		{
			yield return Rotator(i);
		}
	}

	public float[] Zoom()
	{
		return GetZoomArray();
	}

	public IEnumerable<float> ZoomIter()
	{
		int length = ZoomLength;
		for (int i = 0; i < length; i++)
		{
			yield return Zoom(i);
		}
	}
}

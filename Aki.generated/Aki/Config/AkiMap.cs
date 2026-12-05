using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct AkiMap : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MapId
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

	public string MapName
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

	public int FatherMap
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

	public int GroupMark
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

	public int Floor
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

	public string SwitchCondition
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

	public string MapPic3d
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

	public string MapPic2d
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

	public int BigMapDefaultScale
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

	public int BigMapMinScale
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BigMapMaxScale
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int LittleMapDefaultScale
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string LimitContent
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

	public bool IsGravityMap
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsNeedCustomizedThumbnail
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int SafeAreaOffsetLength
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ShowMode
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int FogFullUnlockDungeonListLength
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ExtraMapScale
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static AkiMap GetRootAsAkiMap(ByteBuffer _bb)
	{
		return GetRootAsAkiMap(_bb, default);
	}

	public static AkiMap GetRootAsAkiMap(ByteBuffer _bb, AkiMap obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public AkiMap __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMapNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMapNameArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSwitchConditionBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetSwitchConditionArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMapPic3dBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetMapPic3dArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMapPic2dBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetMapPic2dArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLimitContentBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetLimitContentArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public int SafeAreaOffset(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSafeAreaOffsetBytes()
	{
		return __p.__vector_as_span<int>(34, 4);
	}

	public int[] GetSafeAreaOffsetArray()
	{
		return __p.__vector_as_array<int>(34) ?? Array.Empty<int>();
	}

	public int FogFullUnlockDungeonList(int j)
	{
		int num = __p.__offset(38);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFogFullUnlockDungeonListBytes()
	{
		return __p.__vector_as_span<int>(38, 4);
	}

	public int[] GetFogFullUnlockDungeonListArray()
	{
		return __p.__vector_as_array<int>(38) ?? Array.Empty<int>();
	}

	public int[] FogFullUnlockDungeonList()
	{
		return GetFogFullUnlockDungeonListArray();
	}

	public IEnumerable<int> FogFullUnlockDungeonListIter()
	{
		int length = FogFullUnlockDungeonListLength;
		for (int i = 0; i < length; i++)
		{
			yield return FogFullUnlockDungeonList(i);
		}
	}

	public int[] SafeAreaOffset()
	{
		return GetSafeAreaOffsetArray();
	}

	public IEnumerable<int> SafeAreaOffsetIter()
	{
		int length = SafeAreaOffsetLength;
		for (int i = 0; i < length; i++)
		{
			yield return SafeAreaOffset(i);
		}
	}
}

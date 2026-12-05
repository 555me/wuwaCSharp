using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PhantomItem : IFlatbufferObject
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

	public int MonsterId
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

	public int ParentMonsterId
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

	public string MonsterName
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

	public int ElementTypeLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public PhantomPropRandom? MainProp
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(PhantomPropRandom).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int LevelUpGroupId
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SkillId
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CalabashBuffsLength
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

	public int Rarity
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

	public int MeshId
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

	public int ZoomLength
	{
		get
		{
			int num = __p.__offset(26);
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
			int num = __p.__offset(28);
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
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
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

	public string TypeDescription
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AttributesDescription
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Icon
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string IconBig
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string IconMiddle
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string IconSmall
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Mesh
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int QualityId
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MaxCapcity
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return 999999999;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ItemAccessLength
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ObtainedShow
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string ObtainedShowDescription
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int NumLimit
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool ShowInBag
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int SortIndex
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string SkillIcon
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool Destructible
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int RedDotDisableRule
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int FetterGroupLength
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PhantomType
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static PhantomItem GetRootAsPhantomItem(ByteBuffer _bb)
	{
		return GetRootAsPhantomItem(_bb, default);
	}

	public static PhantomItem GetRootAsPhantomItem(ByteBuffer _bb, PhantomItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PhantomItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMonsterNameBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetMonsterNameArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public int ElementType(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetElementTypeBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetElementTypeArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public long CalabashBuffs(int j)
	{
		int num = __p.__offset(20);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetCalabashBuffsBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(20, 8));
	}

	public long[] GetCalabashBuffsArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(20) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public float Zoom(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetZoomBytes()
	{
		return __p.__vector_as_span<float>(26, 4);
	}

	public float[] GetZoomArray()
	{
		return __p.__vector_as_array<float>(26) ?? Array.Empty<float>();
	}

	public float Location(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetLocationBytes()
	{
		return __p.__vector_as_span<float>(28, 4);
	}

	public float[] GetLocationArray()
	{
		return __p.__vector_as_array<float>(28) ?? Array.Empty<float>();
	}

	public float Rotator(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetRotatorBytes()
	{
		return __p.__vector_as_span<float>(30, 4);
	}

	public float[] GetRotatorArray()
	{
		return __p.__vector_as_array<float>(30) ?? Array.Empty<float>();
	}

	public Span<byte> GetStandAnimBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetStandAnimArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTypeDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetTypeDescriptionArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAttributesDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetAttributesDescriptionArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBigBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetIconBigArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconMiddleBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetIconMiddleArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconSmallBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetIconSmallArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMeshBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetMeshArray()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}

	public int ItemAccess(int j)
	{
		int num = __p.__offset(52);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetItemAccessBytes()
	{
		return __p.__vector_as_span<int>(52, 4);
	}

	public int[] GetItemAccessArray()
	{
		return __p.__vector_as_array<int>(52) ?? Array.Empty<int>();
	}

	public Span<byte> GetObtainedShowDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(56, 1);
	}

	public byte[] GetObtainedShowDescriptionArray()
	{
		return __p.__vector_as_array<byte>(56) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkillIconBytes()
	{
		return __p.__vector_as_span<byte>(64, 1);
	}

	public byte[] GetSkillIconArray()
	{
		return __p.__vector_as_array<byte>(64) ?? Array.Empty<byte>();
	}

	public int FetterGroup(int j)
	{
		int num = __p.__offset(70);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFetterGroupBytes()
	{
		return __p.__vector_as_span<int>(70, 4);
	}

	public int[] GetFetterGroupArray()
	{
		return __p.__vector_as_array<int>(70) ?? Array.Empty<int>();
	}

	public long[] CalabashBuffs()
	{
		return GetCalabashBuffsArray();
	}

	public IEnumerable<long> CalabashBuffsIter()
	{
		int length = CalabashBuffsLength;
		for (int i = 0; i < length; i++)
		{
			yield return CalabashBuffs(i);
		}
	}

	public int[] ElementType()
	{
		return GetElementTypeArray();
	}

	public IEnumerable<int> ElementTypeIter()
	{
		int length = ElementTypeLength;
		for (int i = 0; i < length; i++)
		{
			yield return ElementType(i);
		}
	}

	public int[] FetterGroup()
	{
		return GetFetterGroupArray();
	}

	public IEnumerable<int> FetterGroupIter()
	{
		int length = FetterGroupLength;
		for (int i = 0; i < length; i++)
		{
			yield return FetterGroup(i);
		}
	}

	public int[] ItemAccess()
	{
		return GetItemAccessArray();
	}

	public IEnumerable<int> ItemAccessIter()
	{
		int length = ItemAccessLength;
		for (int i = 0; i < length; i++)
		{
			yield return ItemAccess(i);
		}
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

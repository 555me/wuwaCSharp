using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct WeaponSkin : IFlatbufferObject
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

	public bool IsShow
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int WeaponSkinType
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

	public string Name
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

	public bool HideInSkinView
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int QualityId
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

	public int ModelId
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

	public int TransformId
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

	public int ModelsLength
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

	public int ModelsIndexLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int EffectLength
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

	public int StandAnimLength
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

	public string TypeDescription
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

	public string AttributesDescription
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

	public string BgDescription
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

	public string CardIconPath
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

	public string IconBig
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

	public string IconMiddle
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

	public string IconSmall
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

	public string Mesh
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

	public int MaxCapcity
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 99;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ItemAccessLength
	{
		get
		{
			int num = __p.__offset(48);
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
			int num = __p.__offset(50);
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
			int num = __p.__offset(52);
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
			int num = __p.__offset(54);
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
			int num = __p.__offset(56);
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
			int num = __p.__offset(58);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float HiddenTime
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return 10f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool Destructible
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int RedDotDisableRule
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int HandBookTrialId
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return 21110501;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static WeaponSkin GetRootAsWeaponSkin(ByteBuffer _bb)
	{
		return GetRootAsWeaponSkin(_bb, default);
	}

	public static WeaponSkin GetRootAsWeaponSkin(ByteBuffer _bb, WeaponSkin obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public WeaponSkin __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public int Models(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetModelsBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetModelsArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public int ModelsIndex(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetModelsIndexBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetModelsIndexArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public long Effect(int j)
	{
		int num = __p.__offset(24);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetEffectBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(24, 8));
	}

	public long[] GetEffectArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(24) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public string StandAnim(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetTypeDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetTypeDescriptionArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAttributesDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetAttributesDescriptionArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetBgDescriptionArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetCardIconPathBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetCardIconPathArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBigBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetIconBigArray()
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

	public Span<byte> GetIconMiddleBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetIconMiddleArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconSmallBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetIconSmallArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMeshBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetMeshArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public int ItemAccess(int j)
	{
		int num = __p.__offset(48);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetItemAccessBytes()
	{
		return __p.__vector_as_span<int>(48, 4);
	}

	public int[] GetItemAccessArray()
	{
		return __p.__vector_as_array<int>(48) ?? Array.Empty<int>();
	}

	public Span<byte> GetObtainedShowDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(52, 1);
	}

	public byte[] GetObtainedShowDescriptionArray()
	{
		return __p.__vector_as_array<byte>(52) ?? Array.Empty<byte>();
	}

	public long[] Effect()
	{
		return GetEffectArray();
	}

	public IEnumerable<long> EffectIter()
	{
		int length = EffectLength;
		for (int i = 0; i < length; i++)
		{
			yield return Effect(i);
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

	public int[] Models()
	{
		return GetModelsArray();
	}

	public IEnumerable<int> ModelsIter()
	{
		int length = ModelsLength;
		for (int i = 0; i < length; i++)
		{
			yield return Models(i);
		}
	}

	public int[] ModelsIndex()
	{
		return GetModelsIndexArray();
	}

	public IEnumerable<int> ModelsIndexIter()
	{
		int length = ModelsIndexLength;
		for (int i = 0; i < length; i++)
		{
			yield return ModelsIndex(i);
		}
	}

	public string[] StandAnim()
	{
		return StandAnimIter().ToArray();
	}

	public IEnumerable<string> StandAnimIter()
	{
		int length = StandAnimLength;
		for (int i = 0; i < length; i++)
		{
			string text = StandAnim(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct WeaponVisibleConfig : IFlatbufferObject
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

	public int BaseTypeLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int VisibleTagsLength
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

	public int HiddenTagsLength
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

	public static WeaponVisibleConfig GetRootAsWeaponVisibleConfig(ByteBuffer _bb)
	{
		return GetRootAsWeaponVisibleConfig(_bb, default);
	}

	public static WeaponVisibleConfig GetRootAsWeaponVisibleConfig(ByteBuffer _bb, WeaponVisibleConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public WeaponVisibleConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int BaseType(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBaseTypeBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetBaseTypeArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public string VisibleTags(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string HiddenTags(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int[] BaseType()
	{
		return GetBaseTypeArray();
	}

	public IEnumerable<int> BaseTypeIter()
	{
		int length = BaseTypeLength;
		for (int i = 0; i < length; i++)
		{
			yield return BaseType(i);
		}
	}

	public string[] HiddenTags()
	{
		return HiddenTagsIter().ToArray();
	}

	public IEnumerable<string> HiddenTagsIter()
	{
		int length = HiddenTagsLength;
		for (int i = 0; i < length; i++)
		{
			string text = HiddenTags(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] VisibleTags()
	{
		return VisibleTagsIter().ToArray();
	}

	public IEnumerable<string> VisibleTagsIter()
	{
		int length = VisibleTagsLength;
		for (int i = 0; i < length; i++)
		{
			string text = VisibleTags(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}

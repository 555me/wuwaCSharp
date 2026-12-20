using System;
using System.Collections.Generic;
using System.Linq;
using CSharpScript.Core.Common;
using Google.FlatBuffers;

namespace Aki.Config;

[GeneratePropertyAccessMethod(false, false, "int")]
public struct TrapDefenseMonster : IFlatbufferObject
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

	public string Name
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

	public string Desc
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

	public int DescArgsLength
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

	public int MonsterType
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

	public int SimpleCombatSubtypeId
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

	public int InitBuffsLength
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

	public int DropGold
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

	public int Deathrattle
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

	public int CampDamage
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

	public int TagLength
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

	public int TagDescLength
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

	public int AttrShowLength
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

	public int Sort
	{
		get
		{
			int num = __p.__offset(30);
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

	public static TrapDefenseMonster GetRootAsTrapDefenseMonster(ByteBuffer _bb)
	{
		return GetRootAsTrapDefenseMonster(_bb, default);
	}

	public static TrapDefenseMonster GetRootAsTrapDefenseMonster(ByteBuffer _bb, TrapDefenseMonster obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TrapDefenseMonster __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public string DescArgs(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int InitBuffs(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetInitBuffsBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetInitBuffsArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public int Tag(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTagBytes()
	{
		return __p.__vector_as_span<int>(24, 4);
	}

	public int[] GetTagArray()
	{
		return __p.__vector_as_array<int>(24) ?? Array.Empty<int>();
	}

	public string TagDesc(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int AttrShow(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAttrShowBytes()
	{
		return __p.__vector_as_span<int>(28, 4);
	}

	public int[] GetAttrShowArray()
	{
		return __p.__vector_as_array<int>(28) ?? Array.Empty<int>();
	}

	public bool TryGetMember(string key, out int value)
	{
		switch (key)
		{
		case "Id":
			value = Id;
			return true;
		case "DescArgsLength":
			value = DescArgsLength;
			return true;
		case "MonsterType":
			value = MonsterType;
			return true;
		case "SimpleCombatSubtypeId":
			value = SimpleCombatSubtypeId;
			return true;
		case "InitBuffsLength":
			value = InitBuffsLength;
			return true;
		case "DropGold":
			value = DropGold;
			return true;
		case "Deathrattle":
			value = Deathrattle;
			return true;
		case "CampDamage":
			value = CampDamage;
			return true;
		case "TagLength":
			value = TagLength;
			return true;
		case "TagDescLength":
			value = TagDescLength;
			return true;
		case "AttrShowLength":
			value = AttrShowLength;
			return true;
		case "Sort":
			value = Sort;
			return true;
		default:
			value = 0;
			return false;
		}
	}

	public int[] AttrShow()
	{
		return GetAttrShowArray();
	}

	public IEnumerable<int> AttrShowIter()
	{
		int length = AttrShowLength;
		for (int i = 0; i < length; i++)
		{
			yield return AttrShow(i);
		}
	}

	public string[] DescArgs()
	{
		return DescArgsIter().ToArray();
	}

	public IEnumerable<string> DescArgsIter()
	{
		int length = DescArgsLength;
		for (int i = 0; i < length; i++)
		{
			string text = DescArgs(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] InitBuffs()
	{
		return GetInitBuffsArray();
	}

	public IEnumerable<int> InitBuffsIter()
	{
		int length = InitBuffsLength;
		for (int i = 0; i < length; i++)
		{
			yield return InitBuffs(i);
		}
	}

	public int[] Tag()
	{
		return GetTagArray();
	}

	public IEnumerable<int> TagIter()
	{
		int length = TagLength;
		for (int i = 0; i < length; i++)
		{
			yield return Tag(i);
		}
	}

	public string[] TagDesc()
	{
		return TagDescIter().ToArray();
	}

	public IEnumerable<string> TagDescIter()
	{
		int length = TagDescLength;
		for (int i = 0; i < length; i++)
		{
			string text = TagDesc(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}

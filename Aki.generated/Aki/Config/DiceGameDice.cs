using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DiceGameDice : IFlatbufferObject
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

	public int ActivityId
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

	public int Rarity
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

	public int MaxCount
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

	public bool IsRed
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

	public int Type
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CategoryId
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

	public int SortIndex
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

	public bool IsDefault
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int Recommend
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

	public int SpecialDiceFaceLength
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

	public int FacePointLength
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

	public int FaceProbLength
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

	public int SuitId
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

	public string Name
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

	public string Desc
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

	public int ProperValLength
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string DiceIcon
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

	public string DiceIconDetailed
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

	public string DiceTips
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

	public string DiceBP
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

	public int Source
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SourceListLength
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

	public string AttributesDescription
	{
		get
		{
			int num = __p.__offset(50);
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
			int num = __p.__offset(52);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static DiceGameDice GetRootAsDiceGameDice(ByteBuffer _bb)
	{
		return GetRootAsDiceGameDice(_bb, default);
	}

	public static DiceGameDice GetRootAsDiceGameDice(ByteBuffer _bb, DiceGameDice obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DiceGameDice __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int SpecialDiceFace(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSpecialDiceFaceBytes()
	{
		return __p.__vector_as_span<int>(24, 4);
	}

	public int[] GetSpecialDiceFaceArray()
	{
		return __p.__vector_as_array<int>(24) ?? Array.Empty<int>();
	}

	public int FacePoint(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFacePointBytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetFacePointArray()
	{
		return __p.__vector_as_array<int>(26) ?? Array.Empty<int>();
	}

	public int FaceProb(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFaceProbBytes()
	{
		return __p.__vector_as_span<int>(28, 4);
	}

	public int[] GetFaceProbArray()
	{
		return __p.__vector_as_array<int>(28) ?? Array.Empty<int>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public string ProperVal(int j)
	{
		int num = __p.__offset(36);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetDiceIconBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetDiceIconArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDiceIconDetailedBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetDiceIconDetailedArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDiceTipsBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetDiceTipsArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDiceBPBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetDiceBPArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public int SourceList(int j)
	{
		int num = __p.__offset(48);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSourceListBytes()
	{
		return __p.__vector_as_span<int>(48, 4);
	}

	public int[] GetSourceListArray()
	{
		return __p.__vector_as_array<int>(48) ?? Array.Empty<int>();
	}

	public Span<byte> GetAttributesDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(50, 1);
	}

	public byte[] GetAttributesDescriptionArray()
	{
		return __p.__vector_as_array<byte>(50) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(52, 1);
	}

	public byte[] GetBgDescriptionArray()
	{
		return __p.__vector_as_array<byte>(52) ?? Array.Empty<byte>();
	}

	public int[] FacePoint()
	{
		return GetFacePointArray();
	}

	public IEnumerable<int> FacePointIter()
	{
		int length = FacePointLength;
		for (int i = 0; i < length; i++)
		{
			yield return FacePoint(i);
		}
	}

	public int[] FaceProb()
	{
		return GetFaceProbArray();
	}

	public IEnumerable<int> FaceProbIter()
	{
		int length = FaceProbLength;
		for (int i = 0; i < length; i++)
		{
			yield return FaceProb(i);
		}
	}

	public string[] ProperVal()
	{
		return ProperValIter().ToArray();
	}

	public IEnumerable<string> ProperValIter()
	{
		int length = ProperValLength;
		for (int i = 0; i < length; i++)
		{
			string text = ProperVal(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] SourceList()
	{
		return GetSourceListArray();
	}

	public IEnumerable<int> SourceListIter()
	{
		int length = SourceListLength;
		for (int i = 0; i < length; i++)
		{
			yield return SourceList(i);
		}
	}

	public int[] SpecialDiceFace()
	{
		return GetSpecialDiceFaceArray();
	}

	public IEnumerable<int> SpecialDiceFaceIter()
	{
		int length = SpecialDiceFaceLength;
		for (int i = 0; i < length; i++)
		{
			yield return SpecialDiceFace(i);
		}
	}
}

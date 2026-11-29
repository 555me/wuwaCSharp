using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct QuestChapter : IFlatbufferObject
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

	public string ChapterNum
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

	public string SectionNum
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

	public string ActName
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

	public string ChapterName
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

	public string ChapterIcon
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

	public string PrefabName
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static QuestChapter GetRootAsQuestChapter(ByteBuffer _bb)
	{
		return GetRootAsQuestChapter(_bb, default);
	}

	public static QuestChapter GetRootAsQuestChapter(ByteBuffer _bb, QuestChapter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public QuestChapter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetChapterNumBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetChapterNumArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSectionNumBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetSectionNumArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetActNameBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetActNameArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetChapterNameBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetChapterNameArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetChapterIconBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetChapterIconArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPrefabNameBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetPrefabNameArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}
}

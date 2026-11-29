using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RogueResGlobalParam : IFlatbufferObject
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

	public int LimitedRolesLength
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

	public int EventStartSeqTypeLength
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

	public int EventStartSpineTypeLength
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

	public int GridTakeTipsEventTypeLength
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

	public int GridTakeSpineEventTypeLength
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

	public int EventDisappearEventTypeLength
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

	public int ShowMoodChangeEventTypeLength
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

	public int ShowLvChangeEventTypeLength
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

	public int ShowCurrencyChangeEventTypeLength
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

	public int FocusTime
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 500;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MainHelpImageDescLength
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

	public int MainHelpImageFigLength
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

	public string MainHelpRuleDesc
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

	public int GridValidRangeTolerance
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 1000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool OpenMapViewBlackScreen
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RogueResGlobalParam GetRootAsRogueResGlobalParam(ByteBuffer _bb)
	{
		return GetRootAsRogueResGlobalParam(_bb, default);
	}

	public static RogueResGlobalParam GetRootAsRogueResGlobalParam(ByteBuffer _bb, RogueResGlobalParam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RogueResGlobalParam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int LimitedRoles(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLimitedRolesBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetLimitedRolesArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int EventStartSeqType(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEventStartSeqTypeBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetEventStartSeqTypeArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int EventStartSpineType(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEventStartSpineTypeBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetEventStartSpineTypeArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int GridTakeTipsEventType(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetGridTakeTipsEventTypeBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetGridTakeTipsEventTypeArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public int GridTakeSpineEventType(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetGridTakeSpineEventTypeBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetGridTakeSpineEventTypeArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public int EventDisappearEventType(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEventDisappearEventTypeBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetEventDisappearEventTypeArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public int ShowMoodChangeEventType(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShowMoodChangeEventTypeBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetShowMoodChangeEventTypeArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public int ShowLvChangeEventType(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShowLvChangeEventTypeBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetShowLvChangeEventTypeArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public int ShowCurrencyChangeEventType(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShowCurrencyChangeEventTypeBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetShowCurrencyChangeEventTypeArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public string MainHelpImageDesc(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string MainHelpImageFig(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetMainHelpRuleDescBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetMainHelpRuleDescArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public int[] EventDisappearEventType()
	{
		return GetEventDisappearEventTypeArray();
	}

	public IEnumerable<int> EventDisappearEventTypeIter()
	{
		int length = EventDisappearEventTypeLength;
		for (int i = 0; i < length; i++)
		{
			yield return EventDisappearEventType(i);
		}
	}

	public int[] EventStartSeqType()
	{
		return GetEventStartSeqTypeArray();
	}

	public IEnumerable<int> EventStartSeqTypeIter()
	{
		int length = EventStartSeqTypeLength;
		for (int i = 0; i < length; i++)
		{
			yield return EventStartSeqType(i);
		}
	}

	public int[] EventStartSpineType()
	{
		return GetEventStartSpineTypeArray();
	}

	public IEnumerable<int> EventStartSpineTypeIter()
	{
		int length = EventStartSpineTypeLength;
		for (int i = 0; i < length; i++)
		{
			yield return EventStartSpineType(i);
		}
	}

	public int[] GridTakeSpineEventType()
	{
		return GetGridTakeSpineEventTypeArray();
	}

	public IEnumerable<int> GridTakeSpineEventTypeIter()
	{
		int length = GridTakeSpineEventTypeLength;
		for (int i = 0; i < length; i++)
		{
			yield return GridTakeSpineEventType(i);
		}
	}

	public int[] GridTakeTipsEventType()
	{
		return GetGridTakeTipsEventTypeArray();
	}

	public IEnumerable<int> GridTakeTipsEventTypeIter()
	{
		int length = GridTakeTipsEventTypeLength;
		for (int i = 0; i < length; i++)
		{
			yield return GridTakeTipsEventType(i);
		}
	}

	public int[] LimitedRoles()
	{
		return GetLimitedRolesArray();
	}

	public IEnumerable<int> LimitedRolesIter()
	{
		int length = LimitedRolesLength;
		for (int i = 0; i < length; i++)
		{
			yield return LimitedRoles(i);
		}
	}

	public string[] MainHelpImageDesc()
	{
		return MainHelpImageDescIter().ToArray();
	}

	public IEnumerable<string> MainHelpImageDescIter()
	{
		int length = MainHelpImageDescLength;
		for (int i = 0; i < length; i++)
		{
			string text = MainHelpImageDesc(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] MainHelpImageFig()
	{
		return MainHelpImageFigIter().ToArray();
	}

	public IEnumerable<string> MainHelpImageFigIter()
	{
		int length = MainHelpImageFigLength;
		for (int i = 0; i < length; i++)
		{
			string text = MainHelpImageFig(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] ShowCurrencyChangeEventType()
	{
		return GetShowCurrencyChangeEventTypeArray();
	}

	public IEnumerable<int> ShowCurrencyChangeEventTypeIter()
	{
		int length = ShowCurrencyChangeEventTypeLength;
		for (int i = 0; i < length; i++)
		{
			yield return ShowCurrencyChangeEventType(i);
		}
	}

	public int[] ShowLvChangeEventType()
	{
		return GetShowLvChangeEventTypeArray();
	}

	public IEnumerable<int> ShowLvChangeEventTypeIter()
	{
		int length = ShowLvChangeEventTypeLength;
		for (int i = 0; i < length; i++)
		{
			yield return ShowLvChangeEventType(i);
		}
	}

	public int[] ShowMoodChangeEventType()
	{
		return GetShowMoodChangeEventTypeArray();
	}

	public IEnumerable<int> ShowMoodChangeEventTypeIter()
	{
		int length = ShowMoodChangeEventTypeLength;
		for (int i = 0; i < length; i++)
		{
			yield return ShowMoodChangeEventType(i);
		}
	}
}

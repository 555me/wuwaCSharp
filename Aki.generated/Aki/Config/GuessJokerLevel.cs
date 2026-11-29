using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct GuessJokerLevel : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, string>? FailTextCache;

	private FrozenDictionary<int, string>? WinTextCache;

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

	public int InstId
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

	public int AiRole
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

	public int PreLevelId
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

	public int UnLockCondition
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

	public int PassReward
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

	public int WhoCardSkill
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

	public int AiCardSkill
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

	public int InitHP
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

	public string CoinIconPath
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

	public int WinEmojiPathLength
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

	public int FailEmojiPathLength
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

	public int WinTextLength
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

	public int FailTextLength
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

	public string LockText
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

	public int FirstEnterFlowLength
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

	public int FirstLeftFlowLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static GuessJokerLevel GetRootAsGuessJokerLevel(ByteBuffer _bb)
	{
		return GetRootAsGuessJokerLevel(_bb, default);
	}

	public static GuessJokerLevel GetRootAsGuessJokerLevel(ByteBuffer _bb, GuessJokerLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public GuessJokerLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCoinIconPathBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetCoinIconPathArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public string WinEmojiPath(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string FailEmojiPath(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public DicIntString? WinText(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntString? FailText(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetLockTextBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetLockTextArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public string FirstEnterFlow(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string FirstLeftFlow(int j)
	{
		int num = __p.__offset(36);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] FailEmojiPath()
	{
		return FailEmojiPathIter().ToArray();
	}

	public IEnumerable<string> FailEmojiPathIter()
	{
		int length = FailEmojiPathLength;
		for (int i = 0; i < length; i++)
		{
			string text = FailEmojiPath(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public Dictionary<int, string> FailText()
	{
		return FailTextIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> FailTextIter()
	{
		int length = FailTextLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = FailText(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public string[] FirstEnterFlow()
	{
		return FirstEnterFlowIter().ToArray();
	}

	public IEnumerable<string> FirstEnterFlowIter()
	{
		int length = FirstEnterFlowLength;
		for (int i = 0; i < length; i++)
		{
			string text = FirstEnterFlow(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] FirstLeftFlow()
	{
		return FirstLeftFlowIter().ToArray();
	}

	public IEnumerable<string> FirstLeftFlowIter()
	{
		int length = FirstLeftFlowLength;
		for (int i = 0; i < length; i++)
		{
			string text = FirstLeftFlow(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] WinEmojiPath()
	{
		return WinEmojiPathIter().ToArray();
	}

	public IEnumerable<string> WinEmojiPathIter()
	{
		int length = WinEmojiPathLength;
		for (int i = 0; i < length; i++)
		{
			string text = WinEmojiPath(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public Dictionary<int, string> WinText()
	{
		return WinTextIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> WinTextIter()
	{
		int length = WinTextLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = WinText(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public string? GetFailText(int key)
	{
		EnsureFailTextCacheIfNeeded();
		if (!FailTextCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetWinText(int key)
	{
		EnsureWinTextCacheIfNeeded();
		if (!WinTextCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureFailTextCacheIfNeeded()
	{
		if (FailTextCache == null)
		{
			FailTextCache = FailTextIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	private void EnsureWinTextCacheIfNeeded()
	{
		if (WinTextCache == null)
		{
			WinTextCache = WinTextIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, string> GetFailTextFrozenDict()
	{
		EnsureFailTextCacheIfNeeded();
		return FailTextCache;
	}

	public FrozenDictionary<int, string> GetWinTextFrozenDict()
	{
		EnsureWinTextCacheIfNeeded();
		return WinTextCache;
	}
}

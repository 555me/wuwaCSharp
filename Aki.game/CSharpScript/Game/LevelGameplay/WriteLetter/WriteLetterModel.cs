using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.LevelGamePlay.WriteLetter;

[Model(0)]
public class WriteLetterModel : ModelBase
{
	private readonly Dictionary<int, HashSet<string>> LetterContents = new Dictionary<int, HashSet<string>>();

	private static WriteLetterModel? _Instance;

	public static WriteLetterModel Instance => _Instance;

	public void SetLetterContentsFromProto(IReadOnlyList<MiniLetterContentPb>? contents)
	{
		LetterContents.Clear();
		if (contents == null)
		{
			return;
		}
		foreach (MiniLetterContentPb content in contents)
		{
			int letterId = content.LetterId;
			HashSet<string> orCreateSet = GetOrCreateSet(letterId);
			RepeatedField<string> contentKey = content.ContentKey;
			if (contentKey == null)
			{
				continue;
			}
			foreach (string item in contentKey)
			{
				if (!string.IsNullOrEmpty(item))
				{
					orCreateSet.Add(item);
				}
			}
		}
	}

	public void ResetLetterContent(int letterId)
	{
		LetterContents.Remove(letterId);
	}

	public bool RecordLetterContent(int letterId, ITalkItem talkItem)
	{
		string tidTalk = talkItem.TidTalk;
		if (string.IsNullOrEmpty(tidTalk))
		{
			return false;
		}
		HashSet<string> orCreateSet = GetOrCreateSet(letterId);
		if (orCreateSet.Contains(tidTalk))
		{
			return false;
		}
		orCreateSet.Add(tidTalk);
		return true;
	}

	public bool HasLetterContent(int letterId)
	{
		if (!LetterContents.TryGetValue(letterId, out HashSet<string> value))
		{
			return false;
		}
		if (value != null)
		{
			return value.Count > 0;
		}
		return false;
	}

	public IReadOnlySet<string>? GetLetterContentKeys(int letterId)
	{
		if (LetterContents.TryGetValue(letterId, out HashSet<string> value))
		{
			return value;
		}
		return null;
	}

	public MiniLetterContentPb? GetLetterContentPb(int letterId)
	{
		if (!LetterContents.TryGetValue(letterId, out HashSet<string> value) || value == null || value.Count == 0)
		{
			return null;
		}
		MiniLetterContentPb val = MiniLetterContentPb.Create();
		val.LetterId = letterId;
		foreach (string item in value)
		{
			val.ContentKey.Add(item);
		}
		return val;
	}

	protected override bool OnClear()
	{
		LetterContents.Clear();
		return true;
	}

	private HashSet<string> GetOrCreateSet(int letterId)
	{
		if (!LetterContents.TryGetValue(letterId, out HashSet<string> value) || value == null)
		{
			value = new HashSet<string>();
			LetterContents[letterId] = value;
		}
		return value;
	}

	public static WriteLetterModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new WriteLetterModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WriteLetterModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

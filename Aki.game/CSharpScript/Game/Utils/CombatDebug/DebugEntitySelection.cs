using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Utils.CombatDebug;

public class DebugEntitySelection : Singleton
{
	private const string PRIMARY_CHANNEL_NAME = "Primary";

	private int PrimaryEntityId;

	private readonly Dictionary<string, int> PinnedEntityIds = new Dictionary<string, int>();

	private static DebugEntitySelection? _instance;

	public static DebugEntitySelection Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new DebugEntitySelection();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void TogglePrimary(int entityId)
	{
		PrimaryEntityId = ((PrimaryEntityId != entityId) ? entityId : 0);
	}

	public void SetPrimary(int entityId)
	{
		PrimaryEntityId = entityId;
	}

	public int GetPrimary()
	{
		if (!IsAlive(PrimaryEntityId))
		{
			PrimaryEntityId = 0;
		}
		return PrimaryEntityId;
	}

	public int Get(string? channel)
	{
		string text = NormalizeChannel(channel);
		if (string.IsNullOrEmpty(text))
		{
			return GetPrimary();
		}
		if (!PinnedEntityIds.TryGetValue(text, out var value))
		{
			return GetPrimary();
		}
		if (!IsAlive(value))
		{
			PinnedEntityIds.Remove(text);
			return GetPrimary();
		}
		return value;
	}

	public void Pin(string? channel, int entityId)
	{
		string text = NormalizeChannel(channel);
		if (!string.IsNullOrEmpty(text))
		{
			if (IsAlive(entityId))
			{
				PinnedEntityIds[text] = entityId;
			}
			else
			{
				PinnedEntityIds.Remove(text);
			}
		}
	}

	public void Unpin(string? channel)
	{
		PinnedEntityIds.Remove(NormalizeChannel(channel));
	}

	public void UnpinAll()
	{
		PinnedEntityIds.Clear();
	}

	public bool IsPinned(string? channel)
	{
		return PinnedEntityIds.ContainsKey(NormalizeChannel(channel));
	}

	public Dictionary<int, string> GetActiveEntityIds(Dictionary<int, string> outEntityIds)
	{
		outEntityIds.Clear();
		int primary = GetPrimary();
		if (primary != 0)
		{
			outEntityIds[primary] = "Primary";
		}
		List<string> list = new List<string>();
		foreach (var (text2, num2) in PinnedEntityIds)
		{
			if (!IsAlive(num2))
			{
				list.Add(text2);
				continue;
			}
			outEntityIds.TryGetValue(num2, out string value);
			outEntityIds[num2] = (string.IsNullOrEmpty(value) ? text2 : (value + "/" + text2));
		}
		foreach (string item in list)
		{
			PinnedEntityIds.Remove(item);
		}
		return outEntityIds;
	}

	private static string NormalizeChannel(string? channel)
	{
		return channel?.Trim() ?? "";
	}

	private static bool IsAlive(int entityId)
	{
		if (entityId != 0)
		{
			return EntitySystem.Instance.Get(entityId) != null;
		}
		return false;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		DebugEntitySelection? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static DebugEntitySelection()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

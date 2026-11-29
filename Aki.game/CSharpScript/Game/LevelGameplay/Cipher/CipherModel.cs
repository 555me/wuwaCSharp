using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.Cipher;

[Model(0)]
public class CipherModel : ModelBase
{
	private const int LEN = 4;

	private const int INVLID = -1;

	private string CipherId = "";

	private List<int>? Passwords;

	private List<int>? CurPasswords;

	private Dictionary<int, bool>? CheckMap;

	private static CipherModel? _Instance;

	public static CipherModel Instance => _Instance;

	public void InitCipherConfig(string inRow)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		CipherId = inRow;
		if (GetCipherConfig(inRow).HasValue)
		{
			if (Passwords == null)
			{
				Passwords = new List<int>();
			}
			if (CurPasswords == null)
			{
				CurPasswords = new List<int>();
			}
			if (CheckMap == null)
			{
				CheckMap = new Dictionary<int, bool>();
			}
			Passwords.Clear();
			CurPasswords.Clear();
			CheckMap.Clear();
			CipherGameplay value = GetCipherConfig(inRow).Value;
			string text = value.Password.ToString().PadLeft(4, '0');
			for (int i = 0; i < 4; i++)
			{
				int num = UKismetStringLibrary.Conv_StringToInt(text[i].ToString());
				Passwords.Add(num);
				CurPasswords.Add(-1);
				CheckMap[num] = false;
			}
		}
	}

	public Nullable GetCipherConfig(string inRow)
	{
		return ConfigCipherGameplayById.GetConfig(inRow, true);
	}

	public bool IsPasswordCorrect()
	{
		for (int i = 0; i < 4; i++)
		{
			CheckMap[i] = Passwords[i] == CurPasswords[i];
		}
		for (int j = 0; j < 4; j++)
		{
			if (!CheckMap.TryGetValue(j, out var value) || !value)
			{
				return false;
			}
		}
		return true;
	}

	public bool GetCheckResultByIndex(int inValue)
	{
		if (CheckMap.TryGetValue(inValue, out var value))
		{
			return value;
		}
		return false;
	}

	public void SetCurPassword(int index, int value)
	{
		if (index < CurPasswords.Count)
		{
			CurPasswords[index] = value;
		}
	}

	public string GetCipherConfigId()
	{
		return CipherId;
	}

	public static CipherModel GetOrCreateInstance()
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
		_Instance = new CipherModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CipherModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

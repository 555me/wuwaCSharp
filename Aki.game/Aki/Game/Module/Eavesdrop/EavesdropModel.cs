using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest;

namespace Aki.Game.Module.Eavesdrop;

[Model(0)]
public class EavesdropModel : ModelBase
{
	private readonly HashSet<int> ListenedEntities = new HashSet<int>();

	private static EavesdropModel? _Instance;

	public IEavesdropGamePlayConfig? Config { get; set; }

	public bool IsGameplayActive { get; set; }

	public bool InHint { get; set; }

	public bool InListenable { get; set; }

	public bool InTooClose { get; set; }

	public EEavesdropZone CurrentZone { get; set; }

	public static EavesdropModel Instance => _Instance;

	public bool IsListened(int pbDataId)
	{
		return ListenedEntities.Contains(pbDataId);
	}

	public void SetListened(int pbDataId, bool listened)
	{
		if (pbDataId > 0)
		{
			if (listened)
			{
				ListenedEntities.Add(pbDataId);
			}
			else
			{
				ListenedEntities.Remove(pbDataId);
			}
		}
	}

	protected override bool OnLeaveLevel()
	{
		ListenedEntities.Clear();
		return true;
	}

	protected override bool OnClear()
	{
		Config = null;
		IsGameplayActive = false;
		InHint = false;
		InListenable = false;
		InTooClose = false;
		CurrentZone = EEavesdropZone.None;
		ListenedEntities.Clear();
		return true;
	}

	public static EavesdropModel GetOrCreateInstance()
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
		_Instance = new EavesdropModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static EavesdropModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

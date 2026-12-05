using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.MusicalInstrument;

[Model(0)]
public class MusicalInstrumentModel : ModelBase
{
	private readonly Dictionary<EInstrumentType, MusicalInstrumentSubModel> SubModels = new Dictionary<EInstrumentType, MusicalInstrumentSubModel>();

	private static MusicalInstrumentModel? _Instance;

	public bool IsAnyInputRestricted
	{
		get
		{
			foreach (MusicalInstrumentSubModel value in SubModels.Values)
			{
				if (value.IsInputRestricted)
				{
					return true;
				}
			}
			return false;
		}
	}

	public static MusicalInstrumentModel Instance => _Instance;

	protected override bool OnInit()
	{
		Register(new GuqinSubModel());
		return true;
	}

	private void Register(MusicalInstrumentSubModel subModel)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		subModel.OnRegister();
		SubModels[subModel.GetType()] = subModel;
	}

	public MusicalInstrumentSubModel? GetSubModel(EInstrumentType type)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return SubModels.GetValueOrDefault(type);
	}

	protected override bool OnClear()
	{
		foreach (MusicalInstrumentSubModel value in SubModels.Values)
		{
			value.OnClear();
			value.IsInputRestricted = false;
		}
		SubModels.Clear();
		return true;
	}

	public static MusicalInstrumentModel GetOrCreateInstance()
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
		_Instance = new MusicalInstrumentModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MusicalInstrumentModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

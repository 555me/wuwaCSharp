using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.EffectSave;

[Model(0)]
public class EffectSaveModel : ModelBase
{
	public FTransformDouble TempTransform = new FTransformDouble();

	public FVectorDouble TempPosition = new FVectorDouble();

	public FRotator TempRotation = new FRotator();

	public Dictionary<long, int> EffectSaveMap = new Dictionary<long, int>();

	private static EffectSaveModel? _Instance;

	public static EffectSaveModel Instance => _Instance;

	protected override bool OnInit()
	{
		EffectSaveMap.Clear();
		return true;
	}

	public static EffectSaveModel GetOrCreateInstance()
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
		_Instance = new EffectSaveModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static EffectSaveModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public EffectSaveModel()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
	}
}

using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.Input.Enum;
using AkiClient.Game.Aki.Data.Fight.Struct;
using CSharpScript.Game.Input.BattleInputData;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.Input;

[Model(0)]
public class InputModel : ModelBase
{
	public const string INPUT_COMMAND_TRANSFORM_DT_PATH = "/Game/Aki/Data/Fight/DT_InputCommandTransform.DT_InputCommandTransform";

	private readonly Dictionary<ECommandType, int> CommandPriorities = new Dictionary<ECommandType, int>
	{
		[ECommandType.Jump] = 0,
		[ECommandType.Climb] = 0,
		[ECommandType.Sprint] = 0,
		[ECommandType.FastSwim] = 0,
		[ECommandType.FastClimb] = 0,
		[ECommandType.SwitchCharacter] = 0,
		[ECommandType.SwitchWalk] = 0,
		[ECommandType.SendGameplayEvent] = 0,
		[ECommandType.XaBoost] = 0,
		[ECommandType.Drop] = 0
	};

	private readonly List<IInputHandler> InputHandlers = new List<IInputHandler>();

	private readonly Dictionary<EInputAction, float> PressTimes = new Dictionary<EInputAction, float>();

	private readonly Dictionary<EInputAction, float> HoldTimes = new Dictionary<EInputAction, float>();

	private readonly Dictionary<EInputAxis, float> AxisValues = new Dictionary<EInputAxis, float>();

	private readonly Dictionary<int, InputLayerUnit> InputLayers = new Dictionary<int, InputLayerUnit>();

	public Switcher OnlyMoveForward = new Switcher(defaultActive: false);

	public bool IsOpenInputAxisLog;

	private Dictionary<AkiClient.Game.Aki.Character.Input.Enum.EInputAction, Dictionary<EInputState, SInputCommandTransform[]>>? InputCommandTransformMap;

	private bool IsInitTransformMap;

	private readonly Dictionary<EInputDataType, CSharpScript.Game.Input.BattleInputData.BattleInputData> InputDataMap = new Dictionary<EInputDataType, CSharpScript.Game.Input.BattleInputData.BattleInputData>();

	private EInputDataType CurrentInputDataType;

	private bool LastTemporaryClearAxisValue;

	private static InputModel? _Instance;

	public bool LastClearAxisValue => LastTemporaryClearAxisValue;

	public static InputModel Instance => _Instance;

	protected override bool OnInit()
	{
		InputDataMap[EInputDataType.NormalWorld] = new NormalWorldInputData();
		InputDataMap[EInputDataType.TrapDefense] = new TrapDefenseInputData();
		InputDataMap[EInputDataType.SurvivorsRogue] = new SurvivorsRogueInputData();
		InputDataMap[EInputDataType.NormalWorldMotor] = new NormalWorldMotorInputData();
		InputDataMap[EInputDataType.SpringManor] = new SpringManorInputData();
		InputDataMap[EInputDataType.PinballBattle] = new PinballBattleInputData();
		InputDataMap[EInputDataType.MeleeMecha] = new MeleeMechaInputData();
		InputDataMap[EInputDataType.RemoteMecha] = new RemoteMechaInputData();
		return true;
	}

	public void SetCurrentInputDataType(EInputDataType dataType)
	{
		CurrentInputDataType = dataType;
	}

	public EInputDataType GetCurrentInputDataType()
	{
		return CurrentInputDataType;
	}

	public CSharpScript.Game.Input.BattleInputData.BattleInputData? GetCurrentInputData()
	{
		if (InputDataMap.TryGetValue(CurrentInputDataType, out CSharpScript.Game.Input.BattleInputData.BattleInputData value))
		{
			return value;
		}
		return null;
	}

	public bool IsActionInAnyInputData(string actionName)
	{
		foreach (CSharpScript.Game.Input.BattleInputData.BattleInputData value in InputDataMap.Values)
		{
			if (value.HasAction(actionName))
			{
				return true;
			}
		}
		return false;
	}

	public CSharpScript.Game.Input.BattleInputData.BattleInputData GetInputData(EInputDataType dataType)
	{
		if (InputDataMap.TryGetValue(dataType, out CSharpScript.Game.Input.BattleInputData.BattleInputData value))
		{
			return value;
		}
		throw new Exception($"InputData not found for type: {dataType}");
	}

	public List<IInputHandler> GetHandlers()
	{
		return InputHandlers;
	}

	public Dictionary<EInputAction, float> GetPressTimes()
	{
		return PressTimes;
	}

	public Dictionary<EInputAction, float> GetHoldTimes()
	{
		return HoldTimes;
	}

	public float? GetHoldTime(EInputAction action)
	{
		if (!HoldTimes.ContainsKey(action))
		{
			return null;
		}
		return HoldTimes[action];
	}

	public void SetHoldTime(EInputAction action, float? value = null)
	{
		float valueOrDefault = value.GetValueOrDefault();
		HoldTimes[action] = valueOrDefault;
	}

	public Dictionary<EInputAxis, float> GetAxisValues()
	{
		return AxisValues;
	}

	public void ResetLastTemporaryClearAxisValues()
	{
		LastTemporaryClearAxisValue = false;
	}

	public void TemporaryClearAxisValues()
	{
		LastTemporaryClearAxisValue = true;
		AxisValues.Clear();
	}

	public void NextFrameRefreshAxisValues()
	{
		LastTemporaryClearAxisValue = true;
	}

	public int? QueryCommandPriority(ECommandType commandType)
	{
		if (CommandPriorities.TryGetValue(commandType, out var value))
		{
			return value;
		}
		return null;
	}

	public void AddInputHandler(IInputHandler handler)
	{
		if (!InputHandlers.Contains(handler))
		{
			InputHandlers.Add(handler);
			InputHandlers.Sort((IInputHandler a, IInputHandler b) => b.GetPriority() - a.GetPriority());
		}
	}

	public bool IsAxisBlock(EInputAxis axis)
	{
		for (int i = 0; i < InputHandlers.Count; i++)
		{
			if (InputHandlers[i].GetInputFilter().BlockAxis(axis))
			{
				return true;
			}
		}
		return false;
	}

	public void RemoveInputHandler(IInputHandler handler)
	{
		int num = InputHandlers.IndexOf(handler);
		if (num != -1)
		{
			InputHandlers.RemoveAt(num);
		}
	}

	protected override bool OnClear()
	{
		InputHandlers.Clear();
		PressTimes.Clear();
		HoldTimes.Clear();
		AxisValues.Clear();
		foreach (InputLayerUnit value in InputLayers.Values)
		{
			value.Clear();
		}
		InputLayers.Clear();
		return true;
	}

	public void AddInputLayer(int unitId, InputLayer layer)
	{
		if (!InputLayers.TryGetValue(unitId, out InputLayerUnit value))
		{
			value = new InputLayerUnit();
			InputLayers[unitId] = value;
		}
		value.Add(layer);
	}

	public void RemoveInputLayer(InputLayer layer)
	{
		if (InputLayers.TryGetValue(layer.UnitId, out InputLayerUnit value))
		{
			value.Remove(layer);
			if (value.LayerMap.Count == 0)
			{
				InputLayers.Remove(layer.UnitId);
			}
		}
	}

	public InputLayer? GetInputLayer(int unitId, EInputLayer layerType)
	{
		if (!InputLayers.TryGetValue(unitId, out InputLayerUnit value))
		{
			return null;
		}
		if (!value.LayerMap.TryGetValue(layerType, out InputLayer value2))
		{
			return null;
		}
		return value2;
	}

	public List<InputLayer>? GetInputLayers(int unitId)
	{
		if (!InputLayers.TryGetValue(unitId, out InputLayerUnit value))
		{
			return null;
		}
		return value.GetLayerList();
	}

	public SInputCommandTransform[]? GetInputCommandTransformData(AkiClient.Game.Aki.Character.Input.Enum.EInputAction action, EInputState state)
	{
		if (!IsInitTransformMap)
		{
			InitInputCommandTransformMap();
		}
		if (InputCommandTransformMap == null)
		{
			return null;
		}
		if (!InputCommandTransformMap.TryGetValue(action, out Dictionary<EInputState, SInputCommandTransform[]> value))
		{
			return null;
		}
		if (!value.TryGetValue(state, out var value2))
		{
			return null;
		}
		return value2;
	}

	public void InitInputCommandTransformMap()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		if (IsInitTransformMap)
		{
			return;
		}
		IsInitTransformMap = true;
		Dictionary<AkiClient.Game.Aki.Character.Input.Enum.EInputAction, Dictionary<EInputState, SInputCommandTransform[]>> dictionary = new Dictionary<AkiClient.Game.Aki.Character.Input.Enum.EInputAction, Dictionary<EInputState, SInputCommandTransform[]>>();
		List<SInputCommandTransform> dataTableAllRow = DataTableUtil.GetDataTableAllRow<SInputCommandTransform>(EDataTable.InputCommandTransform);
		for (int i = 0; i < dataTableAllRow.Count; i++)
		{
			SInputCommandTransform sInputCommandTransform = dataTableAllRow[i];
			if (sInputCommandTransform.Action == TEnumAsByte<AkiClient.Game.Aki.Character.Input.Enum.EInputAction>.op_Implicit(AkiClient.Game.Aki.Character.Input.Enum.EInputAction.None) || sInputCommandTransform.State == TEnumAsByte<EInputState>.op_Implicit(EInputState.None) || sInputCommandTransform.Tag.TagName == FName.op_Implicit("None"))
			{
				continue;
			}
			if (!dictionary.ContainsKey(TEnumAsByte<AkiClient.Game.Aki.Character.Input.Enum.EInputAction>.op_Implicit(sInputCommandTransform.Action)))
			{
				dictionary[TEnumAsByte<AkiClient.Game.Aki.Character.Input.Enum.EInputAction>.op_Implicit(sInputCommandTransform.Action)] = new Dictionary<EInputState, SInputCommandTransform[]>();
			}
			Dictionary<EInputState, SInputCommandTransform[]> dictionary2 = dictionary[TEnumAsByte<AkiClient.Game.Aki.Character.Input.Enum.EInputAction>.op_Implicit(sInputCommandTransform.Action)];
			if (!dictionary2.ContainsKey(TEnumAsByte<EInputState>.op_Implicit(sInputCommandTransform.State)))
			{
				dictionary2[TEnumAsByte<EInputState>.op_Implicit(sInputCommandTransform.State)] = new SInputCommandTransform[1] { sInputCommandTransform };
				continue;
			}
			SInputCommandTransform[] array = dictionary2[TEnumAsByte<EInputState>.op_Implicit(sInputCommandTransform.State)];
			SInputCommandTransform[] array2 = new SInputCommandTransform[array.Length + 1];
			for (int j = 0; j < array.Length; j++)
			{
				array2[j] = array[j];
			}
			array2[array.Length] = sInputCommandTransform;
			dictionary2[TEnumAsByte<EInputState>.op_Implicit(sInputCommandTransform.State)] = array2;
		}
		InputCommandTransformMap = dictionary;
	}

	public static InputModel GetOrCreateInstance()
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
		_Instance = new InputModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InputModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

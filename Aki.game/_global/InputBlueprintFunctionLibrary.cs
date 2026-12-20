using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.Input.Blueprints;
using AkiClient.Game.Aki.Character.Input.Enum;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Input/InputBlueprintFunctionLibrary.InputBlueprintFunctionLibrary_C")]
public class InputBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __PreProcessInput_FunctionParams
	{
		[FieldOffset(0)]
		public float deltaTime;

		[FieldOffset(4)]
		public bool gamePaused;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __PostProcessInput_FunctionParams
	{
		[FieldOffset(0)]
		public float deltaTime;

		[FieldOffset(4)]
		public bool gamePaused;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __IsKeyDown_FunctionParams
	{
		[FieldOffset(0)]
		public int action;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetKeyDownTime_FunctionParams
	{
		[FieldOffset(0)]
		public int action;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetCommandInterval_FunctionParams
	{
		[FieldOffset(0)]
		public byte commandType;

		[FieldOffset(4)]
		public float defaultInterval;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetTimeDilation_FunctionParams
	{
		[FieldOffset(0)]
		public float timeDilation;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetActionInputDistributeTag_FunctionParams
	{
		[FieldOffset(0)]
		public FString actionName;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetAxisInputDistributeTag_FunctionParams
	{
		[FieldOffset(0)]
		public FString axisName;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetAllInputDistributeTag_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __HasMoveAxisInput_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __HasRightMoveAxisInput_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __CreateSkillCommand_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int skillId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __CanResponseInput_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __CharacterAttackOnPress_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte parentCommand;

		[FieldOffset(24)]
		public nint bpInputComp;

		[FieldOffset(32)]
		public nint __WorldContext;

		[FieldOffset(40)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __CharacterAttackOnRelease_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte parentCommand;

		[FieldOffset(24)]
		public nint bpInputComp;

		[FieldOffset(32)]
		public nint __WorldContext;

		[FieldOffset(40)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __CharacterVisionSkill1OnPress_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte parentCommand;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __CharacterVisionSkill1OnRelease_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte parentCommand;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __CharacterVisionSkill2OnPress_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte parentCommand;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __CharacterVisionSkill2OnRelease_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte parentCommand;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __FishingBoatVisionSkill1OnPress_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte parentCommand;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __FishingBoatVisionSkill1OnRelease_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte parentCommand;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __CreateFishingBoatSprintCommand_FunctionParams
	{
		[FieldOffset(0)]
		public int skillId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __MotorcycleVisionSkill1OnPress_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte parentCommand;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __MotorcycleVisionSkill1OnRelease_FunctionParams
	{
		[FieldOffset(0)]
		public float time;

		[FieldOffset(4)]
		public byte parentCommand;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __ExecuteCommandForInputEvent_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public byte command;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Input/InputBlueprintFunctionLibrary.InputBlueprintFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void PreProcessInput(float deltaTime, bool gamePaused)
	{
		InputController.Instance.PreProcessInput(deltaTime, gamePaused);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void PostProcessInput(float deltaTime, bool gamePaused)
	{
		InputController.Instance.PostProcessInput(deltaTime, gamePaused);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool IsKeyDown(int action)
	{
		return InputController.Instance.IsKeyDown((CSharpScript.Game.Input.EInputAction)(byte)action);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static float GetKeyDownTime(int action)
	{
		return InputController.Instance.GetKeyDownTime((CSharpScript.Game.Input.EInputAction)(byte)action);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static float GetCommandInterval(ECommandType commandType, float defaultInterval = 1f)
	{
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object obj;
		if (baseCharacter == null)
		{
			obj = null;
		}
		else
		{
			Entity? entityNoBlueprint = baseCharacter.GetEntityNoBlueprint();
			obj = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<CharacterInputComponent>() : null);
		}
		return ((CharacterInputComponent)obj)?.GetCommandInterval(commandType) ?? defaultInterval;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetTimeDilation(float timeDilation)
	{
		GameModeController.Instance.SetTimeDilation(timeDilation);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static string? GetActionInputDistributeTag(string actionName)
	{
		return InputDistributeModel.Instance.GetActionInputDistributeTagName(actionName);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static string? GetAxisInputDistributeTag(string axisName)
	{
		return InputDistributeModel.Instance.GetAxisInputDistributeTagName(axisName);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static TArray<string> GetAllInputDistributeTag()
	{
		TArray<string> val = new TArray<string>();
		foreach (var item in InputDistributeDefine.InitializeInputDistributeTagDefine)
		{
			val.Add(item.Tag);
		}
		return val;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool HasMoveAxisInput()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)Info.Instance.OperationType == 1 && BattleUiModel.Instance.IsPressJoyStick)
		{
			return true;
		}
		Dictionary<EInputAxis, float> dictionary = InputModel.Instance?.GetAxisValues();
		if (dictionary == null)
		{
			return false;
		}
		bool flag = dictionary.TryGetValue(EInputAxis.MoveForward, out var value);
		if (flag && value != 0f)
		{
			return true;
		}
		bool flag2 = dictionary.TryGetValue(EInputAxis.MoveRight, out var value2);
		if (flag2 && value2 != 0f)
		{
			return true;
		}
		if ((flag && value == 0f) || (flag2 && value2 == 0f))
		{
			return false;
		}
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object obj;
		if (baseCharacter == null)
		{
			obj = null;
		}
		else
		{
			Entity? entityNoBlueprint = baseCharacter.GetEntityNoBlueprint();
			obj = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<CharacterInputComponent>() : null);
		}
		CharacterInputComponent characterInputComponent = (CharacterInputComponent)obj;
		if (characterInputComponent == null)
		{
			return false;
		}
		float? num = characterInputComponent.QueryInputAxis(EInputAxis.MoveForward);
		if (num.HasValue && num.GetValueOrDefault() != 0f)
		{
			return true;
		}
		float? num2 = characterInputComponent.QueryInputAxis(EInputAxis.MoveRight);
		if (num2.HasValue && num2.GetValueOrDefault() != 0f)
		{
			return true;
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static float HasRightMoveAxisInput()
	{
		Dictionary<EInputAxis, float> axisValues = InputModel.Instance.GetAxisValues();
		if (axisValues == null || !axisValues.TryGetValue(EInputAxis.MoveRight, out var value))
		{
			return 0f;
		}
		return value;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static SInputCommand? CreateSkillCommand(int entityId, int skillId)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null || !((ObjectBase)val).Valid)
		{
			return null;
		}
		return InputFunctionCommon.CreateSkillCommand(val, skillId);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool CanResponseInput(int entityId)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val != null && ((ObjectBase)val).Valid)
		{
			return InputFunctionCommon.CanResponseInput(val);
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static SInputCommand CharacterAttackOnPress(float time, SInputCommand parentCommand, BP_InputComponent_C bpInputComp)
	{
		return InputFunctionAttack.AttackOnPress(time, bpInputComp) ?? parentCommand;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static SInputCommand CharacterAttackOnRelease(float time, SInputCommand parentCommand, BP_InputComponent_C bpInputComp)
	{
		SInputCommand sInputCommand = InputFunctionAttack.AttackOnRelease(time, bpInputComp);
		if (!((UnrealScriptStructProxy)(object)sInputCommand != (UnrealScriptStructProxy)null))
		{
			return parentCommand;
		}
		return sInputCommand;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static SInputCommand CharacterVisionSkill1OnPress(float time, SInputCommand parentCommand)
	{
		SInputCommand sInputCommand = InputFunctionVisionSkill1.VisionSkill1OnPress(time);
		if (!((UnrealScriptStructProxy)(object)sInputCommand != (UnrealScriptStructProxy)null))
		{
			return parentCommand;
		}
		return sInputCommand;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static SInputCommand CharacterVisionSkill1OnRelease(float time, SInputCommand parentCommand)
	{
		SInputCommand sInputCommand = InputFunctionVisionSkill1.VisionSkill1OnRelease(time);
		if (!((UnrealScriptStructProxy)(object)sInputCommand != (UnrealScriptStructProxy)null))
		{
			return parentCommand;
		}
		return sInputCommand;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static SInputCommand CharacterVisionSkill2OnPress(float time, SInputCommand parentCommand)
	{
		SInputCommand sInputCommand = InputFunctionVisionSkill2.VisionSkill2OnPress(time);
		if (!((UnrealScriptStructProxy)(object)sInputCommand != (UnrealScriptStructProxy)null))
		{
			return parentCommand;
		}
		return sInputCommand;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static SInputCommand CharacterVisionSkill2OnRelease(float time, SInputCommand parentCommand)
	{
		SInputCommand sInputCommand = InputFunctionVisionSkill2.VisionSkill2OnRelease(time);
		if (!((UnrealScriptStructProxy)(object)sInputCommand != (UnrealScriptStructProxy)null))
		{
			return parentCommand;
		}
		return sInputCommand;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static SInputCommand FishingBoatVisionSkill1OnPress(float time, SInputCommand parentCommand)
	{
		SInputCommand sInputCommand = InputFunctionFishingBoat.FishingBoatVisionSkill1OnPress(time);
		if (!((UnrealScriptStructProxy)(object)sInputCommand != (UnrealScriptStructProxy)null))
		{
			return parentCommand;
		}
		return sInputCommand;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static SInputCommand FishingBoatVisionSkill1OnRelease(float time, SInputCommand parentCommand)
	{
		SInputCommand sInputCommand = InputFunctionFishingBoat.FishingBoatVisionSkill1OnRelease(time);
		if (!((UnrealScriptStructProxy)(object)sInputCommand != (UnrealScriptStructProxy)null))
		{
			return parentCommand;
		}
		return sInputCommand;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static SInputCommand? CreateFishingBoatSprintCommand(int skillId)
	{
		return InputFunctionFishingBoat.CreateFishingBoatSprintCommand(skillId);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static SInputCommand MotorcycleVisionSkill1OnPress(float time, SInputCommand parentCommand)
	{
		SInputCommand sInputCommand = InputFunctionMotorcycle.MotorcycleVisionSkill1OnPress(time);
		if (!((UnrealScriptStructProxy)(object)sInputCommand != (UnrealScriptStructProxy)null))
		{
			return parentCommand;
		}
		return sInputCommand;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static SInputCommand MotorcycleVisionSkill1OnRelease(float time, SInputCommand parentCommand)
	{
		SInputCommand sInputCommand = InputFunctionMotorcycle.MotorcycleVisionSkill1OnRelease(time);
		if (!((UnrealScriptStructProxy)(object)sInputCommand != (UnrealScriptStructProxy)null))
		{
			return parentCommand;
		}
		return sInputCommand;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ExecuteCommandForInputEvent(int entityId, SInputCommand command)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val != null)
		{
			CreatureDataComponent component = val.GetComponent<CreatureDataComponent>();
			if (component != null && component.IsVehicle())
			{
				val.GetComponent<VehicleInputComponent>()?.ExecuteInputCommandDirectly(command, "InputBlueprintFunctionLibrary.ExecuteCommandDirectly");
			}
			else
			{
				val.GetComponent<CharacterInputComponent>()?.ExecuteInputCommandDirectly(command, "InputBlueprintFunctionLibrary.ExecuteCommandDirectly");
			}
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Input/InputBlueprintFunctionLibrary.InputBlueprintFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public InputBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public InputBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected InputBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_PreProcessInput_Implementation(__PreProcessInput_FunctionParams* __Params)
	{
		PreProcessInput(__Params->deltaTime, __Params->gamePaused);
	}

	protected unsafe static void __CPPCALL_PostProcessInput_Implementation(__PostProcessInput_FunctionParams* __Params)
	{
		PostProcessInput(__Params->deltaTime, __Params->gamePaused);
	}

	protected unsafe static void __CPPCALL_IsKeyDown_Implementation(__IsKeyDown_FunctionParams* __Params)
	{
		__Params->__Result = IsKeyDown(__Params->action);
	}

	protected unsafe static void __CPPCALL_GetKeyDownTime_Implementation(__GetKeyDownTime_FunctionParams* __Params)
	{
		__Params->__Result = GetKeyDownTime(__Params->action);
	}

	protected unsafe static void __CPPCALL_GetCommandInterval_Implementation(__GetCommandInterval_FunctionParams* __Params)
	{
		ECommandType commandType = (ECommandType)__Params->commandType;
		__Params->__Result = GetCommandInterval(commandType, __Params->defaultInterval);
	}

	protected unsafe static void __CPPCALL_SetTimeDilation_Implementation(__SetTimeDilation_FunctionParams* __Params)
	{
		SetTimeDilation(__Params->timeDilation);
	}

	protected unsafe static void __CPPCALL_GetActionInputDistributeTag_Implementation(__GetActionInputDistributeTag_FunctionParams* __Params)
	{
		string actionName = FString.ToString((void*)(&__Params->actionName));
		FString.CopyFrom((void*)(&__Params->__Result), GetActionInputDistributeTag(actionName));
	}

	protected unsafe static void __CPPCALL_GetAxisInputDistributeTag_Implementation(__GetAxisInputDistributeTag_FunctionParams* __Params)
	{
		string axisName = FString.ToString((void*)(&__Params->axisName));
		FString.CopyFrom((void*)(&__Params->__Result), GetAxisInputDistributeTag(axisName));
	}

	protected unsafe static void __CPPCALL_GetAllInputDistributeTag_Implementation(__GetAllInputDistributeTag_FunctionParams* __Params)
	{
		TArray<string> allInputDistributeTag = GetAllInputDistributeTag();
		if (allInputDistributeTag != null)
		{
			((UnrealProxyObject)allInputDistributeTag).CopyTo((nint)(&__Params->__Result));
		}
	}

	protected unsafe static void __CPPCALL_HasMoveAxisInput_Implementation(__HasMoveAxisInput_FunctionParams* __Params)
	{
		__Params->__Result = HasMoveAxisInput();
	}

	protected unsafe static void __CPPCALL_HasRightMoveAxisInput_Implementation(__HasRightMoveAxisInput_FunctionParams* __Params)
	{
		__Params->__Result = HasRightMoveAxisInput();
	}

	protected unsafe static void __CPPCALL_CreateSkillCommand_Implementation(__CreateSkillCommand_FunctionParams* __Params)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		UScriptStructStackOnlyPtr val = SInputCommand.StaticStruct();
		byte* num = &__Params->__Result;
		SInputCommand? sInputCommand = CreateSkillCommand(__Params->entityId, __Params->skillId);
		UnrealReflectionUtils.CopyNativeStruct(val, (nint)num, (sInputCommand != null) ? ((UnrealObject)sInputCommand).NativePtr : 0, 1, false);
	}

	protected unsafe static void __CPPCALL_CanResponseInput_Implementation(__CanResponseInput_FunctionParams* __Params)
	{
		__Params->__Result = CanResponseInput(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_CharacterAttackOnPress_Implementation(__CharacterAttackOnPress_FunctionParams* __Params)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		SInputCommand parentCommand = new SInputCommand((nint)(&__Params->parentCommand), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		BP_InputComponent_C orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<BP_InputComponent_C>(__Params->bpInputComp);
		UScriptStructStackOnlyPtr val = SInputCommand.StaticStruct();
		byte* num = &__Params->__Result;
		SInputCommand sInputCommand = CharacterAttackOnPress(__Params->time, parentCommand, orCreateUObjectByNativePointer);
		UnrealReflectionUtils.CopyNativeStruct(val, (nint)num, (sInputCommand != null) ? ((UnrealObject)sInputCommand).NativePtr : 0, 1, false);
	}

	protected unsafe static void __CPPCALL_CharacterAttackOnRelease_Implementation(__CharacterAttackOnRelease_FunctionParams* __Params)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		SInputCommand parentCommand = new SInputCommand((nint)(&__Params->parentCommand), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		BP_InputComponent_C orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<BP_InputComponent_C>(__Params->bpInputComp);
		UScriptStructStackOnlyPtr val = SInputCommand.StaticStruct();
		byte* num = &__Params->__Result;
		SInputCommand sInputCommand = CharacterAttackOnRelease(__Params->time, parentCommand, orCreateUObjectByNativePointer);
		UnrealReflectionUtils.CopyNativeStruct(val, (nint)num, (sInputCommand != null) ? ((UnrealObject)sInputCommand).NativePtr : 0, 1, false);
	}

	protected unsafe static void __CPPCALL_CharacterVisionSkill1OnPress_Implementation(__CharacterVisionSkill1OnPress_FunctionParams* __Params)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		SInputCommand parentCommand = new SInputCommand((nint)(&__Params->parentCommand), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UScriptStructStackOnlyPtr val = SInputCommand.StaticStruct();
		byte* num = &__Params->__Result;
		SInputCommand sInputCommand = CharacterVisionSkill1OnPress(__Params->time, parentCommand);
		UnrealReflectionUtils.CopyNativeStruct(val, (nint)num, (sInputCommand != null) ? ((UnrealObject)sInputCommand).NativePtr : 0, 1, false);
	}

	protected unsafe static void __CPPCALL_CharacterVisionSkill1OnRelease_Implementation(__CharacterVisionSkill1OnRelease_FunctionParams* __Params)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		SInputCommand parentCommand = new SInputCommand((nint)(&__Params->parentCommand), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UScriptStructStackOnlyPtr val = SInputCommand.StaticStruct();
		byte* num = &__Params->__Result;
		SInputCommand sInputCommand = CharacterVisionSkill1OnRelease(__Params->time, parentCommand);
		UnrealReflectionUtils.CopyNativeStruct(val, (nint)num, (sInputCommand != null) ? ((UnrealObject)sInputCommand).NativePtr : 0, 1, false);
	}

	protected unsafe static void __CPPCALL_CharacterVisionSkill2OnPress_Implementation(__CharacterVisionSkill2OnPress_FunctionParams* __Params)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		SInputCommand parentCommand = new SInputCommand((nint)(&__Params->parentCommand), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UScriptStructStackOnlyPtr val = SInputCommand.StaticStruct();
		byte* num = &__Params->__Result;
		SInputCommand sInputCommand = CharacterVisionSkill2OnPress(__Params->time, parentCommand);
		UnrealReflectionUtils.CopyNativeStruct(val, (nint)num, (sInputCommand != null) ? ((UnrealObject)sInputCommand).NativePtr : 0, 1, false);
	}

	protected unsafe static void __CPPCALL_CharacterVisionSkill2OnRelease_Implementation(__CharacterVisionSkill2OnRelease_FunctionParams* __Params)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		SInputCommand parentCommand = new SInputCommand((nint)(&__Params->parentCommand), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UScriptStructStackOnlyPtr val = SInputCommand.StaticStruct();
		byte* num = &__Params->__Result;
		SInputCommand sInputCommand = CharacterVisionSkill2OnRelease(__Params->time, parentCommand);
		UnrealReflectionUtils.CopyNativeStruct(val, (nint)num, (sInputCommand != null) ? ((UnrealObject)sInputCommand).NativePtr : 0, 1, false);
	}

	protected unsafe static void __CPPCALL_FishingBoatVisionSkill1OnPress_Implementation(__FishingBoatVisionSkill1OnPress_FunctionParams* __Params)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		SInputCommand parentCommand = new SInputCommand((nint)(&__Params->parentCommand), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UScriptStructStackOnlyPtr val = SInputCommand.StaticStruct();
		byte* num = &__Params->__Result;
		SInputCommand sInputCommand = FishingBoatVisionSkill1OnPress(__Params->time, parentCommand);
		UnrealReflectionUtils.CopyNativeStruct(val, (nint)num, (sInputCommand != null) ? ((UnrealObject)sInputCommand).NativePtr : 0, 1, false);
	}

	protected unsafe static void __CPPCALL_FishingBoatVisionSkill1OnRelease_Implementation(__FishingBoatVisionSkill1OnRelease_FunctionParams* __Params)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		SInputCommand parentCommand = new SInputCommand((nint)(&__Params->parentCommand), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UScriptStructStackOnlyPtr val = SInputCommand.StaticStruct();
		byte* num = &__Params->__Result;
		SInputCommand sInputCommand = FishingBoatVisionSkill1OnRelease(__Params->time, parentCommand);
		UnrealReflectionUtils.CopyNativeStruct(val, (nint)num, (sInputCommand != null) ? ((UnrealObject)sInputCommand).NativePtr : 0, 1, false);
	}

	protected unsafe static void __CPPCALL_CreateFishingBoatSprintCommand_Implementation(__CreateFishingBoatSprintCommand_FunctionParams* __Params)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		UScriptStructStackOnlyPtr val = SInputCommand.StaticStruct();
		byte* num = &__Params->__Result;
		SInputCommand? sInputCommand = CreateFishingBoatSprintCommand(__Params->skillId);
		UnrealReflectionUtils.CopyNativeStruct(val, (nint)num, (sInputCommand != null) ? ((UnrealObject)sInputCommand).NativePtr : 0, 1, false);
	}

	protected unsafe static void __CPPCALL_MotorcycleVisionSkill1OnPress_Implementation(__MotorcycleVisionSkill1OnPress_FunctionParams* __Params)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		SInputCommand parentCommand = new SInputCommand((nint)(&__Params->parentCommand), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UScriptStructStackOnlyPtr val = SInputCommand.StaticStruct();
		byte* num = &__Params->__Result;
		SInputCommand sInputCommand = MotorcycleVisionSkill1OnPress(__Params->time, parentCommand);
		UnrealReflectionUtils.CopyNativeStruct(val, (nint)num, (sInputCommand != null) ? ((UnrealObject)sInputCommand).NativePtr : 0, 1, false);
	}

	protected unsafe static void __CPPCALL_MotorcycleVisionSkill1OnRelease_Implementation(__MotorcycleVisionSkill1OnRelease_FunctionParams* __Params)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		SInputCommand parentCommand = new SInputCommand((nint)(&__Params->parentCommand), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UScriptStructStackOnlyPtr val = SInputCommand.StaticStruct();
		byte* num = &__Params->__Result;
		SInputCommand sInputCommand = MotorcycleVisionSkill1OnRelease(__Params->time, parentCommand);
		UnrealReflectionUtils.CopyNativeStruct(val, (nint)num, (sInputCommand != null) ? ((UnrealObject)sInputCommand).NativePtr : 0, 1, false);
	}

	protected unsafe static void __CPPCALL_ExecuteCommandForInputEvent_Implementation(__ExecuteCommandForInputEvent_FunctionParams* __Params)
	{
		SInputCommand command = new SInputCommand((nint)(&__Params->command), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		ExecuteCommandForInputEvent(__Params->entityId, command);
	}
}

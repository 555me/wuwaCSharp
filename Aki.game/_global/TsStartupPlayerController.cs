using System;
using Aki.Config;
using CSharpScript.Game.InputSetting;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Controller/TsStartupPlayerController.TsStartupPlayerController_C")]
public class TsStartupPlayerController : TsBasePlayerController, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/Controller/TsStartupPlayerController.TsStartupPlayerController_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	protected override void BindActionHandle()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		base.BindActionHandle();
		foreach (ActionMapping item in InputSettingsConfig.Instance.GetAllActionMappingConfig())
		{
			ActionMapping current = item;
			AddActionHandle(current.ActionName);
		}
	}

	protected override void BindAxisHandle()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		base.BindAxisHandle();
		foreach (AxisMapping item in InputSettingsConfig.Instance.GetAllAxisMappingConfig())
		{
			AxisMapping current = item;
			AddAxisHandle(current.AxisName);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Controller/TsStartupPlayerController.TsStartupPlayerController_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsStartupPlayerController()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsStartupPlayerController(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsStartupPlayerController(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}

using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/Bullet/LogicDataClass/LogicDataCameraModify.LogicDataCameraModify_C")]
public class LogicDataCameraModify : LogicDataBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/Bullet/LogicDataClass/LogicDataCameraModify.LogicDataCameraModify_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_Player;

	private static int __PropertyOffset_Tag;

	private static int __PropertyOffset_Duration;

	private static int __PropertyOffset_BlendIn;

	private static int __PropertyOffset_BlendOut;

	private static int __PropertyOffset_BlendOutInterrupt;

	private static int __PropertyOffset_ModifierSettings;

	private SCameraModifier_Settings? _ModifierSettings;

	private static int __PropertyOffset_ClientType;

	private static int __PropertyOffset_CameraAttachSocket;

	private static int __PropertyOffset_Conditions;

	private TArray<SCameraModifier_Condition>? _Conditions;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe EBulletCameraModifyPlayer Player
	{
		get
		{
			return *(EBulletCameraModifyPlayer*)(((UnrealObject)this).NativePtr + __PropertyOffset_Player);
		}
		set
		{
			*(EBulletCameraModifyPlayer*)(((UnrealObject)this).NativePtr + __PropertyOffset_Player) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FGameplayTag Tag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tag), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float Duration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Duration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Duration) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float BlendIn
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendIn);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendIn) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float BlendOut
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOut);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOut) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float BlendOutInterrupt
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutInterrupt);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutInterrupt) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public SCameraModifier_Settings ModifierSettings
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ModifierSettings ?? (_ModifierSettings = new SCameraModifier_Settings(((UnrealObject)this).NativePtr + __PropertyOffset_ModifierSettings, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCameraModifier_Settings.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ModifierSettings, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe ECameraAnsEffectiveClientType ClientType
	{
		get
		{
			return *(ECameraAnsEffectiveClientType*)(((UnrealObject)this).NativePtr + __PropertyOffset_ClientType);
		}
		set
		{
			*(ECameraAnsEffectiveClientType*)(((UnrealObject)this).NativePtr + __PropertyOffset_ClientType) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string CameraAttachSocket
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraAttachSocket));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraAttachSocket), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<SCameraModifier_Condition> Conditions
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Conditions ?? (_Conditions = new TArray<SCameraModifier_Condition>(((UnrealObject)this).NativePtr + __PropertyOffset_Conditions, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SCameraModifier_Condition>(Conditions, value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/Bullet/LogicDataClass/LogicDataCameraModify.LogicDataCameraModify_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public LogicDataCameraModify()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public LogicDataCameraModify(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected LogicDataCameraModify(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}

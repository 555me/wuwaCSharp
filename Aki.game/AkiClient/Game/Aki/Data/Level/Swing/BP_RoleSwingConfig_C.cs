using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Level.Swing;

[UnrealObjectPath("/Game/Aki/Data/Level/Swing/BP_RoleSwingConfig.BP_RoleSwingConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_RoleSwingConfig_C : BP_BaseSwingConfig_C, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/Data/Level/Swing/BP_RoleSwingConfig.BP_RoleSwingConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SwingAnimation;

	private TArray<SRoleSwingConfig>? _SwingAnimation;

	public TArray<SRoleSwingConfig> SwingAnimation
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SwingAnimation ?? (_SwingAnimation = new TArray<SRoleSwingConfig>(((UnrealObject)this).NativePtr + __PropertyOffset_SwingAnimation, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SRoleSwingConfig>(SwingAnimation, value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Level/Swing/BP_RoleSwingConfig.BP_RoleSwingConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_RoleSwingConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_RoleSwingConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_RoleSwingConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}

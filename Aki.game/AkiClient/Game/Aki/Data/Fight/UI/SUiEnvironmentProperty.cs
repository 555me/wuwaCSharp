using System;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect.Data;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Fight.UI;

[UnrealObjectPath("/Game/Aki/Data/Fight/UI/SUiEnvironmentProperty.SUiEnvironmentProperty")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SUiEnvironmentProperty : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Fight/UI/SUiEnvironmentProperty.SUiEnvironmentProperty";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_IconFrame;

	private FSoftObjectPath? _IconFrame;

	internal static int __PropertyOffset_Icon;

	private FSoftObjectPath? _Icon;

	internal static int __PropertyOffset_IconFull;

	private FSoftObjectPath? _IconFull;

	internal static int __PropertyOffset_WarningPercent;

	internal static int __PropertyOffset_BgColors;

	private TArray<FColor>? _BgColors;

	internal static int __PropertyOffset_BarColors;

	private TArray<FColor>? _BarColors;

	internal static int __PropertyOffset_SceneEffect;

	internal static int __PropertyOffset_Colors;

	private TArray<FColor>? _Colors;

	public FSoftObjectPath IconFrame
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftObjectPath obj = _IconFrame;
			if (obj == null)
			{
				FSoftObjectPath val = new FSoftObjectPath(((UnrealObject)this).NativePtr + __PropertyOffset_IconFrame, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FSoftObjectPath val2 = val;
				_IconFrame = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_IconFrame, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FSoftObjectPath Icon
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftObjectPath obj = _Icon;
			if (obj == null)
			{
				FSoftObjectPath val = new FSoftObjectPath(((UnrealObject)this).NativePtr + __PropertyOffset_Icon, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FSoftObjectPath val2 = val;
				_Icon = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_Icon, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FSoftObjectPath IconFull
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftObjectPath obj = _IconFull;
			if (obj == null)
			{
				FSoftObjectPath val = new FSoftObjectPath(((UnrealObject)this).NativePtr + __PropertyOffset_IconFull, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FSoftObjectPath val2 = val;
				_IconFull = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_IconFull, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe float WarningPercent
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WarningPercent);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WarningPercent) = value;
		}
	}

	public TArray<FColor> BgColors
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BgColors ?? (_BgColors = new TArray<FColor>(((UnrealObject)this).NativePtr + __PropertyOffset_BgColors, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FColor>(BgColors, value);
		}
	}

	public TArray<FColor> BarColors
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BarColors ?? (_BarColors = new TArray<FColor>(((UnrealObject)this).NativePtr + __PropertyOffset_BarColors, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FColor>(BarColors, value);
		}
	}

	public TSoftObjectPtr<EffectScreenPlayData_C> SceneEffect
	{
		get
		{
			return new TSoftObjectPtr<EffectScreenPlayData_C>(((UnrealObject)this).NativePtr + __PropertyOffset_SceneEffect, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_SceneEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TArray<FColor> Colors
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Colors ?? (_Colors = new TArray<FColor>(((UnrealObject)this).NativePtr + __PropertyOffset_Colors, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FColor>(Colors, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Fight/UI/SUiEnvironmentProperty.SUiEnvironmentProperty", ref _ScriptStructPtr));
	}

	public SUiEnvironmentProperty()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SUiEnvironmentProperty(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SUiEnvironmentProperty(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SUiEnvironmentProperty(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SUiEnvironmentProperty(Pointer, MemoryOwner);
	}
}

#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIExtendToggleTextTransition")]
[UnrealStructLayout(744, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 744)]
public class UUIExtendToggleTextTransition : UUIExtendToggleTransitionBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIExtendToggleTextTransition";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TransitionState;

	private FExtendToggleTextTransitionState? _TransitionState;

	internal static int __PropertyOffset_ColorTweener;

	internal static int __PropertyOffset_OutlineColorTweener;

	public FExtendToggleTextTransitionState TransitionState
	{
		get
		{
			FastCheckIsValid();
			return _TransitionState ?? (_TransitionState = new FExtendToggleTextTransitionState(NativePtr + __PropertyOffset_TransitionState, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FExtendToggleTextTransitionState.StaticStruct(), NativePtr + __PropertyOffset_TransitionState, value.NativePtr);
		}
	}

	public unsafe ULTweener? ColorTweener
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULTweener>((void**)(NativePtr + __PropertyOffset_ColorTweener));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ColorTweener), value);
		}
	}

	public unsafe ULTweener? OutlineColorTweener
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULTweener>((void**)(NativePtr + __PropertyOffset_OutlineColorTweener));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_OutlineColorTweener), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIExtendToggleTextTransition()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIExtendToggleTextTransition(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UUIExtendToggleTextTransition()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIExtendToggleTextTransition");
	}

	protected UUIExtendToggleTextTransition(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}

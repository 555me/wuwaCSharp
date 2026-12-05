#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UITextTransition")]
[UnrealStructLayout(920, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 920)]
public class UUITextTransition : UUITransitionBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UITextTransition";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TransitionInfo;

	private FTextTransitionInfo? _TransitionInfo;

	internal static int __PropertyOffset_FontColorTweener;

	internal static int __PropertyOffset_OutlineColorTweener;

	public FTextTransitionInfo TransitionInfo
	{
		get
		{
			FastCheckIsValid();
			return _TransitionInfo ?? (_TransitionInfo = new FTextTransitionInfo(NativePtr + __PropertyOffset_TransitionInfo, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FTextTransitionInfo.StaticStruct(), NativePtr + __PropertyOffset_TransitionInfo, value.NativePtr);
		}
	}

	public unsafe ULTweener? FontColorTweener
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULTweener>((void**)(NativePtr + __PropertyOffset_FontColorTweener));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_FontColorTweener), value);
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

	public UUITextTransition()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUITextTransition(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UUITextTransition()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UITextTransition");
	}

	protected UUITextTransition(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}

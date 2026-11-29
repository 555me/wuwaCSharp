#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UISpriteAnimator")]
[UnrealStructLayout(312, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 312)]
public class UUISpriteAnimator : ULGUIBehaviour, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UISpriteAnimator";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CurFrame;

	internal static int __PropertyOffset_Sprite;

	internal static int __PropertyOffset_SpriteDatas;

	private TArray<ULGUISpriteData_BaseObject>? _SpriteDatas;

	public unsafe float CurFrame
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CurFrame);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CurFrame) = value;
		}
	}

	public unsafe UUISprite? Sprite
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UUISprite>((void**)(NativePtr + __PropertyOffset_Sprite));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Sprite), value);
		}
	}

	public TArray<ULGUISpriteData_BaseObject> SpriteDatas
	{
		get
		{
			FastCheckIsValid();
			return _SpriteDatas ?? (_SpriteDatas = new TArray<ULGUISpriteData_BaseObject>(NativePtr + __PropertyOffset_SpriteDatas, this));
		}
		set
		{
			SpriteDatas.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUISpriteAnimator()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUISpriteAnimator(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetCurFrame(float newCurFrame)
	{
		__SetCurFrame_Internal(NativePtr, newCurFrame);
	}

	public void ResetSpriteImporter()
	{
		__ResetSpriteImporter_Internal(NativePtr);
	}

	public float GetCurFrame()
	{
		return __GetCurFrame_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCurFrame_Internal(nint @this, float newCurFrame);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetSpriteImporter_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetCurFrame_Internal(nint @this);

	static UUISpriteAnimator()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UISpriteAnimator");
	}

	protected UUISpriteAnimator(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}

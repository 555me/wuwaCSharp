using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 8, Size = 72)]
public struct FCScriptMapHelperWrapper
{
	[FieldOffset(0)]
	private nint _vtable;

	[FieldOffset(8)]
	internal nint KeyProp;

	[FieldOffset(16)]
	internal nint ValueProp;

	[FieldOffset(24)]
	internal nint Map;

	[FieldOffset(32)]
	internal FScriptMapLayout MapLayout;

	[FieldOffset(56)]
	internal int MapFlags;

	[FieldOffset(64)]
	internal bool bIsScriptMapAllocated;

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern void* AllocNativeMemory(UnrealReflectionPropertyTypeCode KeyElementTypeCode, nint KeyInnerUStructPtr, int KeyElementSize, int KeyElementMinAlignment, UnrealReflectionPropertyTypeCode ValueElementTypeCode, nint ValueInnerUStructPtr, int ValueElementSize, int ValueElementMinAlignment);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DeallocNativeMemory(nint ScriptMapHelperPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void AllocNativeScriptMap(nint ScriptMapHelperPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetNativeScriptMap(nint ScriptMapHelperPtr, nint ScriptMapPtr, bool bIsNativeScriptMapPtrAllocated);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void MoveAssign(nint DestScriptMapHelperPtr, nint SrcScriptMapPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void MoveTo(nint DestScriptMapPtr, nint SrcScriptMapHelperPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void CopyAssign(nint DestScriptMapHelperPtr, nint SrcScriptMapPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void CopyTo(nint DestScriptMapPtr, nint SrcScriptMapHelperPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern void Add(nint ScriptMapHelperPtr, void* Key, void* Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern bool Remove(nint ScriptMapHelperPtr, void* Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern void* GetKeyPtr(nint ScriptMapHelperPtr, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern void* GetValuePtr(nint ScriptMapHelperPtr, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern void* FindValue(nint ScriptMapHelperPtr, void* Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern int FindIndex(nint ScriptMapHelperPtr, void* Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetMaxIndex(nint ScriptMapHelperPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsValidIndex(nint ScriptMapHelperPtr, int index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int Num(nint ScriptMapHelperPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int Empty(nint ScriptMapHelperPtr, int Slack);
}

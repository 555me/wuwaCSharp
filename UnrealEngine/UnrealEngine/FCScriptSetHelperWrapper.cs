using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 8, Size = 56)]
public struct FCScriptSetHelperWrapper
{
	[FieldOffset(0)]
	private nint _vtable;

	[FieldOffset(8)]
	internal nint ElementProp;

	[FieldOffset(16)]
	internal nint Set;

	[FieldOffset(24)]
	internal FScriptSetLayout SetLayout;

	[FieldOffset(48)]
	internal bool bIsScriptSetAllocated;

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern void* AllocNativeMemory(UnrealReflectionPropertyTypeCode ElementTypeCode, nint InnerUStructPtr, int ElementSize, int ElementMinAlignment);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DeallocNativeMemory(nint ScriptSetHelperPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void AllocNativeScriptSet(nint ScriptSetHelperPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetNativeScriptSet(nint ScriptSetHelperPtr, nint ScriptSetPtr, bool bIsNativeScriptSetPtrAllocated);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void MoveAssign(nint DestScriptSetHelperPtr, nint SrcScriptSetPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void MoveTo(nint DestScriptSetPtr, nint SrcScriptSetHelperPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void CopyAssign(nint DestScriptSetHelperPtr, nint SrcScriptSetPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void CopyTo(nint DestScriptSetPtr, nint SrcScriptSetHelperPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern void Add(nint ScriptSetHelperPtr, void* ElementToAdd);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern bool Remove(nint ScriptSetHelperPtr, void* ElementToRemove);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern int FindIndex(nint ScriptSetHelperPtr, void* ElementToFind);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern void* GetElementPtr(nint ScriptSetHelperPtr, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsValidIndex(nint ScriptSetHelperPtr, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetMaxIndex(nint ScriptSetHelperPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int Num(nint ScriptSetHelperPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int Empty(nint ScriptSetHelperPtr, int Slack);
}

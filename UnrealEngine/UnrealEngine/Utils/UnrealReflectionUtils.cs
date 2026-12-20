using System.Runtime.CompilerServices;

namespace UnrealEngine.Utils;

public class UnrealReflectionUtils
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern void CallUFunctionImpl(nint NativeObjectPtr, nint NativeUFunctionPtr, void* ParamsBuffer);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe static void CallUFunction(nint NativeObjectPtr, nint NativeUFunctionPtr, void* ParamsBuffer)
	{
		CallUFunctionImpl(NativeObjectPtr, NativeUFunctionPtr, ParamsBuffer);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern void CallVirtualUFunctionImpl(nint NativeObjectPtr, nint NativeUFunctionPtr, void* ParamsBuffer);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe static void CallVirtualUFunction(nint NativeObjectPtr, nint NativeUFunctionPtr, void* ParamsBuffer)
	{
		CallVirtualUFunctionImpl(NativeObjectPtr, NativeUFunctionPtr, ParamsBuffer);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern nint GetDefaultObject(UClassStackOnlyPtr Class, bool bCreateIfNeeded = true);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern nint GetUFunctionPtrForClass(UClassStackOnlyPtr Class, FName FunctionName, out int ParamSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern nint GetUFunctionPtr(nint NativeObjectPtr, FName FunctionName);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static nint GetUFunctionPtrChecked(nint NativeObjectPtr, FName FunctionName)
	{
		nint uFunctionPtr = GetUFunctionPtr(NativeObjectPtr, FunctionName);
		if (uFunctionPtr == 0)
		{
			throw new UFunctionPtrIsNullException();
		}
		return uFunctionPtr;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern nint GetUFunctionPtrAndSize(nint NativeObjectPtr, FName FunctionName, out int PropertySize);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static nint GetUFunctionPtrAndSizeChecked(nint NativeObjectPtr, FName FunctionName, out int PropertySize)
	{
		nint uFunctionPtrAndSize = GetUFunctionPtrAndSize(NativeObjectPtr, FunctionName, out PropertySize);
		if (uFunctionPtrAndSize == 0)
		{
			throw new UFunctionPtrIsNullException();
		}
		return uFunctionPtrAndSize;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern nint GetUFunctionPtrAndSizePack(nint NativeObjectPtr, FName FunctionName, out int PropertySize, out int PropertyPackMinusOne);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static nint GetUFunctionPtrAndSizePackChecked(nint NativeObjectPtr, FName FunctionName, out int PropertySize, out int PropertyPackMinusOne)
	{
		nint uFunctionPtrAndSizePack = GetUFunctionPtrAndSizePack(NativeObjectPtr, FunctionName, out PropertySize, out PropertyPackMinusOne);
		if (uFunctionPtrAndSizePack == 0)
		{
			throw new UFunctionPtrIsNullException();
		}
		return uFunctionPtrAndSizePack;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern nint GetUFunctionPtrAndSizeAndNeedVirtual(nint NativeObjectPtr, FName FunctionName, UClassStackOnlyPtr CompareClass, out int PropertySize, out bool NeedVirtual);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool GetUFunctionPtrAndSizeAndNeedVirtualChecked(nint NativeObjectPtr, FName FunctionName, UClassStackOnlyPtr CompareClass, out nint FunctionPtr, out int PropertySize)
	{
		FunctionPtr = GetUFunctionPtrAndSizeAndNeedVirtual(NativeObjectPtr, FunctionName, CompareClass, out PropertySize, out var NeedVirtual);
		if (FunctionPtr == 0)
		{
			throw new UFunctionPtrIsNullException();
		}
		return NeedVirtual;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern nint GetUFunctionPtrAndSizeAndParamSize(nint NativeObjectPtr, FName FunctionName, out int PropertySize, out int ParamSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern void CallUFunction_Fast(nint NativeObjectPtr, nint NativeUFunctionPtr, void* ParamsBuffer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern nint AllocNativeStruct(UScriptStructStackOnlyPtr NativeUStructPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DestroyAndDeallocNativeStruct(UScriptStructStackOnlyPtr NativeUStructPtr, nint Dest, int ArrayDim = 1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern void InitializeStruct(UScriptStructStackOnlyPtr NativeUStructPtr, void* Dest, int ArrayDim = 1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern void DestroyStruct(UScriptStructStackOnlyPtr NativeUStructPtr, void* Dest, int ArrayDim = 1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void CopyNativeStruct(UScriptStructStackOnlyPtr NativeUStructPtr, nint Dest, nint Src, int ArrayDim = 1, bool bShouldInitialize = false);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool CompareNativeStruct(UScriptStructStackOnlyPtr NativeUStructPtr, nint Dest, nint Src);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int FindNativeStructIndexInArray(UScriptStructStackOnlyPtr NativeStructPtr, nint ArrayPtr, nint StructPtr, int ArrayDim);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void GetUScriptStructProps(UScriptStructStackOnlyPtr NativeStructPtr, out int size, out int minAlignment, out int propertiesSize);

	public static int GetUScriptStructSize(UScriptStructStackOnlyPtr staticStruct)
	{
		GetUScriptStructProps(staticStruct, out var size, out var _, out var _);
		return size;
	}

	public static int GetUScriptStructMinAlignment(UScriptStructStackOnlyPtr staticStruct)
	{
		GetUScriptStructProps(staticStruct, out var _, out var minAlignment, out var _);
		return minAlignment;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern bool GetUFunctionReflection(UScriptStructStackOnlyPtr Function, FScriptArray* OutParameterTypes);
}

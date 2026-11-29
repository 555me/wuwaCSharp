using System.Reflection;
using System.Runtime.CompilerServices;
using UnrealEngine.Service;

namespace UnrealEngine;

public sealed class StringArrayProcessor : NativeArrayProcessorBase<string>
{
	public StringArrayProcessor()
	{
		RequireConstructAndDestruct = true;
		HasGetTypeHash = true;
		UnrealStructLayoutAttribute customAttribute = typeof(FString).GetCustomAttribute<UnrealStructLayoutAttribute>();
		Size = customAttribute.Size;
		MinAlignment = customAttribute.Pack;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override string Get(nint Data, int Index)
	{
		return FString.ToString((void*)(Data + Index * Size));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void Set(nint Data, int Index, string? Value)
	{
		FString.CopyFrom((void*)(Data + Index * Size), Value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override int FindIndex(nint Data, int Num, string? Value)
	{
		if (Value == null)
		{
			Value = string.Empty;
		}
		fixed (char* ptr = Value)
		{
			return FString.FindIndex(Data, Num, new FCSharpStringView(ptr, Value.Length));
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void ConstructValues(nint Data, int Index, int Count)
	{
		FString.NativeConstruct((FString*)(Data + Index * Size), Count);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void DestructValues(nint Data, int Index, int Count)
	{
		FString.NativeDestruct((FString*)(Data + Index * Size), Count);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void CopyTo(nint Data, nint Dest, int Num)
	{
		FString.NativeCopy((FString*)Dest, (FString*)Data, Num);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void* GetElementPtr(ref string Value, ref bool bRequireToDelete)
	{
		bRequireToDelete = true;
		if (Value == null || Value.Length == 0)
		{
			return FString.Alloc(default(FCSharpStringView));
		}
		fixed (char* ptr = Value)
		{
			return FString.Alloc(new FCSharpStringView(ptr, Value.Length));
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void DeleteElementPtr(void* Data)
	{
		FString.Delete((FString*)Data);
	}
}

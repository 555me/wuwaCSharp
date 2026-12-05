using System;
using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Typing;

public static class KuroGasStaticLibrary
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void SetMultiAttributesValue_Internal(nint attributeSet, nint multiAttributes, nint baseValues, nint currentValues);

	public static void SetMultiAttributesValue(UBaseAttributeSet? attributeSet, ref TArray<int> multiAttributes, ref TArray<float> baseValues, ref TArray<float> currentValues)
	{
		if (attributeSet == null || !((UnrealObject)attributeSet).IsValid())
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)64, "[KuroGasStaticLibrary.SetMultiAttributesValue] attributeSet", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			SetMultiAttributesValue_Internal(((UnrealObject)attributeSet).NativePtr, ((UnrealObject)multiAttributes).NativePtr, ((UnrealObject)baseValues).NativePtr, ((UnrealObject)currentValues).NativePtr);
		}
	}
}

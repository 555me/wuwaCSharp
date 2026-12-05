using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Typing;

public class KuroCharacterShadowLibrary
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Set_Internal(in FGuid a);

	public static void Set(in FGuid a)
	{
		Set_Internal(in a);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void SetR_Internal(in FArrayBuffer view);

	public static void SetR(in FArrayBuffer view)
	{
		SetR_Internal(in view);
	}
}

using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Typing;

public static class GameplayTagsManager
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern string GetOriginalTag_Internal(in FName tagName);

	public static string GetOriginalTag(in FName tagName)
	{
		return GetOriginalTag_Internal(in tagName);
	}
}

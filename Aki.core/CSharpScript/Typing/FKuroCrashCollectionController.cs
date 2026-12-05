using System;
using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Typing;

public static class FKuroCrashCollectionController
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Initialize_Internal(nint world, FName actorLocationName, FName actorRotationName, FName cameraLocationName, FName cameraRotationName, FName worldName);

	public static void Initialize(UWorld? world, FName actorLocationName, FName actorRotationName, FName cameraLocationName, FName cameraRotationName, FName worldName)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (world == null || !((UnrealObject)world).IsValid())
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)64, "[FKuroCrashCollectionController.Initialize] World为空", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			Initialize_Internal(((UnrealObject)world).NativePtr, actorLocationName, actorRotationName, cameraLocationName, cameraRotationName, worldName);
		}
	}
}

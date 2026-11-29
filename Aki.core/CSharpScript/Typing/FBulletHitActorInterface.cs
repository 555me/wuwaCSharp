using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Typing;

public static class FBulletHitActorInterface
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Execute_OnBulletHit_Internal(nint obj, int bulletEntityId, FVector hitPoint);

	public static void Execute_OnBulletHit(UObject? obj, int bulletEntityId, FVector hitPoint)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (obj == null || !((UnrealObject)obj).IsValid())
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)64, "[FBulletHitActorInterface.Execute_OnBulletHit] UObject为空", ("BulletEntityId", (object)bulletEntityId));
		}
		else
		{
			Execute_OnBulletHit_Internal(((UnrealObject)obj).NativePtr, bulletEntityId, hitPoint);
		}
	}
}

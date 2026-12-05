using System;
using Aki.Config;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera;
using CSharpScript.Game;
using UnrealEngine;

public static class PhotoModeCollisionHelper
{
	private const string COLLISION_DEBUG_KEY = "PhotoModeCollision";

	public static bool IsModeCollisionBlocked(PhotoCameraType mode, out string? tips)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		tips = null;
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		TsBaseCharacter tsBaseCharacter = characterActorComponent?.Actor;
		if (characterActorComponent == null || tsBaseCharacter == null)
		{
			return false;
		}
		float defaultRadius = characterActorComponent.DefaultRadius;
		float modeCollisionRadius = PhotographConfig.Instance.GetModeCollisionRadius(mode, defaultRadius);
		if (modeCollisionRadius == defaultRadius)
		{
			return false;
		}
		UTraceCapsuleElement val = new UTraceCapsuleElement();
		((UTraceBaseElement)val).bIsSingle = true;
		((UTraceBaseElement)val).bIgnoreSelf = true;
		((UTraceBaseElement)val).bTraceComplex = false;
		((UTraceBaseElement)val).WorldContextObject = (UObject)(object)GlobalData.World;
		((UTraceBaseElement)val).SetTraceTypeQuery(KuroTraceTypeQuery.IkGround);
		float num = (float)((double)modeCollisionRadius * characterActorComponent.ActorScaleProxy.X);
		float num2 = Math.Max(characterActorComponent.ScaledHalfHeight, num);
		val.Radius = num;
		val.HalfHeight = num2;
		((UTraceBaseElement)val).ActorsToIgnore.Add((AActor)(object)tsBaseCharacter);
		Vector val2 = Vector.Create((IVector)(object)characterActorComponent.ActorLocationProxy);
		GravityUtils.Instance.AddZnInGravityForActor(characterActorComponent, val2, num2 - characterActorComponent.ScaledHalfHeight);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)val, (IVector)(object)val2);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)val, (IVector)(object)val2);
		if (SundryModel.Instance.GetModuleDebugLevel("PhotoModeCollision") > 0)
		{
			((UTraceBaseElement)val).SetDrawDebugTrace((EDrawDebugTrace)2);
			((UTraceBaseElement)val).DrawTime = 5f;
			((UTraceBaseElement)val).SetTraceColor(0f, 1f, 0f, 1f);
			((UTraceBaseElement)val).SetTraceHitColor(1f, 0f, 0f, 1f);
		}
		else
		{
			((UTraceBaseElement)val).SetDrawDebugTrace((EDrawDebugTrace)0);
		}
		if (TraceElementCommon.Instance.CapsuleTrace(val, "PhotoModeCollisionHelper.IsModeCollisionBlocked"))
		{
			UKuroHitResult hitResult = ((UTraceBaseElement)val).HitResult;
			if (hitResult != null && hitResult.bBlockingHit)
			{
				Nullable photoModeConfigByType = PhotographConfig.Instance.GetPhotoModeConfigByType((int)mode);
				object obj;
				if (!photoModeConfigByType.HasValue)
				{
					obj = null;
				}
				else
				{
					PhotoMode valueOrDefault = photoModeConfigByType.GetValueOrDefault();
					obj = valueOrDefault.CollisionBlockedTip;
				}
				tips = (string?)obj;
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("Mode", mode.ToString());
				buffer[1] = ("CheckRadius", val.Radius);
				buffer[2] = ("HalfHeight", val.HalfHeight);
				instance.Info((ELogModule)228, (ELogAuthor)72, "拍照模式预检:放大碰撞体会与场景碰撞,禁止进入", (ReadOnlySpan<(string, object)>)buffer);
				return true;
			}
		}
		return false;
	}
}

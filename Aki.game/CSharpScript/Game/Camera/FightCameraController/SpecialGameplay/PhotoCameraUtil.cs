using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera;
using CSharpScript.Game.Module.RoleUi;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public class PhotoCameraUtil
{
	[StaticVariableRuleIgnore]
	private static readonly HashSet<PhotoCameraType> PhotoModeAllowCharacterMoveSet = new HashSet<PhotoCameraType>
	{
		PhotoCameraType.Selfie,
		PhotoCameraType.FirstPerson
	};

	public static bool IsModeAllowCharacterMove(PhotoCameraType? mode)
	{
		if (mode.HasValue)
		{
			return PhotoModeAllowCharacterMoveSet.Contains(mode.Value);
		}
		return false;
	}

	public static bool IsMoveBlocked()
	{
		PhotoJoystickOwnerController currentJoystickOwner = PhotographController.Instance.CurrentJoystickOwner;
		if (currentJoystickOwner != null)
		{
			return currentJoystickOwner.Current != EPhotoJoystickOwner.CameraMove;
		}
		return false;
	}

	public static bool IsInCursorMode()
	{
		PhotoJoystickOwnerController currentJoystickOwner = PhotographController.Instance.CurrentJoystickOwner;
		if (currentJoystickOwner != null)
		{
			return currentJoystickOwner.Current == EPhotoJoystickOwner.Cursor;
		}
		return false;
	}

	public static bool IsCameraMoveBlockedByUi()
	{
		PhotoJoystickOwnerController currentJoystickOwner = PhotographController.Instance.CurrentJoystickOwner;
		if (currentJoystickOwner != null && currentJoystickOwner.Current != EPhotoJoystickOwner.CameraMove)
		{
			return currentJoystickOwner.Current != EPhotoJoystickOwner.Cursor;
		}
		return false;
	}

	public static float ReverseFovByRange(float value, float minFov, float maxFov)
	{
		return MathUtils.Instance.RangeClamp(value, minFov, maxFov, maxFov, minFov);
	}

	public static EPhotoCameraBodyType ToPhotoCameraBodyType(string? roleBody)
	{
		if (string.IsNullOrEmpty(roleBody))
		{
			return EPhotoCameraBodyType.None;
		}
		if (!Enum.TryParse<EPhotoCameraBodyType>(roleBody, out var result))
		{
			Log.Instance.Error((ELogModule)228, (ELogAuthor)72, "拍照体型:配表体型字符串在EPhotoCameraBodyType中没有同名枚举,请先在蓝图枚举中补充", new ReadOnlySpan<(string, object)>(("RoleBody", (object)roleBody)));
			return EPhotoCameraBodyType.None;
		}
		return result;
	}

	public static EPhotoCameraBodyType GetBodyType(int roleId, EMorphType morphType)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (morphType == EMorphType.默认形态)
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
			if (!roleConfig.HasValue)
			{
				Log.Instance.Error((ELogModule)228, (ELogAuthor)72, "拍照体型:默认形态取不到角色配置", new ReadOnlySpan<(string, object)>(("RoleId", (object)roleId)));
				return EPhotoCameraBodyType.None;
			}
			RoleInfo value = roleConfig.Value;
			return ToPhotoCameraBodyType(value.RoleBody);
		}
		Nullable config = ConfigPhotoRoleBodyByRoleIdAndMorph.GetConfig(roleId, (int)morphType, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("RoleId", roleId);
			buffer[1] = ("Morph", (int)morphType);
			instance.Error((ELogModule)228, (ELogAuthor)72, "拍照体型:非默认形态在拍照体型表中没有配置", (ReadOnlySpan<(string, object)>)buffer);
			return EPhotoCameraBodyType.None;
		}
		PhotoRoleBody value2 = config.Value;
		return ToPhotoCameraBodyType(value2.RoleBody);
	}
}

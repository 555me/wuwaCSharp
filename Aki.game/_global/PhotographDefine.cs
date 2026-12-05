using System;
using System.Collections.Generic;
using UnrealEngine;

public class PhotographDefine
{
	public const int DEFAULT_FOV = 60;

	public const int MIN_FOV = 30;

	public const int MAX_FOV = 90;

	public const int MAX_DISTANCE_VALUE = 9999999;

	public const int DEFAULT_FILTER_CONFIGID = 1;

	public const int FILTER_MIN_STRENGTH = 0;

	public const int FILTER_MAX_STREGNTH = 100;

	public const int FILTER_DEFAULT_STRENGTH = 100;

	public const int DEFAULT_PHOTO_LIGHT_ID = 1;

	public const int ENV_TIME_MIN = 0;

	public const int ENV_TIME_MAX = 24;

	public const int DEFAULT_MANUAL_FOCUS_DISTANCE = 300;

	public const int DEFAULT_FOCAL_LENTGH = 35;

	public const int DEFAULT_APERTURE = 0;

	public const int MIN_TOUCH_MOVE_DIFFERENCE = -50000;

	public const int MAX_TOUCH_MOVE_DIFFERENCE = 50000;

	public static readonly FName SPAWN_SOCKET_NAME = new FName("CameraPosition");

	public const float SCREEN_SHOT_TEXTURE_SCALE = 1.5f;

	public const int MAX_HIGH_RES_MULTIPLIER = 4;

	public const int MIN_HIGH_RES_MULTIPLIER = 1;

	public const int MAX_LOD_BIAS = -7;

	public const int DEFAULT_LOD_BIAS = 0;

	public const int FIRST_SHARE_DROP_ID = 90005;

	public const float PHOTOGRAPH_CAMERA_BLEND_OUT = 0.5f;

	public static readonly FName ignoreTouchTag = new FName("IgnoreTouch");

	public const int DEFAULT_SHARE_WIDTH = 1750;

	public const int DEFAULT_SHARE_HEIGHT = 986;

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EPhotoTabType, Func<PhotoDetailPanelBase>> PhotoTabDetailPanelMap = new Dictionary<EPhotoTabType, Func<PhotoDetailPanelBase>>
	{
		{
			EPhotoTabType.Setting,
			() => new PhotoSettingPanel()
		},
		{
			EPhotoTabType.Filter,
			() => new PhotoFilterPanel()
		},
		{
			EPhotoTabType.Light,
			() => new PhotoLightPanel()
		},
		{
			EPhotoTabType.Environment,
			() => new PhotoEnvironmentPanel()
		},
		{
			EPhotoTabType.Character,
			() => new PhotoCharacterPanel()
		},
		{
			EPhotoTabType.Decoration,
			() => new PhotoDecorationPanel()
		}
	};

	static PhotographDefine()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
	}
}

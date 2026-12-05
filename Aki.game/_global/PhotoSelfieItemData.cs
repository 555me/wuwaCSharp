using System;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;

public class PhotoSelfieItemData : IComparable<PhotoSelfieItemData>
{
	public int Id;

	public EPhotoCharacterSubTabType SubTabType;

	public Nullable MotionConfig;

	public Nullable ExpressionConfig;

	private bool IsMotion => SubTabType == EPhotoCharacterSubTabType.Motion;

	public string Icon
	{
		get
		{
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			object obj;
			if (!IsMotion)
			{
				ref Nullable expressionConfig = ref ExpressionConfig;
				if (!expressionConfig.HasValue)
				{
					obj = null;
				}
				else
				{
					PhotoExpression valueOrDefault = expressionConfig.GetValueOrDefault();
					obj = valueOrDefault.Icon;
				}
			}
			else
			{
				ref Nullable motionConfig = ref MotionConfig;
				if (!motionConfig.HasValue)
				{
					obj = null;
				}
				else
				{
					PhotoSelfieMontage valueOrDefault2 = motionConfig.GetValueOrDefault();
					obj = valueOrDefault2.Icon;
				}
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public string Name
	{
		get
		{
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			object obj;
			if (!IsMotion)
			{
				ref Nullable expressionConfig = ref ExpressionConfig;
				if (!expressionConfig.HasValue)
				{
					obj = null;
				}
				else
				{
					PhotoExpression valueOrDefault = expressionConfig.GetValueOrDefault();
					obj = valueOrDefault.Name;
				}
			}
			else
			{
				ref Nullable motionConfig = ref MotionConfig;
				if (!motionConfig.HasValue)
				{
					obj = null;
				}
				else
				{
					PhotoSelfieMontage valueOrDefault2 = motionConfig.GetValueOrDefault();
					obj = valueOrDefault2.Name;
				}
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public int RelativeItem
	{
		get
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			int? num;
			if (!IsMotion)
			{
				ref Nullable expressionConfig = ref ExpressionConfig;
				if (!expressionConfig.HasValue)
				{
					num = null;
				}
				else
				{
					PhotoExpression valueOrDefault = expressionConfig.GetValueOrDefault();
					num = valueOrDefault.RelativeItem;
				}
			}
			else
			{
				ref Nullable motionConfig = ref MotionConfig;
				if (!motionConfig.HasValue)
				{
					num = null;
				}
				else
				{
					PhotoSelfieMontage valueOrDefault2 = motionConfig.GetValueOrDefault();
					num = valueOrDefault2.RelativeItem;
				}
			}
			int? num2 = num;
			return num2.GetValueOrDefault();
		}
	}

	public bool IsDefault
	{
		get
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			bool? flag;
			if (!IsMotion)
			{
				ref Nullable expressionConfig = ref ExpressionConfig;
				if (!expressionConfig.HasValue)
				{
					flag = null;
				}
				else
				{
					PhotoExpression valueOrDefault = expressionConfig.GetValueOrDefault();
					flag = valueOrDefault.IsDefault;
				}
			}
			else
			{
				ref Nullable motionConfig = ref MotionConfig;
				if (!motionConfig.HasValue)
				{
					flag = null;
				}
				else
				{
					PhotoSelfieMontage valueOrDefault2 = motionConfig.GetValueOrDefault();
					flag = valueOrDefault2.IsDefault;
				}
			}
			bool? flag2 = flag;
			return flag2 == true;
		}
	}

	public int MontageConfigDtId
	{
		get
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			int? num;
			if (!IsMotion)
			{
				ref Nullable expressionConfig = ref ExpressionConfig;
				if (!expressionConfig.HasValue)
				{
					num = null;
				}
				else
				{
					PhotoExpression valueOrDefault = expressionConfig.GetValueOrDefault();
					num = valueOrDefault.MontageConfigDtId;
				}
			}
			else
			{
				ref Nullable motionConfig = ref MotionConfig;
				if (!motionConfig.HasValue)
				{
					num = null;
				}
				else
				{
					PhotoSelfieMontage valueOrDefault2 = motionConfig.GetValueOrDefault();
					num = valueOrDefault2.MontageConfigDtId;
				}
			}
			int? num2 = num;
			return num2.GetValueOrDefault();
		}
	}

	public ESelfieMontageType MontageType
	{
		get
		{
			if (!IsMotion)
			{
				return ESelfieMontageType.FacePerform;
			}
			return ESelfieMontageType.UpperPerform;
		}
	}

	public int SortId
	{
		get
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			int? num;
			if (!IsMotion)
			{
				ref Nullable expressionConfig = ref ExpressionConfig;
				if (!expressionConfig.HasValue)
				{
					num = null;
				}
				else
				{
					PhotoExpression valueOrDefault = expressionConfig.GetValueOrDefault();
					num = valueOrDefault.SortId;
				}
			}
			else
			{
				ref Nullable motionConfig = ref MotionConfig;
				if (!motionConfig.HasValue)
				{
					num = null;
				}
				else
				{
					PhotoSelfieMontage valueOrDefault2 = motionConfig.GetValueOrDefault();
					num = valueOrDefault2.SortId;
				}
			}
			int? num2 = num;
			return num2.GetValueOrDefault();
		}
	}

	public int CompareTo(PhotoSelfieItemData other)
	{
		if (IsDefault != other.IsDefault)
		{
			if (!IsDefault)
			{
				return 1;
			}
			return -1;
		}
		bool flag = PhotoUnlockAnimPlayer.IsUnlockAnimationUnplayed(RelativeItem);
		bool flag2 = PhotoUnlockAnimPlayer.IsUnlockAnimationUnplayed(other.RelativeItem);
		if (flag != flag2)
		{
			if (!flag)
			{
				return 1;
			}
			return -1;
		}
		bool flag3 = PhotoUnlockAnimPlayer.IsUnlockByItem(RelativeItem);
		bool flag4 = PhotoUnlockAnimPlayer.IsUnlockByItem(other.RelativeItem);
		if (flag3 != flag4)
		{
			if (!flag3)
			{
				return 1;
			}
			return -1;
		}
		return SortId.CompareTo(other.SortId);
	}

	public static PhotoSelfieItemData FromMotion(PhotoSelfieMontage cfg)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		return new PhotoSelfieItemData
		{
			SubTabType = EPhotoCharacterSubTabType.Motion,
			Id = cfg.Id,
			MotionConfig = cfg
		};
	}

	public static PhotoSelfieItemData FromExpression(PhotoExpression cfg)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		return new PhotoSelfieItemData
		{
			SubTabType = EPhotoCharacterSubTabType.Expression,
			Id = cfg.Id,
			ExpressionConfig = cfg
		};
	}
}

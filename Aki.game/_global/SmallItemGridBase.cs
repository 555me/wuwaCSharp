using System;

public abstract class SmallItemGridBase : IMediumItemGridBase
{
	public object? Data;

	public int? SkinId;

	public bool? IsIconHide;

	public int? ItemConfigId;

	public string? BottomTextId;

	public object[]? BottomTextParameter;

	public string? BottomText;

	public string? IconPath;

	public bool? IsQualityHidden;

	public string? QualityIconResourceId;

	public string? QualityIcon;

	public int? QualityId;

	public Nullable QualityType;

	public bool? IsDisable;

	public string? TopRightTextId;

	public object?[]? TopRightTextParameter;

	public string? TopRightText;

	public string? TopRightTextBgColor;

	public string? TopRightTextColor;

	public string? RightTopValue;

	public bool? IsRedDotVisible;

	public bool? IsDoubleRewardVisible;

	public string? SpriteIconPath;

	public abstract ESmallItemGridType Type { get; }
}

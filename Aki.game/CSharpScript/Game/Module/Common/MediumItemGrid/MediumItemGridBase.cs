using System;

namespace CSharpScript.Game.Module.Common.MediumItemGrid;

public abstract class MediumItemGridBase : IMediumItemGridBase
{
	public object? Data;

	public int? ItemConfigId;

	public string? BottomTextId;

	public object[]? BottomTextParameter;

	public string? BottomText;

	public bool? IsOmitBottomText;

	public string? IconPath;

	public int? QualityId;

	public string? QualityIcon;

	public Nullable QualityType;

	public bool? IsQualityHidden;

	public string? SpriteIconPath;

	public string? LeftUpperIconPath;

	public abstract EMediumItemGridType Type { get; }
}

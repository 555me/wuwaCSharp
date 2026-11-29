public interface IAttributeInfo
{
	string? Name { get; set; }

	string? IconPath { get; set; }

	bool? ShowArrow { get; set; }

	string? PreText { get; set; }

	string? CurText { get; set; }

	bool? IsNormalBg { get; set; }

	bool? InnerShowBg { get; set; }

	bool? IsLine { get; set; }
}

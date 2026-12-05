public static class ELogoSizeExtensions
{
	public static string ToValue(this ELogoSize size)
	{
		return size switch
		{
			ELogoSize.Small => "36", 
			ELogoSize.Medium => "40", 
			ELogoSize.Large => "52", 
			_ => "36", 
		};
	}
}

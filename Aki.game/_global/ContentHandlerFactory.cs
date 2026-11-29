using System;

public static class ContentHandlerFactory
{
	public static IContentHandler<T> CreateContentHandler<T>(Action<T> showItem, Action<T, RoleFavorContentItem>? playContent = null) where T : RoleFavorContentDataBase
	{
		return new ContentHandler<T>(showItem, playContent);
	}
}

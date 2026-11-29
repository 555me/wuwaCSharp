using System;

public class ContentHandler<T> : IContentHandler<T>, IContentHandler where T : RoleFavorContentDataBase
{
	private Action<T> ShowItemAction;

	private Action<T, RoleFavorContentItem>? PlayContentAction;

	public ContentHandler(Action<T> showItem, Action<T, RoleFavorContentItem>? playContent)
	{
		ShowItemAction = showItem;
		PlayContentAction = playContent;
	}

	public void ShowItem(T contentData)
	{
		ShowItemAction(contentData);
	}

	public void PlayContent(T contentData, RoleFavorContentItem roleFavorContentItem)
	{
		PlayContentAction?.Invoke(contentData, roleFavorContentItem);
	}

	void IContentHandler.ShowItem(RoleFavorContentDataBase contentData)
	{
		ShowItem((T)contentData);
	}

	void IContentHandler.PlayContent(RoleFavorContentDataBase contentData, RoleFavorContentItem roleFavorContentItem)
	{
		PlayContent((T)contentData, roleFavorContentItem);
	}
}

public interface IContentHandler
{
	void ShowItem(RoleFavorContentDataBase contentData);

	void PlayContent(RoleFavorContentDataBase contentData, RoleFavorContentItem roleFavorContentItem);
}
public interface IContentHandler<T> : IContentHandler where T : RoleFavorContentDataBase
{
	void ShowItem(T contentData);

	void PlayContent(T contentData, RoleFavorContentItem roleFavorContentItem);
}

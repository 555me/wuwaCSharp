using Aki.Protocol;

public class PayShopRecommendData
{
	public int Id;

	public int RecommendType;

	public int RecommendId;

	public string TabName = "";

	public string PrefabPath = "";

	public int Sort;

	public bool Show = true;

	public string TabImage = "";

	public void Phrase(PayShopRecommendConfigInfo info)
	{
		Id = info.Id;
		RecommendType = info.RecommendType;
		RecommendId = info.RecommendId;
		TabName = info.TabName;
		PrefabPath = info.PrefabPath;
		Sort = info.Sort;
		Show = info.Show;
		TabImage = info.TabImage;
	}
}

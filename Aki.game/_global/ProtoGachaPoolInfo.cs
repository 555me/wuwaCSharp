using System;
using Aki.Config;
using Aki.Protocol;

public class ProtoGachaPoolInfo
{
	public int Id;

	public double BeginTime;

	public double EndTime;

	public int Sort;

	public string Title = "";

	public string Description = "";

	public int UiType;

	public string ThemeColor = "";

	public int[] ShowIdList = Array.Empty<int>();

	public int[] UpList = Array.Empty<int>();

	public int[] PreviewIdList = Array.Empty<int>();

	public string ComplianceDetail = "";

	public ProtoGachaPoolInfo(GachaPoolInfo poolInfo)
	{
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		Id = poolInfo.Id;
		BeginTime = MathUtils.Instance.LongToNumber(poolInfo.BeginTime);
		EndTime = MathUtils.Instance.LongToNumber(poolInfo.EndTime);
		Title = poolInfo.Title;
		Description = poolInfo.SummaryDescribe;
		UiType = poolInfo.UIType;
		ThemeColor = poolInfo.ThemeColor;
		int[] array = new int[poolInfo.ShowIdList.Count];
		poolInfo.ShowIdList.CopyTo(array, 0);
		ShowIdList = array;
		int[] array2 = new int[poolInfo.UpList.Count];
		poolInfo.UpList.CopyTo(array2, 0);
		UpList = array2;
		int[] array3 = new int[poolInfo.PreviewIdList.Count];
		poolInfo.PreviewIdList.CopyTo(array3, 0);
		PreviewIdList = array3;
		ComplianceDetail = poolInfo.ComplianceDetail;
		Nullable gachaPoolConfig = GachaConfig.Instance.GetGachaPoolConfig(Id);
		if (gachaPoolConfig.HasValue)
		{
			GachaPool value = gachaPoolConfig.Value;
			Sort = value.Sort;
		}
	}
}

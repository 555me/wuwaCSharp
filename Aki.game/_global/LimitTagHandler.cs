using System;
using System.Collections.Generic;

public class LimitTagHandler
{
	private const int MAX_PRIORITY = 3;

	public int TagId;

	public double Priority;

	public bool TagExist;

	public Action<bool> CallBack;

	public List<int> MutuallyTags = new List<int>();

	public bool Active;

	public LimitTagHandler(int tagId, int priority, bool tagExist, Action<bool> callBack)
	{
		TagId = tagId;
		Priority = MathUtils.Instance.Clamp(priority, 0, 3);
		TagExist = tagExist;
		CallBack = callBack;
	}
}

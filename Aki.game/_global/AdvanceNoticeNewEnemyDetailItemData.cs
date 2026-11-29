using System;
using System.Collections.Generic;
using Aki.Config;

public class AdvanceNoticeNewEnemyDetailItemData
{
	public string Title = "";

	public object[] TitleArgs = Array.Empty<object>();

	public List<PhantomFetterGroup> FetterSuitList = new List<PhantomFetterGroup>();

	public string DescText = "";

	public bool TitleChangeColor;
}

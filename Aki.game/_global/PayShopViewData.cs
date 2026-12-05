using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;

public class PayShopViewData : UiViewData
{
	public PayShopDefine.EPayShopTabType PayShopId = PayShopDefine.EPayShopTabType.Recommend;

	public int? SwitchId;

	public int? RecommendId;

	public List<int> ShowShopIdList = new List<int>();

	public Func<PayShopJumpParam>? JumpTabResolver;
}

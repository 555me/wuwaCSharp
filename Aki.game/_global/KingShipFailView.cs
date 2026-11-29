using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class KingShipFailView : UiViewBase
{
	private class EComponentDefine
	{
		public const int TitleText = 0;

		public const int DesText = 1;

		public const int CloseBtn = 2;
	}

	public KingShipFailView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnClickCloseBtn)) };
	}

	protected override void OnStart()
	{
		int cardId = ((IKingShipFailViewData)OpenParam).CardId;
		string configTextByKey = PublicUtil.Instance.GetConfigTextByKey("ReignsCard_" + cardId + "_CardDesc");
		GetText(1).SetText(configTextByKey, true);
		string configTextByKey2 = PublicUtil.Instance.GetConfigTextByKey("ReignsCard_" + cardId + "_CardTitle");
		GetText(0).SetText(configTextByKey2, true);
	}

	private void OnClickCloseBtn()
	{
		((IKingShipFailViewData)OpenParam).OnCloseCallBack();
		CloseMe();
	}

	protected override void OnBeforeDestroy()
	{
	}
}

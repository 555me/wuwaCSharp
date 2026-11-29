using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;

public class CollectGridCardItem : GridProxyAbstract<CollectGridCardData>
{
	private static class EGirdComponent
	{
		public const int PanelBg = 0;

		public const int ItemCard = 1;
	}

	protected CollectGridCardData Data;

	private CollectCardItem CardItem;

	public Action<int> CallbackOnClick;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem))
		};
	}

	public override void Refresh(CollectGridCardData data, bool isSelected, int gridIndex)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		if (CardItem == null)
		{
			CardItem = new CollectCardItem();
			PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(data.CardId);
			int activityId = phantomBattleCardConfig.ActivityId;
			CardItem.IsNewPhantomArenaActivity = PhantomArenaModel.Instance.IsNewPhantomArenaActivity(activityId);
			CardItem.CallbackOnClick = CallbackOnClick;
			UniTaskExtensions.Forget(CardItem.CreateThenShowByActorAsync(((UActorComponent)GetItem(1)).GetOwner(), data));
		}
		else
		{
			CardItem.Refresh(data);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
	}

	public override void OnDeselected(bool fireEvent)
	{
	}

	public override object GetKey(CollectGridCardData data, int displayIndex)
	{
		return data.CardId;
	}
}

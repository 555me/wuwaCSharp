using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Sheriff.View;

public class SheriffCriminalIdentityConfirmedView : UiViewBase
{
	private static class EComponents
	{
		public const int BtnClose = 0;

		public const int ImgNpc = 1;

		public const int TxtBountyNum = 2;

		public const int TxtCriminalName = 3;

		public const int TxtCriminalDescription = 4;

		public const int TxtEnvironment = 5;

		public const int TxtCriminalIdentity = 6;
	}

	public SheriffCriminalIdentityConfirmedView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnCloseClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		if (!(OpenParam is SheriffCriminalIdentityConfirmedViewData sheriffCriminalIdentityConfirmedViewData))
		{
			return;
		}
		Nullable identityConfigById = SheriffConfig.Instance.GetIdentityConfigById(sheriffCriminalIdentityConfirmedViewData.BoardId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(3);
		object textStringId;
		SheriffIdentity val;
		if (!identityConfigById.HasValue)
		{
			textStringId = null;
		}
		else
		{
			val = identityConfigById.GetValueOrDefault();
			textStringId = val.Name;
		}
		instance.SetLocalTextNew(text, (string?)textStringId);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(4);
		object textStringId2;
		if (!identityConfigById.HasValue)
		{
			textStringId2 = null;
		}
		else
		{
			val = identityConfigById.GetValueOrDefault();
			textStringId2 = val.Accusal;
		}
		instance2.SetLocalTextNew(text2, (string?)textStringId2);
		LguiUtil instance3 = LguiUtil.Instance;
		UUIText? text3 = GetText(5);
		object textStringId3;
		if (!identityConfigById.HasValue)
		{
			textStringId3 = null;
		}
		else
		{
			val = identityConfigById.GetValueOrDefault();
			textStringId3 = val.Witness;
		}
		instance3.SetLocalTextNew(text3, (string?)textStringId3);
		IReadOnlyDictionary<int, string> sheriffCriminalIdentityTxt = SheriffPopupDefine.SheriffCriminalIdentityTxt;
		int key;
		if (!identityConfigById.HasValue)
		{
			key = 0;
		}
		else
		{
			val = identityConfigById.GetValueOrDefault();
			key = val.IdentityState;
		}
		string valueOrDefault = sheriffCriminalIdentityTxt.GetValueOrDefault(key, "");
		LguiUtil.Instance.SetLocalTextNew(GetText(6), valueOrDefault);
		if (identityConfigById.HasValue)
		{
			val = identityConfigById.Value;
			if (!string.IsNullOrEmpty(val.IconConfirm))
			{
				val = identityConfigById.Value;
				SetTextureByPath(val.IconConfirm, GetTexture(1));
			}
		}
		SheriffConfig instance4 = SheriffConfig.Instance;
		int id;
		if (!identityConfigById.HasValue)
		{
			id = 0;
		}
		else
		{
			val = identityConfigById.GetValueOrDefault();
			id = val.CriminalId;
		}
		Nullable criminalConfigById = instance4.GetCriminalConfigById(id);
		RewardConfig instance5 = RewardConfig.Instance;
		int id2;
		if (!criminalConfigById.HasValue)
		{
			id2 = 0;
		}
		else
		{
			SheriffCriminal valueOrDefault2 = criminalConfigById.GetValueOrDefault();
			id2 = valueOrDefault2.DropId;
		}
		Dictionary<int, int>? dropPackagePreview = instance5.GetDropPackagePreview(id2);
		List<int> payShopInfoMoney = PayShopModel.Instance.GetPayShopInfoMoney(SheriffModel.Instance.ShopId);
		int num = ((payShopInfoMoney.Count > 0) ? payShopInfoMoney[0] : 0);
		int num2 = ((dropPackagePreview != null && dropPackagePreview.TryGetValue(num, out var value)) ? value : 0);
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(num);
		string text4 = ((itemConfigData != null) ? itemConfigData.Icon : "");
		LguiUtil.Instance.TrySetLocalTextNew(GetText(2), "Sheriff_HudDesc_7", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			text4 + ",0.2",
			num2
		}));
	}

	private void OnBtnCloseClick()
	{
		CloseMe();
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Sheriff.View;

public class SheriffArrestPopupView : UiViewBase
{
	private static class EComponents
	{
		public const int TxtName = 0;

		public const int TxtTips = 1;

		public const int ImgIcon = 2;
	}

	public SheriffArrestPopupView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		if (!(OpenParam is SheriffArrestPopupViewData sheriffArrestPopupViewData))
		{
			return;
		}
		int identity = SheriffModel.Instance.GetCriminalInfo(sheriffArrestPopupViewData.CriminalId).Identity;
		Nullable criminalConfigById = SheriffConfig.Instance.GetCriminalConfigById(sheriffArrestPopupViewData.CriminalId);
		int num;
		if (!criminalConfigById.HasValue)
		{
			num = 0;
		}
		else
		{
			SheriffCriminal valueOrDefault = criminalConfigById.GetValueOrDefault();
			num = valueOrDefault.DropId;
		}
		int id = num;
		Dictionary<int, int> dropPackagePreview = RewardConfig.Instance.GetDropPackagePreview(id);
		int num2 = 0;
		if (dropPackagePreview != null)
		{
			using Dictionary<int, int>.Enumerator enumerator = dropPackagePreview.GetEnumerator();
			if (enumerator.MoveNext())
			{
				num2 = enumerator.Current.Value;
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "Sheriff_HudDesc_8", new _003C_003Ez__ReadOnlySingleElementList<object>(num2));
		Nullable identityConfigById = SheriffConfig.Instance.GetIdentityConfigById(identity);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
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
		instance.TrySetLocalTextNew(text, (string?)textStringId);
		if (identityConfigById.HasValue)
		{
			val = identityConfigById.Value;
			if (!string.IsNullOrEmpty(val.IconConfirm))
			{
				val = identityConfigById.Value;
				SetTextureByPath(val.IconConfirm, GetTexture(2));
			}
		}
	}

	protected override void OnFinishShow()
	{
		CloseMe();
	}
}

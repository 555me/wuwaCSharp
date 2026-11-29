using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Infrastructure;

public class InfrArchiveRoleCardItem : GridProxyAbstract<int>
{
	private class EChildType
	{
		public const int BtnItem = 0;

		public const int PanelLock = 1;

		public const int TextLockTitle = 2;

		public const int PanelUnlock = 3;

		public const int TextureCardRole = 4;

		public const int TextTitle = 5;
	}

	private int Id;

	public Action<int>? SelectedCallBack;

	public int MsgId => Id;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtnItem));
		BtnBindInfo = list2;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		Id = data;
		RefreshCardView();
	}

	private void RefreshCardView()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		Nullable infrPhoneMessageConfigById = InfrastructureConfig.Instance.GetInfrPhoneMessageConfigById(Id);
		bool flag = PhoneMsgModel.Instance.IsPhoneMsgUnlock(Id);
		GetItem(1).SetUIActive(!flag);
		GetItem(3).SetUIActive(flag);
		InfrPhoneMessage value = infrPhoneMessageConfigById.Value;
		SetTextureByPath(value.RoleTexturePath, GetTexture(4));
		UUIText? text = GetText(5);
		value = infrPhoneMessageConfigById.Value;
		text.ShowTextNew(value.Name);
	}

	public void SetSelectedCallBack(Action<int> callback)
	{
		SelectedCallBack = callback;
	}

	private void OnClickBtnItem()
	{
		SelectedCallBack?.Invoke(GridIndex);
	}
}

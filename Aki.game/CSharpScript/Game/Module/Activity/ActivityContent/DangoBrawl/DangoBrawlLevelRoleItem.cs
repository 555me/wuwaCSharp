using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlLevelRoleItem : UiPanelBase
{
	private enum EComponent
	{
		BtnRole,
		TexRole,
		LockItem,
		UnlockItem
	}

	private DangoBrawlRoleData? RoleData;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITextureTransitionComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnRoleClick));
		BtnBindInfo = list2;
	}

	public void Refresh(DangoBrawlRoleData roleData)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		RoleData = roleData;
		Nullable roleConfigById = DangoBrawlConfig.Instance.GetRoleConfigById(roleData.RoleId);
		if (roleConfigById.HasValue)
		{
			DangoBrawlRole value = roleConfigById.Value;
			UniTaskExtensions.Forget(SetTextureTransitionByPath(value.RoleUnlockIcon, GetUiTextureTransitionComponent(1), (EUISelectableSelectionState)5));
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(!roleData.IsUnlocked);
			}
			UUIItem? item2 = GetItem(3);
			if (item2 != null)
			{
				item2.SetUIActive(roleData.IsUnlocked);
			}
		}
	}

	private void OnBtnRoleClick()
	{
		DangoBrawlRoleViewOpenData param = new DangoBrawlRoleViewOpenData
		{
			RoleId = RoleData?.RoleId
		};
		UiManager.Instance.OpenView(EUiViewName.DangoBrawlRoleHandBookView, param);
	}
}

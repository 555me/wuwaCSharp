using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Pause;

internal class KurotatoSaveArchivePanel : UiPanelBase
{
	private enum ESaveArchiveComp
	{
		PanelEmpty,
		PanelInfo,
		TextSaveTime,
		TextSaveLevel,
		BtnGoDetail
	}

	private int SaveIndex;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickBtnGoDetail));
		BtnBindInfo = list2;
	}

	public void SetGoDetailActive(bool active)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = ((ULGUIBehaviour)GetButton(4)).RootUIComp.Get();
		if (val != null)
		{
			val.SetUIActive(active);
		}
	}

	public void RefreshSaveInfo(KurotatoSaveData? saveData, int saveIndex)
	{
		SaveIndex = saveIndex;
		bool flag = saveData != null;
		GetItem(0).SetUIActive(!flag);
		GetItem(1).SetUIActive(flag);
		if (flag)
		{
			GetText(2).SetText(TimeUtil.Instance.DateFormatString(saveData.SaveTimestamp), true);
			GetText(3).SetText(ConfigMultiTextLang.GetLocalTextNew("Kurotato_Lv", (string)null) + saveData.RoleLevel, true);
		}
	}

	private void OnClickBtnGoDetail()
	{
		List<KurotatoInstInfo> roleSaveInstInfos = KurotatoModel.Instance.GetRoleSaveInstInfos();
		KurotatoSaveViewOpenParam param = new KurotatoSaveViewOpenParam
		{
			InstInfos = roleSaveInstInfos,
			DefaultIndex = SaveIndex
		};
		UiManager.Instance.OpenView(EUiViewName.KurotatoTabMainView, param);
	}
}

using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SurvivorsRoleTabDetail : UiPanelBase
{
	private SurvivorsRoleVisionAttribute? RoleVisionAttribute;

	private int CurrentRoleId;

	private const int DEFAULT_SHOW_ATTRIBUTE_NUM = 4;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnClickMoreBtn)) };
	}

	protected override void OnStart()
	{
		RoleVisionAttribute = new SurvivorsRoleVisionAttribute(GetItem(1));
		RoleVisionAttribute.Init();
		TermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(3),
			ViewType = ETermExplanationViewType.Center,
			ReportType = ETermExplanationReportType.SurvivorsRogue
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
	}

	public void Refresh(int cfgId, bool playGridAnim = false, int showAttrNum = 4)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		SurvivorsRole value = SurvivorsRogueConfig.Instance.GetSurvivorsRole(cfgId).Value;
		int trialRoleId = value.TrialRoleId;
		CurrentRoleId = cfgId;
		int[] recommendPropertyArray = value.GetRecommendPropertyArray();
		int[] propertyListArray = value.GetPropertyListArray();
		List<int> list = new List<int>(recommendPropertyArray);
		if (list.Count > showAttrNum)
		{
			list = list.GetRange(0, showAttrNum);
		}
		if (list.Count < showAttrNum)
		{
			foreach (int item in propertyListArray)
			{
				if (!list.Contains(item))
				{
					list.Add(item);
					if (list.Count == showAttrNum)
					{
						break;
					}
				}
			}
		}
		List<ISurvivorsAttributeUiData> roleDefaultAttributeList = SurvivorsRogueModel.Instance.GetRoleDefaultAttributeList(cfgId, list);
		RoleVisionAttribute?.Refresh(roleDefaultAttributeList, playGridAnim);
		SurvivorsRoleEvolve value2 = SurvivorsRogueConfig.Instance.GetSurvivorsRoleDefaultEvolve(cfgId).Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(3), value2.Describe);
		RoleInfo value3 = RoleConfig.Instance.GetRoleConfig(trialRoleId).Value;
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.ShowTextNew(value3.Name);
		}
	}

	public void RefreshFourAttr(int cfgId, bool playGridAnim = false)
	{
		Refresh(cfgId, playGridAnim);
	}

	private void OnClickMoreBtn()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentRoleId != 0)
		{
			SurvivorsRole value = SurvivorsRogueConfig.Instance.GetSurvivorsRole(CurrentRoleId).Value;
			UiManager.Instance.OpenView(EUiViewName.SurvivorsAttributeDetailView, SurvivorsRogueModel.Instance.GetRoleDefaultAttributeList(CurrentRoleId, value.GetPropertyListArray()));
		}
	}
}

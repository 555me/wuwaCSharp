using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Phantom.Vision.View;

public class VisionDetailDesc
{
	public string Title = "";

	public bool TitleItemShowState = true;

	public Action? JumpCallBack;

	public bool NeedActiveState;

	public bool GreenActiveState;

	public bool NewState;

	public int FetterId;

	public VisionFetterData? FetterData;

	public bool IfMainPosition;

	public bool EmptyState;

	public string EmptyText = "";

	public string EmptyContentText = "";

	public Nullable SkillConfig;

	public int Level;

	public int FetterGroupId;

	private bool NeedCheckChangeColor = true;

	public bool DoNotNeedCheckSimplyState;

	public bool NeedSimplyStateChangeAnimation;

	public bool AnimationState = true;

	public int Quality;

	public int TitleType = -1;

	public bool EquipSameMonster;

	public bool EquipOverNeed;

	public bool CompareState;

	public void SetNeedCheckChangeColor(bool state)
	{
		NeedCheckChangeColor = state;
	}

	public bool GetNeedCheckChangeColor()
	{
		return NeedCheckChangeColor;
	}

	public bool GetNeedWarn()
	{
		if (!EquipSameMonster)
		{
			return EquipOverNeed;
		}
		return true;
	}

	public bool GetIsFetterData()
	{
		return FetterId > 0;
	}

	public static List<VisionDetailDesc> CreateEmptySkillDescData()
	{
		return new List<VisionDetailDesc>
		{
			new VisionDetailDesc
			{
				TitleItemShowState = true,
				Title = (ConfigMultiTextLang.GetLocalTextNew("VisionSkillTitle", (string)null) ?? ""),
				EmptyState = true,
				EmptyText = (ConfigMultiTextLang.GetLocalTextNew("MainVisionEmpty", (string)null) ?? ""),
				TitleType = 0
			}
		};
	}

	public static List<VisionDetailDesc> CreateEmptyFetterDescData()
	{
		return new List<VisionDetailDesc>
		{
			new VisionDetailDesc
			{
				TitleItemShowState = true,
				Title = (ConfigMultiTextLang.GetLocalTextNew("VisionFetterTitle", (string)null) ?? ""),
				EmptyState = true,
				EmptyText = (ConfigMultiTextLang.GetLocalTextNew("FetterEmpty", (string)null) ?? ""),
				TitleType = 1
			}
		};
	}

	public static List<VisionDetailDesc> CreateSameMonsterTips()
	{
		return new List<VisionDetailDesc>
		{
			new VisionDetailDesc
			{
				Title = (ConfigMultiTextLang.GetLocalTextNew("VisionFetterTitle", (string)null) ?? ""),
				EquipSameMonster = true,
				TitleItemShowState = false
			}
		};
	}

	public static List<VisionDetailDesc> CreateOverNeedTips()
	{
		return new List<VisionDetailDesc>
		{
			new VisionDetailDesc
			{
				Title = (ConfigMultiTextLang.GetLocalTextNew("VisionFetterTitle", (string)null) ?? ""),
				EquipOverNeed = true,
				TitleItemShowState = false
			}
		};
	}

	public static List<VisionDetailDesc> ConvertVisionSkillDescToDescData(PhantomSkill data, int level, bool ifMainPosition, bool ifPreview, int quality)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		List<VisionDetailDesc> list = new List<VisionDetailDesc>();
		VisionDetailDesc visionDetailDesc = new VisionDetailDesc
		{
			TitleItemShowState = true,
			SkillConfig = data,
			Level = level,
			Quality = quality,
			IfMainPosition = (ifMainPosition && !ifPreview),
			NeedActiveState = true
		};
		if (ifMainPosition && !ifPreview)
		{
			visionDetailDesc.GreenActiveState = true;
		}
		else
		{
			visionDetailDesc.GreenActiveState = false;
		}
		if (data.IfCounterSkill)
		{
			visionDetailDesc.JumpCallBack = callback;
			visionDetailDesc.Title = ConfigMultiTextLang.GetLocalTextNew("VisionCounterSkillText", (string)null) ?? "";
		}
		else
		{
			visionDetailDesc.Title = ConfigMultiTextLang.GetLocalTextNew("VisionSkillTitle", (string)null) ?? "";
		}
		list.Add(visionDetailDesc);
		return list;
		static void callback()
		{
			HelpController.Instance.OpenHelpById(59);
		}
	}

	public static List<VisionDetailDesc> ConvertVisionFetterDataToDetailDescData(List<VisionFetterData> data, bool ifEquipSameMonster, bool? ifEquipOverNeed = null, Action? jumpCallBack = null)
	{
		List<VisionDetailDesc> list = new List<VisionDetailDesc>();
		int count = data.Count;
		for (int i = 0; i < count; i++)
		{
			VisionDetailDesc visionDetailDesc = new VisionDetailDesc();
			if (i >= 1)
			{
				visionDetailDesc.TitleItemShowState = false;
			}
			visionDetailDesc.Title = ConfigMultiTextLang.GetLocalTextNew("VisionFetterTitle", (string)null) ?? "";
			visionDetailDesc.NeedActiveState = true;
			visionDetailDesc.NewState = data[i].NewAdd;
			visionDetailDesc.EquipSameMonster = ifEquipSameMonster;
			visionDetailDesc.EquipOverNeed = ifEquipOverNeed == true;
			if (data[i].ActiveState || data[i].NewAdd)
			{
				visionDetailDesc.GreenActiveState = true;
			}
			else
			{
				visionDetailDesc.GreenActiveState = false;
			}
			visionDetailDesc.FetterGroupId = data[i].FetterGroupId;
			visionDetailDesc.FetterId = data[i].FetterId;
			visionDetailDesc.FetterData = data[i];
			visionDetailDesc.JumpCallBack = jumpCallBack;
			list.Add(visionDetailDesc);
		}
		return list;
	}
}

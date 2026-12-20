using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Game.Module.MechaSystem.Data;
using CSharpScript.Game.Ui;

public class MechaRootViewModel
{
	protected List<int> MechaIdList = new List<int>();

	protected int CurSelectMechaId;

	protected EUiTabViewName? CurSelectTabName;

	public MechaCameraComponent CameraComponent = new MechaCameraComponent();

	public SkeletalObserverHandle? UiModelHandle;

	public void Init(int selectMechaId = 0, EUiTabViewName? selectTabName = null, List<int>? mechaIdList = null)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		CurSelectTabName = selectTabName;
		if (mechaIdList != null && mechaIdList.Count > 0)
		{
			MechaIdList = mechaIdList;
		}
		else if (selectMechaId != 0)
		{
			MechaIdList = new List<int> { selectMechaId };
		}
		else
		{
			MechaIdList.Clear();
			foreach (MechaModel item in MechaSystemConfig.Instance.GetMechaModelConfigList() ?? Array.Empty<MechaModel>())
			{
				MechaModel current = item;
				MechaIdList.Add(current.Id);
			}
			if (MechaIdList.Count <= 0)
			{
				Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "机体列表为空，请检查配置表", new ReadOnlySpan<(string, object)>(("界面名称", (object)"MechaRootView")));
			}
		}
		CurSelectMechaId = (MechaIdList.Contains(selectMechaId) ? selectMechaId : GetDefaultSelectMechaId());
	}

	private int GetDefaultSelectMechaId()
	{
		int modelEquipped = MechaSystemModel.Instance.GetDiyData().GetModelEquipped();
		if (modelEquipped != 0 && MechaIdList.Contains(modelEquipped))
		{
			return modelEquipped;
		}
		if (MechaIdList.Count > 0)
		{
			return MechaIdList[0];
		}
		return 90700009;
	}

	public IReadOnlyList<int> GetMechaIdList()
	{
		if (MechaIdList.Count <= 0)
		{
			return new List<int> { CurSelectMechaId };
		}
		return MechaIdList;
	}

	public void SetMechaIdList(List<int> mechaIdList)
	{
		MechaIdList = mechaIdList;
	}

	public int GetCurSelectMechaId()
	{
		return CurSelectMechaId;
	}

	public int GetCurSelectModelId()
	{
		return MechaSystemModel.Instance.GetMechaData(CurSelectMechaId).GetModelId();
	}

	public void SetCurSelectMechaId(int mechaId)
	{
		CurSelectMechaId = mechaId;
	}

	public virtual EMechaSystemMode GetMechaSystemMode()
	{
		int curSelectMechaId = GetCurSelectMechaId();
		if (MechaSystemModel.Instance.GetMechaData(curSelectMechaId).IsTrialMecha())
		{
			return EMechaSystemMode.Trial;
		}
		if (!MechaSystemModel.Instance.IsMechaOwned(curSelectMechaId))
		{
			return EMechaSystemMode.Preview;
		}
		return EMechaSystemMode.Normal;
	}

	public MechaSystemUiParams? GetMechaSystemUiParams()
	{
		Dictionary<EMechaSystemMode, MechaSystemUiParams> mechaSystemModeUiParam = MechaSystemDefine.MechaSystemModeUiParam;
		if (mechaSystemModeUiParam == null)
		{
			return null;
		}
		return mechaSystemModeUiParam.GetValueOrDefault(GetMechaSystemMode());
	}

	public EUiTabViewName? GetCurSelectTabName()
	{
		return CurSelectTabName;
	}

	public void SetCurSelectTabName(EUiTabViewName tabName)
	{
		CurSelectTabName = tabName;
	}

	public List<UiDynamicTab> GetMechaTabDataList()
	{
		return MechaSystemModel.Instance.GetMechaTabListByMode(GetMechaSystemMode());
	}

	public bool IsMaxLevel(int level)
	{
		MechaBaseData mechaData = MechaSystemModel.Instance.GetMechaData(CurSelectMechaId);
		return level >= mechaData.GetMaxLevel();
	}

	public IReadOnlyList<MechaAttrDisplayData> GetAttrDisplayDataList(int level, EMechaAttrDisplayMode displayMode, bool useEntityAttr = false)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		MechaBaseData mechaData = MechaSystemModel.Instance.GetMechaData(CurSelectMechaId);
		IReadOnlyList<MechaAttrDisplayInfo> readOnlyList = ((displayMode != EMechaAttrDisplayMode.AttrTabView) ? MechaSystemConfig.Instance.GetMechaAttrDisplayInfoList(displayMode) : MechaSystemModel.Instance.GetMechaAttrDisplayInfoForAttrTabView(CurSelectMechaId, level));
		IReadOnlyList<MechaAttrDisplayInfo> readOnlyList2 = readOnlyList;
		MechaAttrDisplayData[] array = new MechaAttrDisplayData[readOnlyList2.Count];
		for (int i = 0; i < readOnlyList2.Count; i++)
		{
			int num = i;
			MechaAttrDisplayData mechaAttrDisplayData = new MechaAttrDisplayData
			{
				MechaData = mechaData
			};
			MechaAttrDisplayInfo val = readOnlyList2[i];
			mechaAttrDisplayData.IsBattleAttr = val.IsBattleAttr;
			val = readOnlyList2[i];
			mechaAttrDisplayData.AttrId = val.AttrId;
			mechaAttrDisplayData.Level = level;
			mechaAttrDisplayData.DisplayBg = (i + 1) % 2 != 0;
			mechaAttrDisplayData.UseEntityAttr = useEntityAttr;
			array[num] = mechaAttrDisplayData;
		}
		return array;
	}

	public IReadOnlyList<TItem> GetNextLevelRewardList(int level)
	{
		return MechaSystemModel.Instance.GetLevelRewardList(GetCurSelectModelId(), level + 1);
	}

	public bool CanShowSwitchVehicle()
	{
		return GetMechaSystemUiParams()?.SwitchVehicle ?? false;
	}

	public bool CanShowMechaList()
	{
		return false;
	}

	public bool CanShowHideToggle()
	{
		if (!(CurSelectTabName == EUiTabViewName.MechaAttributeTabView))
		{
			return CurSelectTabName == EUiTabViewName.MechaDiyTabView;
		}
		return true;
	}
}

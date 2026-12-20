using System;
using System.Collections.Generic;
using Aki.Config;

public class RouletteGridForbiddenSettings : IStaticVariableResetter
{
	private static Func<bool>? IsBanHook;

	private static Func<bool>? IsBanFloaterAim;

	private static Func<bool>? IsBanMotorcyclePark;

	private static Action? MotorcycleParkBanTips;

	private static Dictionary<ERouletteExploreId, Func<bool>>? ExploreGridForbiddenCheckMap;

	private static Dictionary<ERouletteExploreId, Action>? ExploreGridForbiddenTipsMap;

	static RouletteGridForbiddenSettings()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static bool CheckForbiddenState(ERouletteGridType gridType, int id)
	{
		switch (gridType)
		{
		case ERouletteGridType.Explore:
		{
			if (ExploreGridForbiddenCheckMap.TryGetValue((ERouletteExploreId)id, out Func<bool> value))
			{
				return value();
			}
			break;
		}
		case ERouletteGridType.Stunt:
			return !MechaFunctionHelper.IsMechaFlying();
		}
		return false;
	}

	public static void TipsForbiddenState(ERouletteGridType gridType, int id)
	{
		switch (gridType)
		{
		case ERouletteGridType.Explore:
		{
			if (ExploreGridForbiddenTipsMap.TryGetValue((ERouletteExploreId)id, out Action value))
			{
				value();
			}
			break;
		}
		case ERouletteGridType.Stunt:
			ScrollingTipsController.Instance.ShowTipsByTextId("Mecha_StuntUI_005");
			break;
		}
	}

	public static bool CheckLockState(ERouletteGridType gridType, int id)
	{
		switch (gridType)
		{
		case ERouletteGridType.Explore:
			if (!RouletteModel.Instance.GetExploreDataBySkillId(id).HasValue)
			{
				return true;
			}
			break;
		case ERouletteGridType.Function:
			if (!RouletteModel.Instance.GetFuncDataByFuncId(id).HasValue)
			{
				return true;
			}
			break;
		case ERouletteGridType.Stunt:
			return !MechaSystemModel.Instance.IsFreeStuntUnlocked(id);
		}
		return false;
	}

	public static void TipsLockState(ERouletteGridType gridType, int id)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (gridType != ERouletteGridType.Explore)
		{
			return;
		}
		Nullable exploreConfigById = RouletteConfig.Instance.GetExploreConfigById(id);
		if (exploreConfigById.HasValue)
		{
			ExploreTools value = exploreConfigById.Value;
			if (value.SkillType == 4)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_SkillUnlockTech");
			}
		}
	}

	public static EGridBehavior? CheckGridSpecialState(ERouletteViewType rouletteViewType, ERouletteGridType gridType, int id)
	{
		switch (gridType)
		{
		case ERouletteGridType.Explore:
			if (CheckForbiddenState(gridType, id))
			{
				return EGridBehavior.Forbidden;
			}
			if (CheckLockState(gridType, id))
			{
				return EGridBehavior.Lock;
			}
			break;
		case ERouletteGridType.Function:
			if (CheckLockState(gridType, id))
			{
				return EGridBehavior.Empty;
			}
			break;
		case ERouletteGridType.EquipItem:
		{
			bool flag = rouletteViewType == ERouletteViewType.Main;
			bool flag2 = RouletteModel.Instance.GetCurrentExploreRouletteListData().IsRouletteReplace();
			if ((flag & flag2) && RouletteModel.Instance.CurrentEquipItemId == 0)
			{
				return EGridBehavior.Empty;
			}
			break;
		}
		case ERouletteGridType.Stunt:
			if (rouletteViewType == ERouletteViewType.Main && CheckForbiddenState(gridType, id))
			{
				return EGridBehavior.Forbidden;
			}
			if (CheckLockState(gridType, id))
			{
				return EGridBehavior.Lock;
			}
			break;
		}
		return null;
	}

	public static void CreateStaticDefaultValue()
	{
		IsBanHook = () =>
		{
			EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
			object obj;
			if (getCurrentEntity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = getCurrentEntity.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
			}
			return ((BaseTagComponent)obj)?.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.禁用自由钩锁"]) ?? false;
		};
		IsBanFloaterAim = () =>
		{
			EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
			object obj;
			if (getCurrentEntity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = getCurrentEntity.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
			}
			return ((BaseTagComponent)obj)?.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.禁用辅助机"]) ?? false;
		};
		IsBanMotorcyclePark = () => GameModeModel.Instance.IsMulti;
		MotorcycleParkBanTips = () =>
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Flying_Tip_002");
		};
		ExploreGridForbiddenCheckMap = new Dictionary<ERouletteExploreId, Func<bool>>
		{
			{
				ERouletteExploreId.钩索,
				IsBanHook
			},
			{
				ERouletteExploreId.辅助机,
				IsBanFloaterAim
			},
			{
				ERouletteExploreId.摩托车停靠,
				IsBanMotorcyclePark
			}
		};
		ExploreGridForbiddenTipsMap = new Dictionary<ERouletteExploreId, Action> { 
		{
			ERouletteExploreId.摩托车停靠,
			MotorcycleParkBanTips
		} };
	}

	public static void ResetStaticDefaultValue()
	{
		IsBanHook = null;
		IsBanFloaterAim = null;
		IsBanMotorcyclePark = null;
		MotorcycleParkBanTips = null;
		ExploreGridForbiddenCheckMap = null;
		ExploreGridForbiddenTipsMap = null;
	}
}

using System;
using System.Collections.Generic;
using UnrealEngine;

public class EffectEnvironment : Singleton
{
	public double GameTimeInSeconds;

	private float GlobalTimeScaleInternal = 1f;

	public bool UseLog = true;

	private readonly HashSet<int> BlockedEffectSourceEntityIds = new HashSet<int>();

	private readonly HashSet<string> BlockedEffectSourceAllowlist = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_JiJia_Attack01_DG_2.DA_Fx_Group_JiJia_Attack01_DG_2", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_JiJia_Attack01_DG_4.DA_Fx_Group_JiJia_Attack01_DG_4", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_JiJia_Attack03_DG_2.DA_Fx_Group_JiJia_Attack03_DG_2", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_JiJia_Attack07_DG2.DA_Fx_Group_JiJia_Attack07_DG2", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_JiJia_Attack01_DG_3.DA_Fx_Group_JiJia_Attack01_DG_3", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_JiJia_attack07_DG1.DA_Fx_Group_JiJia_attack07_DG1", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_JiJia_ShouPao_KaiQiang_Pro_01.DA_Fx_Group_JiJia_ShouPao_KaiQiang_Pro_01", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_JiJia_JiGuang_Xuli_01.DA_Fx_Group_JiJia_JiGuang_Xuli_01", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_JiJia_SheJi_KaiQiang_Pro_02.DA_Fx_Group_JiJia_SheJi_KaiQiang_Pro_02", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_JiJia_ShouPao_KaiQiang_Pro_02.DA_Fx_Group_JiJia_ShouPao_KaiQiang_Pro_02",
		"/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_JiJia_DaoDan_PengQi_01.DA_Fx_Group_JiJia_DaoDan_PengQi_01", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_Jijia_XiaZa_BaoZha_01.DA_Fx_Group_Jijia_XiaZa_BaoZha_01", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_R1s_Dianziping_07.DA_Fx_Group_R1s_Dianziping_07", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_R1a_Fireworks.DA_Fx_Group_R1a_Fireworks", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_R1a_Fireworks_1.DA_Fx_Group_R1a_Fireworks_1", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_R1a_Fireworks_2.DA_Fx_Group_R1a_Fireworks_2", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_JiJia_Baozha_DaoDan_01.DA_Fx_Group_JiJia_Baozha_DaoDan_01", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_Jijia_Bullet_ShouPao_Pro_01.DA_Fx_Group_Jijia_Bullet_ShouPao_Pro_01", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_Jijia_Bullet_ShouPao_Pro_02.DA_Fx_Group_Jijia_Bullet_ShouPao_Pro_02", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_JiJia_Baozha_DaoDan_02.DA_Fx_Group_JiJia_Baozha_DaoDan_02",
		"/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_JiJia_Bullet_LianShe_01.DA_Fx_Group_JiJia_Bullet_LianShe_01", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_Jijia_Shouji_SheJi_01.DA_Fx_Group_Jijia_Shouji_SheJi_01", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_Jijia_Shouji_ShouPao_Pro_01.DA_Fx_Group_Jijia_Shouji_ShouPao_Pro_01", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_JiJia_DaoDan_01.DA_Fx_Group_JiJia_DaoDan_01", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_JiJia_DaoDan_02.DA_Fx_Group_JiJia_DaoDan_02", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_R1a_AttackShouji_01.DA_Fx_Group_R1a_AttackShouji_01", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_R1a_AttackShouji_02.DA_Fx_Group_R1a_AttackShouji_02", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_JiJia_Attack04_Xian.DA_Fx_Group_JiJia_Attack04_Xian", "/Game/Aki/Effect/EffectGroup/R2T1AimisiMd10011/Shouji/DA_Fx_Group_R1a_Shouji_01.DA_Fx_Group_R1a_Shouji_01", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_JiJia_Attack04_xz.DA_Fx_Group_JiJia_Attack04_xz",
		"/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_JiJia_Danqi_Loop_06.DA_Fx_Group_JiJia_Danqi_Loop_06", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_JiJia_Danqi_Loop_11.DA_Fx_Group_JiJia_Danqi_Loop_11", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_JiJia_Attack05_DGdm.DA_Fx_Group_JiJia_Attack05_DGdm", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_JiJia_Attack05_DGdm_Link.DA_Fx_Group_JiJia_Attack05_DGdm_Link", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_Jijia_XiaZa_Chongji_01.DA_Fx_Group_Jijia_XiaZa_Chongji_01", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_JiJia_Attack05_Charge_Xulihand.DA_Fx_Group_JiJia_Attack05_Charge_Xulihand", "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_JiJia_Skill01_Xuliman_bao.DA_Fx_Group_JiJia_Skill01_Xuliman_bao"
	};

	private bool DisableOtherEffectInternal;

	public bool UsePool = true;

	private int EffectQualityBiasRemoteInternal = -1;

	public bool CloseEffectSubStat = true;

	public readonly bool OpenVisibilityOptimize = true;

	public readonly bool OpenDistanceOptimize = true;

	private static EffectEnvironment? _instance;

	public float GlobalTimeScale
	{
		get
		{
			return GlobalTimeScaleInternal;
		}
		set
		{
			if (GlobalTimeScaleInternal != value)
			{
				GlobalTimeScaleInternal = value;
				UKuroEffectSystemFunctionLibrary.SetGlobalTimeScale(value);
			}
		}
	}

	public bool EffectSourceBlockingEnabled { get; set; } = true;

	public bool DisableOtherEffect
	{
		get
		{
			return DisableOtherEffectInternal;
		}
		set
		{
			if (DisableOtherEffectInternal != value)
			{
				DisableOtherEffectInternal = value;
				UKuroEffectSystemFunctionLibrary.OnDisableOtherEffectChange(value);
			}
		}
	}

	public int EffectQualityBiasRemote
	{
		get
		{
			return EffectQualityBiasRemoteInternal;
		}
		set
		{
			if (EffectQualityBiasRemoteInternal != value)
			{
				EffectQualityBiasRemoteInternal = value;
				UKuroEffectSystemFunctionLibrary.OnEffectQualityBiasRemoteChange((float)value);
			}
		}
	}

	public static EffectEnvironment Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new EffectEnvironment();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public bool IsEffectSourceBlocked(int entityId)
	{
		if (EffectSourceBlockingEnabled)
		{
			return BlockedEffectSourceEntityIds.Contains(entityId);
		}
		return false;
	}

	public bool IsEffectAllowedForBlockedSource(string? path)
	{
		if (path != null)
		{
			return BlockedEffectSourceAllowlist.Contains(path);
		}
		return false;
	}

	public bool RegisterBlockedEffectSource(int entityId)
	{
		if (entityId != 0)
		{
			return BlockedEffectSourceEntityIds.Add(entityId);
		}
		return false;
	}

	public bool UnregisterBlockedEffectSource(int entityId)
	{
		return BlockedEffectSourceEntityIds.Remove(entityId);
	}

	public void Initialize()
	{
		UseLog = false;
	}

	public void Tick(float delta, UWorld world)
	{
		float num = delta * 0.001f;
		GameTimeInSeconds += num;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		EffectEnvironment? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static EffectEnvironment()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

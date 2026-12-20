using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.Vision;
using CSharpScript.Game.Module.AutoPilot;
using CSharpScript.Game.Module.QuestMultiLine;
using Cysharp.Threading.Tasks;
using UnrealEngine;

[Controller(0)]
public class RouletteExploreSkillController : ControllerBase
{
	private readonly Dictionary<ERouletteSkillId, Action<int, int>> RouletteExploreSkillUseWayMap = new Dictionary<ERouletteSkillId, Action<int, int>>
	{
		{
			ERouletteSkillId.道具装配,
			OnUseEquipItem
		},
		{
			ERouletteSkillId.道具空置,
			OpenEmptyTips
		},
		{
			ERouletteSkillId.临时传送,
			UseMapExploreTool
		},
		{
			ERouletteSkillId.声匣探测,
			UseMapExploreTool
		},
		{
			ERouletteSkillId.物资探测,
			UseMapExploreTool
		},
		{
			ERouletteSkillId.溯言刻录,
			OpenAdviceCreateView
		},
		{
			ERouletteSkillId.影像速采,
			PhotographFastScreenShot
		},
		{
			ERouletteSkillId.时停相机,
			OpenFightPhotograph
		},
		{
			ERouletteSkillId.摩托自动巡航,
			EnterMotorAutoPilot
		},
		{
			ERouletteSkillId.摩托车电台,
			OpenMotorMusicPlayer
		},
		{
			ERouletteSkillId.摩托上车接自动巡航,
			SummonMotorAndEnterAutoPilot
		},
		{
			ERouletteSkillId.声骸显像界面入口,
			OpenPhantomSummonView
		},
		{
			ERouletteSkillId.摩托车声骸显像界面入口,
			OpenPhantomSummonView
		},
		{
			ERouletteSkillId.摩托车切换科技树,
			OpenMotorTechTreeSwitchView
		},
		{
			ERouletteSkillId.主线任务分线界面,
			OpenQuestMultiLineView
		}
	};

	private static RouletteExploreSkillController? _Instance;

	public static RouletteExploreSkillController Instance => _Instance;

	public void UseRouletteExploreId(ERouletteExploreId exploreId)
	{
		if (RouletteModel.Instance.GetCurrentExploreRouletteListData().IsExploreSkillIdAllowEquip((int)exploreId))
		{
			UseRouletteExploreIdInternal(exploreId);
		}
	}

	public void UseStuntExploreId(ERouletteExploreId exploreId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable exploreConfigById = RouletteConfig.Instance.GetExploreConfigById((int)exploreId);
		if (exploreConfigById.HasValue)
		{
			ExploreTools valueOrDefault = exploreConfigById.GetValueOrDefault();
			if (valueOrDefault.SkillType == 9)
			{
				UseRouletteExploreIdInternal(exploreId);
			}
		}
	}

	private void UseRouletteExploreIdInternal(ERouletteExploreId exploreId)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		SVisionData visionData = PhantomUtil.GetVisionData((int)exploreId);
		if ((UnrealScriptStructProxy)(object)visionData == (UnrealScriptStructProxy)null)
		{
			return;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || getCurrentEntity.Entity == null)
		{
			return;
		}
		Nullable exploreConfigById = RouletteConfig.Instance.GetExploreConfigById((int)exploreId);
		if (exploreConfigById.HasValue)
		{
			ExploreTools valueOrDefault = exploreConfigById.GetValueOrDefault();
			int skillType = valueOrDefault.SkillType;
			if ((skillType != 9) ? UseExploreSkillId(getCurrentEntity.Id, visionData.技能ID) : UseStuntSkillId(getCurrentEntity.Entity, visionData.技能ID))
			{
				RouletteModel.Instance.TrySendExploreToolGeneralUseLogData((int)exploreId);
			}
		}
	}

	public bool UseExploreSkillId(int entityId, int skillId)
	{
		if (RouletteExploreSkillUseWayMap.TryGetValue((ERouletteSkillId)skillId, out Action<int, int> value))
		{
			value(entityId, skillId);
			return true;
		}
		return false;
	}

	public static bool UseStuntSkillId(WorldEntity entity, int skillId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		CharacterSkillComponent component = ((Entity)entity).GetComponent<CharacterSkillComponent>();
		int num;
		if (component != null)
		{
			Skill? currentSkill = component.CurrentSkill;
			if (currentSkill == null)
			{
				num = 1;
			}
			else
			{
				num = ((currentSkill.SkillId != skillId) ? 1 : 0);
				if (num == 0)
				{
					goto IL_0032;
				}
			}
			UniTaskExtensions.Forget<bool>(component.BeginSkillAsync(skillId));
			goto IL_0032;
		}
		return false;
		IL_0032:
		return (byte)num != 0;
	}

	private static void OnUseEquipItem(int entityId, int skillId)
	{
		RouletteController.Instance.OnUseEquipItem();
	}

	private static void OpenEmptyTips(int entityId, int skillId)
	{
		RouletteController.Instance.OpenEmptyTips();
	}

	private static void UseMapExploreTool(int entityId, int skillId)
	{
		MapExploreToolController.Instance.CheckUseMapExploreTool(entityId, skillId);
	}

	private static void OpenAdviceCreateView(int entityId, int skillId)
	{
		AdviceController.Instance.OpenAdviceCreateView();
	}

	private static void PhotographFastScreenShot(int entityId, int skillId)
	{
		PhotographController.Instance.PhotographFastScreenShot();
	}

	private static void OpenFightPhotograph(int entityId, int skillId)
	{
		PhotographController.Instance.TryOpenPhotograph(ECameraCaptureType.FightPhotographCamera);
	}

	private static void EnterMotorAutoPilot(int entityId, int skillId)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(AutoPilotController.Instance.EnterAutoPilot());
	}

	private static void SummonMotorAndEnterAutoPilot(int entityId, int skillId)
	{
		AutoPilotController.Instance.SummonMotorAndEnterAutoPilot();
	}

	private static void OpenMotorMusicPlayer(int entityId, int skillId)
	{
		MotorcycleMusicPlayerController.Instance.OpenMusicPlayerView();
	}

	private static void OpenPhantomSummonView(int entityId, int skillId)
	{
		PhantomInteractController.Instance.OpenPhantomVisionSummonView(entityId, skillId);
	}

	private static void OpenMotorTechTreeSwitchView(int entityId, int skillId)
	{
		MotorcycleDevelopController.Instance.OpenMotorTechTreeSwitchView();
	}

	private static void OpenQuestMultiLineView(int entityId, int skillId)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		QuestMultiLineController.Instance.OpenQuestMultiLineView();
	}

	public static RouletteExploreSkillController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new RouletteExploreSkillController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RouletteExploreSkillController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

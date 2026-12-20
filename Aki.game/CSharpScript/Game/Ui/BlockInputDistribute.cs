using System;
using CSharpScript.Game.Camera;
using CSharpScript.Game.LevelGamePlay.ResetPlayer;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.DeadRevive;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Plot.PlotView;
using CSharpScript.Game.Module.SeamlessTravel;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.World.Model;

namespace CSharpScript.Game.Ui;

public class BlockInputDistribute : InputDistributeSetup
{
	public override bool OnRefresh()
	{
		if (IsInSeamlessTravel())
		{
			SeamlessTravelModel instance = SeamlessTravelModel.Instance;
			if (instance != null && instance.IsSeamlessTravel)
			{
				Log.Instance.Info((ELogModule)31, (ELogAuthor)51, "[InputDistribute]无缝加载过渡场景中，使用无缝加载设置的输入分发tag", default(ReadOnlySpan<(string, object)>));
				SetInputDistributeTags(SeamlessTravelModel.Instance.SeamlessTravelInputDistributeTags);
				return true;
			}
			Log.Instance.Info((ELogModule)31, (ELogAuthor)51, "[InputDistribute]无缝加载过渡场景中，只允许角色轴向输入", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTag("FightInputRoot.FightInput.AxisInput");
			return true;
		}
		if (IsLoading())
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]加载中设置输入分发tag为 MouseInputTag NavigationTag", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTags(new string[2] { "UiInputRoot.MouseInputTag", "UiInputRoot.Navigation" });
			return true;
		}
		if (IsKick())
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]断线中，则设置输入分发tag为 BlockAllInputTag", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTag("BlockAllInputTag");
			return true;
		}
		if (IsSdkGetFocus())
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]Sdk打开界面，则设置输入分发tag为 BlockAllInputTag", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTag("BlockAllInputTag");
			return true;
		}
		if (IsInBattleSettlement())
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)17, "[InputDistribute]战斗结算中设置输入分发tag为 BlockAllInputTag", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTag("BlockAllInputTag");
			return true;
		}
		if (DeadReviveModel.Instance.BlockAllInput)
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)49, "[InputDistribute]死亡界面打开中设置输入分发tag为 BlockAllInputTag", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTag("BlockAllInputTag");
			return true;
		}
		if (DeadReviveModel.Instance.BlockInputInDarkTideDying)
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)68, "[InputDistribute]黑潮玩法中濒死, 只允许角色轴向输入和UI界面交互", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTags(new string[2] { "FightInputRoot.FightInput.AxisInput", "UiInputRoot" });
			return true;
		}
		if (ResetPlayerModel.Instance.IsReseting)
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)49, "[InputDistribute]重置玩家位置中设置输入分发tag为 BlockAllInputTag", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTag("BlockAllInputTag");
			return true;
		}
		if (SceneTeamModel.Instance.IsSeamlessUpdateTeamBlockInput)
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)49, "[InputDistribute]切换编队无缝表现中, 只允许角色轴向输入", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTag("FightInputRoot.FightInput.AxisInput");
			return true;
		}
		if (IsInVideoView())
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)46, "[InputDistribute]CG中，则设置输入分发tag为 UiInputRootTag", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTag("UiInputRoot");
			return true;
		}
		if (IsInBlackScreen())
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)46, "[InputDistribute]黑幕中，则设置输入分发tag为 MouseInputTag", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTag("UiInputRoot.MouseInputTag");
			return true;
		}
		if (IsTransitionPopupBlock())
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)46, "[InputDistribute] 转场弹窗中，禁用输入", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTag("BlockAllInputTag");
			return true;
		}
		if (CameraController.Instance.IsSequenceCameraInCinematic())
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]玩家角色在播放处决中，大招中等镜头时，只允许角色技能输入，设置输入分发tag为 CharacterSkillInputTag", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTag("FightInputRoot.FightInput.ActionInput.CharacterSkillInput");
			return true;
		}
		MapModel instance2 = MapModel.Instance;
		if (instance2 != null && instance2.IsInUnopenedAreaPullback())
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]角色进入未开放区域启动拉回，设置输入分发tag为 MouseInputTag", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTag("UiInputRoot.MouseInputTag");
			return true;
		}
		if (IsInWaterfallMove())
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)51, "[InputDistribute]角色处于载具攀瀑状态，禁止所有输入", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTag("BlockAllInputTag");
			return true;
		}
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
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
		if (baseTagComponent != null && baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.溺水"]))
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]角色落水中，则设置输入分发tag为 MouseInputTag", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTag("UiInputRoot.MouseInputTag");
			return true;
		}
		if (baseTagComponent != null && baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.驾驶载具.退出中"]))
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)51, "[InputDistribute]角色退出载具中，禁止交互和战斗输入", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTags(new string[2] { "FightInputRoot.FightInput.AxisInput", "UiInputRoot.Navigation" });
			return true;
		}
		MenuModel instance3 = MenuModel.Instance;
		if (instance3 != null && instance3.IsWaitForKeyInput)
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]玩家设置按键中，则设置输入分发tag为 NavigationTag", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTags(new string[2] { "UiInputRoot.Navigation", "UiInputRoot.MouseInputTag" });
			return true;
		}
		if (GeneralLogicTreeModel.Instance.DisableInput)
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]行为配置禁用输入 设置输入分发tag为 BlockAllInputTag", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTag("BlockAllInputTag");
			return true;
		}
		if (IsInLinkExplosion())
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)68, "[InputDistribute]播放Link分屏中 设置输入分发tag为 BlockAllInputTag", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTag("BlockAllInputTag");
			return true;
		}
		SubLevelModel instance4 = SubLevelModel.Instance;
		if (instance4 != null && instance4.IsInSubLevelSwitchingAndBlockingInput())
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]切换子关卡且禁止输入 设置输入分发tag为 BlockAllInputTag", default(ReadOnlySpan<(string, object)>));
			SetInputDistributeTag("BlockAllInputTag");
			return true;
		}
		if (DeadEyeModeModel.Instance.IsInDeadEyeMode)
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)68, "[InputDistribute]死眼跳台玩法中 设置输入分发tag为 BlockAllInputTag", default(ReadOnlySpan<(string, object)>));
			string[] inputDistributeTags = new string[2] { "FightInputRoot.FightInput.AxisInput.CameraInput.CameraRotation", "UiInputRoot" };
			SetInputDistributeTags(inputDistributeTags);
			return true;
		}
		return false;
	}

	private bool IsInSeamlessTravel()
	{
		if (!SeamlessTravelModel.Instance.IsSeamlessTravel)
		{
			return TeleportModel.Instance.TeleportContext?.IsInSeamlessTeleport ?? false;
		}
		return true;
	}

	private bool IsLoading()
	{
		return LoadingModel.Instance.IsLoading;
	}

	private bool IsKick()
	{
		return ReConnectModel.Instance.GetReConnectStatus() == EReConnectStatus.ReConnectDoing;
	}

	private bool IsSdkGetFocus()
	{
		return KuroSdkModel.Instance.GetSdkFocusState();
	}

	private bool IsInVideoView()
	{
		return UiManager.Instance.IsViewOpen(EUiViewName.VideoView);
	}

	private bool IsInBlackScreen()
	{
		return BlackScreenFadeController.Instance.NeedInputDis;
	}

	private bool IsInBattleSettlement()
	{
		return BattleUiModel.Instance.IsInBattleSettlement;
	}

	private bool IsInWaterfallMove()
	{
		CharacterActorComponent? characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		CharacterDriveVehicleComponent obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity.GetComponent<CharacterDriveVehicleComponent>() : null);
		object obj2;
		if (obj == null)
		{
			obj2 = null;
		}
		else
		{
			Entity? vehicleEntity = obj.VehicleEntity;
			obj2 = ((vehicleEntity != null) ? vehicleEntity.GetComponent<GongduolaPerformComponent>() : null);
		}
		return ((GongduolaPerformComponent)obj2)?.IsWaterfallMove ?? false;
	}

	private bool IsInLinkExplosion()
	{
		return BattleLinkController.Instance?.GetIsInLinkExplosion() ?? false;
	}

	private bool IsTransitionPopupBlock()
	{
		TransitionPopupView obj = UiManager.Instance.GetViewByName(EUiViewName.TransitionPopupView) as TransitionPopupView;
		if (obj != null && obj.IsLimitOperation)
		{
			return true;
		}
		return false;
	}
}

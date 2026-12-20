using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Core.Framework;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.NewWorld.Pawn.Controllers;

[TickController(0)]
public class PanoramicController : ControllerBase
{
	private PanoramicModel? PanoramicModel;

	private InputLayerHelper? InputLayerHelper;

	private const int PANORMIC_TAG = -826780033;

	private static PanoramicController? _Instance;

	public static PanoramicController Instance => _Instance;

	public override bool Init()
	{
		bool result = ((ControllerBase)this).Init();
		PanoramicModel = global::PanoramicModel.Instance;
		InputLayerHelper = new InputLayerHelper();
		InputLayerHelper.Init(EInputLayer.Panoramic);
		EventSystem.Instance.Add(EEventName.OnPanoramicActive, (Action)OnPanoramicActive);
		EventSystem.Instance.Add(EEventName.OnPanoramicDisable, (Action)OnPanoramicDisable);
		EventSystem.Instance.Add<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle);
		return result;
	}

	public override bool Clear()
	{
		if (InputLayerHelper != null)
		{
			InputLayerHelper.Clear();
			InputLayerHelper = null;
		}
		EventSystem.Instance.Remove(EEventName.OnPanoramicActive, (Action)OnPanoramicActive);
		EventSystem.Instance.Remove(EEventName.OnPanoramicDisable, (Action)OnPanoramicDisable);
		EventSystem.Instance.Remove<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle);
		return ((ControllerBase)this).Clear();
	}

	protected override void OnTick(float delta)
	{
		if (PanoramicModel == null || PanoramicModel.GetPointNum() <= 0)
		{
			PanoramicModel?.SetCurrentPanoramic(null);
		}
		else if (CheckDisablePanoramic())
		{
			foreach (KeyValuePair<long, PanoramicPointComponent> item in PanoramicModel.GetPoint() ?? new Dictionary<long, PanoramicPointComponent>())
			{
				UpdatePanoramicPointComponentVisibleAndTickable(item.Value);
			}
			PanoramicModel.SetCurrentPanoramic(null, noUpdate: true);
			PanoramicModel.ChangeAllPanoramicType(EPanoramicType.Ban);
			RemoveInputLayer();
		}
		else
		{
			PanoramicModel? panoramicModel = PanoramicModel;
			if (panoramicModel == null || !panoramicModel.IsPanoramic)
			{
				CheckToGetNowPanoramic();
			}
		}
	}

	private void CreateInputLayer()
	{
		InputLayerHelper?.AddInputLayer();
	}

	public void RemoveInputLayer()
	{
		InputLayerHelper?.RemoveInputLayer();
	}

	private void CheckToGetNowPanoramic()
	{
		if (PanoramicModel == null)
		{
			return;
		}
		Dictionary<long, PanoramicPointComponent> point = PanoramicModel.GetPoint();
		if (point == null || point.Count <= 0)
		{
			return;
		}
		float num = 180f;
		PanoramicPointComponent panoramicPointComponent = null;
		foreach (KeyValuePair<long, PanoramicPointComponent> item in point)
		{
			UpdatePanoramicPointComponentVisibleAndTickable(item.Value);
			if (item.Value.CheckCondition() && item.Value.Angle < num)
			{
				num = item.Value.Angle;
				panoramicPointComponent = item.Value;
				panoramicPointComponent.GetId();
			}
		}
		PanoramicModel.SetCurrentPanoramic(panoramicPointComponent);
		if (panoramicPointComponent != null)
		{
			CreateInputLayer();
		}
	}

	private void UpdatePanoramicPointComponentVisibleAndTickable(PanoramicPointComponent spotComp)
	{
		PawnInteractNewComponent component = ((EntityComponent)spotComp).Entity.GetComponent<PawnInteractNewComponent>();
		if (component == null)
		{
			return;
		}
		PawnInteractController interactController = component.GetInteractController();
		component.ForceUpdate();
		if (interactController != null && interactController.CurrentInteractOption != null)
		{
			if (!component.CanInteraction)
			{
				spotComp.ChangeSpotHidden(value: true);
				spotComp.ChangeNeedTickCheck(value: false);
			}
			else if (!component.IsPawnInteractive())
			{
				spotComp.ChangeSpotHidden(value: true);
				spotComp.ChangeNeedTickCheck(value: false);
			}
			else if (!spotComp.CheckInCircle())
			{
				spotComp.ChangeSpotHidden(value: true);
				spotComp.ChangeNeedTickCheck(value: false);
			}
			else
			{
				spotComp.ChangeNeedTickCheck(value: true);
				spotComp.ChangeSpotHidden(value: false);
			}
		}
	}

	public void InteractPawn()
	{
		if (CheckDisablePanoramic() || PanoramicModel == null)
		{
			return;
		}
		if (!CheckCanEnterCameraGuide())
		{
			Log.Instance.Info((ELogModule)310, (ELogAuthor)75, "[环视] InteractPawn 当前无法进入CameraGuide", default(ReadOnlySpan<(string, object)>));
			return;
		}
		PanoramicPointComponent currentPanoramic = PanoramicModel.GetCurrentPanoramic();
		if (currentPanoramic == null || ((EntityComponent)currentPanoramic).Entity == null)
		{
			Log.Instance.Info((ELogModule)310, (ELogAuthor)46, "[环视] InteractPawn 现在的Panoramic为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!currentPanoramic.CheckCondition())
		{
			Log.Instance.Info((ELogModule)310, (ELogAuthor)46, "[环视] InteractPawn 检查未通过", new ReadOnlySpan<(string, object)>(("currentPanoramic", (object)currentPanoramic.GetId())));
			return;
		}
		PawnInteractNewComponent component = ((EntityComponent)currentPanoramic).Entity.GetComponent<PawnInteractNewComponent>();
		if (component != null)
		{
			PawnInteractController interactController = component.GetInteractController();
			if (interactController != null && interactController.CurrentInteractOption != null && component.PanoramicInteract(interactController.CurrentInteractOption.InstanceId))
			{
				PanoramicUiDeferController.Instance.StartDefer();
				Log.Instance.Info((ELogModule)310, (ELogAuthor)46, "[环视] InteractPawn成功", new ReadOnlySpan<(string, object)>(("currentPanoramic", (object)currentPanoramic.GetId())));
				currentPanoramic.ChangeSpotHidden(value: true);
			}
		}
	}

	private bool IsInFight()
	{
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		bool? flag;
		if (baseCharacter == null)
		{
			flag = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
			if (characterActorComponent == null)
			{
				flag = null;
			}
			else
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				flag = ((entity == null) ? ((bool?)null) : entity.GetComponent<BaseTagComponent>()?.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]));
			}
		}
		return flag ?? false;
	}

	private bool IsInAir()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null)
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			if (((entity == null) ? ((bool?)null) : ((Entity)entity).GetComponent<BaseMoveComponent>()?.IsInAir()) == true)
			{
				return true;
			}
		}
		Entity motorEntity = GetMotorEntity();
		if (motorEntity == null)
		{
			return false;
		}
		Nullable val = motorEntity.GetComponent<MotorcycleMoveComponent>()?.MotorSubState;
		if (!val.HasValue)
		{
			return false;
		}
		if (val != (Nullable)3)
		{
			return val == (Nullable)5;
		}
		return true;
	}

	public bool CheckDisablePanoramic()
	{
		if (IsInFight())
		{
			return true;
		}
		if (IsInAir())
		{
			return true;
		}
		return false;
	}

	public bool CheckCanEnterCameraGuide()
	{
		FightCameraLogicComponent fightCameraLogicComponent = CameraController.Instance.MainModel.FightCamera?.LogicComponent;
		if (fightCameraLogicComponent == null)
		{
			return false;
		}
		return fightCameraLogicComponent.CameraGuideController?.IsCameraGuideAvailable() ?? false;
	}

	private void ToggleVehicleTag(bool value)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Invalid comparison between Unknown and I4
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		int num;
		if (getCurrentEntity != null && getCurrentEntity.Valid)
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			if (entity != null && ((Entity)entity).GetComponent<CharacterDriveVehicleComponent>()?.IsOnVehicle == true)
			{
				WorldEntity? entity2 = getCurrentEntity.Entity;
				num = ((entity2 != null && (int)(((Entity)entity2).GetComponent<CharacterDriveVehicleComponent>()?.VehicleType).GetValueOrDefault() == 5) ? 1 : 0);
				goto IL_0081;
			}
		}
		num = 0;
		goto IL_0081;
		IL_0081:
		bool flag = (byte)num != 0;
		object obj;
		if (!flag)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity3 = getCurrentEntity.Entity;
			obj = ((entity3 == null) ? null : ((Entity)entity3).GetComponent<CharacterDriveVehicleComponent>()?.VehicleEntity);
		}
		Entity val = (Entity)obj;
		if (PanoramicModel == null || !flag || val == null)
		{
			return;
		}
		VehicleTagComponent component = val.GetComponent<VehicleTagComponent>();
		if (value)
		{
			if (component != null && !component.HasTag(PanoramicModel.PlayMoveMotorTag))
			{
				component?.AddTag(PanoramicModel.PlayMoveMotorTag);
			}
		}
		else if (component != null && component.HasTag(PanoramicModel.PlayMoveMotorTag))
		{
			component?.RemoveTag(PanoramicModel.PlayMoveMotorTag);
		}
	}

	public void EnterPanoramic(bool value, Nullable playerMoveTag)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (PanoramicModel != null)
		{
			PanoramicModel.IsPanoramic = value;
			if (value)
			{
				if (playerMoveTag.HasValue)
				{
					PanoramicModel.PlayMoveMotorTag = GameplayTagUtils.GetTagIdByName(EPlayerMoveTagExtensions.ToEnumString(playerMoveTag.Value));
				}
				else
				{
					Entity? motorEntity = GetMotorEntity();
					if (motorEntity != null)
					{
						motorEntity.GetComponent<MotorcycleInputComponent>()?.ExternalResetAssistInput("进入环视");
					}
					PanoramicModel.PlayMoveMotorTag = GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.强制刹停"];
				}
			}
			ToggleVehicleTag(value);
		}
		Dictionary<long, PanoramicPointComponent> dictionary = PanoramicModel?.GetPoint();
		if (dictionary != null)
		{
			foreach (PanoramicPointComponent value2 in dictionary.Values)
			{
				value2.ChangeNeedTickCheck(!value);
				value2.ChangeSpotHidden(value);
			}
		}
		if (value)
		{
			PanoramicUiDeferController.Instance.StartDefer();
		}
		else
		{
			PanoramicUiDeferController.Instance.StopDeferAndReplay();
		}
	}

	private Entity? GetMotorEntity()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Invalid comparison between Unknown and I4
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null && getCurrentEntity.Valid)
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			if (entity != null && ((Entity)entity).GetComponent<CharacterDriveVehicleComponent>()?.IsOnVehicle == true)
			{
				WorldEntity? entity2 = getCurrentEntity.Entity;
				if (entity2 != null && (int)(((Entity)entity2).GetComponent<CharacterDriveVehicleComponent>()?.VehicleType).GetValueOrDefault() == 5)
				{
					WorldEntity? entity3 = getCurrentEntity.Entity;
					if (entity3 == null)
					{
						return null;
					}
					return ((Entity)entity3).GetComponent<CharacterDriveVehicleComponent>()?.VehicleEntity;
				}
			}
		}
		return null;
	}

	private void OnPanoramicActive()
	{
		int playerId = CreatureModel.Instance.GetPlayerId();
		if (FormationDataController.Instance.IsPlayerExist(playerId) && !FormationDataController.Instance.HasPlayerTag(playerId, -826780033))
		{
			FormationDataController.Instance.AddPlayerTag(playerId, -826780033);
		}
	}

	private void OnPanoramicDisable()
	{
		int playerId = CreatureModel.Instance.GetPlayerId();
		if (FormationDataController.Instance.IsPlayerExist(playerId) && FormationDataController.Instance.HasPlayerTag(playerId, -826780033))
		{
			FormationDataController.Instance.RemovePlayerTag(playerId, -826780033);
		}
	}

	private void OnEnterVehicle(VehiclePassengerInfo info, bool byChangeRole)
	{
		ToggleVehicleTag(value: false);
	}

	public static PanoramicController GetOrCreateInstance()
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
		_Instance = new PanoramicController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PanoramicController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

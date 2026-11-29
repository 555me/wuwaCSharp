using System;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.SunSpirit.SunSpiritPerform;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SunSpirit.SunSpiritState;

public class SunSpiritOccupiedByPlayerState : SunSpiritBaseState
{
	public SunSpiritOccupiedByPlayerState(SunSpiritData sunSpiritData)
		: base(ESunSpiritStateType.OccupiedByPlayer, sunSpiritData)
	{
	}

	protected override bool OnEnter()
	{
		SunSpiritBasePerform sunSpiritPerform = SunSpiritData.GetSunSpiritPerform();
		if (!(sunSpiritPerform is SunSpiritCrowdPerform))
		{
			Transform val = Transform.Create();
			SunSpiritData.ChangeSunSpiritPerform(new SunSpiritCrowdPerform(SunSpiritData, GetInitTransform(val) ? val : null));
		}
		else
		{
			((SunSpiritCrowdPerform)sunSpiritPerform).UpdateCtrlByCrowdAi(bCtrlByCrowdAi: true);
			((SunSpiritCrowdPerform)sunSpiritPerform).UpdateForceSpawn(bForceSpawn: false);
		}
		EventSystem.Instance.Emit(EEventName.OnSunSpiritOccupiedByPlayerChanged);
		return true;
	}

	protected override void OnExit()
	{
		EventSystem.Instance.Emit(EEventName.OnSunSpiritOccupiedByPlayerChanged);
	}

	private bool CheckTransformValid(Transform transform)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		SunSpiritConfig sunSpiritConfig = SunSpiritModel.Instance?.GetSunSpiritConfig();
		if (sunSpiritConfig == null)
		{
			return false;
		}
		if (transform == null || transform.GetLocation().IsZero())
		{
			return false;
		}
		if (Global.BaseCharacter?.CharacterActorComponent == null)
		{
			return false;
		}
		UKuroCrowdAiSubsystem crowdAiSubsystem = CrowdAiController.Instance.CrowdAiSubsystem;
		if (crowdAiSubsystem == null)
		{
			return false;
		}
		FVector val = transform.GetLocation().ToUeVectorOld();
		FVector val2 = crowdAiSubsystem.QueryUsablePositionForBoid(ref val, 0f, sunSpiritConfig.AroundPlayerPosQueryBoidRadius, sunSpiritConfig.AroundPlayerPosQueryMaxTryCount);
		if (val2.IsZero())
		{
			return false;
		}
		return true;
	}

	private bool GetInitTransform(Transform outTransform)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		SunSpiritConfig sunSpiritConfig = SunSpiritModel.Instance?.GetSunSpiritConfig();
		if (sunSpiritConfig == null)
		{
			return false;
		}
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		if (characterActorComponent == null)
		{
			return false;
		}
		Transform transform = SunSpiritData.Transform;
		if (transform == null || !CheckTransformValid(transform))
		{
			Log.Instance.Info((ELogModule)320, (ELogAuthor)40, "日灵: SunSpiritFlyingToPlayerState.GetInitTransform 当前位置不合法，重新查询角色附近的可用位置", new ReadOnlySpan<(string, object)>(("SpiritConfigId", (object)SunSpiritData.ConfigId)));
			bool flag = false;
			UKuroCrowdAiSubsystem crowdAiSubsystem = CrowdAiController.Instance.CrowdAiSubsystem;
			if (crowdAiSubsystem != null)
			{
				FVector val = characterActorComponent.ActorLocationProxy.ToUeVectorOld();
				FVector val2 = crowdAiSubsystem.QueryUsablePositionForBoid(ref val, sunSpiritConfig.AroundPlayerPosQueryRadius, sunSpiritConfig.AroundPlayerPosQueryBoidRadius, sunSpiritConfig.AroundPlayerPosQueryMaxTryCount);
				if (!val2.IsZero())
				{
					outTransform.SetLocation((IVector)(object)val2);
					outTransform.SetRotation((IQuat)(object)characterActorComponent.ActorQuatProxy);
					flag = true;
				}
			}
			if (!flag)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("SpiritConfigId", SunSpiritData.ConfigId);
				buffer[1] = ("TargetLocation", characterActorComponent.ActorLocationProxy);
				instance.Info((ELogModule)320, (ELogAuthor)40, "日灵: SunSpiritFlyingToPlayerState.GetInitTransform 查找角色附近的可用位置失败", (ReadOnlySpan<(string, object)>)buffer);
				return false;
			}
		}
		else
		{
			outTransform.Set((IVector)(object)transform.GetLocation(), (IQuat)(object)transform.GetRotation(), (IVector)(object)transform.GetScale3D());
		}
		SunSpiritModel instance2 = SunSpiritModel.Instance;
		float? num;
		if (instance2 == null)
		{
			num = null;
		}
		else
		{
			SunSpiritCollectComponent? sunSpiritConfigByConfigId = instance2.GetSunSpiritConfigByConfigId(SunSpiritData.InstId, SunSpiritData.ConfigId);
			num = ((sunSpiritConfigByConfigId != null) ? sunSpiritConfigByConfigId.SunSpiritScale : ((float?)null));
		}
		double num2 = num ?? 1f;
		if (num2 == 0.0)
		{
			num2 = 1.0;
		}
		outTransform.GetScale3D().Set(num2, num2, num2);
		return true;
	}
}

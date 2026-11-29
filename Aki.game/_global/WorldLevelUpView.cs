using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Ui;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class WorldLevelUpView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private int EffectHandle;

	private float Time;

	private readonly int CloseTime = ConfigCommonParamById.GetIntConfig("WorldLevelDisplayTime").Value;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SetLevelText();
		PlayWorldLevelUpEffect();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.WorldLevelUpViewRefresh, (Action)OnViewRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.WorldLevelUpViewRefresh, (Action)OnViewRefresh);
	}

	private void SetLevelText()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		int originWorldLevel = WorldLevelModel.Instance.OriginWorldLevel;
		GetText(0).SetText(originWorldLevel.ToString(), true);
		Nullable worldLevelConfig = WorldLevelConfig.Instance.GetWorldLevelConfig(originWorldLevel - 1);
		int? num;
		WorldLevel valueOrDefault;
		if (!worldLevelConfig.HasValue)
		{
			num = null;
		}
		else
		{
			valueOrDefault = worldLevelConfig.GetValueOrDefault();
			num = valueOrDefault.PlayerLevelMax;
		}
		int? num2 = num;
		worldLevelConfig = WorldLevelConfig.Instance.GetWorldLevelConfig(originWorldLevel);
		int? num3;
		if (!worldLevelConfig.HasValue)
		{
			num3 = null;
		}
		else
		{
			valueOrDefault = worldLevelConfig.GetValueOrDefault();
			num3 = valueOrDefault.PlayerLevelMax;
		}
		int? num4 = num3;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "WorldLevelTips", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num2, num4 }));
	}

	protected override void OnTick(float delta)
	{
		if (!(Time < 0f))
		{
			Time += delta;
			if (Time > (float)CloseTime)
			{
				CloseView();
				Time = -1f;
			}
		}
	}

	private void OnViewRefresh()
	{
		SetLevelText();
	}

	private void CloseView()
	{
		CloseMe();
	}

	protected override void OnBeforeDestroy()
	{
		RecycleEffect();
	}

	private void PlayWorldLevelUpEffect()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (Global.BaseCharacter != null)
		{
			string effectPath = EffectUtil.GetEffectPath("WorldLevelUpEffect");
			if (effectPath != null && effectPath.Length != 0)
			{
				TsBaseCharacter? baseCharacter = Global.BaseCharacter;
				FTransformDouble value = ((AActor)baseCharacter).D_GetTransform();
				float capsuleHalfHeight = ((ACharacter)baseCharacter).CapsuleComponent.CapsuleHalfHeight;
				FVectorDouble location = value.GetLocation();
				location.Z -= capsuleHalfHeight;
				value.SetLocation(ref location);
				EffectHandle = EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)GlobalData.World, new Nullable(value), effectPath, "[WorldLevelUpView.PlayWorldLevelUpEffect]");
				EffectSystem.Instance.SetAdditionTimeScale(ETimeScaleSourceType.SelfCentered, EffectHandle, CharacterModel.Instance.InverseSelfCenteredTimeDilation);
			}
		}
	}

	private void RecycleEffect()
	{
		if (EffectSystem.Instance.IsValid(EffectHandle))
		{
			EffectSystem.Instance.StopEffectById(EffectHandle, "[WorldLevelUpView.RecycleEffect]", immediately: true);
			EffectHandle = 0;
		}
	}
}

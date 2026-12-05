using System;
using AkiClient.Game.Aki.Render.RuntimeBP.Battle;
using UnrealEngine;
using UnrealEngine.Extension;

namespace CSharpScript.Game.Render;

public class WuYinQuBattleStateFighting1 : WuYinQuBattleStateBase
{
	protected float Timer;

	public WuYinQuBattleStateFighting1(WuYinQuBattleActor Owner, EWuYinQuBattleState State, StateMachine<WuYinQuBattleActor, EWuYinQuBattleState>? StateMachine = null)
		: base(Owner, State, StateMachine)
	{
	}

	protected virtual PDA_WuYinQuBattleFightingData_C? GetFightingData()
	{
		return ((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.WuYinQuFightingData?.WuYinQuFightingData1;
	}

	protected override void OnEnter(EWuYinQuBattleState? lastState)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)76, (ELogAuthor)11, "进入战斗阶段", default(ReadOnlySpan<(string, object)>));
		((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.当前状态 = "战斗阶段1";
		PDA_WuYinQuBattleFightingData_C? fightingData = GetFightingData();
		Timer = 0f;
		if (fightingData != null && ((UnrealObject)fightingData).IsValid())
		{
			UMaterialParameterCollection globalMPC = ((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.WuYinQuFightingData.GlobalMPC;
			PDA_WuYinQuBattleData_C wuYinQuFightingData = ((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner.WuYinQuFightingData;
			if (globalMPC != null)
			{
				UWorld world = UObjectExtensions.GetWorld((UObject)(object)((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner);
				FName globalLandscapeRadiusAndHardness = WuYinQuBattleNameDefines.GlobalLandscapeRadiusAndHardness;
				FLinearColor val = new FLinearColor(wuYinQuFightingData.LandscapeShowingRadiusCurve.GetFloatValue(1f), 0.0001f, 0f, 0f);
				UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)world, globalMPC, globalLandscapeRadiusAndHardness, ref val);
				UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)((StateBase<WuYinQuBattleActor, EWuYinQuBattleState>)(object)this).Owner), globalMPC, WuYinQuBattleNameDefines.GlobalBlackStoneErosion, 1f);
			}
		}
		else
		{
			Log.Instance.Warn((ELogModule)76, (ELogAuthor)11, "没有配置有效的战斗氛围数据", default(ReadOnlySpan<(string, object)>));
		}
	}

	protected override void OnUpdate(float delta)
	{
	}

	protected override void OnExit(EWuYinQuBattleState lastState)
	{
		Log.Instance.Info((ELogModule)76, (ELogAuthor)11, "退出战斗阶段", default(ReadOnlySpan<(string, object)>));
	}
}

using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.GamePlay.FindSunSpirit;
using CSharpScript.Game.LevelGamePlay.Common.GameplayAction;
using CSharpScript.Game.LevelGamePlay.Common.GameplayAction.ActionImplement;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.FindSunSprite.Performance.SunSpiritMove;

public class SunSpiritActionManager : GameplayActionManager
{
	private UAnimMontage? JumpMontage;

	private IJumpConfig? JumpConfig;

	private UAnimMontage? RunMontage;

	private IRunConfig? RunConfig;

	private int RunWaitNextTime;

	private UAnimMontage? FailMontage;

	private UAnimMontage? SuccessMontage;

	private UAnimMontage? EndMontage;

	public void InitByConfig(BP_FindSunSpiritGlobalConfig_C config)
	{
		JumpMontage = config.跳跃蒙太奇;
		JumpConfig = new JumpConfig
		{
			RotateSpeed = config.跳跃旋转速度,
			JumpTime = config.跳跃时间,
			MoveBaseHeightOffset = config.跳跃高度偏移基准,
			MaxRiseHeightEdge = Math.Abs(config.跳跃上升偏移曲线高度范围),
			MaxFallHeightEdge = Math.Abs(config.跳跃下降偏移曲线高度范围),
			MoveRiseCurve = config.跳跃上升偏移曲线,
			MoveFallCurve = config.跳跃下降偏移曲线
		};
		RunMontage = config.奔跑蒙太奇;
		RunConfig = new RunConfig
		{
			RotateSpeed = config.奔跑旋转速度,
			MoveSpeed = config.奔跑移动速度
		};
		RunWaitNextTime = config.奔跑结束停顿时间;
		FailMontage = config.寻路失败蒙太奇;
		SuccessMontage = config.到达终点蒙太奇;
		EndMontage = config.终点待机蒙太奇;
		Init(new SunSpiritActionTicker());
	}

	public override void Clear()
	{
		base.Clear();
		JumpMontage = null;
		JumpConfig = null;
		RunMontage = null;
		RunConfig = null;
		FailMontage = null;
		SuccessMontage = null;
		EndMontage = null;
	}

	public void ExecuteSunSpiritMove(IReadOnlyList<ISunSpiritMoveParams> paramsList, Action onFinish)
	{
		if (paramsList.Count <= 0)
		{
			onFinish();
			return;
		}
		List<GameplayActionGroup> list = new List<GameplayActionGroup>();
		foreach (ISunSpiritMoveParams @params in paramsList)
		{
			foreach (GameplayActionGroup item in CreateMoveActionGroup(@params))
			{
				list.Add(item);
			}
		}
		ExecuteActionGroups(list, onFinish);
	}

	public void ExecuteSunSpiritFail(EntityHandle entityHandle, Action onFinish)
	{
		List<GameplayActionGroup> list = new List<GameplayActionGroup>();
		GameplayActionGroup gameplayActionGroup = new GameplayActionGroup();
		NpcPlayMontageAction npcPlayMontageAction = new NpcPlayMontageAction();
		npcPlayMontageAction.Init(entityHandle, FailMontage, isLoop: false);
		gameplayActionGroup.PushAction(npcPlayMontageAction);
		list.Add(gameplayActionGroup);
		ExecuteActionGroups(list, onFinish);
	}

	public void ExecuteSunSpiritStopEndMontage(EntityHandle entityHandle)
	{
		List<GameplayActionGroup> list = new List<GameplayActionGroup>();
		GameplayActionGroup gameplayActionGroup = new GameplayActionGroup();
		NpcStopMontageAction npcStopMontageAction = new NpcStopMontageAction();
		npcStopMontageAction.Init(entityHandle, EndMontage);
		gameplayActionGroup.PushAction(npcStopMontageAction);
		list.Add(gameplayActionGroup);
		ExecuteActionGroups(list);
	}

	private List<GameplayActionGroup> CreateMoveActionGroup(ISunSpiritMoveParams @params)
	{
		EntityHandle moveTarget = @params.MoveTarget;
		ESunSpiritMovePerformType performType = @params.PerformType;
		List<GameplayActionGroup> list = new List<GameplayActionGroup>();
		switch (performType)
		{
		case ESunSpiritMovePerformType.Run:
		{
			GameplayActionGroup gameplayActionGroup2 = new GameplayActionGroup();
			EntityRunAction entityRunAction = new EntityRunAction();
			entityRunAction.Init(moveTarget, RunConfig, @params.TargetLocation, @params.TargetRotator);
			gameplayActionGroup2.PushAction(entityRunAction);
			NpcPlayMontageAction npcPlayMontageAction2 = new NpcPlayMontageAction();
			npcPlayMontageAction2.Init(moveTarget, RunMontage, isLoop: true);
			gameplayActionGroup2.PushAction(npcPlayMontageAction2);
			list.Add(gameplayActionGroup2);
			int runWaitNextTime = RunWaitNextTime;
			if (runWaitNextTime > 0)
			{
				GameplayActionGroup gameplayActionGroup3 = new GameplayActionGroup();
				WaitAction waitAction = new WaitAction();
				waitAction.Init(runWaitNextTime);
				gameplayActionGroup3.PushAction(waitAction);
				list.Add(gameplayActionGroup3);
			}
			break;
		}
		case ESunSpiritMovePerformType.Jump:
		{
			GameplayActionGroup gameplayActionGroup = new GameplayActionGroup();
			EntityJumpFixTimeAction entityJumpFixTimeAction = new EntityJumpFixTimeAction();
			entityJumpFixTimeAction.Init(moveTarget, JumpConfig, @params.TargetLocation, @params.TargetRotator);
			gameplayActionGroup.PushAction(entityJumpFixTimeAction);
			NpcPlayMontageAction npcPlayMontageAction = new NpcPlayMontageAction();
			npcPlayMontageAction.Init(moveTarget, JumpMontage, isLoop: false);
			gameplayActionGroup.PushAction(npcPlayMontageAction);
			list.Add(gameplayActionGroup);
			break;
		}
		}
		if (@params.SuccessPerform == true)
		{
			GameplayActionGroup gameplayActionGroup4 = new GameplayActionGroup();
			NpcPlayMontageAction npcPlayMontageAction3 = new NpcPlayMontageAction();
			npcPlayMontageAction3.Init(moveTarget, SuccessMontage, isLoop: false);
			gameplayActionGroup4.PushAction(npcPlayMontageAction3);
			list.Add(gameplayActionGroup4);
			GameplayActionGroup gameplayActionGroup5 = new GameplayActionGroup();
			NpcPlayMontageAction npcPlayMontageAction4 = new NpcPlayMontageAction();
			npcPlayMontageAction4.Init(moveTarget, EndMontage, isLoop: true, needInterrupt: false);
			gameplayActionGroup5.PushAction(npcPlayMontageAction4);
			list.Add(gameplayActionGroup5);
		}
		return list;
	}
}

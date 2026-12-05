using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using CSharpScript.Game.Module.Map.Misc;
using CSharpScript.Game.Module.WorldMap;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class PunishReportMarkItem : ConfigMarkItem
{
	private PunishReportTarget? ReportTarget;

	public PunishReportMarkItem(int markId, MapMark markConfig, UUIItem parent, EMapType mapType, float markScale, ETrackSource trackSource = ETrackSource.MapMark)
		: base(markId, markConfig, parent, mapType, markScale, trackSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.PunishReportMarkItemView;
	}

	protected override PunishReportMarkItemView CreateView()
	{
		return new PunishReportMarkItemView(this);
	}

	protected override void OnInitialize()
	{
		base.OnInitialize();
		EventSystem.Instance.Add<IReadOnlyDictionary<string, VarDefinePb>>(EEventName.OnReceivePlayerVar, OnReceivePlayerVar);
	}

	protected override void OnDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnReceivePlayerVar, (Delegate)new Action<IReadOnlyDictionary<string, VarDefinePb>>(OnReceivePlayerVar));
		base.OnDestroy();
	}

	private void OnReceivePlayerVar(IReadOnlyDictionary<string, VarDefinePb> readOnlyDictionary)
	{
		ReportTarget = GetPunishReportTarget();
	}

	public EPunishReportMarkStateType GetPunishMarkState()
	{
		if (ReportTarget == null)
		{
			ReportTarget = GetPunishReportTarget();
		}
		EPunishReportMarkStateType result = EPunishReportMarkStateType.Complete;
		foreach (EPunishReportTargetState state in ReportTarget.States)
		{
			if (state != EPunishReportTargetState.Achieve)
			{
				result = EPunishReportMarkStateType.Proceed;
			}
		}
		return result;
	}

	public bool IsPunishReportFinish()
	{
		return GetPunishMarkState() == EPunishReportMarkStateType.Complete;
	}

	public bool CanGetReward()
	{
		int num = 0;
		PunishReportTarget punishReportTarget = GetPunishReportTarget();
		foreach (EPunishReportTargetState state in punishReportTarget.States)
		{
			if (state == EPunishReportTargetState.Achieve)
			{
				num++;
			}
		}
		return num > punishReportTarget.GetBoxNum;
	}

	public PunishReportTarget GetPunishReportTarget()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		PunishReportTarget punishReportTarget = new PunishReportTarget
		{
			States = new List<EPunishReportTargetState>(),
			ConditionTxtIds = new List<string>(),
			GetBoxNum = 0L
		};
		MapMark value = MarkConfig.Value;
		int relativeId = value.RelativeId;
		Nullable punishReportConfig = WorldMapConfig.Instance.GetPunishReportConfig(relativeId);
		if (!punishReportConfig.HasValue)
		{
			MapLogger.ErrorOnce(relativeId, (ELogAuthor)87, "[地图系统]->讨伐报告标记获取配置失败", ("levelPlayId", (object)relativeId));
			return punishReportTarget;
		}
		WorldModel instance = WorldModel.Instance;
		PunishReport value2 = punishReportConfig.Value;
		bool worldStateBool = instance.GetWorldStateBool(value2.Cond1Key);
		WorldModel instance2 = WorldModel.Instance;
		value2 = punishReportConfig.Value;
		bool worldStateBool2 = instance2.GetWorldStateBool(value2.Cond2ey);
		WorldModel instance3 = WorldModel.Instance;
		value2 = punishReportConfig.Value;
		bool worldStateBool3 = instance3.GetWorldStateBool(value2.Cond3Key);
		bool[] array = new bool[3] { worldStateBool, worldStateBool2, worldStateBool3 };
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i])
			{
				punishReportTarget.States.Add(EPunishReportTargetState.Achieve);
			}
			else
			{
				punishReportTarget.States.Add(EPunishReportTargetState.UnAchieve);
			}
		}
		value2 = punishReportConfig.Value;
		string condDescription = value2.CondDescription1;
		value2 = punishReportConfig.Value;
		string condDescription2 = value2.CondDescription2;
		value2 = punishReportConfig.Value;
		string condDescription3 = value2.CondDescription3;
		punishReportTarget.ConditionTxtIds.Add(condDescription);
		punishReportTarget.ConditionTxtIds.Add(condDescription2);
		punishReportTarget.ConditionTxtIds.Add(condDescription3);
		WorldModel instance4 = WorldModel.Instance;
		value2 = punishReportConfig.Value;
		long valueOrDefault = instance4.GetWorldStateLong(value2.GetBoxKey).GetValueOrDefault();
		punishReportTarget.GetBoxNum = valueOrDefault;
		return punishReportTarget;
	}

	protected override void InitIcon()
	{
		UpdateIconPath();
	}

	public override void UpdateIconPath()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		MapMark value = MarkConfig.Value;
		IconPath = value.UnlockMarkPic;
	}

	public override bool IsMarkDisabled()
	{
		return false;
	}

	protected override bool IsGamePlayFinishRaw()
	{
		return IsPunishReportFinish();
	}
}

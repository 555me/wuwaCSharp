using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class MotorcycleHeadStateManager
{
	private const int NEXT_BUFF_DURATION = 500;

	private readonly Dictionary<int, UiPanelBase> HeadStateMap = new Dictionary<int, UiPanelBase>();

	private UCurveFloat? DropHeadStateScaleCurve;

	private float NextBuffTime;

	public MotorcycleBattleBuff? MotorcycleBattleBuff;

	public MotorcycleBattleBuff? MotorcycleBattleBuffUp;

	public List<IBuffGateDesc> WaitToShowBattleBuff = new List<IBuffGateDesc>();

	public void Init()
	{
		string stringConfig = ConfigCommonParamById.GetStringConfig("MotorArrowDropHeadScaleCurvePath");
		DropHeadStateScaleCurve = ResourceSystem.Instance.Load<UCurveFloat>(stringConfig, "js_undefined");
	}

	public void UpdateHeadState(Func<UiPanelBase> headStateClass, FKSC_HeadHpContext headInfo, IBuffGateDesc? buffGateInfo = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Invalid comparison between Unknown and I4
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		UiPanelBase value2;
		if ((int)headInfo.ActionType == 0 || (int)headInfo.ActionType == 1)
		{
			if (!HeadStateMap.TryGetValue(headInfo.EntityId, out UiPanelBase value))
			{
				value = headStateClass();
				if (value is MotorcycleBuffGateHeadState motorcycleBuffGateHeadState)
				{
					motorcycleBuffGateHeadState.CreateHeadStateView((USceneComponent)(object)UiLayer.Instance.WorldSpaceUiRootItem, buffGateInfo);
				}
				else if (value is MotorcycleDropBuffGateHeadState motorcycleDropBuffGateHeadState)
				{
					motorcycleDropBuffGateHeadState.CreateHeadStateView((USceneComponent)(object)UiLayer.Instance.WorldSpaceUiRootItem, buffGateInfo, DropHeadStateScaleCurve);
				}
				else
				{
					((DigitalHpHeadStateHeadState)value).CreateHeadStateView((USceneComponent)(object)UiLayer.Instance.WorldSpaceUiRootItem, headInfo);
				}
				HeadStateMap[headInfo.EntityId] = value;
			}
			if (value is DigitalHpHeadStateHeadState digitalHpHeadStateHeadState)
			{
				digitalHpHeadStateHeadState.UpdateByHeadInfo(headInfo);
			}
			else if (value is MotorcycleBuffGateHeadState motorcycleBuffGateHeadState2)
			{
				motorcycleBuffGateHeadState2.UpdateByHeadInfo(headInfo);
			}
			else if (value is MotorcycleDropBuffGateHeadState motorcycleDropBuffGateHeadState2)
			{
				motorcycleDropBuffGateHeadState2.UpdateByHeadInfo(headInfo);
			}
		}
		else if ((int)headInfo.ActionType == 2 && HeadStateMap.TryGetValue(headInfo.EntityId, out value2))
		{
			UniTaskExtensions.Forget<bool>(value2.DestroyAsync());
			HeadStateMap.Remove(headInfo.EntityId);
		}
	}

	private void SwapBattleBuff()
	{
		MotorcycleBattleBuff motorcycleBattleBuff = MotorcycleBattleBuff;
		MotorcycleBattleBuff = MotorcycleBattleBuffUp;
		MotorcycleBattleBuffUp = motorcycleBattleBuff;
	}

	private bool TryPlayBattleBuff(IBuffGateDesc buffGateInfo)
	{
		if ((float)Time.Instance.WorldTimeSeconds < NextBuffTime)
		{
			return false;
		}
		MotorcycleBattleBuff? motorcycleBattleBuff = MotorcycleBattleBuff;
		if (motorcycleBattleBuff != null && motorcycleBattleBuff.IsFree)
		{
			MotorcycleBattleBuff.UpdateBuffInfo(buffGateInfo);
			MotorcycleBattleBuff.SetActive(visibility: true);
			NextBuffTime = (float)Time.Instance.WorldTimeSeconds + 500f;
			return true;
		}
		MotorcycleBattleBuff? motorcycleBattleBuffUp = MotorcycleBattleBuffUp;
		if (motorcycleBattleBuffUp != null && motorcycleBattleBuffUp.IsFree)
		{
			MotorcycleBattleBuffUp.UpdateBuffInfo(buffGateInfo);
			MotorcycleBattleBuffUp.SetActive(visibility: true);
			MotorcycleBattleBuff.SetUp();
			SwapBattleBuff();
			NextBuffTime = (float)Time.Instance.WorldTimeSeconds + 500f;
			return true;
		}
		return false;
	}

	public void CreateMotorcycleBuffItem(IBuffGateDesc buffGateInfo)
	{
		if (MotorcycleBattleBuff == null)
		{
			MotorcycleBattleBuff = new MotorcycleBattleBuff();
			MotorcycleBattleBuff.CreateHeadStateView((USceneComponent)(object)UiLayer.Instance.WorldSpaceUiRootItem, buffGateInfo);
			MotorcycleBattleBuffUp = new MotorcycleBattleBuff();
			MotorcycleBattleBuffUp.CreateHeadStateView((USceneComponent)(object)UiLayer.Instance.WorldSpaceUiRootItem, buffGateInfo);
		}
		if (!TryPlayBattleBuff(buffGateInfo))
		{
			WaitToShowBattleBuff.Add(buffGateInfo);
		}
	}

	public void Tick()
	{
		if (MotorcycleBattleBuff != null)
		{
			if (WaitToShowBattleBuff.Count > 0 && TryPlayBattleBuff(WaitToShowBattleBuff[0]))
			{
				WaitToShowBattleBuff.RemoveAt(0);
			}
			MotorcycleBattleBuff.Tick();
			MotorcycleBattleBuffUp.Tick();
		}
	}

	public void Clear()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		foreach (UiPanelBase value in HeadStateMap.Values)
		{
			UniTaskExtensions.Forget<bool>(value.DestroyAsync());
		}
		HeadStateMap.Clear();
		MotorcycleBattleBuff? motorcycleBattleBuff = MotorcycleBattleBuff;
		if (motorcycleBattleBuff != null)
		{
			UniTaskExtensions.Forget<bool>(motorcycleBattleBuff.DestroyAsync());
		}
		MotorcycleBattleBuff = null;
		MotorcycleBattleBuff? motorcycleBattleBuffUp = MotorcycleBattleBuffUp;
		if (motorcycleBattleBuffUp != null)
		{
			UniTaskExtensions.Forget<bool>(motorcycleBattleBuffUp.DestroyAsync());
		}
		MotorcycleBattleBuffUp = null;
		WaitToShowBattleBuff.Clear();
		DropHeadStateScaleCurve = null;
	}
}

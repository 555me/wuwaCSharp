using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Weather;

public class SimpleNpcController : ControllerBase
{
	private readonly HashSet<TsSimpleNpc> SimpleNpcElements = new HashSet<TsSimpleNpc>();

	private readonly HashSet<TsSimpleNpc> InLogicRangeElements = new HashSet<TsSimpleNpc>();

	private readonly HashSet<TsSimpleNpc> PendingLoadSet = new HashSet<TsSimpleNpc>();

	private readonly HashSet<TsSimpleNpc> PendingUnloadSet = new HashSet<TsSimpleNpc>();

	private readonly HashSet<ESimpleNpcClearOutModuleDefine> ClearOutFlags = new HashSet<ESimpleNpcClearOutModuleDefine>();

	private float CheckLogicRangeSquared;

	private bool IsInit;

	private const int PC_CHECK_RANGE = 6000;

	private const int PC_CHECK_RANGE_SQUARED = 36000000;

	private const int MOBILE_CHECK_RANGE = 3000;

	private const int MOBILE_CHECK_RANGE_SQUARED = 9000000;

	private const float DITHER_STEP = 0.33f;

	private const float DITHER_MAX = 1f;

	private const float DITHER_MIN = 0f;

	private const float MILLISECOND_TO_SECOND = 0.001f;

	private static SimpleNpcController? _Instance;

	private bool IsClearOut => ClearOutFlags.Count > 0;

	public static SimpleNpcController Instance => _Instance;

	protected override bool OnInit()
	{
		OnAddEvents();
		return true;
	}

	protected override bool OnClear()
	{
		OnRemoveEvents();
		return true;
	}

	public void OnAddEvents()
	{
		EventSystem.Instance.Add<IReadOnlyDictionary<string, VarDefinePb>>(EEventName.OnReceivePlayerVar, OnReceivePlayerVar);
		EventSystem.Instance.Add(EEventName.WeatherChange, (Action)OnWeatherChange);
		EventSystem.Instance.Add(EEventName.SetImageQuality, (Action)OnImageQualityChanged);
	}

	protected void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WeatherChange, (Action)OnWeatherChange);
		EventSystem.Instance.Remove(EEventName.SetImageQuality, (Action)OnImageQualityChanged);
	}

	protected override bool OnLeaveLevel()
	{
		SimpleNpcElements.Clear();
		InLogicRangeElements.Clear();
		PendingLoadSet.Clear();
		PendingUnloadSet.Clear();
		return true;
	}

	public void Add(TsSimpleNpc npc)
	{
		SimpleNpcElements.Add(npc);
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter != null)
		{
			UpdateNpcDistanceLogic(npc, baseCharacter.CharacterActorComponent.ActorLocationProxy, checkNpcShowState: false);
		}
		CheckNpcShowState(npc, isInit: true);
		UpdateLodSingle(npc);
	}

	public void Remove(TsSimpleNpc npc)
	{
		SimpleNpcElements.Remove(npc);
		InLogicRangeElements.Remove(npc);
		PendingLoadSet.Remove(npc);
		PendingUnloadSet.Remove(npc);
	}

	public void SetClearOutState(ESimpleNpcClearOutModuleDefine flag, bool isClearOut)
	{
		bool flag2 = false;
		if (isClearOut && !ClearOutFlags.Contains(flag))
		{
			ClearOutFlags.Add(flag);
			flag2 = true;
		}
		else if (!isClearOut && ClearOutFlags.Contains(flag))
		{
			ClearOutFlags.Remove(flag);
			flag2 = true;
		}
		if (!flag2)
		{
			return;
		}
		foreach (TsSimpleNpc inLogicRangeElement in InLogicRangeElements)
		{
			CheckNpcShowState(inLogicRangeElement, isInit: true, useDitherAnimation: false);
			inLogicRangeElement.ChangeLogicRangeState(isInLogicRange: false);
		}
	}

	protected override void OnTick(float deltaTime)
	{
		HandleLoadingNpc(deltaTime);
		HandleUnloadingNpc(deltaTime);
	}

	public List<TsSimpleNpc> GetSimpleNpcListByRange(float range)
	{
		List<TsSimpleNpc> list = new List<TsSimpleNpc>();
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null)
		{
			return list;
		}
		float num = range * range;
		Vector actorLocationProxy = baseCharacter.CharacterActorComponent.ActorLocationProxy;
		foreach (TsSimpleNpc simpleNpcElement in SimpleNpcElements)
		{
			Vector selfLocationProxy = simpleNpcElement.SelfLocationProxy;
			if (!(Vector.DistSquared(actorLocationProxy, selfLocationProxy) > (double)num))
			{
				list.Add(simpleNpcElement);
			}
		}
		return list;
	}

	private void ExecuteInitLogic()
	{
		if (Info.Instance.IsPcOrGamepadPlatform())
		{
			CheckLogicRangeSquared = 36000000f;
		}
		else
		{
			CheckLogicRangeSquared = 9000000f;
		}
		UpdateLodSetting();
	}

	public void UpdateDistanceLogic()
	{
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null)
		{
			return;
		}
		if (!IsInit)
		{
			ExecuteInitLogic();
			IsInit = true;
		}
		Vector actorLocationProxy = baseCharacter.CharacterActorComponent.ActorLocationProxy;
		foreach (TsSimpleNpc simpleNpcElement in SimpleNpcElements)
		{
			UpdateNpcDistanceLogic(simpleNpcElement, actorLocationProxy);
		}
	}

	private void UpdateNpcDistanceLogic(TsSimpleNpc npc, Vector playerLocation, bool checkNpcShowState = true)
	{
		if (npc.IsNotUnload)
		{
			Vector selfLocationProxy = npc.SelfLocationProxy;
			double num = Vector.DistSquared(playerLocation, selfLocationProxy);
			if (num > (double)CheckLogicRangeSquared)
			{
				SetSimpleNpcRangeLogic(npc, newState: false, checkNpcShowState);
			}
			else
			{
				SetSimpleNpcRangeLogic(npc, newState: true, checkNpcShowState);
			}
			npc.TempDistanceSquared = num;
		}
	}

	private void SetSimpleNpcRangeLogic(TsSimpleNpc npc, bool newState, bool checkNpcShowState = true)
	{
		bool isInLogicRange = npc.IsInLogicRange;
		npc.ChangeLogicRangeState(newState);
		if (isInLogicRange == newState)
		{
			return;
		}
		npc.SetTickEnabled(newState);
		npc.SetMainShadowEnabled(newState);
		if (!isInLogicRange & newState)
		{
			InLogicRangeElements.Add(npc);
			if (checkNpcShowState)
			{
				CheckNpcShowState(npc, isInit: false);
			}
		}
		else if (isInLogicRange && !newState)
		{
			InLogicRangeElements.Remove(npc);
		}
	}

	private void AddToPendingLoadSet(TsSimpleNpc npc)
	{
		npc.CurDither = 0f;
		npc.IsNotUnload = true;
		npc.SetDitherEffect(0f, ECharacterDitherType.Fight);
		PendingLoadSet.Add(npc);
		PendingUnloadSet.Remove(npc);
	}

	private void AddToPendingUnloadSet(TsSimpleNpc npc)
	{
		npc.CurDither = 1f;
		npc.IsNotUnload = false;
		npc.SetDitherEffect(1f, ECharacterDitherType.Fight);
		PendingUnloadSet.Add(npc);
		PendingLoadSet.Remove(npc);
	}

	private void HandleLoadingNpc(float deltaTime)
	{
		if (PendingLoadSet.Count <= 0)
		{
			return;
		}
		List<TsSimpleNpc> list = null;
		foreach (TsSimpleNpc item in PendingLoadSet)
		{
			item.CurDither += 0.33f * deltaTime * 0.001f;
			item.CurDither = MathUtils.Instance.Clamp(item.CurDither, 0f, 1f);
			item.SetDitherEffect(item.CurDither, ECharacterDitherType.Fight);
			if (MathUtils.Instance.IsNearlyEqual((double)item.CurDither, 1.0, (double?)null))
			{
				if (list == null)
				{
					list = new List<TsSimpleNpc>();
				}
				list.Add(item);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (TsSimpleNpc item2 in list)
		{
			PendingLoadSet.Remove(item2);
		}
	}

	private void HandleUnloadingNpc(float deltaTime)
	{
		if (PendingUnloadSet.Count <= 0)
		{
			return;
		}
		List<TsSimpleNpc> list = null;
		foreach (TsSimpleNpc item in PendingUnloadSet)
		{
			item.CurDither -= 0.33f * deltaTime * 0.001f;
			item.CurDither = MathUtils.Instance.Clamp(item.CurDither, 0f, 1f);
			item.SetDitherEffect(item.CurDither, ECharacterDitherType.Fight);
			if (MathUtils.Instance.IsNearlyEqual((double)item.CurDither, 0.0, (double?)null))
			{
				if (list == null)
				{
					list = new List<TsSimpleNpc>();
				}
				list.Add(item);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (TsSimpleNpc item2 in list)
		{
			PendingUnloadSet.Remove(item2);
		}
	}

	private void SetNpcShowStateImmediately(TsSimpleNpc npc, bool showState)
	{
		npc.CurDither = (showState ? 1f : 0f);
		npc.IsNotUnload = showState;
		npc.SetDitherEffect(npc.CurDither, ECharacterDitherType.Fight);
		PendingLoadSet.Remove(npc);
		PendingUnloadSet.Remove(npc);
	}

	private void OnWeatherChange()
	{
		foreach (TsSimpleNpc inLogicRangeElement in InLogicRangeElements)
		{
			CheckNpcShowState(inLogicRangeElement, isInit: false);
		}
	}

	public void CheckNpcShowState(TsSimpleNpc npc, bool isInit, bool useDitherAnimation = true)
	{
		bool flag = !IsClearOut && CheckNpcShowInWeather(npc);
		if (flag && !npc.IsLodShow)
		{
			return;
		}
		if (!useDitherAnimation)
		{
			SetNpcShowStateImmediately(npc, flag);
		}
		else if (isInit)
		{
			if (!flag)
			{
				SetNpcShowStateImmediately(npc, flag);
			}
			else
			{
				AddToPendingLoadSet(npc);
			}
		}
		else if (npc.IsNotUnload && !flag)
		{
			AddToPendingUnloadSet(npc);
		}
		else if (!npc.IsNotUnload & flag)
		{
			AddToPendingLoadSet(npc);
		}
	}

	private bool CheckNpcShowInWeather(TsSimpleNpc npc)
	{
		WeatherModel instance = WeatherModel.Instance;
		if (instance == null)
		{
			return true;
		}
		bool result = true;
		switch (instance.CurrentWeatherId)
		{
		case 1:
			if (npc.DisappearOnSunny)
			{
				result = false;
			}
			break;
		case 2:
			if (npc.DisappearOnCloudy)
			{
				result = false;
			}
			break;
		case 3:
			if (npc.DisappearOnRainy)
			{
				result = false;
			}
			break;
		case 4:
			if (npc.DisappearOnThunderRain)
			{
				result = false;
			}
			break;
		case 5:
			if (npc.DisappearOnSnowy)
			{
				result = false;
			}
			break;
		}
		return result;
	}

	private void OnReceivePlayerVar(IReadOnlyDictionary<string, VarDefinePb> varInfos)
	{
		OnChangeWorldState();
	}

	private void OnChangeWorldState()
	{
		foreach (TsSimpleNpc simpleNpcElement in SimpleNpcElements)
		{
			simpleNpcElement.FilterFlowWorldState();
		}
	}

	private void UpdateLodSetting()
	{
		foreach (TsSimpleNpc simpleNpcElement in SimpleNpcElements)
		{
			UpdateLodSingle(simpleNpcElement);
		}
	}

	private void UpdateLodSingle(TsSimpleNpc npc)
	{
		if (npc.IsLodShow)
		{
			if (!npc.IsNotUnload)
			{
				AddToPendingLoadSet(npc);
			}
		}
		else if (npc.IsNotUnload)
		{
			AddToPendingUnloadSet(npc);
			npc.ChangeLogicRangeState(isInLogicRange: false);
		}
	}

	private void OnImageQualityChanged()
	{
		UpdateLodSetting();
	}

	public static SimpleNpcController GetOrCreateInstance()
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
		_Instance = new SimpleNpcController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SimpleNpcController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

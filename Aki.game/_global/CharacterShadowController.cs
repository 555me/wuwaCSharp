using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Aki.Protocol.CombatMessage;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
[TickController(0)]
public class CharacterShadowController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTrySendMessage_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CharacterShadowController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Expected Obj, but got Unknown
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CharacterShadowController characterShadowController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f4;
				}
				DateTime now = DateTime.Now;
				if ((double)(now.Ticks - characterShadowController.LastDate.Value.Ticks) / 10000000.0 / 60.0 >= 3.0)
				{
					characterShadowController.LastDate = now;
					FGuid val2 = FGuid.NewGuid();
					KuroCharacterShadowLibrary.Set(ref val2);
					CombatMessagePrefixInfoRequest val3 = CombatMessagePrefixInfoRequest.Create();
					val3.Id = ((object)val2/*cast due to constrained. prefix*/).ToString();
					val = Net.Instance.CallAsync((ERequestMessageId)20053, (IMessage)(object)val3, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CTrySendMessage_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_00f4;
				}
				goto end_IL_000e;
				IL_00f4:
				CombatMessagePrefixInfoResponse val4 = (CombatMessagePrefixInfoResponse)val.GetResult();
				if (val4 != null)
				{
					fixed (byte* data = val4.PrefixInfo.Span)
					{
						FArrayBuffer val5 = new FArrayBuffer
						{
							Data = data,
							Length = (ulong)val4.PrefixInfo.Length
						};
						KuroCharacterShadowLibrary.SetR(ref val5);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private int EnableRealShadowDistance;

	private int EnableRealShadowNum;

	private int MaxDecalShadowDistance;

	private int LastUpdateFrame;

	private bool IsMainPlayerUseRealRoleShadow;

	private readonly HashSet<EntityHandle> RoleEntityHandles = new HashSet<EntityHandle>();

	private readonly HashSet<EntityHandle> AllCharacterEntities = new HashSet<EntityHandle>();

	private readonly List<EntityHandle> QueryEntityResultCache = new List<EntityHandle>();

	private readonly HashSet<EntityHandle> DecalShadowEntitiesSet = new HashSet<EntityHandle>();

	private readonly HashSet<EntityHandle> RealShadowEntitiesSet = new HashSet<EntityHandle>();

	private HashSet<EntityHandle> LastFrameDecalShadowEntitiesSet = new HashSet<EntityHandle>();

	private bool IsPlotShadowOverrideActive;

	private readonly bool DebugLogEnabled;

	private FOnCharacterShadowConfigChanged? CharacterShadowConfigChangedDelegate;

	private DateTime? LastDate;

	private static CharacterShadowController? _Instance;

	protected override bool IsTickEvenPausedInternal => true;

	public static CharacterShadowController Instance => _Instance;

	protected override bool OnInit()
	{
		GetConfigByGameSetting();
		OnAddEvents();
		LastDate = DateTime.Now;
		return true;
	}

	protected override bool OnClear()
	{
		OnRemoveEvents();
		IsPlotShadowOverrideActive = false;
		AllCharacterEntities.Clear();
		return true;
	}

	private void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.SetImageQuality, (Action)OnSetImageQuality);
		EventSystem.Instance.Add<EAddEntityType, EntityHandle, AActor>(EEventName.AddEntity, OnAddEntity);
		EventSystem.Instance.Add<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnRemoveEntity);
		EventSystem.Instance.Add<PlotInfo>(EEventName.PlotNetworkStart, OnPlotNetworkStart);
		EventSystem.Instance.Add<PlotResultInfo>(EEventName.PlotNetworkEnd, OnPlotNetworkEnd);
		CharacterShadowConfigChangedDelegate = DelegateUtils.ToManualReleaseDelegate<FOnCharacterShadowConfigChanged>((Delegate)new Action<FName>(OnCharacterShadowConfigChanged));
		UKuroCharRenderingComponent.BindCharacterShadowConfigChangedCallback(CharacterShadowConfigChangedDelegate);
	}

	private void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.SetImageQuality, (Action)OnSetImageQuality);
		EventSystem.Instance.Remove<EAddEntityType, EntityHandle, AActor>(EEventName.AddEntity, OnAddEntity);
		EventSystem.Instance.Remove<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnRemoveEntity);
		EventSystem.Instance.Remove<PlotInfo>(EEventName.PlotNetworkStart, OnPlotNetworkStart);
		EventSystem.Instance.Remove<PlotResultInfo>(EEventName.PlotNetworkEnd, OnPlotNetworkEnd);
		if (CharacterShadowConfigChangedDelegate != null)
		{
			UKuroCharRenderingComponent.UnbindCharacterShadowConfigChangedCallback();
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<FName>(OnCharacterShadowConfigChanged));
			CharacterShadowConfigChangedDelegate = null;
		}
	}

	private void OnCharacterShadowConfigChanged(FName cVarName)
	{
		GetConfigByGameSetting();
	}

	private void OnSetImageQuality()
	{
		GetConfigByGameSetting();
	}

	private void OnAddEntity(EAddEntityType addType, EntityHandle handle, AActor? actor)
	{
		WorldEntity? entity = handle.Entity;
		CreatureDataComponent creatureDataComponent = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
		if (creatureDataComponent == null || !creatureDataComponent.IsCharacter())
		{
			return;
		}
		AllCharacterEntities.Add(handle);
		if (creatureDataComponent.IsRole() || creatureDataComponent.GetSummonerPlayerId() != 0 || creatureDataComponent.IsVision())
		{
			RoleEntityHandles.Add(handle);
			return;
		}
		BaseCharacterComponent component = ((Entity)handle.Entity).GetComponent<BaseCharacterComponent>();
		if (component == null || !((UnrealObject)component.Actor).IsValid())
		{
			return;
		}
		CharRenderingComponent charRenderingComponent = component.Actor.CharRenderingComponent;
		if (charRenderingComponent != null)
		{
			if (IsPlotShadowOverrideActive)
			{
				charRenderingComponent.SetDecalShadowEnabled(enable: false);
				charRenderingComponent.SetRealTimeShadowEnabled(enable: true);
			}
			else if (EnableRealShadowNum == 0 || (MaxDecalShadowDistance > 0 && !PlotModel.Instance.IsInHighLevelPlot()))
			{
				charRenderingComponent.DisableAllShadowByDecalShadowComponent();
			}
		}
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		RoleEntityHandles.Remove(handle);
		AllCharacterEntities.Remove(handle);
	}

	private void OnPlotNetworkStart(PlotInfo plotInfo)
	{
		if (plotInfo.PlotLevel == EPlotLevel.LevelD || plotInfo.PlotLevel == EPlotLevel.LevelE || IsPlotShadowOverrideActive)
		{
			return;
		}
		IsPlotShadowOverrideActive = true;
		foreach (EntityHandle allCharacterEntity in AllCharacterEntities)
		{
			if (!allCharacterEntity.Valid || (RealShadowEntitiesSet.Contains(allCharacterEntity) && !DecalShadowEntitiesSet.Contains(allCharacterEntity)))
			{
				continue;
			}
			WorldEntity? entity = allCharacterEntity.Entity;
			BaseCharacterComponent baseCharacterComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseCharacterComponent>() : null);
			if (baseCharacterComponent == null || !((UnrealObject)baseCharacterComponent.Actor).IsValid())
			{
				continue;
			}
			CharRenderingComponent charRenderingComponent = baseCharacterComponent.Actor.CharRenderingComponent;
			if (charRenderingComponent != null)
			{
				if (!RealShadowEntitiesSet.Contains(allCharacterEntity))
				{
					charRenderingComponent.SetRealTimeShadowEnabled(enable: true);
				}
				if (DecalShadowEntitiesSet.Contains(allCharacterEntity))
				{
					charRenderingComponent.SetDecalShadowEnabled(enable: false);
				}
			}
		}
	}

	private void OnPlotNetworkEnd(PlotResultInfo plotResult)
	{
		if (!IsPlotShadowOverrideActive)
		{
			return;
		}
		IsPlotShadowOverrideActive = false;
		foreach (EntityHandle allCharacterEntity in AllCharacterEntities)
		{
			if (!allCharacterEntity.Valid || (RealShadowEntitiesSet.Contains(allCharacterEntity) && !DecalShadowEntitiesSet.Contains(allCharacterEntity)))
			{
				continue;
			}
			WorldEntity? entity = allCharacterEntity.Entity;
			BaseCharacterComponent baseCharacterComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseCharacterComponent>() : null);
			if (baseCharacterComponent == null || !((UnrealObject)baseCharacterComponent.Actor).IsValid())
			{
				continue;
			}
			CharRenderingComponent charRenderingComponent = baseCharacterComponent.Actor.CharRenderingComponent;
			if (charRenderingComponent != null)
			{
				if (!RealShadowEntitiesSet.Contains(allCharacterEntity))
				{
					charRenderingComponent.SetRealTimeShadowEnabled(enable: false);
				}
				if (DecalShadowEntitiesSet.Contains(allCharacterEntity))
				{
					charRenderingComponent.SetDecalShadowEnabled(enable: true);
				}
			}
		}
	}

	private void GetConfigByGameSetting()
	{
		float consoleVariableFloatValue = UKismetSystemLibrary.GetConsoleVariableFloatValue("r.Kuro.CharacterShadow.RealShadowDistanceOverride");
		int consoleVariableIntValue = UKismetSystemLibrary.GetConsoleVariableIntValue("r.Kuro.CharacterShadow.RealShadowNumOverride");
		float consoleVariableFloatValue2 = UKismetSystemLibrary.GetConsoleVariableFloatValue("r.Kuro.CharacterShadow.DecalShadowDistanceOverride");
		EnableRealShadowDistance = ((consoleVariableFloatValue >= 0f) ? ((int)consoleVariableFloatValue) : GameSettingsDeviceRender.Instance.GetMaxRoleShadowDistance());
		EnableRealShadowNum = ((consoleVariableIntValue >= 0) ? consoleVariableIntValue : GameSettingsDeviceRender.Instance.GetMaxRoleShadowNum());
		MaxDecalShadowDistance = ((consoleVariableFloatValue2 >= 0f) ? ((int)consoleVariableFloatValue2) : GameSettingsDeviceRender.Instance.GetMaxDecalShadowDistance());
		IsMainPlayerUseRealRoleShadow = GameSettingsDeviceRender.Instance.IsMainPlayerUseRealRoleShadow() != 0;
	}

	[AsyncStateMachine(typeof(_003CTrySendMessage_003Ed__28))]
	private UniTask TrySendMessage()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTrySendMessage_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTrySendMessage_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnTick(float deltaTime)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (Net.Instance.IsFinishLogin())
		{
			UniTaskExtensions.Forget(TrySendMessage());
		}
		if (TickSystem.Instance.IsPaused || Time.Instance.Frame - LastUpdateFrame < 15)
		{
			return;
		}
		_ = DebugLogEnabled;
		LastUpdateFrame = Time.Instance.Frame;
		if (IsPlotShadowOverrideActive)
		{
			return;
		}
		if (!PlotModel.Instance.IsInHighLevelPlot() && MaxDecalShadowDistance > 0)
		{
			CreatureModel.Instance.GetEntitiesInRange(MaxDecalShadowDistance, (EEntityTypeQuery)496, QueryEntityResultCache);
			int num = 0;
			RealShadowEntitiesSet.Clear();
			DecalShadowEntitiesSet.Clear();
			foreach (EntityHandle item in QueryEntityResultCache)
			{
				if (!item.Valid)
				{
					continue;
				}
				BaseCharacterComponent component = ((Entity)item.Entity).GetComponent<BaseCharacterComponent>();
				if (component == null || !((UnrealObject)component.Actor).IsValid())
				{
					continue;
				}
				AActor? owner = component.Owner;
				if (owner == null || !owner.WasRecentlyRenderedOnScreen(0.2f))
				{
					continue;
				}
				if (EnableRealShadowNum > 0 && num < EnableRealShadowNum && ((Entity)item.Entity).DistanceWithCamera < (float)EnableRealShadowDistance)
				{
					component.Actor.CharRenderingComponent?.SetDecalShadowEnabled(enable: false);
					component.Actor.CharRenderingComponent?.SetRealTimeShadowEnabled(enable: true);
					RealShadowEntitiesSet.Add(item);
					num++;
					if (!DebugLogEnabled)
					{
					}
				}
				else
				{
					if (num >= EnableRealShadowNum)
					{
						component.Actor.CharRenderingComponent?.SetDecalShadowEnabled(enable: true);
						component.Actor.CharRenderingComponent?.SetRealTimeShadowEnabled(enable: false);
						DecalShadowEntitiesSet.Add(item);
					}
					_ = DebugLogEnabled;
				}
			}
			foreach (EntityHandle item2 in LastFrameDecalShadowEntitiesSet)
			{
				if (item2.Valid && !RealShadowEntitiesSet.Contains(item2) && !DecalShadowEntitiesSet.Contains(item2))
				{
					BaseCharacterComponent component2 = ((Entity)item2.Entity).GetComponent<BaseCharacterComponent>();
					if (component2 != null && ((UnrealObject)component2.Actor).IsValid())
					{
						component2.Actor.CharRenderingComponent?.DisableAllShadowByDecalShadowComponent();
					}
				}
			}
		}
		LastFrameDecalShadowEntitiesSet = new HashSet<EntityHandle>(DecalShadowEntitiesSet);
		foreach (EntityHandle roleEntityHandle in RoleEntityHandles)
		{
			if (!roleEntityHandle.Valid)
			{
				continue;
			}
			BaseCharacterComponent component3 = ((Entity)roleEntityHandle.Entity).GetComponent<BaseCharacterComponent>();
			if (component3 == null || !((UnrealObject)component3.Actor).IsValid())
			{
				continue;
			}
			WorldEntity? entity = roleEntityHandle.Entity;
			if (entity != null && ((Entity)entity).Active)
			{
				if (IsMainPlayerUseRealRoleShadow)
				{
					component3.Actor.CharRenderingComponent?.SetDecalShadowEnabled(enable: false);
					component3.Actor.CharRenderingComponent?.SetRealTimeShadowEnabled(enable: true);
				}
				else
				{
					component3.Actor.CharRenderingComponent?.SetDecalShadowEnabled(enable: true);
					component3.Actor.CharRenderingComponent?.SetRealTimeShadowEnabled(enable: false);
				}
			}
			else
			{
				component3.Actor.CharRenderingComponent?.DisableAllShadowByDecalShadowComponent();
			}
			_ = DebugLogEnabled;
		}
	}

	public static CharacterShadowController GetOrCreateInstance()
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
		_Instance = new CharacterShadowController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CharacterShadowController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

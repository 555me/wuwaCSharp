using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.GamePlay.Bubble.Enum;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;
using CSharpScript.Game.LevelEntityAbility;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public class ConsciousnessManifestComponent : EntityComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnterAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string profilePath;

		public int requestId;

		public ConsciousnessManifestComponent _003C_003E4__this;

		public PDA_ConsciousnessManifestProfileSet_C profileSet;

		private ConsciousnessManifestProfileRegistry _003Cregistry_003E5__2;

		private bool _003CkeepProfileSetReference_003E5__3;

		private PDA_ConsciousnessManifestProfile_C _003CacquiredProfile_003E5__4;

		private ConsciousnessManifestProfileLoadRequest _003CloadRequest_003E5__5;

		private Awaiter<PDA_ConsciousnessManifestProfile_C?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0305: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ConsciousnessManifestComponent consciousnessManifestComponent = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003Cregistry_003E5__2 = ConsciousnessManifestProfileRegistry.Instance;
					_003CkeepProfileSetReference_003E5__3 = false;
					_003CacquiredProfile_003E5__4 = null;
				}
				try
				{
					Awaiter<PDA_ConsciousnessManifestProfile_C> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00d2;
					}
					_003CloadRequest_003E5__5 = _003Cregistry_003E5__2.LoadProfileAsync(profilePath);
					if (requestId == consciousnessManifestComponent._enterRequestId)
					{
						consciousnessManifestComponent._profileLoadRequest = _003CloadRequest_003E5__5;
						val = _003CloadRequest_003E5__5.Task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PDA_ConsciousnessManifestProfile_C>, _003CEnterAsync_003Ed__17>(ref val, ref this);
							return;
						}
						goto IL_00d2;
					}
					_003CloadRequest_003E5__5.Cancel();
					goto end_IL_002b;
					IL_00d2:
					PDA_ConsciousnessManifestProfile_C result = val.GetResult();
					if (consciousnessManifestComponent._profileLoadRequest == _003CloadRequest_003E5__5)
					{
						consciousnessManifestComponent._profileLoadRequest = null;
					}
					if (requestId == consciousnessManifestComponent._enterRequestId && _003Cregistry_003E5__2.IsValidLoadedProfile(result, profilePath) && result != null && !consciousnessManifestComponent.Context.IsActive && _003Cregistry_003E5__2.IsCurrentMatch(((EntityComponent)consciousnessManifestComponent).Entity, profileSet, profilePath))
					{
						long? num2 = ((EntityComponent)consciousnessManifestComponent).Entity.GetComponent<MechaPerformComponent>()?.GetDriver();
						if (num2.HasValue && num2.GetValueOrDefault() > 0)
						{
							_003Cregistry_003E5__2.AcquireActiveResources(null, result);
							_003CacquiredProfile_003E5__4 = result;
							consciousnessManifestComponent._isActivating = true;
							try
							{
								_003CkeepProfileSetReference_003E5__3 = consciousnessManifestComponent.Activate(result, profileSet, profilePath);
							}
							finally
							{
								if (num < 0)
								{
									consciousnessManifestComponent._isActivating = false;
								}
							}
							if (_003CkeepProfileSetReference_003E5__3)
							{
								consciousnessManifestComponent.ValidateCurrentMatch();
							}
							_003CloadRequest_003E5__5 = null;
						}
					}
					end_IL_002b:;
				}
				catch (Exception ex)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("profilePath", profilePath);
					buffer[1] = ("error", ex.Message);
					instance.Error((ELogModule)109, (ELogAuthor)73, "[ConsciousnessManifest] 异步加载 Profile 失败", (ReadOnlySpan<(string, object)>)buffer);
					if (consciousnessManifestComponent.Context.IsActive && requestId == consciousnessManifestComponent._enterRequestId)
					{
						consciousnessManifestComponent.Exit(EConsciousnessManifestExitReason.InvalidState);
						_003CacquiredProfile_003E5__4 = null;
						consciousnessManifestComponent._exitRequested = true;
						UniTaskExtensions.Forget(consciousnessManifestComponent.NotifyEnterFailureAfterYield(consciousnessManifestComponent._enterRequestId));
					}
				}
				finally
				{
					if (num < 0)
					{
						if (!_003CkeepProfileSetReference_003E5__3 && _003CacquiredProfile_003E5__4 != null)
						{
							_003Cregistry_003E5__2.ReleaseActiveResources(null, _003CacquiredProfile_003E5__4);
						}
						if (!_003CkeepProfileSetReference_003E5__3)
						{
							consciousnessManifestComponent.ReleasePendingProfileSet(profileSet);
						}
						if (requestId == consciousnessManifestComponent._enterRequestId)
						{
							consciousnessManifestComponent._isEntering = false;
							consciousnessManifestComponent._pendingProfileSet = null;
							consciousnessManifestComponent._pendingProfilePath = "";
							ConsciousnessManifestSessionRegistry.ReleaseReservation(consciousnessManifestComponent);
							if (!_003CkeepProfileSetReference_003E5__3)
							{
								consciousnessManifestComponent.StopWatchingMatch();
								consciousnessManifestComponent._exitRequested = true;
								UniTaskExtensions.Forget(consciousnessManifestComponent.NotifyEnterFailureAfterYield(requestId));
							}
						}
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cregistry_003E5__2 = null;
				_003CacquiredProfile_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cregistry_003E5__2 = null;
			_003CacquiredProfile_003E5__4 = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNotifyActiveExitAfterYield_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ConsciousnessManifestComponent _003C_003E4__this;

		public int sessionId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ConsciousnessManifestComponent consciousnessManifestComponent = _003C_003E4__this;
			try
			{
				Awaiter val;
				YieldAwaitable val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_010e;
					}
					val2 = UniTask.Yield();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNotifyActiveExitAfterYield_003Ed__29>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				if (((ObjectBase)((EntityComponent)consciousnessManifestComponent).Entity).Valid && consciousnessManifestComponent._exitRequested && consciousnessManifestComponent.Context.IsActive && consciousnessManifestComponent.Context.SessionId == sessionId)
				{
					consciousnessManifestComponent.RequestExit(EConsciousnessManifestExitReason.InvalidState);
					val2 = UniTask.Yield();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNotifyActiveExitAfterYield_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_010e;
				}
				goto end_IL_000e;
				IL_010e:
				val.GetResult();
				if (consciousnessManifestComponent.Context.IsActive && consciousnessManifestComponent.Context.SessionId == sessionId)
				{
					Log.Instance.Error((ELogModule)109, (ELogAuthor)73, "[ConsciousnessManifest] GA 未响应退出事件，直接清理当前玩法", new ReadOnlySpan<(string, object)>(("entity", (object)((ObjectBase)((EntityComponent)consciousnessManifestComponent).Entity).Id)));
					consciousnessManifestComponent.Exit(EConsciousnessManifestExitReason.InvalidState);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNotifyEnterFailureAfterYield_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ConsciousnessManifestComponent _003C_003E4__this;

		public int requestId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ConsciousnessManifestComponent consciousnessManifestComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					YieldAwaitable val = UniTask.Yield();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNotifyEnterFailureAfterYield_003Ed__30>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				if (((ObjectBase)((EntityComponent)consciousnessManifestComponent).Entity).Valid && consciousnessManifestComponent._exitRequested && requestId == consciousnessManifestComponent._enterRequestId && !consciousnessManifestComponent.Context.IsActive && !consciousnessManifestComponent._isEntering)
				{
					Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(EnterFailureExitEventTagName);
					BaseAbilityComponent component = ((EntityComponent)consciousnessManifestComponent).Entity.GetComponent<BaseAbilityComponent>();
					if (!gameplayTagById.HasValue)
					{
						goto IL_00ee;
					}
					FGameplayTag valueOrDefault = gameplayTagById.GetValueOrDefault();
					if (component == null || !((EntityComponent)component).Valid)
					{
						goto IL_00ee;
					}
					component.SendGameplayEventToActor(valueOrDefault);
				}
				goto end_IL_000e;
				IL_00ee:
				Log.Instance.Error((ELogModule)109, (ELogAuthor)73, "[ConsciousnessManifest] 进入失败后无法通知 GA 退出", new ReadOnlySpan<(string, object)>(("entity", (object)((ObjectBase)((EntityComponent)consciousnessManifestComponent).Entity).Id)));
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

	[StaticVariableRuleIgnore]
	private static readonly int EnterFailureExitEventTagName = GameplayTagDefine.EGameplayTagId["关卡.玩法.潮汐之心.频率显形.退出"];

	private LevelEntityAbilityContainer? _abilityContainerInternal;

	private readonly List<ELevelEntityAbilityType> _activeAbilityTypes = new List<ELevelEntityAbilityType>();

	private bool _isEntering;

	private int _enterRequestId;

	private ConsciousnessManifestProfileLoadRequest? _profileLoadRequest;

	private PDA_ConsciousnessManifestProfileSet_C? _pendingProfileSet;

	private string _pendingProfilePath = "";

	private readonly List<ITagTask> _modeTagListeners = new List<ITagTask>();

	private bool _watchingProfileSet;

	private bool _isActivating;

	private bool _exitRequested;

	public readonly ConsciousnessManifestContext Context = new ConsciousnessManifestContext();

	public LevelEntityAbilityContainer AbilityContainer => _abilityContainerInternal ?? (_abilityContainerInternal = new LevelEntityAbilityContainer(((EntityComponent)this).Entity));

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedAfterTickInternal => true;

	public bool CanEnter()
	{
		if (!Context.IsActive && !_isEntering && !_exitRequested)
		{
			long? num = ((EntityComponent)this).Entity.GetComponent<MechaPerformComponent>()?.GetDriver();
			if (num.HasValue)
			{
				return num.GetValueOrDefault() > 0;
			}
			return false;
		}
		return false;
	}

	public bool Enter()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if (!CanEnter())
		{
			return false;
		}
		ConsciousnessManifestProfileRegistry instance = ConsciousnessManifestProfileRegistry.Instance;
		if (!instance.TryGetMatchedProfilePath(((EntityComponent)this).Entity, out PDA_ConsciousnessManifestProfileSet_C profileSet, out string profilePath, logModeTags: true) || profileSet == null || !ConsciousnessManifestSessionRegistry.TryReserve(this))
		{
			return false;
		}
		_isEntering = true;
		int requestId = ++_enterRequestId;
		_pendingProfileSet = profileSet;
		_pendingProfilePath = profilePath;
		_exitRequested = false;
		instance.AcquireActiveResources(profileSet, null);
		StartWatchingMatch(profileSet);
		if (!_isEntering)
		{
			return true;
		}
		UniTaskExtensions.Forget(EnterAsync(requestId, profileSet, profilePath));
		return true;
	}

	[AsyncStateMachine(typeof(_003CEnterAsync_003Ed__17))]
	private UniTask EnterAsync(int requestId, PDA_ConsciousnessManifestProfileSet_C profileSet, string profilePath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.requestId = requestId;
		obj.profileSet = profileSet;
		obj.profilePath = profilePath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool Activate(PDA_ConsciousnessManifestProfile_C profile, PDA_ConsciousnessManifestProfileSet_C profileSet, string profilePath)
	{
		EConsciousnessManifestMode mode = ConsciousnessManifestProfileUtils.GetMode(profile);
		Context.Begin(profile, profileSet, profilePath);
		List<ELevelEntityAbilityType> list = new List<ELevelEntityAbilityType>
		{
			ELevelEntityAbilityType.PlayerManifestStateGuard,
			ELevelEntityAbilityType.PlayerManifestScanField
		};
		switch (mode)
		{
		case EConsciousnessManifestMode.Bubble:
		case EConsciousnessManifestMode.BubbleEnergy:
			list.Add(ELevelEntityAbilityType.PlayerManifestBubbleColorConfig);
			list.AddRange(NoLinq.Select<(ELevelEntityAbilityType, BPE_BubbleColor), ELevelEntityAbilityType>((IEnumerable<(ELevelEntityAbilityType, BPE_BubbleColor)>)ConsciousnessManifestBubbleColorUtils.Instance.UnlockAbilities, (Func<(ELevelEntityAbilityType, BPE_BubbleColor), ELevelEntityAbilityType>)(((ELevelEntityAbilityType Type, BPE_BubbleColor Color) ability) => ability.Type)));
			list.Add(ELevelEntityAbilityType.PlayerManifestBubbleColorWeight);
			if (mode == EConsciousnessManifestMode.BubbleEnergy)
			{
				list.Add(ELevelEntityAbilityType.PlayerManifestBubbleCombo);
				list.Add(ELevelEntityAbilityType.PlayerManifestBubbleUniversal);
			}
			list.Add(ELevelEntityAbilityType.PlayerManifestBubbleColorSelect);
			list.Add(ELevelEntityAbilityType.PlayerManifestBubbleShoot);
			break;
		case EConsciousnessManifestMode.Jellyfish:
			list.Add(ELevelEntityAbilityType.PlayerManifestJellyfish);
			break;
		case EConsciousnessManifestMode.Fish:
			list.Add(ELevelEntityAbilityType.PlayerManifestFishAim);
			break;
		}
		_activeAbilityTypes.Clear();
		if (AbilityContainer.TryAddAbilitiesTransactional(list, _activeAbilityTypes))
		{
			ConsciousnessManifestSessionRegistry.SetActive(this);
			ConsciousnessManifestTagUtils.UpdateColor(((EntityComponent)this).Entity, Context);
			return true;
		}
		Context.Reset();
		return false;
	}

	public void Exit(EConsciousnessManifestExitReason reason)
	{
		if (_isEntering)
		{
			CancelPendingEnter();
		}
		StopWatchingMatch();
		_exitRequested = false;
		if (Context.IsActive || _activeAbilityTypes.Count != 0)
		{
			Context.IsActive = false;
			PDA_ConsciousnessManifestProfileSet_C activeProfileSet = Context.ActiveProfileSet;
			PDA_ConsciousnessManifestProfile_C activeProfile = Context.ActiveProfile;
			for (int num = _activeAbilityTypes.Count - 1; num >= 0; num--)
			{
				_abilityContainerInternal?.RemoveAbility(_activeAbilityTypes[num]);
			}
			_activeAbilityTypes.Clear();
			ConsciousnessManifestSessionRegistry.Clear(this);
			Context.Reset();
			ConsciousnessManifestProfileRegistry.Instance.ReleaseActiveResources(activeProfileSet, activeProfile);
		}
	}

	public void RequestExit(EConsciousnessManifestExitReason reason)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		FGameplayTag eventTag = Context.ActiveProfile?.ExitEventTag ?? default(FGameplayTag);
		if (eventTag.TagName.IsNone())
		{
			Log.Instance.Error((ELogModule)109, (ELogAuthor)73, "[ConsciousnessManifest] 强制退出 GameplayTag 无效", default(ReadOnlySpan<(string, object)>));
			Exit(reason);
			return;
		}
		BaseAbilityComponent component = ((EntityComponent)this).Entity.GetComponent<BaseAbilityComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			Log.Instance.Error((ELogModule)109, (ELogAuthor)73, "[ConsciousnessManifest] 缺少能力组件，直接清理当前玩法", new ReadOnlySpan<(string, object)>(("entity", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			Exit(reason);
		}
		else
		{
			component.SendGameplayEventToActor(eventTag);
		}
	}

	protected override void OnTick(float deltaMilliseconds)
	{
		if (!_exitRequested)
		{
			_abilityContainerInternal?.Tick(deltaMilliseconds);
		}
	}

	protected override void OnAfterTick(float deltaMilliseconds)
	{
		if (!_exitRequested)
		{
			_abilityContainerInternal?.AfterTick(deltaMilliseconds);
		}
	}

	protected override bool OnEnd()
	{
		CancelPendingEnter();
		Exit(EConsciousnessManifestExitReason.EntityEnd);
		_abilityContainerInternal?.Destroy();
		_abilityContainerInternal = null;
		return true;
	}

	private void StartWatchingMatch(PDA_ConsciousnessManifestProfileSet_C profileSet)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		StopWatchingMatch();
		ConsciousnessManifestProfileRegistry.Instance.ProfileSetChanged += OnProfileSetChanged;
		_watchingProfileSet = true;
		BaseTagComponent component = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		if (component != null)
		{
			Enumerator<FGameplayTag, TSoftObjectPtr<PDA_ConsciousnessManifestProfile_C>> enumerator = profileSet.Profiles.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					enumerator.Current.Deconstruct(out var key, out var _);
					int num = GameplayTagExtensions.TagId(key);
					if (num != 0)
					{
						ITagTask tagTask = component.ListenForTagAddOrRemove(num, OnModeTagChanged);
						if (tagTask != null)
						{
							_modeTagListeners.Add(tagTask);
						}
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		ValidateCurrentMatch();
	}

	private void StopWatchingMatch()
	{
		foreach (ITagTask modeTagListener in _modeTagListeners)
		{
			modeTagListener.EndTask();
		}
		_modeTagListeners.Clear();
		if (_watchingProfileSet)
		{
			ConsciousnessManifestProfileRegistry.Instance.ProfileSetChanged -= OnProfileSetChanged;
			_watchingProfileSet = false;
		}
	}

	private void OnModeTagChanged(int tagId, bool tagExists)
	{
		ValidateCurrentMatch();
	}

	private void OnProfileSetChanged()
	{
		PDA_ConsciousnessManifestProfileSet_C pDA_ConsciousnessManifestProfileSet_C = Context.ActiveProfileSet ?? _pendingProfileSet;
		if (pDA_ConsciousnessManifestProfileSet_C != null && ((UnrealObject)pDA_ConsciousnessManifestProfileSet_C).IsValid())
		{
			StartWatchingMatch(pDA_ConsciousnessManifestProfileSet_C);
		}
		else
		{
			ValidateCurrentMatch();
		}
	}

	private void ValidateCurrentMatch()
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		if (_exitRequested || _isActivating)
		{
			return;
		}
		ConsciousnessManifestProfileRegistry instance = ConsciousnessManifestProfileRegistry.Instance;
		if (Context.IsActive)
		{
			PDA_ConsciousnessManifestProfileSet_C activeProfileSet = Context.ActiveProfileSet;
			if (activeProfileSet == null || !instance.IsCurrentMatch(((EntityComponent)this).Entity, activeProfileSet, Context.ActiveProfilePath))
			{
				Log.Instance.Error((ELogModule)109, (ELogAuthor)73, "[ConsciousnessManifest] 活动期间 ModeTag 对应配置发生变化，请求退出当前玩法", new ReadOnlySpan<(string, object)>(("entity", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
				_exitRequested = true;
				UniTaskExtensions.Forget(NotifyActiveExitAfterYield(Context.SessionId));
			}
		}
		else if (_isEntering && _pendingProfileSet != null && !instance.IsCurrentMatch(((EntityComponent)this).Entity, _pendingProfileSet, _pendingProfilePath))
		{
			Log.Instance.Error((ELogModule)109, (ELogAuthor)73, "[ConsciousnessManifest] 进入期间 ModeTag 对应配置发生变化，请求 GA 退出", new ReadOnlySpan<(string, object)>(("entity", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			CancelPendingEnter();
			_exitRequested = true;
			UniTaskExtensions.Forget(NotifyEnterFailureAfterYield(_enterRequestId));
		}
	}

	[AsyncStateMachine(typeof(_003CNotifyActiveExitAfterYield_003Ed__29))]
	private UniTask NotifyActiveExitAfterYield(int sessionId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CNotifyActiveExitAfterYield_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sessionId = sessionId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNotifyActiveExitAfterYield_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNotifyEnterFailureAfterYield_003Ed__30))]
	private UniTask NotifyEnterFailureAfterYield(int requestId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CNotifyEnterFailureAfterYield_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.requestId = requestId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNotifyEnterFailureAfterYield_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CancelPendingEnter()
	{
		if (_isEntering || _pendingProfileSet != null)
		{
			_enterRequestId++;
			_isEntering = false;
			_profileLoadRequest?.Cancel();
			_profileLoadRequest = null;
			ReleasePendingProfileSet(_pendingProfileSet);
			_pendingProfileSet = null;
			_pendingProfilePath = "";
			StopWatchingMatch();
			ConsciousnessManifestSessionRegistry.ReleaseReservation(this);
		}
	}

	private void ReleasePendingProfileSet(PDA_ConsciousnessManifestProfileSet_C? profileSet)
	{
		if (profileSet != null && _pendingProfileSet == profileSet)
		{
			ConsciousnessManifestProfileRegistry.Instance.ReleaseActiveResources(profileSet, null);
			_pendingProfileSet = null;
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		ConsciousnessManifestComponent consciousnessManifestComponent = (ConsciousnessManifestComponent)(object)componentTemplate;
		if (consciousnessManifestComponent._abilityContainerInternal == null)
		{
			_abilityContainerInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)_abilityContainerInternal), "_abilityContainerInternal"))
		{
			return false;
		}
		if (consciousnessManifestComponent._activeAbilityTypes != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)_activeAbilityTypes), "_activeAbilityTypes"))
		{
			return false;
		}
		_isEntering = consciousnessManifestComponent._isEntering;
		_enterRequestId = consciousnessManifestComponent._enterRequestId;
		if (consciousnessManifestComponent._profileLoadRequest == null)
		{
			_profileLoadRequest = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)_profileLoadRequest), "_profileLoadRequest"))
		{
			return false;
		}
		if (consciousnessManifestComponent._pendingProfileSet == null)
		{
			_pendingProfileSet = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)_pendingProfileSet), "_pendingProfileSet"))
		{
			return false;
		}
		_pendingProfilePath = consciousnessManifestComponent._pendingProfilePath;
		if (consciousnessManifestComponent._modeTagListeners != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)_modeTagListeners), "_modeTagListeners"))
		{
			return false;
		}
		_watchingProfileSet = consciousnessManifestComponent._watchingProfileSet;
		_isActivating = consciousnessManifestComponent._isActivating;
		_exitRequested = consciousnessManifestComponent._exitRequested;
		if (consciousnessManifestComponent.Context != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Context), "Context"))
		{
			return false;
		}
		return true;
	}
}

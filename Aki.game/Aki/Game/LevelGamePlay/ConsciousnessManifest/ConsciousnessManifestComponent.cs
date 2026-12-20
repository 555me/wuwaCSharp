using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.GamePlay.Bubble.Enum;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelEntityAbility;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public class ConsciousnessManifestComponent : EntityComponent
{
	private sealed class ToggleExitSkillReplacer(ConsciousnessManifestComponent owner) : ISkillBeginReplacer
	{
		public ESkillBeginReplaceResult TryReplaceSkillBegin(ISkillBeginReplaceContext context)
		{
			return owner.TryHandleToggleExitSkillBegin(context);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnterAsync_003Ed__21 : IAsyncStateMachine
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
			//IL_030b: Unknown result type (might be due to invalid IL or missing references)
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
					if (requestId == consciousnessManifestComponent.EnterRequestId)
					{
						consciousnessManifestComponent.ProfileLoadRequest = _003CloadRequest_003E5__5;
						val = _003CloadRequest_003E5__5.Task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PDA_ConsciousnessManifestProfile_C>, _003CEnterAsync_003Ed__21>(ref val, ref this);
							return;
						}
						goto IL_00d2;
					}
					_003CloadRequest_003E5__5.Cancel();
					goto end_IL_002b;
					IL_00d2:
					PDA_ConsciousnessManifestProfile_C result = val.GetResult();
					if (consciousnessManifestComponent.ProfileLoadRequest == _003CloadRequest_003E5__5)
					{
						consciousnessManifestComponent.ProfileLoadRequest = null;
					}
					if (requestId == consciousnessManifestComponent.EnterRequestId && _003Cregistry_003E5__2.IsValidLoadedProfile(result, profilePath) && result != null && !consciousnessManifestComponent.Context.IsActive && _003Cregistry_003E5__2.IsCurrentMatch(((EntityComponent)consciousnessManifestComponent).Entity, profileSet, profilePath))
					{
						long? num2 = ((EntityComponent)consciousnessManifestComponent).Entity.GetComponent<MechaPerformComponent>()?.GetDriver();
						if (num2.HasValue && num2.GetValueOrDefault() > 0)
						{
							_003Cregistry_003E5__2.AcquireActiveResources(null, result);
							_003CacquiredProfile_003E5__4 = result;
							consciousnessManifestComponent.IsActivating = true;
							try
							{
								_003CkeepProfileSetReference_003E5__3 = consciousnessManifestComponent.Activate(result, profileSet, profilePath);
							}
							finally
							{
								if (num < 0)
								{
									consciousnessManifestComponent.IsActivating = false;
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
					if (consciousnessManifestComponent.Context.IsActive && requestId == consciousnessManifestComponent.EnterRequestId)
					{
						consciousnessManifestComponent.Exit(EConsciousnessManifestExitReason.InvalidState);
						_003CacquiredProfile_003E5__4 = null;
						consciousnessManifestComponent.ExitRequested = true;
						UniTaskExtensions.Forget(consciousnessManifestComponent.NotifyEnterFailureAfterYield(consciousnessManifestComponent.EnterRequestId));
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
						if (requestId == consciousnessManifestComponent.EnterRequestId)
						{
							consciousnessManifestComponent.IsEntering = false;
							consciousnessManifestComponent.PendingProfileSet = null;
							consciousnessManifestComponent.PendingProfilePath = "";
							ConsciousnessManifestSessionRegistry.ReleaseReservation(consciousnessManifestComponent);
							if (!_003CkeepProfileSetReference_003E5__3)
							{
								consciousnessManifestComponent.UnregisterToggleSkillReplacer();
								consciousnessManifestComponent.StopWatchingMatch();
								consciousnessManifestComponent.ExitRequested = true;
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
	private struct _003CFallbackExitAfterYield_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ConsciousnessManifestComponent _003C_003E4__this;

		public int requestId;

		public EConsciousnessManifestExitReason reason;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFallbackExitAfterYield_003Ed__34>(ref val2, ref this);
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
				if ((consciousnessManifestComponent.Context.IsActive || consciousnessManifestComponent.IsEntering) && consciousnessManifestComponent.EnterRequestId == requestId)
				{
					Log.Instance.Error((ELogModule)109, (ELogAuthor)73, "[ConsciousnessManifest] GA 未响应退出事件，直接清理当前玩法", new ReadOnlySpan<(string, object)>(("entity", (object)((ObjectBase)((EntityComponent)consciousnessManifestComponent).Entity).Id)));
					consciousnessManifestComponent.Exit(reason);
				}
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
	private struct _003CNotifyActiveExitAfterYield_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ConsciousnessManifestComponent _003C_003E4__this;

		public int sessionId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNotifyActiveExitAfterYield_003Ed__33>(ref val2, ref this);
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
				if (((ObjectBase)((EntityComponent)consciousnessManifestComponent).Entity).Valid && consciousnessManifestComponent.ExitRequested && consciousnessManifestComponent.Context.IsActive && consciousnessManifestComponent.Context.SessionId == sessionId)
				{
					consciousnessManifestComponent.RequestExit(EConsciousnessManifestExitReason.InvalidState);
				}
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
	private struct _003CNotifyEnterFailureAfterYield_003Ed__38 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNotifyEnterFailureAfterYield_003Ed__38>(ref val2, ref this);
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
				if (((ObjectBase)((EntityComponent)consciousnessManifestComponent).Entity).Valid && consciousnessManifestComponent.ExitRequested && requestId == consciousnessManifestComponent.EnterRequestId && !consciousnessManifestComponent.Context.IsActive && !consciousnessManifestComponent.IsEntering)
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

	private LevelEntityAbilityContainer? AbilityContainerInternal;

	private readonly List<ELevelEntityAbilityType> ActiveAbilityTypes = new List<ELevelEntityAbilityType>();

	private bool IsEntering;

	private int EnterRequestId;

	private ConsciousnessManifestProfileLoadRequest? ProfileLoadRequest;

	private PDA_ConsciousnessManifestProfileSet_C? PendingProfileSet;

	private string PendingProfilePath = "";

	private readonly List<ITagTask> ModeTagListeners = new List<ITagTask>();

	private bool WatchingProfileSet;

	private bool IsActivating;

	private bool ExitRequested;

	private BaseSkillComponent? RegisteredSkillComponent;

	private ToggleExitSkillReplacer? SkillReplacer;

	private int OwnerSkillId;

	public readonly ConsciousnessManifestContext Context = new ConsciousnessManifestContext();

	public LevelEntityAbilityContainer AbilityContainer => AbilityContainerInternal ?? (AbilityContainerInternal = new LevelEntityAbilityContainer(((EntityComponent)this).Entity));

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedAfterTickInternal => true;

	public bool CanEnter()
	{
		if (!Context.IsActive && !IsEntering && !ExitRequested)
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

	public bool Enter(int sourceSkillId = 0)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (!CanEnter())
		{
			return false;
		}
		ConsciousnessManifestProfileRegistry instance = ConsciousnessManifestProfileRegistry.Instance;
		if (!instance.TryGetMatchedProfilePath(((EntityComponent)this).Entity, out PDA_ConsciousnessManifestProfileSet_C profileSet, out string profilePath, logModeTags: true) || profileSet == null || !ConsciousnessManifestSessionRegistry.TryReserve(this))
		{
			return false;
		}
		IsEntering = true;
		int requestId = ++EnterRequestId;
		PendingProfileSet = profileSet;
		PendingProfilePath = profilePath;
		ExitRequested = false;
		RegisterToggleSkillReplacer(sourceSkillId);
		instance.AcquireActiveResources(profileSet, null);
		StartWatchingMatch(profileSet);
		if (!IsEntering)
		{
			return true;
		}
		UniTaskExtensions.Forget(EnterAsync(requestId, profileSet, profilePath));
		return true;
	}

	[AsyncStateMachine(typeof(_003CEnterAsync_003Ed__21))]
	private UniTask EnterAsync(int requestId, PDA_ConsciousnessManifestProfileSet_C profileSet, string profilePath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.requestId = requestId;
		obj.profileSet = profileSet;
		obj.profilePath = profilePath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterAsync_003Ed__21>(ref obj);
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
		ActiveAbilityTypes.Clear();
		if (AbilityContainer.TryAddAbilitiesTransactional(list, ActiveAbilityTypes))
		{
			ConsciousnessManifestRegistry.Instance.StartListenBarrierState();
			ConsciousnessManifestSessionRegistry.SetActive(this);
			ConsciousnessManifestTagUtils.UpdateColor(((EntityComponent)this).Entity, Context);
			EventSystem.Instance.Emit(EEventName.ConsciousnessManifestActiveChanged, p1: true);
			return true;
		}
		Context.Reset();
		return false;
	}

	public void Exit(EConsciousnessManifestExitReason reason)
	{
		if (IsEntering)
		{
			CancelPendingEnter();
		}
		UnregisterToggleSkillReplacer();
		StopWatchingMatch();
		ExitRequested = false;
		if (Context.IsActive || ActiveAbilityTypes.Count != 0)
		{
			bool isActive = Context.IsActive;
			Context.IsActive = false;
			PDA_ConsciousnessManifestProfileSet_C activeProfileSet = Context.ActiveProfileSet;
			PDA_ConsciousnessManifestProfile_C activeProfile = Context.ActiveProfile;
			for (int num = ActiveAbilityTypes.Count - 1; num >= 0; num--)
			{
				AbilityContainerInternal?.RemoveAbility(ActiveAbilityTypes[num]);
			}
			ActiveAbilityTypes.Clear();
			ConsciousnessManifestRegistry.Instance.StopListenBarrierState();
			ConsciousnessManifestSessionRegistry.Clear(this);
			Context.Reset();
			ConsciousnessManifestProfileRegistry.Instance.ReleaseActiveResources(activeProfileSet, activeProfile);
			if (isActive)
			{
				EventSystem.Instance.Emit(EEventName.ConsciousnessManifestActiveChanged, p1: false);
			}
		}
	}

	public void RequestExit(EConsciousnessManifestExitReason reason)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		if (!Context.IsActive && !IsEntering)
		{
			return;
		}
		FGameplayTag eventTag = Context.ActiveProfile?.ExitEventTag ?? GameplayTagUtils.GetGameplayTagById(EnterFailureExitEventTagName).GetValueOrDefault();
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
			return;
		}
		int enterRequestId = EnterRequestId;
		component.SendGameplayEventToActor(eventTag);
		if (!Context.IsActive && IsEntering && EnterRequestId == enterRequestId)
		{
			CancelPendingEnter();
		}
		else if ((Context.IsActive || IsEntering) && EnterRequestId == enterRequestId)
		{
			UniTaskExtensions.Forget(FallbackExitAfterYield(enterRequestId, reason));
		}
	}

	protected override void OnTick(float deltaMilliseconds)
	{
		if (!ExitRequested)
		{
			AbilityContainerInternal?.Tick(deltaMilliseconds);
		}
	}

	protected override void OnAfterTick(float deltaMilliseconds)
	{
		if (!ExitRequested)
		{
			AbilityContainerInternal?.AfterTick(deltaMilliseconds);
		}
	}

	protected override bool OnEnd()
	{
		CancelPendingEnter();
		Exit(EConsciousnessManifestExitReason.EntityEnd);
		AbilityContainerInternal?.Destroy();
		AbilityContainerInternal = null;
		return true;
	}

	private void StartWatchingMatch(PDA_ConsciousnessManifestProfileSet_C profileSet)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		StopWatchingMatch();
		ConsciousnessManifestProfileRegistry.Instance.ProfileSetChanged += OnProfileSetChanged;
		WatchingProfileSet = true;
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
							ModeTagListeners.Add(tagTask);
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
		foreach (ITagTask modeTagListener in ModeTagListeners)
		{
			modeTagListener.EndTask();
		}
		ModeTagListeners.Clear();
		if (WatchingProfileSet)
		{
			ConsciousnessManifestProfileRegistry.Instance.ProfileSetChanged -= OnProfileSetChanged;
			WatchingProfileSet = false;
		}
	}

	private void OnModeTagChanged(int tagId, bool tagExists)
	{
		ValidateCurrentMatch();
	}

	private void OnProfileSetChanged()
	{
		PDA_ConsciousnessManifestProfileSet_C pDA_ConsciousnessManifestProfileSet_C = Context.ActiveProfileSet ?? PendingProfileSet;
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
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		if (ExitRequested || IsActivating)
		{
			return;
		}
		ConsciousnessManifestProfileRegistry instance = ConsciousnessManifestProfileRegistry.Instance;
		int matchCount2;
		if (Context.IsActive)
		{
			PDA_ConsciousnessManifestProfileSet_C activeProfileSet = Context.ActiveProfileSet;
			int matchCount = -1;
			if (activeProfileSet == null || !instance.IsCurrentMatch(((EntityComponent)this).Entity, activeProfileSet, Context.ActiveProfilePath, out matchCount))
			{
				if (matchCount == 0)
				{
					Log.Instance.Info((ELogModule)109, (ELogAuthor)73, "[ConsciousnessManifest] ModeTag 已移除，请求退出当前玩法", new ReadOnlySpan<(string, object)>(("entity", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
				}
				else
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("entity", ((ObjectBase)((EntityComponent)this).Entity).Id);
					buffer[1] = ("matchCount", matchCount);
					instance2.Error((ELogModule)109, (ELogAuthor)73, "[ConsciousnessManifest] 活动期间 ModeTag 对应配置发生变化，请求退出当前玩法", (ReadOnlySpan<(string, object)>)buffer);
				}
				ExitRequested = true;
				UniTaskExtensions.Forget(NotifyActiveExitAfterYield(Context.SessionId));
			}
		}
		else if (IsEntering && PendingProfileSet != null && !instance.IsCurrentMatch(((EntityComponent)this).Entity, PendingProfileSet, PendingProfilePath, out matchCount2))
		{
			if (matchCount2 == 0)
			{
				Log.Instance.Info((ELogModule)109, (ELogAuthor)73, "[ConsciousnessManifest] 进入期间 ModeTag 已移除，请求 GA 退出", new ReadOnlySpan<(string, object)>(("entity", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			}
			else
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("entity", ((ObjectBase)((EntityComponent)this).Entity).Id);
				buffer2[1] = ("matchCount", matchCount2);
				instance3.Error((ELogModule)109, (ELogAuthor)73, "[ConsciousnessManifest] 进入期间 ModeTag 对应配置发生变化，请求 GA 退出", (ReadOnlySpan<(string, object)>)buffer2);
			}
			CancelPendingEnter();
			ExitRequested = true;
			UniTaskExtensions.Forget(NotifyEnterFailureAfterYield(EnterRequestId));
		}
	}

	[AsyncStateMachine(typeof(_003CNotifyActiveExitAfterYield_003Ed__33))]
	private UniTask NotifyActiveExitAfterYield(int sessionId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CNotifyActiveExitAfterYield_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sessionId = sessionId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNotifyActiveExitAfterYield_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFallbackExitAfterYield_003Ed__34))]
	private UniTask FallbackExitAfterYield(int requestId, EConsciousnessManifestExitReason reason)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CFallbackExitAfterYield_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.requestId = requestId;
		obj.reason = reason;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFallbackExitAfterYield_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RegisterToggleSkillReplacer(int sourceSkillId)
	{
		if (sourceSkillId <= 0)
		{
			UnregisterToggleSkillReplacer();
			return;
		}
		BaseSkillComponent component = ((EntityComponent)this).Entity.GetComponent<BaseSkillComponent>();
		if (component == null)
		{
			return;
		}
		if (RegisteredSkillComponent == component && SkillReplacer != null)
		{
			OwnerSkillId = sourceSkillId;
			return;
		}
		UnregisterToggleSkillReplacer();
		OwnerSkillId = sourceSkillId;
		if (SkillReplacer == null)
		{
			SkillReplacer = new ToggleExitSkillReplacer(this);
		}
		component.RegisterSkillBeginReplacer(SkillReplacer);
		RegisteredSkillComponent = component;
	}

	private void UnregisterToggleSkillReplacer()
	{
		if (RegisteredSkillComponent != null && SkillReplacer != null)
		{
			RegisteredSkillComponent.UnregisterSkillBeginReplacer(SkillReplacer);
		}
		RegisteredSkillComponent = null;
		OwnerSkillId = 0;
	}

	private ESkillBeginReplaceResult TryHandleToggleExitSkillBegin(ISkillBeginReplaceContext context)
	{
		if ((!Context.IsActive && !IsEntering) || OwnerSkillId <= 0 || context.SourceSkill.SkillId != OwnerSkillId)
		{
			return ESkillBeginReplaceResult.NotHandled;
		}
		context.InterruptSourceSkillTargets();
		if (Context.IsActive || IsEntering)
		{
			RequestExit(EConsciousnessManifestExitReason.InputToggle);
		}
		return ESkillBeginReplaceResult.ReplacedSuccess;
	}

	[AsyncStateMachine(typeof(_003CNotifyEnterFailureAfterYield_003Ed__38))]
	private UniTask NotifyEnterFailureAfterYield(int requestId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CNotifyEnterFailureAfterYield_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.requestId = requestId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNotifyEnterFailureAfterYield_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CancelPendingEnter()
	{
		if (IsEntering || PendingProfileSet != null)
		{
			EnterRequestId++;
			IsEntering = false;
			ProfileLoadRequest?.Cancel();
			ProfileLoadRequest = null;
			ReleasePendingProfileSet(PendingProfileSet);
			PendingProfileSet = null;
			PendingProfilePath = "";
			UnregisterToggleSkillReplacer();
			StopWatchingMatch();
			ConsciousnessManifestSessionRegistry.ReleaseReservation(this);
		}
	}

	private void ReleasePendingProfileSet(PDA_ConsciousnessManifestProfileSet_C? profileSet)
	{
		if (profileSet != null && PendingProfileSet == profileSet)
		{
			ConsciousnessManifestProfileRegistry.Instance.ReleaseActiveResources(profileSet, null);
			PendingProfileSet = null;
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		ConsciousnessManifestComponent consciousnessManifestComponent = (ConsciousnessManifestComponent)(object)componentTemplate;
		if (consciousnessManifestComponent.AbilityContainerInternal == null)
		{
			AbilityContainerInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AbilityContainerInternal), "AbilityContainerInternal"))
		{
			return false;
		}
		if (consciousnessManifestComponent.ActiveAbilityTypes != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActiveAbilityTypes), "ActiveAbilityTypes"))
		{
			return false;
		}
		IsEntering = consciousnessManifestComponent.IsEntering;
		EnterRequestId = consciousnessManifestComponent.EnterRequestId;
		if (consciousnessManifestComponent.ProfileLoadRequest == null)
		{
			ProfileLoadRequest = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ProfileLoadRequest), "ProfileLoadRequest"))
		{
			return false;
		}
		if (consciousnessManifestComponent.PendingProfileSet == null)
		{
			PendingProfileSet = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PendingProfileSet), "PendingProfileSet"))
		{
			return false;
		}
		PendingProfilePath = consciousnessManifestComponent.PendingProfilePath;
		if (consciousnessManifestComponent.ModeTagListeners != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ModeTagListeners), "ModeTagListeners"))
		{
			return false;
		}
		WatchingProfileSet = consciousnessManifestComponent.WatchingProfileSet;
		IsActivating = consciousnessManifestComponent.IsActivating;
		ExitRequested = consciousnessManifestComponent.ExitRequested;
		if (consciousnessManifestComponent.RegisteredSkillComponent == null)
		{
			RegisteredSkillComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RegisteredSkillComponent), "RegisteredSkillComponent"))
		{
			return false;
		}
		if (consciousnessManifestComponent.SkillReplacer == null)
		{
			SkillReplacer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillReplacer), "SkillReplacer"))
		{
			return false;
		}
		OwnerSkillId = consciousnessManifestComponent.OwnerSkillId;
		if (consciousnessManifestComponent.Context != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Context), "Context"))
		{
			return false;
		}
		return true;
	}
}

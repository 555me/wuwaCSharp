using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Qte;
using AkiClient.Game.Aki.Data.QuickTimeAction;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.QuickTimeAction.Context;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickTimeAction;

[Controller(0)]
public class QtaController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPreloadQtaRes_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public QtaController _003C_003E4__this;

		public List<int> qtaIdList;

		public int preloadHandle;

		private QtaContextBase _003Ccontext_003E5__2;

		private List<UniTask> _003CcreateItemPromises_003E5__3;

		private Awaiter<bool[]> _003C_003Eu__1;

		private List<int>.Enumerator _003C_003E7__wrap3;

		private Awaiter<int?> _003C_003Eu__2;

		private Awaiter _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0404: Unknown result type (might be due to invalid IL or missing references)
			//IL_04da: Unknown result type (might be due to invalid IL or missing references)
			//IL_04df: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0336: Unknown result type (might be due to invalid IL or missing references)
			//IL_033b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0343: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03be: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_049c: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03de: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0301: Unknown result type (might be due to invalid IL or missing references)
			//IL_0306: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0450: Unknown result type (might be due to invalid IL or missing references)
			//IL_0455: Unknown result type (might be due to invalid IL or missing references)
			//IL_0459: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_031b: Unknown result type (might be due to invalid IL or missing references)
			//IL_031d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QtaController CS_0024_003C_003E8__locals6 = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				Awaiter<bool[]> val;
				List<UniTask<bool>> list3;
				List<int>.Enumerator enumerator;
				switch (num)
				{
				default:
					_003Ccontext_003E5__2 = CS_0024_003C_003E8__locals6.Context;
					if (qtaIdList.Count == 0)
					{
						result = true;
					}
					else
					{
						if (_003Ccontext_003E5__2 == null || preloadHandle == _003Ccontext_003E5__2.HandleId)
						{
							CS_0024_003C_003E8__locals6.IsPreloadingQta = true;
							List<UniTask<bool>> list = new List<UniTask<bool>>();
							List<string> list2 = new List<string>();
							enumerator = qtaIdList.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									int current = enumerator.Current;
									QtaModel.Instance.GetQtaDa(current, list2);
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								}
							}
							if (list2.Count > 0)
							{
								List<string>.Enumerator enumerator2 = list2.GetEnumerator();
								try
								{
									while (enumerator2.MoveNext())
									{
										string current2 = enumerator2.Current;
										CustomPromise<bool> promise = new CustomPromise<bool>();
										ResourceSystem.Instance.LoadAsync<UPrimaryDataAsset>(current2, (Action<UPrimaryDataAsset, string>)((UPrimaryDataAsset? val5, string path) =>
										{
											promise.SetResult(val5 != null);
										}), (EResourceLoadPriority)103, "js_undefined");
										list.Add(promise.Promise);
									}
								}
								finally
								{
									if (num < 0)
									{
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									}
								}
							}
							val = UniTask.WhenAll<bool>((IEnumerable<UniTask<bool>>)list).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003CPreloadQtaRes_003Ed__41>(ref val, ref this);
								return;
							}
							goto IL_0199;
						}
						result = false;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0199;
				case 1:
				{
					try
					{
						if (num != 1)
						{
							goto IL_037f;
						}
						Awaiter<int?> val3 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0352;
						IL_0352:
						val3.GetResult();
						goto IL_037f;
						IL_037f:
						while (_003C_003E7__wrap3.MoveNext())
						{
							int current5 = _003C_003E7__wrap3.Current;
							string qtaItemName = QtaModel.Instance.GetQtaItemName(current5);
							if (!string.IsNullOrEmpty(qtaItemName))
							{
								Type valueOrDefault = CS_0024_003C_003E8__locals6.defQtaItemClasses.GetValueOrDefault(qtaItemName);
								if (valueOrDefault != null)
								{
									if (Activator.CreateInstance(valueOrDefault) is QtaItemBase qtaItemBase)
									{
										qtaItemBase.SetPreloadQta(current5);
										CS_0024_003C_003E8__locals6.QtaItemMap[current5] = qtaItemBase;
										_003CcreateItemPromises_003E5__3.Add(qtaItemBase.CreateByResourceIdAsync(qtaItemName));
									}
								}
								else
								{
									QtaLog.Error(_003Ccontext_003E5__2, "Qta预加载 缺少界面Class", ("itemName", (object)qtaItemName));
								}
								continue;
							}
							EUiViewName? qtaViewName = QtaModel.Instance.GetQtaViewName(current5);
							if (!qtaViewName.HasValue)
							{
								continue;
							}
							_003Ccontext_003E5__2.QtaViewName = qtaViewName;
							QtaViewParam qtaViewParam = new QtaViewParam
							{
								QtaHandleId = _003Ccontext_003E5__2.HandleId,
								FinishCallback = (int qtaHandleId, EQtaResult qtaResult) =>
								{
									CS_0024_003C_003E8__locals6.StopQtaByResult(qtaResult);
								}
							};
							if (!UiManager.Instance.IsViewShow(qtaViewName.Value))
							{
								val3 = UiManager.Instance.OpenViewAsync(qtaViewName.Value, qtaViewParam).GetAwaiter();
								if (!val3.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = val3;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CPreloadQtaRes_003Ed__41>(ref val3, ref this);
									return;
								}
								goto IL_0352;
							}
							(UiManager.Instance.GetViewByName(qtaViewName.Value) as IQtaView)?.SetQtaParam(qtaViewParam);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)_003C_003E7__wrap3/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003C_003E7__wrap3 = default;
					UniTask val4 = UniTask.WhenAll((IEnumerable<UniTask>)_003CcreateItemPromises_003E5__3);
					val2 = val4.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__3 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadQtaRes_003Ed__41>(ref val2, ref this);
						return;
					}
					goto IL_0413;
				}
				case 2:
					val2 = _003C_003Eu__3;
					_003C_003Eu__3 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0413;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0199:
					val.GetResult();
					_003CcreateItemPromises_003E5__3 = new List<UniTask>();
					_003C_003E7__wrap3 = qtaIdList.GetEnumerator();
					goto case 1;
					IL_0413:
					val2.GetResult();
					list3 = new List<UniTask<bool>>();
					enumerator = qtaIdList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current3 = enumerator.Current;
							List<UniTask<bool>>.Enumerator enumerator3 = QtaModel.Instance.LoadQtaResource(current3).GetEnumerator();
							try
							{
								while (enumerator3.MoveNext())
								{
									UniTask<bool> current4 = enumerator3.Current;
									list3.Add(current4);
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
								}
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val = UniTask.WhenAll<bool>((IEnumerable<UniTask<bool>>)list3).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003CPreloadQtaRes_003Ed__41>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				QtaLog.Info(_003Ccontext_003E5__2, "Qta预加载 全部完成", ("qtaIdList", (object)string.Join(",", qtaIdList)));
				CS_0024_003C_003E8__locals6.IsPreloadingQta = false;
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccontext_003E5__2 = null;
				_003CcreateItemPromises_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccontext_003E5__2 = null;
			_003CcreateItemPromises_003E5__3 = null;
			_003C_003Et__builder.SetResult(result);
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

	private const int EXTRA_EXPIRED_TIME = 5000;

	private const int MAX_EXPIRED_TIME = 60000;

	private readonly Dictionary<string, Type> defQtaItemClasses = new Dictionary<string, Type> { ["UiItem_CircularLimitedLongPress"] = typeof(QtaCustomizationLimitedHoldItem) };

	private QtaContextBase? Context;

	private bool IsInQtaInner;

	private TimerHandle? ExpiredTimer;

	private bool IsPreloadingQta;

	private readonly Dictionary<int, QtaItemBase> QtaItemMap = new Dictionary<int, QtaItemBase>();

	private EUiViewName? FightInputBlockViewName;

	private bool IsSetQtaTimeDilation;

	private readonly QtaPromptPlayer QtaPromptPlayer = new QtaPromptPlayer();

	private static QtaController? _Instance;

	public static QtaController Instance => _Instance;

	protected override bool OnInit()
	{
		EventSystem.Instance.Add<int?>(EEventName.CommonQteStart, OnCommonQteStart);
		EventSystem.Instance.Add<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.CommonQteStart, (Delegate)new Action<int?>(OnCommonQteStart));
		EventSystem.Instance.Remove(EEventName.TeleportComplete, (Delegate)new Action<TeleportContext>(OnTeleportComplete));
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ClearAll();
		return true;
	}

	protected override bool OnChangeMode()
	{
		ClearAll();
		return true;
	}

	private void OnCommonQteStart(int? handleId)
	{
		if (IsInQta())
		{
			StopCurrentQta();
		}
	}

	private void OnTeleportComplete(TeleportContext? _)
	{
		if (!IsInQta())
		{
			return;
		}
		QtaContextBase? context = Context;
		if (context != null && context.IsActive())
		{
			QtaContextBase? context2 = Context;
			if (context2 != null && context2.IsPending())
			{
				SetQtaTimeDilation(Context.Config.BaseConfig.TimeDilation);
			}
		}
	}

	public void RecoverTimeDilationAfterTeleport()
	{
		if (!IsInQta())
		{
			return;
		}
		QtaContextBase? context = Context;
		if (context != null && context.IsActive())
		{
			QtaContextBase? context2 = Context;
			if (context2 != null && context2.IsPending())
			{
				SetQtaTimeDilation(Context.Config.BaseConfig.TimeDilation);
			}
		}
	}

	private void ClearAll()
	{
		if (IsInQta())
		{
			ResetQtaTimeDilation();
		}
		ClearQta();
	}

	public QtaContextBase? StartQta(int qtaId, TQtaCallback? onResult = null, EQtaSource source = EQtaSource.Battle, IQtaExtraParams? extraParams = null)
	{
		string text = null;
		if (IsInQta())
		{
			int num = QtaModel.Instance.GetQtaConfig(qtaId)?.Priority ?? 0;
			int num2 = Context?.QtaPriority ?? 0;
			if (num <= num2 || Context == null)
			{
				text = ((num >= num2 || Context == null) ? "当前存在执行中的Qta, 无法开始新的Qta" : "当前存在优先级更高的执行中的Qta, 无法开始新的Qta");
			}
			else
			{
				StopCurrentQta();
			}
		}
		else if (IsPreloadingQta)
		{
			text = "Qta预加载中, 无法开始新的Qta";
		}
		if (!string.IsNullOrEmpty(text))
		{
			QtaLog.Info(Context, text, default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if (GameModeModel.Instance.IsMulti)
		{
			SQta? qtaConfig = QtaModel.Instance.GetQtaConfig(qtaId);
			if (qtaConfig != null && qtaConfig.AutonomousOnly)
			{
				object obj;
				if (extraParams == null)
				{
					obj = null;
				}
				else
				{
					EntityHandle? entityHandle = extraParams.EntityHandle;
					if (entityHandle == null)
					{
						obj = null;
					}
					else
					{
						WorldEntity? entity = entityHandle.Entity;
						obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
					}
				}
				CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj;
				if (characterActorComponent != null && !characterActorComponent.IsMyRoleAndCtrlByMe())
				{
					QtaLog.Info(Context, "Qta开始失败, 配置了仅主控端可执行", ("qtaId", (object)qtaId));
					return null;
				}
			}
		}
		object obj2;
		if (extraParams == null)
		{
			obj2 = null;
		}
		else
		{
			EntityHandle? entityHandle2 = extraParams.EntityHandle;
			if (entityHandle2 == null)
			{
				obj2 = null;
			}
			else
			{
				WorldEntity? entity2 = entityHandle2.Entity;
				obj2 = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseSkillComponent>() : null);
			}
		}
		BaseSkillComponent baseSkillComponent = (BaseSkillComponent)obj2;
		if (baseSkillComponent != null && (!extraParams.FromSkill.HasValue || extraParams.FromSkill == 0))
		{
			extraParams.FromSkill = baseSkillComponent.CurrentSkill?.SkillId ?? 0;
		}
		QtaContextBase qtaContextBase = QtaModel.Instance.CreateQtaContext(qtaId, onResult, source, extraParams);
		if (qtaContextBase == null)
		{
			return null;
		}
		if (StartQtaInternal(qtaContextBase))
		{
			return qtaContextBase;
		}
		return null;
	}

	private bool StartQtaInternal(QtaContextBase context)
	{
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		QtaLog.Info(context, "Qta开始", default(ReadOnlySpan<(string, object)>));
		QtaModel.Instance.SetCurrentQta(context);
		int qtaId = context.QtaId;
		IsInQtaInner = true;
		Context = context;
		QtaPromptPlayer.SetQtaContext(context);
		string itemName = QtaModel.Instance.GetQtaItemName(qtaId);
		SQta config = context.Config;
		if ((UnrealScriptStructProxy)(object)config != (UnrealScriptStructProxy)null)
		{
			if (config.BaseConfig.IsBlockFightInput)
			{
				AddFightInputBlock(EUiViewName.QtaView);
			}
			QtaPromptPlayer.PlayEffect(EQtaPromptType.Qta开始, context.HandleId);
			QtaPromptPlayer.StartUiEffect(config.BaseConfig);
			SetQtaTimeDilation(config.BaseConfig.TimeDilation);
		}
		InputManager.Instance.PauseImmersiveMouseMode(EImmersiveMouseModeReason.Qta);
		EventSystem.Instance.Emit(EEventName.QtaStart, Context.HandleId);
		int num = 1;
		List<int> list = new List<int>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<int> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = qtaId;
		UniTaskExtensions.ContinueWith<bool>(PreloadQtaRes(list, context.HandleId), (Action<bool>)((bool success) =>
		{
			bool flag = IsInQtaInner && Context?.HandleId == context.HandleId;
			if (!flag)
			{
				QtaContextBase qtaContext = context;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("IsInQta", IsInQtaInner);
				buffer[1] = ("isQtaValid", flag);
				buffer[2] = ("itemName", itemName ?? string.Empty);
				QtaLog.Info(qtaContext, "Qta预加载完成后, Qta已结束或已过期", buffer);
				QtaItemBase valueOrDefault = QtaItemMap.GetValueOrDefault(qtaId);
				if (valueOrDefault != null && !valueOrDefault.IsDestroyOrDestroying)
				{
					valueOrDefault.Destroy();
				}
				QtaItemMap.Remove(qtaId);
				QtaModel.Instance.ClearPreloadCache(qtaId);
			}
			else
			{
				if (success)
				{
					QtaItemBase valueOrDefault2 = QtaItemMap.GetValueOrDefault(qtaId);
					if (valueOrDefault2 != null)
					{
						context.Resource = QtaModel.Instance.GetQtaPromptObj(qtaId);
						context.UiActor = valueOrDefault2.GetRootActor();
						context.OnResourceReady();
						valueOrDefault2.SetQtaContext(context);
						valueOrDefault2.PlayQtaStart();
						context.OnQtaReady();
						QtaPromptPlayer.PlayEffect(EQtaPromptType.Qta开始, context.HandleId);
						return;
					}
					if (context.IsQtaView())
					{
						context.Resource = QtaModel.Instance.GetQtaPromptObj(qtaId);
						context.OnResourceReady();
						context.OnQtaReady();
						QtaPromptPlayer.PlayEffect(EQtaPromptType.Qta开始, context.HandleId);
						return;
					}
					if (context.IsNoUi())
					{
						context.Resource = QtaModel.Instance.GetQtaPromptObj(qtaId);
						context.OnResourceReady();
						context.OnQtaReady();
						QtaPromptPlayer.PlayEffect(EQtaPromptType.Qta开始, context.HandleId);
						return;
					}
				}
				QtaContextBase qtaContext2 = context;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("ItemName", itemName ?? string.Empty);
				buffer2[1] = ("Success", success);
				QtaLog.Info(qtaContext2, "Qta加载失败, 停止当前Qta", buffer2);
				OnQtaEnd();
			}
		}));
		return true;
	}

	public void SetExpiredTimer(QtaContextBase context)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		RemoveExpiredTimer();
		int num = (int)Math.Floor(context.IsPermanent ? 60000f : (context.Duration + 5000f));
		ExpiredTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			if (context.IsSuccess())
			{
				context.SetQtaResult(EQtaResult.Fail);
			}
			else
			{
				OnQtaEnd();
			}
		}), (float)MathUtils.Instance.Clamp(num, 20, 180000), (Stat)null, (string)null, true, 1f);
	}

	public void EnableExternalConditionMet(int qtaHandle, EQtaExternalReason reason)
	{
		if (qtaHandle == Context?.HandleId)
		{
			Context?.EnableExternalConditionMet(reason);
		}
	}

	public void OnExternalConditionMet(int qtaHandle, EQtaExternalReason reason)
	{
		if (qtaHandle == Context?.HandleId)
		{
			Context?.OnExternalConditionMet(reason);
		}
	}

	public int GetCurrentQtaHandleId()
	{
		if (Context != null)
		{
			return Context.HandleId;
		}
		return -1;
	}

	public void ResolveQta(int qtaHandle)
	{
		if (qtaHandle == Context?.HandleId)
		{
			Context?.OnPreEndQta();
			if (Context != null)
			{
				OnQtaEnd();
			}
		}
	}

	public void StopQta(int qtaHandle, bool ignoreResultAction = false)
	{
		if (qtaHandle == Context?.HandleId)
		{
			OnQtaEnd(ignoreResultAction);
		}
	}

	public void StopQtaByResult(EQtaResult result)
	{
		if (Context != null)
		{
			Context.SetQtaResult(result);
			OnQtaEnd();
		}
	}

	public void StopCurrentQta()
	{
		if (Context != null)
		{
			OnQtaEnd();
		}
	}

	private void OnQtaEnd(bool ignoreResultAction = false)
	{
		QtaContextBase? context = Context;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("ig", ignoreResultAction);
		buffer[1] = ("state", Context?.State);
		buffer[2] = ("result", Context?.ResultType);
		buffer[3] = ("pendingResult", Context?.PendingResultType);
		QtaLog.Info(context, "Qta结束", buffer);
		ResetQtaTimeDilation();
		QtaContextBase? context2 = Context;
		if (context2 != null && context2.QtaViewName.HasValue)
		{
			EUiViewName value = Context.QtaViewName.Value;
			if (UiManager.Instance.IsViewShow(value))
			{
				UiManager.Instance.CloseView(value);
			}
		}
		SQta? sQta = Context?.GetConfig();
		if (sQta != null && sQta.HandleFailWhenInvalidStop && Context != null && !Context.IsEnd())
		{
			Context.ForceEnd();
		}
		if (sQta != null && sQta.EndSkillWhenDeactive)
		{
			QtaContextBase? context3 = Context;
			if (context3 != null && context3.ResultType == EQtaResult.DeactiveConditionMet)
			{
				IQtaExtraParams qtaExtraParams = Context?.ExtraParams;
				int? num = qtaExtraParams?.FromSkill;
				if (num.HasValue && num.GetValueOrDefault() != 0)
				{
					EntityHandle? entityHandle = qtaExtraParams.EntityHandle;
					if (entityHandle != null)
					{
						WorldEntity? entity = entityHandle.Entity;
						if (entity != null)
						{
							((Entity)entity).GetComponent<BaseSkillComponent>()?.EndSkill(qtaExtraParams.FromSkill.Value, "Qta:结束源技能, 原因是失活");
						}
					}
				}
			}
		}
		if ((UnrealScriptStructProxy)(object)sQta != (UnrealScriptStructProxy)null && Context.IsEnd() && !ignoreResultAction)
		{
			EQtaResult resultType = Context.ResultType;
			QtaPromptPlayer.PlayEffectByResult(resultType, Context.HandleId);
			IQtaExtraParams extraParams = Context.ExtraParams;
			SQta? config = Context.Config;
			if (config != null && config.EndActiveSkill && (extraParams?.FromSkill).GetValueOrDefault() != 0)
			{
				EntityHandle? entityHandle2 = extraParams.EntityHandle;
				object obj;
				if (entityHandle2 == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity2 = entityHandle2.Entity;
					obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseSkillComponent>() : null);
				}
				((BaseSkillComponent)obj)?.EndSkill(extraParams.FromSkill.Value, "Qta:结束掉激活Qta时的技能");
			}
			TArray<SBattleQteAction> resultActions = Context.GetResultActions(resultType);
			if (resultActions != null && extraParams?.EntityHandle?.Entity != null)
			{
				QtaLog.Info(Context, "Qta结束动作", ("ret", (object)resultType));
				string tips = $"Qta结束时执行的动作 qtaId:{Context?.QtaId} ret:{Context?.ResultType}";
				BattleQteContext.HandleActionTest(resultActions, (Entity?)(object)extraParams.EntityHandle.Entity, extraParams.MessageId, tips);
			}
		}
		QtaContextBase context4 = Context;
		InputManager.Instance.ResumeImmersiveMouseMode(EImmersiveMouseModeReason.Qta);
		QtaModel.Instance.ClearQtaHandleId();
		ClearQta();
		EventSystem.Instance.Emit(EEventName.QtaEnd, context4?.HandleId);
	}

	public void PauseQta(int handleId)
	{
		if (Context != null && handleId == Context.HandleId && ExpiredTimer != null && !ExpiredTimer.IsPause())
		{
			ExpiredTimer.Pause();
		}
	}

	public void ResumeQta(int handleId)
	{
		if (Context != null && handleId == Context.HandleId)
		{
			if (ExpiredTimer != null && ExpiredTimer.IsPause())
			{
				ExpiredTimer.Resume();
			}
			SetQtaTimeDilation(Context.Config.BaseConfig.TimeDilation);
			ResumeFightInputBlock();
		}
	}

	public bool IsInQta()
	{
		return IsInQtaInner;
	}

	public bool IsPreloading()
	{
		return IsPreloadingQta;
	}

	public void PlayEffect(EQtaPromptType promptType, int qtaHandle)
	{
		QtaPromptPlayer.PlayEffect(promptType, qtaHandle);
	}

	public void StopEffect(int qtaHandle)
	{
		QtaPromptPlayer.StopEffect(qtaHandle);
	}

	public void OnQtaMoment(int handleId, EQtaMomentName moment)
	{
		if (Context != null && handleId == Context.HandleId)
		{
			QtaItemMap.GetValueOrDefault(Context.QtaId)?.OnQtaMoment(moment);
		}
	}

	public void ClearQta()
	{
		RemoveFightInputBlock();
		RemoveExpiredTimer();
		QtaPromptPlayer.RemoveEffect();
		IsInQtaInner = false;
		IsPreloadingQta = false;
		IsSetQtaTimeDilation = false;
		Context?.Clear();
		Context = null;
		ClearPreloadQtaRes();
	}

	private void RemoveExpiredTimer()
	{
		if (ExpiredTimer != null)
		{
			TimerSystem.Instance.Remove(ExpiredTimer);
		}
		ExpiredTimer = null;
	}

	public void SetQtaTimeDilation(float timeDilation)
	{
		if (!IsInQta())
		{
			return;
		}
		GameModeModel instance = GameModeModel.Instance;
		if ((instance == null || !instance.IsMulti) && timeDilation != 0f)
		{
			TeleportModel instance2 = TeleportModel.Instance;
			if ((instance2 == null || !instance2.IsTeleport) && Time.Instance.TimeDilation != 0f)
			{
				IsSetQtaTimeDilation = true;
				GameModeController.Instance.SetTimeDilation(timeDilation);
			}
		}
	}

	public void ResetQtaTimeDilation()
	{
		if (IsSetQtaTimeDilation)
		{
			IsSetQtaTimeDilation = false;
			GameModeController.Instance.SetTimeDilation(1f);
		}
	}

	[AsyncStateMachine(typeof(_003CPreloadQtaRes_003Ed__41))]
	private UniTask<bool> PreloadQtaRes(List<int> qtaIdList, int preloadHandle = -1, bool isGroupQta = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadQtaRes_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.qtaIdList = qtaIdList;
		obj.preloadHandle = preloadHandle;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadQtaRes_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ClearPreloadQtaRes()
	{
		foreach (QtaItemBase value in QtaItemMap.Values)
		{
			if (!value.IsDestroyOrDestroying)
			{
				value.Destroy();
			}
		}
		QtaItemMap.Clear();
		QtaModel.Instance.ClearPreloadCache();
	}

	private void AddFightInputBlock(EUiViewName viewName)
	{
		if (!FightInputBlockViewName.HasValue)
		{
			FightInputBlockViewName = viewName;
			InputDistributeModel.Instance?.PreventIgnoredActionRelease(enable: true, viewName);
			InputDistributeModel.Instance?.AddNotAllowFightInputViewName(viewName);
			EventSystem.Instance.Emit(EEventName.OnAddNotAllowFightInputViewName);
		}
	}

	private void RemoveFightInputBlock()
	{
		if (FightInputBlockViewName.HasValue)
		{
			InputDistributeModel.Instance?.PreventIgnoredActionRelease(enable: false, FightInputBlockViewName.Value);
			InputDistributeModel.Instance?.RemoveNotAllowFightInputViewName(FightInputBlockViewName.Value);
			EventSystem.Instance.Emit(EEventName.OnRemoveNotAllowFightInputViewName);
			FightInputBlockViewName = null;
		}
	}

	private void ResumeFightInputBlock()
	{
		if (FightInputBlockViewName.HasValue)
		{
			InputDistributeModel instance = InputDistributeModel.Instance;
			if (instance == null || !instance.HasNotAllowFightInputViewIsOpen(FightInputBlockViewName.Value))
			{
				InputDistributeModel.Instance?.AddNotAllowFightInputViewName(FightInputBlockViewName.Value);
				EventSystem.Instance.Emit(EEventName.OnAddNotAllowFightInputViewName);
			}
		}
	}

	public static QtaController GetOrCreateInstance()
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
		_Instance = new QtaController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static QtaController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

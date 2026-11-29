using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect.Data;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.Plot.Sequence;
using CSharpScript.Game.Render.Effect.ScreenEffectSystem;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class EntitySequenceView : UiPanelBase
{
	private enum EEntitySequenceView
	{
		HotKey,
		SkipButton,
		HotKeyCombine
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EntitySequenceView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EntitySequenceView entitySequenceView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00cb;
					}
					val = entitySequenceView.HideAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseAsync_003Ed__18>(ref val, ref this);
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
				val = entitySequenceView.DestroyAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseAsync_003Ed__18>(ref val, ref this);
					return;
				}
				goto IL_00cb;
				IL_00cb:
				val.GetResult();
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EntitySequenceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EntitySequenceView entitySequenceView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (!Info.Instance.IsInTouch())
					{
						entitySequenceView.KeyItem = new InputMultiKeyItem();
						UUIItem item = entitySequenceView.GetItem(2);
						if (item != null)
						{
							UniTask val = entitySequenceView.KeyItem?.CreateByActorAsync(((UActorComponent)item).GetOwner()) ?? UniTask.CompletedTask;
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
								return;
							}
							goto IL_00ac;
						}
					}
					goto IL_00c5;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00ac;
				IL_00ac:
				val2.GetResult();
				entitySequenceView.KeyItem?.Hide();
				goto IL_00c5;
				IL_00c5:
				UUIButtonComponent? button = entitySequenceView.GetButton(1);
				if (button != null)
				{
					((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
				}
				EventSystem.Instance.Add(EEventName.PlotSequenceStarted, (Action)entitySequenceView.Enable);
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
	private struct _003COnCreateAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EntitySequenceView _003C_003E4__this;

		private Awaiter<EffectScreenPlayData_C> _003C_003Eu__1;

		private Awaiter<EffectModelPostProcess> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EntitySequenceView entitySequenceView = _003C_003E4__this;
			try
			{
				Awaiter<EffectModelPostProcess> val;
				Awaiter<EffectScreenPlayData_C> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_012d;
					}
					if (StringUtils.IsEmpty(PlotModel.Instance.PlotGlobalConfig.EntitySequenceScreenEffectPath))
					{
						goto IL_00aa;
					}
					val2 = new LoadAsyncPromise<EffectScreenPlayData_C>(PlotModel.Instance.PlotGlobalConfig.EntitySequenceScreenEffectPath, (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EffectScreenPlayData_C>, _003COnCreateAsync_003Ed__12>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				EffectScreenPlayData_C result = val2.GetResult();
				entitySequenceView.ScreenEffectCache = result;
				goto IL_00aa;
				IL_012d:
				EffectModelPostProcess result2 = val.GetResult();
				entitySequenceView.PostProcessCache = result2;
				goto end_IL_000e;
				IL_00aa:
				if (!StringUtils.IsEmpty(PlotModel.Instance.PlotGlobalConfig.EntitySequencePostEffectPath))
				{
					val = new LoadAsyncPromise<EffectModelPostProcess>(PlotModel.Instance.PlotGlobalConfig.EntitySequencePostEffectPath, (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EffectModelPostProcess>, _003COnCreateAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_012d;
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
	private struct _003COpenAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EntitySequenceView _003C_003E4__this;

		public UUIItem parentItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EntitySequenceView entitySequenceView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = entitySequenceView.CreateThenShowByResourceIdAsync("UiView_LevelSequenceMain", parentItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenAsync_003Ed__17>(ref val2, ref this);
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

	private const string ENTITY_SEQUENCE_ACCELERATE_RATE_RTPC = "global_seq_rate";

	private const string BLOCK_KEY_REASON = "实机剧情禁用快捷键";

	private EffectScreenPlayData_C? ScreenEffectCache;

	private EffectModelPostProcess? PostProcessCache;

	private bool HasBindActionGamepad;

	private bool HasBindActionOther;

	private InputMultiKeyItem? KeyItem;

	private int? ScreenEffectHandle;

	private int? PostProcessHandle;

	private int? AudioHandle;

	private bool IsAccelerate;

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__12))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		SetEntitySequenceInteractState(active: true);
		if (SequenceModel.Instance.IsPlaying)
		{
			Enable();
		}
	}

	protected override void OnAfterHide()
	{
		SetEntitySequenceInteractState(active: false);
	}

	protected override void OnBeforeDestroy()
	{
		SequenceController.Instance.ClearAccelerateCallback();
		StopAccelerate();
		ScreenEffectCache = null;
		PostProcessCache = null;
		HandleActionBinding(bBind: false);
		SetEntitySequenceInteractState(active: false);
		Disable();
		if (ScreenEffectHandle.HasValue)
		{
			ScreenEffectModel.Instance.EndScreenEffect(ScreenEffectHandle.Value);
		}
		if (PostProcessHandle.HasValue)
		{
			EffectSystem.Instance.StopEffectById(PostProcessHandle.Value, "[EntitySequenceView.OnSkipButtonClick]", immediately: true);
		}
		EventSystem.Instance.Remove(EEventName.PlotSequenceStarted, (Action)Enable);
	}

	[AsyncStateMachine(typeof(_003COpenAsync_003Ed__17))]
	public UniTask OpenAsync(UUIItem parentItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseAsync_003Ed__18))]
	public UniTask CloseAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetParentUiItem(UUIItem parentItem)
	{
		GetRootItem().SetUIParent(parentItem, false);
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnSkipButtonClickFromButton));
		BtnBindInfo = list2;
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((2, typeof(UUIItem)));
		}
	}

	private void OnSkipButtonClickFromButton()
	{
		OnSkipButtonClickCore();
	}

	private void OnSkipButtonInput(string actionName, InputDistributeDefine.EActionType value, InputIdentification inputIdentification)
	{
		if (value != InputDistributeDefine.EActionType.Release)
		{
			OnSkipButtonClickCore();
		}
	}

	private void OnSkipButtonClickCore()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		IsAccelerate = true;
		SequenceController.Instance.AccelerateToNextSubtitleOrChildSeq(StopAccelerate);
		if (IsAccelerate)
		{
			Disable();
			ScreenEffectHandle = ScreenEffectModel.Instance.PlayScreenEffect(PlotModel.Instance.PlotGlobalConfig.EntitySequenceScreenEffectPath);
			PostProcessHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(Transform.Create().ToUeTransform()), PlotModel.Instance.PlotGlobalConfig.EntitySequencePostEffectPath, "[EntitySequenceView.OnSkipButtonClick]");
			AudioHandle = AudioSystem.Instance.PostEvent(PlotModel.Instance.PlotGlobalConfig.EntitySequenceAudioEvent);
			AudioSystem.Instance.SetRtpcValue("global_seq_rate", PlotModel.Instance.PlotGlobalConfig.EntitySequenceAccelerateRate, (Nullable)null);
		}
	}

	private void StopAccelerate()
	{
		if (IsAccelerate)
		{
			IsAccelerate = false;
			Enable();
			int? screenEffectHandle = ScreenEffectHandle;
			if (screenEffectHandle.HasValue && screenEffectHandle.GetValueOrDefault() != 0)
			{
				ScreenEffectModel.Instance.EndScreenEffect(ScreenEffectHandle.Value);
				ScreenEffectHandle = null;
			}
			screenEffectHandle = PostProcessHandle;
			if (screenEffectHandle.HasValue && screenEffectHandle.GetValueOrDefault() != 0)
			{
				EffectSystem.Instance.StopEffectById(PostProcessHandle.Value, "[EntitySequenceView.OnSkipButtonClick]", immediately: true);
				PostProcessHandle = null;
			}
			screenEffectHandle = AudioHandle;
			if (screenEffectHandle.HasValue)
			{
				AudioSystem.Instance.ExecuteAction(AudioHandle.Value, (EAudioActionType)0, (Nullable)null);
				AudioHandle = null;
			}
			AudioSystem.Instance.SetRtpcValue("global_seq_rate", 1f, (Nullable)null);
		}
	}

	public void Enable()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		EntityControlRuntimeOptions? entityControlOptions = PlotModel.Instance.PlotConfig.EntityControlOptions;
		if (entityControlOptions == null || !entityControlOptions.HideSkipButton)
		{
			UUIButtonComponent? button = GetButton(1);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
			}
			HandleActionBinding(bBind: true);
		}
	}

	public void Disable()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		HandleActionBinding(bBind: false);
	}

	private bool OnCheckKey(string actionName, InputDistributeDefine.EActionType actionType)
	{
		if (actionName == "地图")
		{
			return false;
		}
		if (actionName == "功能菜单")
		{
			return false;
		}
		return true;
	}

	public void RefreshActionBinding()
	{
		if (HasBindActionGamepad || HasBindActionOther)
		{
			HandleActionBinding(bBind: false);
			HandleActionBinding(bBind: true);
		}
	}

	private void SetEntitySequenceInteractState(bool active)
	{
		if (active && !PlotModel.Instance.EntitySequenceInteractTag)
		{
			PlotModel.Instance.EntitySequenceInteractTag = true;
			InputManager.Instance.RegisterLockShortcutKeyReason("实机剧情禁用快捷键", OnCheckKey);
			BattleUiModel.Instance.ChildViewData.HideBattleView(EBattleUiVisibleReason.UiControl, new EBattleUiChild[5]
			{
				EBattleUiChild.Joystick,
				EBattleUiChild.ScreenEffect,
				EBattleUiChild.MiniMap,
				EBattleUiChild.ExitButton,
				EBattleUiChild.HomeButton
			});
		}
		else if (!active && PlotModel.Instance.EntitySequenceInteractTag)
		{
			PlotModel.Instance.EntitySequenceInteractTag = false;
			InputManager.Instance.RemoveLockShortcutKeyReason("实机剧情禁用快捷键");
			BattleUiModel.Instance.ChildViewData.ShowBattleView(EBattleUiVisibleReason.UiControl);
		}
	}

	private void HandleActionBinding(bool bBind)
	{
		if (bBind)
		{
			if (Info.Instance.IsInGamepad())
			{
				if (!HasBindActionGamepad)
				{
					KeyItem?.Hide();
					HasBindActionGamepad = true;
				}
			}
			else if (!HasBindActionOther)
			{
				InputDistributeController.Instance.BindActionIgnoreLimit("大招", OnSkipButtonInput);
				KeyItem?.RefreshByActionOrAxis(new InputActionOrAxisKeyItem
				{
					ActionOrAxisName = "大招"
				});
				KeyItem?.Show();
				HasBindActionOther = true;
			}
		}
		else
		{
			if (HasBindActionGamepad)
			{
				HasBindActionGamepad = false;
			}
			if (HasBindActionOther)
			{
				HasBindActionOther = false;
				InputDistributeController.Instance.UnBindActionIgnoreLimit("大招", OnSkipButtonInput);
				KeyItem?.Hide();
			}
		}
	}
}

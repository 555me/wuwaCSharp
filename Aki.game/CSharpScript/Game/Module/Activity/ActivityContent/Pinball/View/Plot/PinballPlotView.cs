using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.Avg;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Plot.PlotView;
using CSharpScript.Game.Module.Plot.PlotView.PlotComponent;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Plot;

public class PinballPlotView : UiTickViewBase, IPlotAvgPerformHandler
{
	private enum EComponent
	{
		CaptionItem,
		AutoPlayToggle,
		SkipButton,
		SelectionItemA,
		SelectionItemB,
		SelectionItemC,
		NextButton,
		ContentRootItem,
		SpeakerNameText,
		DialogScrollView,
		DialogText,
		ContinueArrowSprite,
		ContinueButton,
		SpineRootItem,
		LeftPosItemA,
		LeftPosItemB,
		CenterPosItem,
		RightPosItemB,
		RightPosItemA,
		SpineTemplateItem,
		OptionLayout,
		OptionItem,
		OptionRootItem,
		WaitingItem,
		SpeakerNameRootItem,
		BlackScreenRootItem,
		CenterText,
		BgTexture,
		DecorationTexture
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballPlotView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballPlotView pinballPlotView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					pinballPlotView.OptionItemDataList = new List<IPinballPlotOptionItemData>();
					pinballPlotView.SelectionItemDataList = new List<IPinballPlotSelectionItemData>();
					pinballPlotView.AvgCharacterMap = new Dictionary<int, PinballAvgCharacter>();
					pinballPlotView.PosItemMap = new Dictionary<EAvgRolePosition, UUIItem>();
					pinballPlotView.SelectionItemList = new List<PinballPlotSelectionItem>();
					pinballPlotView.TextScrollComponent = new PlotTextScrollComponent();
					pinballPlotView.OptionComponent = new PlotOptionComponent();
					pinballPlotView.DialogTextWriterComponent = new PlotTextWriterComponent();
					pinballPlotView.CenterTextWriterComponent = new PlotTextWriterComponent();
					pinballPlotView.WaitingProxyComponent = new PlotWaitingProxyComponent();
					pinballPlotView.AutoPlayComponent = new PlotAutoPlayComponent();
					pinballPlotView.PlotTextAkComponent = new PlotTextAudioComponent();
					List<UniTask> list = new List<UniTask>();
					for (int i = 3; i <= 5; i++)
					{
						UUIItem item = pinballPlotView.GetItem(i);
						PinballPlotSelectionItem pinballPlotSelectionItem = new PinballPlotSelectionItem();
						list.Add(pinballPlotSelectionItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
						pinballPlotView.SelectionItemList.Add(pinballPlotSelectionItem);
						PinballPlotSelectionItemData item2 = new PinballPlotSelectionItemData
						{
							OptionIndex = i - 3,
							OptionDelegate = pinballPlotView.OnSelectionItemClick
						};
						pinballPlotView.SelectionItemDataList.Add(item2);
					}
					PlotResultInfo plotResult = PlotModel.Instance.PlotResult;
					string flowListName = plotResult.FlowListName;
					int? flowId = plotResult.FlowId;
					int? stateId = plotResult.StateId;
					HashSet<int> hashSet = PlotModel.Instance.PlotAvg.CollectCharacters(flowListName, flowId.GetValueOrDefault(), stateId.GetValueOrDefault());
					List<UUIItem> list2 = new List<UUIItem> { pinballPlotView.GetItem(19) };
					for (int j = 1; j < hashSet.Count; j++)
					{
						list2.Add(LguiUtil.Instance.CopyItem(list2[0], (USceneComponent?)(object)pinballPlotView.GetItem(13)));
					}
					int num2 = 0;
					HashSet<int>.Enumerator enumerator = hashSet.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							PinballPlotSpineItem pinballPlotSpineItem = new PinballPlotSpineItem();
							PinballAvgCharacter pinballAvgCharacter = new PinballAvgCharacter();
							UUIItem val = list2[num2];
							list.Add(pinballPlotSpineItem.CreateByActorAsync(((UActorComponent)val).GetOwner(), current));
							pinballAvgCharacter.Init(pinballPlotSpineItem);
							pinballPlotView.AvgCharacterMap[current] = pinballAvgCharacter;
							num2++;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					int curLevelId = PinballModel.Instance.CurLevelId;
					Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(curLevelId);
					PinballConfig instance = PinballConfig.Instance;
					int style;
					if (!pinballLevelConfigById.HasValue)
					{
						style = 1;
					}
					else
					{
						PinballLevelConfig valueOrDefault = pinballLevelConfigById.GetValueOrDefault();
						style = valueOrDefault.AvgStyle;
					}
					PinballAvgStyleConfig value = instance.GetPinballAvgStyleConfigById(style).Value;
					list.Add(pinballPlotView.SetTextureAsync(value.BgTexture, pinballPlotView.GetTexture(27)));
					list.Add(pinballPlotView.SetTextureAsync(value.DecorationTexture, pinballPlotView.GetTexture(28)));
					UniTask val2 = UniTask.WhenAll(list.ToArray());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__23>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				for (int k = 0; k < pinballPlotView.SelectionItemDataList.Count; k++)
				{
					pinballPlotView.SelectionItemList[k].Refresh(pinballPlotView.SelectionItemDataList[k]);
				}
				pinballPlotView.PosItemMap[(EAvgRolePosition)1] = pinballPlotView.GetItem(14);
				pinballPlotView.PosItemMap[(EAvgRolePosition)2] = pinballPlotView.GetItem(15);
				pinballPlotView.PosItemMap[(EAvgRolePosition)0] = pinballPlotView.GetItem(16);
				pinballPlotView.PosItemMap[(EAvgRolePosition)3] = pinballPlotView.GetItem(18);
				pinballPlotView.PosItemMap[(EAvgRolePosition)4] = pinballPlotView.GetItem(17);
				PlotModel.Instance.PlotAvg.SetPerformHandler(pinballPlotView);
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
	private struct _003CPlayCharacterEnterPerformAsync_003Ed__82 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballPlotView _003C_003E4__this;

		public AvgTalkerEnterActionContext context;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballPlotView pinballPlotView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d6;
				}
				if (pinballPlotView.AvgCharacterMap.TryGetValue(context.CharacterId, out PinballAvgCharacter value) && pinballPlotView.PosItemMap.TryGetValue(context.Position, out UUIItem value2))
				{
					EPlotAvgCharacterSpineDirection spineDirectionByPosition = PlotAvgUtils.GetSpineDirectionByPosition(context.Position);
					value.PlayEnterPerform(spineDirectionByPosition, value2, context.AnimationType, context.IsLoop);
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCharacterEnterPerformAsync_003Ed__82>(ref val, ref this);
						return;
					}
					goto IL_00d6;
				}
				goto end_IL_000e;
				IL_00d6:
				val.GetResult();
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
	private struct _003CPlayCharacterExitPerformAsync_003Ed__83 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballPlotView _003C_003E4__this;

		public int characterId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballPlotView pinballPlotView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007e;
				}
				if (pinballPlotView.AvgCharacterMap.TryGetValue(characterId, out PinballAvgCharacter value))
				{
					value.PlayExitPerform();
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCharacterExitPerformAsync_003Ed__83>(ref val, ref this);
						return;
					}
					goto IL_007e;
				}
				goto end_IL_000e;
				IL_007e:
				val.GetResult();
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
	private struct _003CPlayCharacterMovePerformAsync_003Ed__84 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballPlotView _003C_003E4__this;

		public AvgTalkerMoveActionContext context;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballPlotView pinballPlotView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ff;
				}
				if (pinballPlotView.AvgCharacterMap.TryGetValue(context.CharacterId, out PinballAvgCharacter value) && pinballPlotView.PosItemMap.TryGetValue(context.TargetPosition, out UUIItem value2))
				{
					string moveAkEvent = PinballAvgUtils.GetMoveAkEvent(Math.Abs(value2.GetAnchorOffsetX() - value.GetPosition()) / context.EaseCurve.Duration);
					if (moveAkEvent != null && moveAkEvent != "")
					{
						AudioSystem.Instance.PostEvent(moveAkEvent);
					}
					UniTask val2 = value.PlayMovePerformAsync(value2, context.EaseCurve);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCharacterMovePerformAsync_003Ed__84>(ref val, ref this);
						return;
					}
					goto IL_00ff;
				}
				goto end_IL_000e;
				IL_00ff:
				val.GetResult();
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

	protected ITalkItem? CurrentContent;

	protected List<IPinballPlotOptionItemData> OptionItemDataList;

	protected List<IPinballPlotSelectionItemData> SelectionItemDataList;

	protected Dictionary<int, PinballAvgCharacter> AvgCharacterMap;

	protected Dictionary<EAvgRolePosition, UUIItem> PosItemMap;

	protected List<PinballPlotSelectionItem> SelectionItemList;

	protected GenericLayout<PinballPlotOptionItem, IPinballPlotOptionItemData>? OptionLayout;

	protected PlotTextScrollComponent TextScrollComponent;

	protected PlotOptionComponent OptionComponent;

	protected PlotTextWriterComponent DialogTextWriterComponent;

	protected PlotTextWriterComponent CenterTextWriterComponent;

	protected PlotWaitingProxyComponent WaitingProxyComponent;

	protected PlotAutoPlayComponent AutoPlayComponent;

	protected PlotTextAudioComponent PlotTextAkComponent;

	protected PlotSkipComponent? SkipComp;

	protected LevelSequencePlayer? WaitingItemSeqPlayer;

	protected ITalkOption[]? CurrentOptions
	{
		get
		{
			if (CurrentContent == null)
			{
				return null;
			}
			return CurrentContent.Options?.ToArray();
		}
	}

	protected bool HasOptions
	{
		get
		{
			ITalkOption[] currentOptions = CurrentOptions;
			if (currentOptions == null)
			{
				return false;
			}
			return currentOptions.Length != 0;
		}
	}

	public PinballPlotView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 29;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUILayoutBase));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIText));
		num2++;
		span[num2] = (27, typeof(UUITexture));
		num2++;
		span[num2] = (28, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnNextButtonClick));
		num++;
		span2[num] = (12, new Action(OnContinueButtonClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__23))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUILayoutBase layoutBase = GetLayoutBase(20);
		OptionLayout = new GenericLayout<PinballPlotOptionItem, IPinballPlotOptionItemData>(layoutBase, CreateOptionItem);
		InitSkipComponent();
		InitDialogTextWriterComponent();
		InitCenterTextWriterComponent();
		InitTextScrollComponent();
		InitOptionComponent();
		InitWaitingProxyComponent();
		InitWaitingItemSeqPlayer();
		InitAutoPlayComponent();
		GetItem(7).SetUIActive(false);
		GetItem(25).SetUIActive(false);
		UiViewSequence.AddSequenceFinishEvent("Scene_Out", (string _) =>
		{
			OnSceneOutSeqEnd();
		});
		UiViewSequence.StartSequenceName = "Switch_In";
		UiViewSequence.CloseSequenceName = "Switch_Out";
		RootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnEventSequence);
	}

	private void OnEventSequence(string sequenceName, string eventName)
	{
		if (eventName == "Switch_In")
		{
			EventSystem.Instance.Emit(EEventName.OnPinballBattleViewSwitchIn);
		}
	}

	private void OnSceneOutSeqEnd()
	{
		GetItem(7).SetUIActive(false);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.PlotConfigChanged, (Action)UpdateByPlotConfig);
		EventSystem.Instance.Add<ShowTalk>(EEventName.PlotStartShowTalk, OnShowTalkStart);
		EventSystem.Instance.Add(EEventName.ClearPlotSubtitle, (Action)ClearPlotSubtitle);
		EventSystem.Instance.Add<bool>(EEventName.HidePlotUi, HideAll);
		EventSystem.Instance.Add(EEventName.ShowPlotSubtitleOptions, (Action)ShowOptions);
		EventSystem.Instance.Add<ITalkItem>(EEventName.UpdatePlotSubtitle, PlayTalk);
		SkipComp.AddEventListener();
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.PlotConfigChanged, (Action)UpdateByPlotConfig);
		EventSystem.Instance.Remove<ShowTalk>(EEventName.PlotStartShowTalk, OnShowTalkStart);
		EventSystem.Instance.Remove(EEventName.ClearPlotSubtitle, (Action)ClearPlotSubtitle);
		EventSystem.Instance.Remove<bool>(EEventName.HidePlotUi, HideAll);
		EventSystem.Instance.Remove(EEventName.ShowPlotSubtitleOptions, (Action)ShowOptions);
		EventSystem.Instance.Remove<ITalkItem>(EEventName.UpdatePlotSubtitle, PlayTalk);
		SkipComp.RemoveEventListener();
	}

	protected override void OnAfterShow()
	{
		EventSystem.Instance.Emit(EEventName.PlotViewChange, ViewInfo.Name, p2: true);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Emit(EEventName.PlotViewChange, ViewInfo.Name, p2: false);
	}

	protected override void OnBeforeDestroy()
	{
		TextScrollComponent.Clear();
		DialogTextWriterComponent.Clear();
		CenterTextWriterComponent.Clear();
		WaitingProxyComponent.Clear();
		AutoPlayComponent.Clear();
		foreach (PinballAvgCharacter value in AvgCharacterMap.Values)
		{
			value.Destroy();
		}
		AvgCharacterMap.Clear();
	}

	private void InitSkipComponent()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(false);
		SkipComp = new PlotSkipComponent(GetButton(2), OnSkip, OnSkipPop, null, OnSkipCancel, EUiBehaviourPopType.PinballSmall, "UiItem_ComConfirmPopup");
		SkipComp.EnableSkipButton(enable: false);
	}

	private void InitTextScrollComponent()
	{
		PlotTextScrollComponentContext context = new PlotTextScrollComponentContext
		{
			TextComponent = GetText(10),
			TextScrollView = GetScrollView(9)
		};
		TextScrollComponent.Init(context);
	}

	private void InitDialogTextWriterComponent()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(10);
		AActor owner = ((UActorComponent)text).GetOwner();
		UActorComponent componentByClass = owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIEffectTextAnimation.StaticClass()));
		UUIEffectTextAnimation textAnimComp = (UUIEffectTextAnimation)(object)((componentByClass is UUIEffectTextAnimation) ? componentByClass : null);
		UActorComponent componentByClass2 = owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		ULGUIPlayTweenComponent tweenComp = (ULGUIPlayTweenComponent)(object)((componentByClass2 is ULGUIPlayTweenComponent) ? componentByClass2 : null);
		PlotTextWriterComponentContext context = new PlotTextWriterComponentContext
		{
			TextComponent = text,
			TextAnimComp = textAnimComp,
			TweenComp = tweenComp,
			OnAnimCompleteDelegate = OnTextWriterEnd,
			OnStopDelegate = OnTextWriterEnd
		};
		DialogTextWriterComponent.Init(context);
	}

	private void InitCenterTextWriterComponent()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(26);
		AActor owner = ((UActorComponent)text).GetOwner();
		UActorComponent componentByClass = owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIEffectTextAnimation.StaticClass()));
		UUIEffectTextAnimation textAnimComp = (UUIEffectTextAnimation)(object)((componentByClass is UUIEffectTextAnimation) ? componentByClass : null);
		UActorComponent componentByClass2 = owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		ULGUIPlayTweenComponent tweenComp = (ULGUIPlayTweenComponent)(object)((componentByClass2 is ULGUIPlayTweenComponent) ? componentByClass2 : null);
		PlotTextWriterComponentContext context = new PlotTextWriterComponentContext
		{
			TextComponent = text,
			TextAnimComp = textAnimComp,
			TweenComp = tweenComp,
			OnAnimCompleteDelegate = OnTextWriterEnd,
			OnStopDelegate = OnTextWriterEnd
		};
		CenterTextWriterComponent.Init(context);
	}

	private void InitOptionComponent()
	{
		PlotOptionComponentContext context = new PlotOptionComponentContext
		{
			OptionsRefreshDelegate = OnRefreshOptions,
			OptionsShowDelegate = OnOptionsShow,
			OptionsHideDelegate = OnOptionsHide
		};
		OptionComponent.Init(context);
	}

	private void InitWaitingProxyComponent()
	{
		PlotWaitingProxyComponentContext context = new PlotWaitingProxyComponentContext
		{
			OnWaitingStartDelegate = OnWaitingStart,
			OnWaitingCompleteDelegate = OnWaitingComplete,
			OnWaitingCancelDelegate = OnWaitingCancel
		};
		WaitingProxyComponent.Init(context);
	}

	private void InitWaitingItemSeqPlayer()
	{
		WaitingItemSeqPlayer = new LevelSequencePlayer(GetItem(23));
	}

	private void InitAutoPlayComponent()
	{
		UUIExtendToggle extendToggle = GetExtendToggle(1);
		PlotAutoPlayComponentContext context = new PlotAutoPlayComponentContext
		{
			Toggle = extendToggle,
			WaitTime = PlotComponentUtils.GetAutoPlayEndWaitTime(bIsInteraction: false),
			AutoInSeqName = "Auto_In",
			AutoOutSeqName = "Auto_Out",
			CheckTalkFinishedDelegate = CheckTalkFinished,
			ContinueToNextTalkDelegate = ContinueToNextTalk
		};
		AutoPlayComponent.Init(context);
	}

	protected override void OnTick(float delta)
	{
		WaitingProxyComponent.OnTick(delta);
	}

	private void UpdateByPlotConfig()
	{
		SkipComp.EnableSkipButton(enable: false);
		bool canPause = PlotModel.Instance.PlotConfig.CanPause;
		AutoPlayComponent.SetToggleActive(canPause);
		AutoPlayComponent.UpdateAutoPlayToggle();
	}

	private void OnShowTalkStart(ShowTalk inShowTalk)
	{
		SkipComp?.AddSummary(inShowTalk.TalkOutline);
	}

	private void PlayTalk(ITalkItem talkItem)
	{
		ClearTalk();
		CurrentContent = talkItem;
		HandleTextLogic();
	}

	private void HandleTextLogic()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		if (CurrentContent == null)
		{
			return;
		}
		ITalkItem currentContent = CurrentContent;
		bool flag = (int)currentContent.Type.GetValueOrDefault() == 12;
		bool flag2 = GetItem(7).IsUIActiveSelf();
		if (flag & flag2)
		{
			UiViewSequence?.PlaySequence("Scene_Out");
		}
		else if (!flag && !flag2)
		{
			GetItem(7).SetUIActive(true);
			UiViewSequence?.PlaySequence("Scene_In");
		}
		GetItem(25).SetUIActive(flag);
		if (flag)
		{
			HandleAvgCenterText(currentContent);
			return;
		}
		int? whoId = currentContent.WhoId;
		Nullable avgTalkerConfig = null;
		if (whoId.HasValue && whoId.Value != 0)
		{
			avgTalkerConfig = PlotAvgUtils.GetAvgTalkerConfigByTalkerId(whoId.Value);
		}
		if (avgTalkerConfig.HasValue)
		{
			GetItem(24).SetUIActive(true);
			string configIdByTable = PublicUtil.Instance.GetConfigIdByTable(ETableText.SpeakerName, whoId.Value);
			LguiUtil.Instance.SetLocalTextNew(GetText(8), configIdByTable);
		}
		else
		{
			GetItem(24).SetUIActive(false);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(10), currentContent.TidTalk);
		UUIText textComponent = DialogTextWriterComponent.GetTextComponent();
		if (textComponent != null)
		{
			float textWriterAnimSpeed = PlotComponentUtils.GetTextWriterAnimSpeed(bIsInteraction: false);
			float textScrollDelayCharNum = PlotComponentUtils.GetTextScrollDelayCharNum();
			float textWriterAnimDuration = PlotComponentUtils.GetTextWriterAnimDuration(currentContent, textComponent, textWriterAnimSpeed);
			DialogTextWriterComponent.SetPlayDuration(textWriterAnimDuration);
			DialogTextWriterComponent.Play();
			TextScrollComponent.SetDelayCharNum(textScrollDelayCharNum);
			TextScrollComponent.SetCharReadSpeed(textWriterAnimSpeed);
			TextScrollComponent.PlayNextFrame();
			float talkWaitTime = PlotComponentUtils.GetTalkWaitTime(currentContent);
			WaitingProxyComponent.Wait(talkWaitTime);
			HashSet<int> speakerList = HandleAvgCharacterActions(currentContent, whoId, avgTalkerConfig);
			UpdateTalkerSpeakState(speakerList);
			PlotTextAkComponent.PlayTalkItemStartEvent(currentContent);
		}
	}

	private void HandleAvgCenterText(ITalkItem talkItem)
	{
		UUIText textComponent = CenterTextWriterComponent.GetTextComponent();
		if (textComponent != null)
		{
			string tidTalk = talkItem.TidTalk;
			LguiUtil.Instance.SetLocalTextNew(GetText(26), tidTalk);
			float textWriterAnimSpeed = PlotComponentUtils.GetTextWriterAnimSpeed(bIsInteraction: false);
			float textWriterAnimDuration = PlotComponentUtils.GetTextWriterAnimDuration(talkItem, textComponent, textWriterAnimSpeed);
			CenterTextWriterComponent.SetPlayDuration(textWriterAnimDuration);
			CenterTextWriterComponent.Play();
		}
	}

	private HashSet<int> HandleAvgCharacterActions(ITalkItem talkItem, int? whoId, Nullable avgTalkerConfig)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected I4, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		HashSet<int> hashSet = new HashSet<int>();
		switch (talkItem.Type)
		{
		case (ETalkItemType)0L:
			HandleAvgTalk((ITalkItemAvgTalk)talkItem, whoId, avgTalkerConfig, hashSet);
			break;
		case (ETalkItemType)1L:
			HandleAvgEnter((ITalkItemAvgEnter)talkItem, hashSet);
			break;
		case (ETalkItemType)2L:
			HandleAvgExit((ITalkItemAvgExit)talkItem);
			break;
		}
		return hashSet;
	}

	private void HandleAvgTalk(ITalkItemAvgTalk avgTalkItem, int? whoId, Nullable avgTalkerConfig, HashSet<int> speakerSet)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		EAvgRolePosition positionConfig = avgTalkItem.PositionConfig;
		if (whoId.HasValue && whoId.Value != 0 && avgTalkerConfig.HasValue)
		{
			AvgTalkerConfig value = avgTalkerConfig.Value;
			if (value.IsGroup)
			{
				HandleGroupDialog(avgTalkItem, speakerSet);
				return;
			}
			ITalkItemAvgRoleConfig avgRoleConfig = avgTalkItem.AvgRoleConfig;
			EAvgRoleAnimationType animationType = avgRoleConfig.AnimationType;
			bool isLoop = avgRoleConfig.IsAnimationLoop ?? true;
			HandleSingleDialog(whoId.Value, positionConfig, animationType, isLoop, speakerSet);
		}
	}

	private void HandleGroupDialog(ITalkItemAvgTalk avgTalkItem, HashSet<int> speakerSet)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		List<ActionInfo> actions = ((ITalkItem)avgTalkItem).Actions;
		if (actions == null || actions.Count == 0)
		{
			return;
		}
		foreach (ActionInfo item in actions)
		{
			if ((int)item.Name != 391)
			{
				continue;
			}
			foreach (IAvgPlayRoleActionItem roleAction in ((AvgPlayRoleAction)item.Params).RoleActionList)
			{
				if ((int)roleAction.ActionType == 1)
				{
					AvgTalkerEnterActionContext context = new AvgTalkerEnterActionContext
					{
						CharacterId = roleAction.RoleId,
						Position = roleAction.PositionConfig.Value,
						AnimationType = roleAction.AnimationType,
						IsLoop = (roleAction.IsAnimationLoop ?? true)
					};
					UniTaskExtensions.Forget(PlotModel.Instance.PlotAvg.AvgCharacterEnterOrChangeAnim(context));
					speakerSet.Add(roleAction.RoleId);
				}
			}
		}
	}

	private void HandleSingleDialog(int whoId, EAvgRolePosition positionConfig, EAvgRoleAnimationType animationType, bool isLoop, HashSet<int> speakerSet)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		speakerSet.Add(whoId);
		AvgTalkerEnterActionContext context = new AvgTalkerEnterActionContext
		{
			CharacterId = whoId,
			Position = positionConfig,
			AnimationType = animationType,
			IsLoop = isLoop
		};
		UniTaskExtensions.Forget(PlotModel.Instance.PlotAvg.AvgCharacterEnterOrChangeAnim(context));
	}

	private void HandleAvgEnter(ITalkItemAvgEnter avgTalkItem, HashSet<int> speakerSet)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		int? whoId = ((ITalkItem)avgTalkItem).WhoId;
		if (whoId.HasValue && whoId.Value != 0)
		{
			speakerSet.Add(whoId.Value);
			ITalkItemAvgRoleConfig avgRoleConfig = avgTalkItem.AvgRoleConfig;
			EAvgRoleAnimationType animationType = avgRoleConfig.AnimationType;
			bool valueOrDefault = avgRoleConfig.IsAnimationLoop == true;
			AvgTalkerEnterActionContext context = new AvgTalkerEnterActionContext
			{
				CharacterId = whoId.Value,
				Position = avgTalkItem.PositionConfig,
				AnimationType = animationType,
				IsLoop = valueOrDefault
			};
			UniTaskExtensions.Forget<bool>(PlotModel.Instance.PlotAvg.AvgCharacterEnterAsync(context));
		}
	}

	private void HandleAvgExit(ITalkItemAvgExit avgTalkItem)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		int? whoId = ((ITalkItem)avgTalkItem).WhoId;
		if (whoId.HasValue && whoId.Value != 0)
		{
			UniTaskExtensions.Forget<bool>(PlotModel.Instance.PlotAvg.AvgCharacterExitAsync(whoId.Value));
		}
	}

	private void ClearTalk()
	{
		if (CurrentContent != null)
		{
			PlotTextAkComponent.PlayTalkItemEndEvent(CurrentContent);
		}
		CurrentContent = null;
		TextScrollComponent.Stop();
		OptionComponent.HideOptions();
		DialogTextWriterComponent.Stop();
		CenterTextWriterComponent.Stop();
		WaitingProxyComponent.Cancel();
	}

	private void TryContinue()
	{
		if (CurrentContent != null && !WaitingProxyComponent.GetIsWaiting())
		{
			if (CenterTextWriterComponent.GetIsPlaying())
			{
				CenterTextWriterComponent.JumpToEnd();
			}
			else if (DialogTextWriterComponent.GetIsPlaying() || TextScrollComponent.GetIsPlaying())
			{
				JumpToEnd();
			}
			else
			{
				ContinueInternal();
			}
		}
	}

	private void ContinueInternal()
	{
		FlowController.Instance.FlowShowTalk.SubmitSubtitle(CurrentContent);
	}

	private void JumpToEnd()
	{
		DialogTextWriterComponent.JumpToEnd();
		TextScrollComponent.JumpToEnd();
	}

	public void ShowOptions()
	{
		if (CurrentContent != null && CurrentContent.Options != null && CurrentContent.Options.Count != 0)
		{
			OptionComponent.ShowOptions();
			OptionComponent.RefreshOptions(CurrentContent.Options?.ToArray());
		}
	}

	private void ClearPlotSubtitle()
	{
		CurrentContent = null;
		ClearPlotView();
	}

	private void ClearPlotView()
	{
		TextScrollComponent.Clear();
	}

	private void HideAll(bool isHidden)
	{
	}

	private void BuildOptionItemDataList(ITalkOption[] options)
	{
		OptionItemDataList.Clear();
		for (int i = 0; i < options.Length; i++)
		{
			ITalkOption val = options[i];
			if (val != null)
			{
				PinballPlotOptionItemData item = new PinballPlotOptionItemData
				{
					OptionIndex = i,
					OptionText = new TableTextArgNew(val.TidTalkOption),
					OptionDelegate = OnOptionClick
				};
				OptionItemDataList.Add(item);
			}
		}
	}

	private void SetOptionRootItemActive(bool active)
	{
		GetItem(22).SetUIActive(active);
	}

	private void OnRefreshOptions(ITalkOption[] options)
	{
		BuildOptionItemDataList(options);
		OptionLayout.RefreshByData(OptionItemDataList);
	}

	private void OnOptionsShow()
	{
		SetOptionRootItemActive(active: true);
	}

	private void OnOptionsHide()
	{
		SetOptionRootItemActive(active: false);
	}

	private void OnOptionClick(int optionIndex)
	{
		OptionComponent.SelectOption(optionIndex);
	}

	private void OnSelectionItemClick(int optionIndex)
	{
		OptionComponent.SelectOption(optionIndex);
	}

	protected void SetContinueArrowActive(bool active)
	{
		PlotModel.Instance.CanClick = active;
		((UUIItem)GetSprite(11)).SetUIActive(active);
		if (active)
		{
			UiViewSequence.PlayOrReplaySequenceByName("Page");
		}
		else
		{
			UiViewSequence.StopSequenceByKey("Page");
		}
	}

	private void ShowWaiting()
	{
		GetItem(23).SetUIActive(true);
		WaitingItemSeqPlayer.PlayOrReplaySequenceByName("Progressing");
		SetContinueArrowActive(active: false);
	}

	private void HideWaiting()
	{
		GetItem(23).SetUIActive(false);
		WaitingItemSeqPlayer.StopSequenceByKey("Progressing");
		SetContinueArrowActive(active: true);
	}

	private void OnWaitingStart()
	{
		ShowWaiting();
	}

	private void OnWaitingComplete()
	{
		HideWaiting();
		AutoPlayComponent.TryDelayPlayNextTalk();
	}

	private void OnWaitingCancel()
	{
		HideWaiting();
	}

	private PinballPlotOptionItem CreateOptionItem()
	{
		return new PinballPlotOptionItem();
	}

	private void OnSkip()
	{
		FlowController.Instance.BackgroundFlow("UI点击跳过(PlotSubtitleView)");
	}

	private void OnSkipPop()
	{
		AutoPlayComponent.MuteAutoPlay(isMute: true);
	}

	private void OnSkipCancel()
	{
		AutoPlayComponent.MuteAutoPlay(isMute: false);
	}

	private void OnNextButtonClick()
	{
		TryContinue();
	}

	private void OnContinueButtonClick()
	{
		TryContinue();
	}

	private bool CheckTalkFinished()
	{
		if (!TextScrollComponent.GetIsPlaying() && !DialogTextWriterComponent.GetIsPlaying() && !CenterTextWriterComponent.GetIsPlaying())
		{
			return !WaitingProxyComponent.GetIsWaiting();
		}
		return false;
	}

	private void ContinueToNextTalk()
	{
		ContinueInternal();
	}

	private void OnTextWriterEnd()
	{
		AutoPlayComponent.TryDelayPlayNextTalk();
	}

	[AsyncStateMachine(typeof(_003CPlayCharacterEnterPerformAsync_003Ed__82))]
	public UniTask PlayCharacterEnterPerformAsync(AvgTalkerEnterActionContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCharacterEnterPerformAsync_003Ed__82 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCharacterEnterPerformAsync_003Ed__82>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayCharacterExitPerformAsync_003Ed__83))]
	public UniTask PlayCharacterExitPerformAsync(int characterId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCharacterExitPerformAsync_003Ed__83 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.characterId = characterId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCharacterExitPerformAsync_003Ed__83>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayCharacterMovePerformAsync_003Ed__84))]
	public UniTask PlayCharacterMovePerformAsync(AvgTalkerMoveActionContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCharacterMovePerformAsync_003Ed__84 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCharacterMovePerformAsync_003Ed__84>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ChangeCharacterAnim(int characterId, EAvgRoleAnimationType animationType, bool isLoop)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (AvgCharacterMap.TryGetValue(characterId, out PinballAvgCharacter value))
		{
			PlotAvgCharacter character = PlotModel.Instance.PlotAvg.GetCharacter(characterId);
			if (character != null)
			{
				value.PlayAnimation(character.Direction, animationType, isLoop);
			}
		}
	}

	private void UpdateTalkerSpeakState(HashSet<int> speakerList)
	{
		foreach (KeyValuePair<int, PinballAvgCharacter> item in AvgCharacterMap)
		{
			item.Value.UpdateSpeakStatus(speakerList.Contains(item.Key));
		}
	}
}

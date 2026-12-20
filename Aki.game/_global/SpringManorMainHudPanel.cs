using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.Functional;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SpringManorMainHudPanel : BattleChildViewPanel
{
	private static class EComp
	{
		public const int BtnExit = 0;

		public const int BtnSetting = 1;

		public const int CostRoot = 2;

		public const int PassBg1 = 3;

		public const int PassBg2 = 4;

		public const int PassBg3 = 5;

		public const int PassLevel = 6;

		public const int PassName = 7;

		public const int PassSliderBar = 8;

		public const int PassProgress = 9;

		public const int BtnQuest = 10;

		public const int QuestContentLayout = 11;

		public const int BtnGameplay = 12;

		public const int BtnReward = 13;

		public const int BtnDIY = 14;

		public const int TimeTips = 15;

		public const int TimeTipsText = 16;

		public const int BtnTimeTips = 17;

		public const int TrackItem = 18;

		public const int BtnAtmosphere = 19;

		public const int AtmospherePanel = 20;

		public const int BtnGameplayRedDotItem = 21;

		public const int BtnDIYRedDotItem = 22;

		public const int BtnRewardRedDotItem = 23;

		public const int BtnCamera = 24;

		public const int BtnSwitch = 25;

		public const int BtnAtmosphereRedDotItem = 26;

		public const int HideLeft = 27;

		public const int HideRight = 28;

		public const int FullScreenPanel = 29;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeFunctionButton_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpringManorMainHudPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpringManorMainHudPanel springManorMainHudPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					SpringManorHudButton springManorHudButton = new SpringManorHudButton();
					springManorHudButton.SetAction("切换角色1");
					springManorHudButton.ClickCallBack = springManorMainHudPanel.OnClickGameplay;
					list.Add(springManorHudButton.CreateThenShowByActorAsync(((UActorComponent)springManorMainHudPanel.GetItem(12)).GetOwner()));
					SpringManorHudButton springManorHudButton2 = new SpringManorHudButton();
					springManorHudButton2.SetAction("切换角色2");
					springManorHudButton2.ClickCallBack = springManorMainHudPanel.OnClickDiy;
					list.Add(springManorHudButton2.CreateThenShowByActorAsync(((UActorComponent)springManorMainHudPanel.GetItem(14)).GetOwner()));
					SpringManorHudButton springManorHudButton3 = new SpringManorHudButton();
					springManorHudButton3.SetAction("切换角色3");
					springManorHudButton3.ClickCallBack = springManorMainHudPanel.OnClickReward;
					list.Add(springManorHudButton3.CreateThenShowByActorAsync(((UActorComponent)springManorMainHudPanel.GetItem(13)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeFunctionButton_003Ed__52>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewFullScreenPanel_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpringManorMainHudPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpringManorMainHudPanel springManorMainHudPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					springManorMainHudPanel.FullScreenPanel = new FullScreenPanel();
					springManorMainHudPanel.FullScreenPanel.OpenParam = EBattleUiChild.ScreenEffect;
					UniTask val = springManorMainHudPanel.FullScreenPanel.CreateThenShowByActorAsync(((UActorComponent)springManorMainHudPanel.GetItem(29)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewFullScreenPanel_003Ed__32>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewMissionPanel_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpringManorMainHudPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpringManorMainHudPanel springManorMainHudPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = springManorMainHudPanel.GetItem(11);
					springManorMainHudPanel.MissionPanel = new MissionPanel();
					springManorMainHudPanel.MissionPanel.OpenParam = EBattleUiChild.Mission;
					int questId = QuestNewModel.Instance.GetCurTrackedQuest()?.Id ?? 0;
					springManorMainHudPanel.MissionPanel.SetRestoreWhenInit(SpringManorModel.Instance.IsMainQuest(questId));
					UniTask val = springManorMainHudPanel.MissionPanel.CreateThenShowByResourceIdAsync("UiItem_Mission", item);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewMissionPanel_003Ed__34>(ref val2, ref this);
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
				springManorMainHudPanel.MissionPanel.GetRootItem().SetAnchorOffset(new FVector2D(0f, 0f));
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
	private struct _003CNewTrackedMarksView_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpringManorMainHudPanel _003C_003E4__this;

		private Awaiter<TrackedMarksView?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpringManorMainHudPanel springManorMainHudPanel = _003C_003E4__this;
			try
			{
				Awaiter<TrackedMarksView> val;
				if (num != 0)
				{
					UUIItem item = springManorMainHudPanel.GetItem(18);
					val = springManorMainHudPanel.NewStaticChildViewAsync<TrackedMarksView>(((UActorComponent)item).GetOwner()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<TrackedMarksView>, _003CNewTrackedMarksView_003Ed__33>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TrackedMarksView result = val.GetResult();
				springManorMainHudPanel.TrackPanel = result;
				springManorMainHudPanel.TrackPanel?.SetUiActive(visibility: true);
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
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpringManorMainHudPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpringManorMainHudPanel springManorMainHudPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0140;
					}
					val2 = ((BattleChildViewPanel)springManorMainHudPanel).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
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
				List<UniTask> list = new List<UniTask>
				{
					springManorMainHudPanel.NewMissionPanel(),
					springManorMainHudPanel.NewTrackedMarksView(),
					springManorMainHudPanel.InitializeFunctionButton(),
					springManorMainHudPanel.NewFullScreenPanel()
				};
				springManorMainHudPanel.QuestButton = new SpringManorQuestButton();
				springManorMainHudPanel.QuestButton.ClickCallback = springManorMainHudPanel.OnClickQuest;
				list.Add(springManorMainHudPanel.QuestButton.CreateThenShowByActorAsync(((UActorComponent)springManorMainHudPanel.GetItem(10)).GetOwner()));
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
					return;
				}
				goto IL_0140;
				IL_0140:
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

	[StaticVariableRuleIgnore]
	private static readonly EBattleUiChild[] controlBattleChildUiChildList = new EBattleUiChild[4]
	{
		EBattleUiChild.BattleFloat,
		EBattleUiChild.InteractionHint,
		EBattleUiChild.SpringManorHud,
		EBattleUiChild.ScreenEffect
	};

	private MissionPanel? MissionPanel;

	private readonly Dictionary<ESpringFunctionType, UUIItem> FunctionButtonMap = new Dictionary<ESpringFunctionType, UUIItem>();

	private TrackedMarksView? TrackPanel;

	private FullScreenPanel? FullScreenPanel;

	private UUIItem? TimeTipsItem;

	private UUIText? TimeTipsText;

	private readonly string TimeLimitString = ConfigMultiTextLang.GetLocalTextNew("Spring26_MainHud_MissionRemain", (string)null) ?? "";

	private LevelSequencePlayer? AtmosphereSeqPlayer;

	private LevelSequencePlayer? SeqPlayer;

	private UUISliderComponent? AtmosphereProgressBar;

	private SpringManorQuestButton? QuestButton;

	private int CurrentTraceMainQuestId;

	private ULTweener? AtmosphereTweener;

	private AtmosphereStageUpParam? AtmosphereStageUpParam;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIArtText)),
			(7, typeof(UUIText)),
			(8, typeof(UUISliderComponent)),
			(9, typeof(UUIText)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIText)),
			(17, typeof(UUIButtonComponent)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIButtonComponent)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIItem)),
			(22, typeof(UUIItem)),
			(23, typeof(UUIItem)),
			(24, typeof(UUIButtonComponent)),
			(25, typeof(UUIButtonComponent)),
			(26, typeof(UUIItem)),
			(27, typeof(UUIItem)),
			(28, typeof(UUIItem)),
			(29, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnClickExit)),
			(1, new Action(OnClickSetting)),
			(19, new Action(OnClickAtmosphere)),
			(24, new Action(OnClickOpenPhotograph)),
			(25, new Action(OnClickRoleSwitch))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitializeBattleViewPanel();
		InitializeFunctionButtonMap();
		TimeTipsItem = GetItem(15);
		TimeTipsText = GetText(16);
		AtmosphereProgressBar = GetSlider(8);
		AtmosphereSeqPlayer = new LevelSequencePlayer(GetItem(20));
		SeqPlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		AtmosphereSeqPlayer?.Clear();
	}

	private void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.SpringManorFunctionOpenNotify, (Action)OnActivityUpdate);
		EventSystem.Instance.Add(EEventName.SpringManorAtmosphereUpdate, (Action)OnAtmosphereUpdate);
		EventSystem.Instance.Add(EEventName.SpringManorTaskUpdateNotify, (Action)OnActivityUpdate);
		EventSystem.Instance.Add<TQuest>(EEventName.OnAddNewQuest, AddNewQuest);
		RedDotController.Instance.BindRedDot(ERedDotName.FurnitureEntranceRedDot, GetItem(22));
		RedDotController.Instance.BindRedDot(ERedDotName.SpringManorGameEntrance, GetItem(21));
		BattleUiModel.Instance.ChildViewData?.AddCallback(EBattleUiChild.SpringManorHud, OnBattleViewChildVisibleChanged);
		BattleUiModel.Instance.ChildViewData?.AddCallback(EBattleUiChild.Mission, RefreshMissionRootPanelVisible);
	}

	private void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SpringManorFunctionOpenNotify, (Action)OnActivityUpdate);
		EventSystem.Instance.Remove(EEventName.SpringManorAtmosphereUpdate, (Action)OnAtmosphereUpdate);
		EventSystem.Instance.Remove(EEventName.SpringManorTaskUpdateNotify, (Action)OnActivityUpdate);
		EventSystem.Instance.Remove(EEventName.OnAddNewQuest, (Delegate)new Action<TQuest>(AddNewQuest));
		RedDotController.Instance.UnBindRedDot(ERedDotName.FurnitureEntranceRedDot);
		RedDotController.Instance.UnBindRedDot(ERedDotName.SpringManorGameEntrance);
		BattleUiModel.Instance.ChildViewData?.RemoveCallback(EBattleUiChild.SpringManorHud, OnBattleViewChildVisibleChanged);
		BattleUiModel.Instance.ChildViewData?.RemoveCallback(EBattleUiChild.Mission, RefreshMissionRootPanelVisible);
	}

	private void OnBattleViewChildVisibleChanged()
	{
		bool? flag = BattleUiModel.Instance.ChildViewData?.GetChildVisible(EBattleUiChild.SpringManorHud);
		UUIItem? item = GetItem(27);
		if (item != null)
		{
			item.SetUIActive(flag == true);
		}
		UUIItem? item2 = GetItem(28);
		if (item2 != null)
		{
			item2.SetUIActive(flag == true);
		}
	}

	private void RefreshMissionRootPanelVisible()
	{
		bool? flag = BattleUiModel.Instance.ChildViewData?.GetChildVisible(EBattleUiChild.Mission);
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(flag == true);
		}
	}

	private void OnAtmosphereUpdate()
	{
		RefreshAtmosphere();
		RefreshRedDot();
	}

	private void AddNewQuest(TQuest quest)
	{
		OnActivityUpdate();
	}

	private void OnActivityUpdate()
	{
		RefreshAtmosphere();
		RefreshFunctionButtonVisible();
		RefreshRedDot();
	}

	private void RefreshRedDot()
	{
		bool valueOrDefault = SpringManorModel.Instance?.ActivityData?.HasAtmosphereRedDot() == true;
		UUIItem? item = GetItem(26);
		if (item != null)
		{
			item.SetUIActive(valueOrDefault);
		}
		bool valueOrDefault2 = SpringManorModel.Instance?.ActivityData?.HasRewardRedDot() == true;
		UUIItem? item2 = GetItem(23);
		if (item2 != null)
		{
			item2.SetUIActive(valueOrDefault2);
		}
		QuestButton?.RefreshRedDot();
	}

	private void InitializeBattleViewPanel()
	{
		Visible = true;
		ShowBattleChildViewPanel();
	}

	protected override void OnShowBattleChildViewPanel(bool isFirst)
	{
		TrackPanel?.OnShowBattleChildViewPanel();
		MissionPanel?.ShowBattleChildViewPanel();
		RefreshMissionRootPanelVisible();
		SetBattleChildViewPanelVisible(visible: true);
		if (SpringManorModel.Instance?.ActivityData != null)
		{
			OnActivityUpdate();
		}
		else
		{
			EventSystem.Instance.Once(EEventName.OnActivityUpdate, OnActivityUpdate);
		}
		SeqPlayer?.StopCurrentSequence();
		SeqPlayer?.PlaySequencePurely(isFirst ? "Start" : "ShowView");
		EventSystem.Instance.Emit(EEventName.UpdateFurnitureEntranceRedDot);
		AddEventListener();
	}

	protected override void OnHideBattleChildViewPanel()
	{
		TrackPanel?.OnHideBattleChildViewPanel();
		MissionPanel?.HideBattleChildViewPanel();
		SetBattleChildViewPanelVisible(visible: false);
		SeqPlayer?.StopCurrentSequence();
		SeqPlayer?.PlaySequencePurely("Close");
		ClearTweener();
		RemoveEventListener();
	}

	public override void OnTickBattleChildViewPanel(float delta)
	{
		CheckMissionTrack();
		MissionPanel?.OnTickBattleChildViewPanel(delta);
		RefreshTimeText();
	}

	public override void Reset()
	{
		MissionPanel?.Reset();
	}

	public override void OnAfterTickBattleChildViewPanel(float delta)
	{
		TrackPanel?.Update(delta);
	}

	private void SetBattleChildViewPanelVisible(bool visible)
	{
		EBattleUiChild[] array = controlBattleChildUiChildList;
		foreach (EBattleUiChild childType in array)
		{
			BattleUiModel.Instance.ChildViewData?.SetChildVisible(EBattleUiVisibleReason.Default, childType, visible);
		}
	}

	[AsyncStateMachine(typeof(_003CNewFullScreenPanel_003Ed__32))]
	private UniTask NewFullScreenPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewFullScreenPanel_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewFullScreenPanel_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewTrackedMarksView_003Ed__33))]
	private UniTask NewTrackedMarksView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewTrackedMarksView_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewTrackedMarksView_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewMissionPanel_003Ed__34))]
	private UniTask NewMissionPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewMissionPanel_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewMissionPanel_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetTipsVisible(bool visible)
	{
		UUIItem? timeTipsItem = TimeTipsItem;
		if (timeTipsItem != null)
		{
			timeTipsItem.SetUIActive(visible);
		}
	}

	public void SetTipsText(string str)
	{
		string text = StringUtils.Format(TimeLimitString, new string[1] { str });
		UUIText? timeTipsText = TimeTipsText;
		if (timeTipsText != null)
		{
			timeTipsText.SetText(text, true);
		}
	}

	private void RefreshTimeText()
	{
		if (CurrentTraceMainQuestId != 0 || SpringManorModel.Instance.CheckMainQuestIsFinished())
		{
			SetTipsVisible(visible: false);
			return;
		}
		int needTraceMainQuestId = GetNeedTraceMainQuestId();
		string mainQuestRemainTimeText = SpringManorModel.Instance.GetMainQuestRemainTimeText(needTraceMainQuestId);
		SetTipsVisible(mainQuestRemainTimeText != null);
		if (mainQuestRemainTimeText != null)
		{
			SetTipsText(mainQuestRemainTimeText);
		}
	}

	private int GetNeedTraceMainQuestId()
	{
		return SpringManorModel.Instance.GetMainQuestId().GetValueOrDefault();
	}

	public void CheckMissionTrack()
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		int needTraceMainQuestId = GetNeedTraceMainQuestId();
		Quest curTrackedQuest = QuestNewModel.Instance.GetCurTrackedQuest();
		if (needTraceMainQuestId == curTrackedQuest?.Id)
		{
			CurrentTraceMainQuestId = needTraceMainQuestId;
			return;
		}
		Quest quest = QuestNewModel.Instance.GetQuest(needTraceMainQuestId);
		if (quest == null || quest.IsSuspend())
		{
			if (curTrackedQuest != null)
			{
				QuestNewController.Instance.RequestTrackQuest(curTrackedQuest.Id, bTrack: false, ERequestTrackOperate.Auto);
			}
			CurrentTraceMainQuestId = 0;
		}
		else
		{
			CurrentTraceMainQuestId = needTraceMainQuestId;
			QuestNewController.Instance.RequestTrackQuest(needTraceMainQuestId, bTrack: true, ERequestTrackOperate.Auto);
			EventSystem.Instance.Emit<BtType, long?>(EEventName.OnLogicTreeTrackUpdate, quest.Tree.BtType, quest.Tree.TreeIncId);
		}
	}

	private void PlayAtmosphereStageUpAnimation()
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		if (AtmosphereStageUpParam != null)
		{
			SpringManorModel instance = SpringManorModel.Instance;
			int atmosphere = instance.ActivityData.GetAtmosphere();
			int nextLevel = instance.GetNextLevel();
			int levelNeedExp = instance.GetLevelNeedExp(nextLevel);
			RefreshAtmosphereProgressText(AtmosphereStageUpParam.OldLevel, atmosphere, levelNeedExp);
			int oldLevel = AtmosphereStageUpParam.OldLevel;
			Nullable levelConfigById = SpringManorConfig.Instance.GetLevelConfigById(oldLevel);
			if (!levelConfigById.HasValue)
			{
				Log.Instance.Error((ELogModule)324, (ELogAuthor)91, $"获取不到等级配置！{oldLevel}", default(ReadOnlySpan<(string, object)>));
				return;
			}
			MathUtils instance2 = MathUtils.Instance;
			int oldAtmosphere = AtmosphereStageUpParam.OldAtmosphere;
			AtmosphereLevel value = levelConfigById.Value;
			int num = oldAtmosphere - value.AtmosphereNeed;
			value = levelConfigById.Value;
			float num2 = instance2.Clamp((float)(num / value.AtmosphereNext), 0f, 1f);
			AtmosphereTweener = ULTweenBPLibrary.FloatTo((UObject)(object)RootActor, DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(OnAtmosphereStageUpAnimationChange)), num2, 1f, 1f, 0f, (LTweenEase)5);
			AtmosphereTweener.OnCompleteCallBack.Bind((Action)OnAtmosphereStageUpAnimationCompleted);
		}
	}

	private void OnAtmosphereStageUpAnimationChange(float value)
	{
		UUISliderComponent? atmosphereProgressBar = AtmosphereProgressBar;
		if (atmosphereProgressBar != null)
		{
			atmosphereProgressBar.SetValue(value, true);
		}
	}

	private void OnAtmosphereStageUpAnimationCompleted()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		ClearTweener();
		SpringManorModel instance = SpringManorModel.Instance;
		int atmosphereLevel = instance.GetAtmosphereLevel();
		UUIArtText? artText = GetArtText(6);
		if (artText != null)
		{
			artText.SetText(atmosphereLevel.ToString());
		}
		PlayAtmosphereStageUpBgAnimation(AtmosphereStageUpParam.Stage);
		int atmosphere = instance.ActivityData.GetAtmosphere();
		Nullable val = SpringManorConfig.Instance?.GetLevelConfigById(atmosphereLevel);
		if (!val.HasValue)
		{
			Log.Instance.Error((ELogModule)324, (ELogAuthor)91, $"获取不到等级配置！{atmosphereLevel}", default(ReadOnlySpan<(string, object)>));
			return;
		}
		MathUtils instance2 = MathUtils.Instance;
		AtmosphereLevel value = val.Value;
		int num = atmosphere - value.AtmosphereNeed;
		value = val.Value;
		float num2 = instance2.Clamp((float)(num / value.AtmosphereNext), 0f, 1f);
		AtmosphereTweener = ULTweenBPLibrary.FloatTo((UObject)(object)RootActor, DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(OnAtmosphereStageUpAnimationChange)), 0f, num2, 1f, 0f, (LTweenEase)5);
		AtmosphereTweener.OnCompleteCallBack.Bind((Action)ClearTweener);
	}

	private void PlayAtmosphereStageUpBgAnimation(int stage)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(stage == 1 || stage == 2);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(stage == 2 || stage == 3);
		}
		UUIItem? item3 = GetItem(5);
		if (item3 != null)
		{
			item3.SetUIActive(stage == 3);
		}
		if (stage > 1)
		{
			string sequenceName = SpringManorDefine.atmosphereLevelUpSeqName[stage - 2];
			AtmosphereSeqPlayer?.StopCurrentSequence();
			AtmosphereSeqPlayer?.PlaySequencePurely(sequenceName);
		}
		AtmosphereSeqPlayer?.PlaySequencePurely("NumChange");
	}

	private void ClearTweener()
	{
		if (AtmosphereTweener != null)
		{
			AtmosphereTweener.Kill(false);
			AtmosphereTweener = null;
		}
	}

	public void RefreshAtmosphere()
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		if (AtmosphereTweener != null)
		{
			ClearTweener();
		}
		AtmosphereStageUpParam atmosphereStageUpParam = SpringManorModel.Instance.GetAtmosphereStageUpParam();
		if (atmosphereStageUpParam != null)
		{
			AtmosphereStageUpParam = atmosphereStageUpParam;
			PlayAtmosphereStageUpAnimation();
			return;
		}
		SpringManorModel instance = SpringManorModel.Instance;
		int atmosphereLevel = instance.GetAtmosphereLevel();
		int atmosphere = instance.ActivityData.GetAtmosphere();
		int nextLevel = instance.GetNextLevel();
		int levelNeedExp = instance.GetLevelNeedExp(nextLevel);
		int atmosphereLevelStage = instance.GetAtmosphereLevelStage(atmosphereLevel);
		RefreshPassBg(atmosphereLevelStage);
		RefreshAtmosphereProgressText(atmosphereLevel, atmosphere, levelNeedExp);
		Nullable val = SpringManorConfig.Instance?.GetLevelConfigById(atmosphereLevel);
		if (!val.HasValue)
		{
			Log.Instance.Error((ELogModule)324, (ELogAuthor)91, $"获取不到等级配置！{atmosphereLevel}", default(ReadOnlySpan<(string, object)>));
			return;
		}
		MathUtils instance2 = MathUtils.Instance;
		AtmosphereLevel value = val.Value;
		int num = atmosphere - value.AtmosphereNeed;
		value = val.Value;
		float num2 = instance2.Clamp((float)(num / value.AtmosphereNext), 0f, 1f);
		UUISliderComponent? atmosphereProgressBar = AtmosphereProgressBar;
		if (atmosphereProgressBar != null)
		{
			atmosphereProgressBar.SetValue(num2, true);
		}
	}

	public void RefreshPassBg(int stage)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(stage == 1);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(stage == 2);
		}
		UUIItem? item3 = GetItem(5);
		if (item3 != null)
		{
			item3.SetUIActive(stage == 3);
		}
	}

	public void RefreshAtmosphereProgressText(int curLevel, int curProgress, int targetProgress)
	{
		UUIArtText? artText = GetArtText(6);
		if (artText != null)
		{
			artText.SetText(curLevel.ToString());
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(9), "Spring26_MainHud_PassProgress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { curProgress, targetProgress }));
	}

	private void OnClickAtmosphere()
	{
		UiManager.Instance.OpenView(EUiViewName.SpringManorAtmosphereLevelView);
	}

	[AsyncStateMachine(typeof(_003CInitializeFunctionButton_003Ed__52))]
	private UniTask InitializeFunctionButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeFunctionButton_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeFunctionButton_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitializeFunctionButtonMap()
	{
		FunctionButtonMap[ESpringFunctionType.Gameplay] = GetItem(12);
		FunctionButtonMap[ESpringFunctionType.DIY] = GetItem(14);
	}

	private void RefreshFunctionButtonVisible()
	{
		SpringManorData activityData = SpringManorModel.Instance.ActivityData;
		foreach (KeyValuePair<ESpringFunctionType, UUIItem> item in FunctionButtonMap)
		{
			bool uIActive = activityData.IsFunctionUnlocked(item.Key);
			item.Value.SetUIActive(uIActive);
		}
	}

	private void OnClickExit()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.BattleViewLeaveInstance);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			SpringManorController.Instance.LeaveInstanceDungeonRequest();
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickSetting()
	{
		UiManager.Instance.OpenView(EUiViewName.MenuView);
	}

	private void OnClickQuest()
	{
		UiManager.Instance.OpenView(EUiViewName.SpringManorQuestView);
	}

	private void OnClickGameplay()
	{
		UiManager.Instance.OpenView(EUiViewName.SpringManorGameplayEntryView);
	}

	private void OnClickDiy()
	{
		FurnitureController.Instance.OpenFurnitureAreaSelectView();
	}

	private void OnClickReward()
	{
		UiManager.Instance.OpenView(EUiViewName.SpringManorRewardView);
	}

	private void OnClickOpenPhotograph()
	{
		FunctionController.Instance.OpenFunctionRelateView(EFunctionType.Photograph);
	}

	private void OnClickRoleSwitch()
	{
		UiManager.Instance.OpenView(EUiViewName.SpringManorRoleSwitchView);
	}
}

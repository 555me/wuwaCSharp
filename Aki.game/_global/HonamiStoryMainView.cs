using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Functional;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryMainView(UiViewInfo viewInfo) : UiViewBase(viewInfo), IUiViewCameraBehavior
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateButtons_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryMainView honamiStoryMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<IHonamiStoryMainButtonConfig>.Enumerator enumerator = honamiStoryMainView.ButtonConfigs.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							HonamiStoryMainView honamiStoryMainView2 = honamiStoryMainView;
							IHonamiStoryMainButtonConfig config = enumerator.Current;
							if (!honamiStoryMainView.CheckButtonShow(config.Type) || honamiStoryMainView.ButtonItems.ContainsKey(config.Type))
							{
								continue;
							}
							HonamiStoryMainButtonItem honamiStoryMainButtonItem = new HonamiStoryMainButtonItem();
							honamiStoryMainButtonItem.SetConfigData(config);
							if (config.OnClickCallback != null)
							{
								honamiStoryMainButtonItem.SetClickCallback(() =>
								{
									honamiStoryMainView2.ExecuteButtonAction(config.OnClickCallback);
								});
							}
							honamiStoryMainView.ButtonItems[config.Type] = honamiStoryMainButtonItem;
							list.Add(honamiStoryMainButtonItem.CreateThenShowByActorAsync(((UActorComponent)honamiStoryMainView.GetItem((int)config.ComponentId)).GetOwner()));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateButtons_003Ed__64>(ref val2, ref this);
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
	private struct _003CExecuteButtonActionAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryMainView _003C_003E4__this;

		public Func<UniTask> action;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryMainView honamiStoryMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007d;
				}
				if (honamiStoryMainView.CheckCanButtonClick())
				{
					honamiStoryMainView.SetHasClickedAnyButton();
					UniTask val2 = action();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteButtonActionAsync_003Ed__37>(ref val, ref this);
						return;
					}
					goto IL_007d;
				}
				goto end_IL_000e;
				IL_007d:
				val.GetResult();
				honamiStoryMainView.ResetHasClickedAnyButton();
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
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_027b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_029e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryMainView CS_0024_003C_003E8__locals24 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (CS_0024_003C_003E8__locals24.OpenParam != null && CS_0024_003C_003E8__locals24.OpenParam is HonamiStoryMainViewParams honamiStoryMainViewParams)
					{
						CS_0024_003C_003E8__locals24.UiCameraName = honamiStoryMainViewParams.UiCameraName;
						CS_0024_003C_003E8__locals24.TalkEntityId = honamiStoryMainViewParams.TalkEntityId;
					}
					val2 = ((UiPanelBase)CS_0024_003C_003E8__locals24).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_00af;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00af;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0155;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d3;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0267;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01d3:
					val.GetResult();
					CS_0024_003C_003E8__locals24.ButtonGoItem = new HonamiStoryMainButtonGoItem();
					CS_0024_003C_003E8__locals24.ButtonGoItem.SetOnBtnEnterCallback(() =>
					{
						//IL_000d: Unknown result type (might be due to invalid IL or missing references)
						CS_0024_003C_003E8__locals24.ExecuteButtonActionAsync(CS_0024_003C_003E8__locals24.OnBtnEnter);
					});
					val2 = CS_0024_003C_003E8__locals24.ButtonGoItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals24.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0267;
					IL_0155:
					val.GetResult();
					CS_0024_003C_003E8__locals24.ProfitPanel = new HonamiStoryProfitPanel();
					val2 = CS_0024_003C_003E8__locals24.ProfitPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals24.GetItem(13)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_01d3;
					IL_00af:
					val.GetResult();
					CS_0024_003C_003E8__locals24.PopupCaption = new PopupCaptionItem(CS_0024_003C_003E8__locals24.GetItem(0));
					CS_0024_003C_003E8__locals24.PopupCaption.SetCloseCallBack(CS_0024_003C_003E8__locals24.OnBtnClose);
					CS_0024_003C_003E8__locals24.QuestPanel = new HonamiStoryQuestPanel();
					val2 = CS_0024_003C_003E8__locals24.QuestPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals24.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0155;
					IL_0267:
					val.GetResult();
					CS_0024_003C_003E8__locals24.InitButtonShow();
					CS_0024_003C_003E8__locals24.InitButtonConfigs();
					val2 = CS_0024_003C_003E8__locals24.CreateButtons();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					break;
				}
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
	private struct _003COnBtnEnter_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b4;
				}
				if (FunctionModel.Instance.IsOpen(10112))
				{
					UiManager.Instance.OpenView(EUiViewName.HonamiStoryLevelInfoView);
				}
				else
				{
					if (!HonamiStoryUtil.CheckInActivityQuest())
					{
						int mainLineInstId = HonamiStoryUtil.GetMainLineInstId();
						int[] allRoleIdList = HonamiStoryModel.Instance.GetAllRoleIdList();
						string item = string.Join(",", allRoleIdList);
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("instId", mainLineInstId);
						buffer[1] = ("roleIdList", item);
						instance.Info((ELogModule)284, (ELogAuthor)79, "主线进穗波物语副本:", (ReadOnlySpan<(string, object)>)buffer);
						HonamiStoryController.Instance.SetHonamiStoryLoadingInfoByTimingOnly(EHonamiStoryLoadingTimingType.MainEnter);
						val = InstanceDungeonController.Instance.PrewarTeamFightRequest(mainLineInstId, new List<int>(), 1521).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBtnEnter_003Ed__50>(ref val, ref this);
							return;
						}
						goto IL_01b4;
					}
					HonamiStoryActivityData activityData = HonamiStoryModel.Instance.GetActivityData();
					if (activityData != null)
					{
						int currentProgressAreaDataId = activityData.GetCurrentProgressAreaDataId();
						HonamiStoryAreaData honamiStoryAreaData = activityData.GetHonamiStoryAreaData(currentProgressAreaDataId);
						if (honamiStoryAreaData != null)
						{
							HonamiStoryArea value = honamiStoryAreaData.Config.Value;
							int dangerLevel = value.DangerLevel;
							value = honamiStoryAreaData.Config.Value;
							int mainBTId = value.MainBTId;
							HonamiStoryController.Instance.SetHonamiStoryLoadingInfoByBtId(mainBTId);
							HonamiStoryController.Instance.SendHonamiStoryItemEnterRequest(isTower: false, dangerLevel, isBuy: false);
						}
					}
				}
				goto end_IL_0007;
				IL_01b4:
				val.GetResult();
				end_IL_0007:;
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
	private static readonly List<EHonamiStoryMainButtonFunctionType> showWhenMainTask = new List<EHonamiStoryMainButtonFunctionType>
	{
		EHonamiStoryMainButtonFunctionType.Technology,
		EHonamiStoryMainButtonFunctionType.Prepare
	};

	private PopupCaptionItem PopupCaption;

	private HonamiStoryQuestPanel QuestPanel;

	private HonamiStoryProfitPanel ProfitPanel;

	private HonamiStoryMainButtonGoItem ButtonGoItem;

	private readonly Dictionary<EHonamiStoryMainButtonFunctionType, HonamiStoryMainButtonItem> ButtonItems = new Dictionary<EHonamiStoryMainButtonFunctionType, HonamiStoryMainButtonItem>();

	private List<IHonamiStoryMainButtonConfig> ButtonConfigs = new List<IHonamiStoryMainButtonConfig>();

	private TimerHandle? TimerHandle;

	private string UiCameraName = string.Empty;

	private int TalkEntityId;

	private bool HasClickedAnyButton;

	private bool IsHideAllUi;

	protected override void OnRegisterComponent()
	{
		int num = 19;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (12, new Action(OnBtnTalk));
		num++;
		span2[num] = (14, new Action<EToggleState>(OnHideToggle));
		BtnBindInfo = list2;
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

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnUiBlendInTimeCameraFinished, (Delegate)new Action<UiCameraHandleData>(OnCameraFinish));
		EventSystem.Instance.Add(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
		EventSystem.Instance.Add<bool>(EEventName.OnHonamiStorySetVisible, OnHonamiStorySetVisible);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnUiBlendInTimeCameraFinished, (Delegate)new Action<UiCameraHandleData>(OnCameraFinish));
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
		EventSystem.Instance.Remove(EEventName.OnHonamiStorySetVisible, (Delegate)new Action<bool>(OnHonamiStorySetVisible));
	}

	protected override void OnBeforeShow()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		UiCameraModel.Instance.DisablePlayerActor();
		if (!HonamiStoryUtil.CheckInMainQuest())
		{
			RefreshTimeText();
			TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
			{
				RefreshTimeText();
			}), (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
		}
		bool flag = CheckIsShowPanel();
		if (flag)
		{
			QuestPanel.Refresh(showSubQuest: false);
			ProfitPanel.Refresh();
		}
		QuestPanel.SetActive(flag);
		ProfitPanel.SetActive(flag);
		RefreshNormalButtonStates();
		ButtonGoItem.RefreshButtonState();
		RefreshTalkButton(isActive: false);
		RefreshPermanentScore();
		IsHideAllUi = false;
		RefreshAllUiState(!IsHideAllUi);
	}

	protected override void OnStart()
	{
		UiViewSequence?.AddSequenceFinishEvent("ShowView", OnShowUiSequenceFinish);
	}

	protected override void OnBeforeHide()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
		ResetHasClickedAnyButton();
	}

	protected override void OnBeforeDestroy()
	{
		foreach (HonamiStoryMainButtonItem value in ButtonItems.Values)
		{
			value.Clear();
		}
		ButtonItems.Clear();
		ButtonConfigs = new List<IHonamiStoryMainButtonConfig>();
	}

	protected override void OnAfterDestroy()
	{
		UiCameraModel.Instance.EnablePlayerActor();
	}

	private void OnActivitySequenceEmitEvent(string param)
	{
		foreach (HonamiStoryMainButtonItem value in ButtonItems.Values)
		{
			if (value.SpecialParamName == param)
			{
				value.SetText();
				value.SetRedDot();
			}
		}
	}

	private void OnHonamiStorySetVisible(bool _)
	{
		RefreshAllUiState(isShow: true);
	}

	private void OnCameraFinish(UiCameraHandleData handleData)
	{
		if (handleData.GetViewName() == EUiViewName.HonamiStoryMainView)
		{
			RefreshTalkButton(isActive: false);
		}
	}

	private void OnShowUiSequenceFinish(string _)
	{
		RefreshSpecialButtonsStates();
	}

	public void RefreshSpecialButtonsStates()
	{
		foreach (HonamiStoryMainButtonItem value in ButtonItems.Values)
		{
			if (value.CheckIsSpecialSet())
			{
				value.SetButtonState();
				UiViewSequence.PlaySequence(value.SpecialSequenceName);
			}
		}
		int lastRecordRevenue = HonamiStoryModel.Instance.LastRecordRevenue;
		int totalRevenue = HonamiStoryModel.Instance.TotalRevenue;
		if (lastRecordRevenue != totalRevenue)
		{
			ProfitPanel.PlayChangeSequence();
		}
	}

	private void RefreshNormalButtonStates()
	{
		foreach (HonamiStoryMainButtonItem value in ButtonItems.Values)
		{
			value.SetButtonState();
			value.SetText();
			value.SetRedDot();
		}
	}

	private void RefreshTimeText()
	{
		HonamiStoryActivityData activityData = HonamiStoryModel.Instance.GetActivityData();
		if (activityData != null)
		{
			bool flag = activityData.CheckIfInLimitTime();
			GetItem(11).SetUIActive(flag && !IsHideAllUi);
			HonamiStoryMainButtonItem value;
			if (!flag && TimerHandle != null)
			{
				TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
				TimerHandle = null;
			}
			else if (ButtonItems.TryGetValue(EHonamiStoryMainButtonFunctionType.LimitTask, out value))
			{
				value.SetText();
				value.SetRedDot();
			}
		}
	}

	private void RefreshTalkButton(bool isActive)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent button = GetButton(12);
		((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		if (!isActive)
		{
			return;
		}
		WorldEntity worldEntity = null;
		List<EntityHandle> outEntities = new List<EntityHandle>();
		CreatureModel.Instance.GetEntitiesWithPbDataId(TalkEntityId, ref outEntities);
		if (outEntities.Count > 0)
		{
			worldEntity = outEntities[0].Entity;
		}
		if (worldEntity == null)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "RefreshTalkButton: entity is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		BaseActorComponent component = ((Entity)worldEntity).GetComponent<BaseActorComponent>();
		if (component != null)
		{
			FVectorDouble actorLocation = component.ActorLocation;
			Vector2D val = new Vector2D();
			if (HudUnitUtils.PositionUtil.ProjectWorldToScreen(actorLocation, val))
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetAnchorOffset(val.ToUeVector2D(false));
			}
		}
	}

	private void RefreshPermanentScore()
	{
		if (ButtonItems.TryGetValue(EHonamiStoryMainButtonFunctionType.ScoreReward, out HonamiStoryMainButtonItem value))
		{
			value.SetButtonState();
			value.SetText();
			value.SetRedDot();
		}
	}

	public void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType)
	{
		if (UiCameraName.Length > 0)
		{
			UiCameraController.Instance.PushCameraHandleByOpenView((EUiViewName)UiCameraName, viewId, operationType);
		}
	}

	public void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType)
	{
		if (UiCameraName.Length > 0)
		{
			UiCameraController.Instance.PopCameraHandleByCloseView((EUiViewName)UiCameraName, nextViewName, closeViewId, operationType);
		}
	}

	private bool CheckCanButtonClick()
	{
		if (HasClickedAnyButton)
		{
			return false;
		}
		return true;
	}

	private void SetHasClickedAnyButton()
	{
		HasClickedAnyButton = true;
	}

	private void ResetHasClickedAnyButton()
	{
		HasClickedAnyButton = false;
	}

	private void ExecuteButtonAction(Action action)
	{
		if (CheckCanButtonClick())
		{
			SetHasClickedAnyButton();
			action();
			ResetHasClickedAnyButton();
		}
	}

	[AsyncStateMachine(typeof(_003CExecuteButtonActionAsync_003Ed__37))]
	private UniTask ExecuteButtonActionAsync(Func<UniTask> action)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteButtonActionAsync_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.action = action;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteButtonActionAsync_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshAllUiState(bool isShow)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(14).SetToggleState((EToggleState)(!isShow), false, false, false);
		GetItem(15).SetUIActive(isShow);
		((ULGUIBehaviour)GetButton(16)).RootUIComp.Get().SetUIActive(isShow);
		bool flag = HonamiStoryUtil.CheckInMainQuest();
		((ULGUIBehaviour)GetButton(18)).RootUIComp.Get().SetUIActive(!flag & isShow);
		QuestPanel.SetActive(CheckIsShowPanel() & isShow);
		ProfitPanel.SetActive(CheckIsShowPanel() & isShow);
		foreach (HonamiStoryMainButtonItem value in ButtonItems.Values)
		{
			if (isShow)
			{
				value.SetButtonState();
			}
			else
			{
				value.SetUiActive(isShow);
			}
		}
		ButtonGoItem.SetUiActive(isShow);
	}

	private bool CheckIsShowPanel()
	{
		return !HonamiStoryUtil.CheckInMainQuest();
	}

	private void OnBtnTalk()
	{
		ScrollingTipsController.Instance.ShowTipsByText("剧情对话");
	}

	private void OnHideToggle(EToggleState toggleState)
	{
		IsHideAllUi = !IsHideAllUi;
		RefreshAllUiState(!IsHideAllUi);
	}

	private void OnBtnTechnology()
	{
		UiManager.Instance.OpenView(EUiViewName.HonamiStoryTechnologyView);
	}

	private void OnBtnPrepare()
	{
		FunctionController.Instance.OpenFunctionRelateView(EFunctionType.HonamiStoryBackpack);
	}

	private void OnBtnShop()
	{
		UiManager.Instance.OpenView(EUiViewName.HonamiStoryShopView);
	}

	private void OnBtnMascotCollect()
	{
		UiManager.Instance.OpenView(EUiViewName.HonamiStoryMascotCollectBookView);
	}

	private void OnBtnItemCollect()
	{
		UiManager.Instance.OpenView(EUiViewName.HonamiStoryItemCollectView);
	}

	private void OnBtnScoreReward()
	{
		UiManager.Instance.OpenView(EUiViewName.HonamiStoryPermanentTaskView);
	}

	private void OnBtnLimitTask()
	{
		UiManager.Instance.OpenView(EUiViewName.HonamiStoryLimitTaskView);
	}

	private bool OnBtnLimitTaskCheckShow()
	{
		return HonamiStoryModel.Instance.GetActivityData()?.CheckIfInLimitTime() ?? false;
	}

	[AsyncStateMachine(typeof(_003COnBtnEnter_003Ed__50))]
	private UniTask OnBtnEnter()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnBtnEnter_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBtnEnter_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnBtnClose()
	{
		CloseMe();
		UiManager.Instance.OpenView(EUiViewName.HonamiStorySmallLoadingView);
	}

	private bool OnBtnMascotCollectRedDot()
	{
		HonamiStoryActivityData activityData = HonamiStoryModel.Instance.GetActivityData();
		if (activityData == null)
		{
			return false;
		}
		if (!activityData.CanMascotCollectGetReward())
		{
			return activityData.CanAreaCollectGetReward();
		}
		return true;
	}

	private bool OnBtnScoreRewardRedDot()
	{
		return HonamiStoryModel.Instance.GetActivityData()?.IsPermanentTaskHasRedDot() ?? false;
	}

	private bool OnBtnLimitTaskRedDot()
	{
		return HonamiStoryModel.Instance.GetActivityData()?.IsLimitTaskHasRedDot() ?? false;
	}

	private bool OnBtnCollectRedDot()
	{
		return HonamiStoryModel.Instance.GetActivityData()?.IsItemCollectionHasRedDot() ?? false;
	}

	private bool OnBtnPrepareRedDot()
	{
		return HonamiStoryModel.Instance.CheckIsNewInInventory();
	}

	private bool OnBtnShopRedDot()
	{
		return HonamiStoryModel.Instance.IsShopHasRedDot();
	}

	private bool OnBtnTechRedDot()
	{
		return HonamiStoryModel.Instance.IsTechHasRedDot();
	}

	private void OnLimitTaskTextCallBack(UUIText? item)
	{
		HonamiStoryActivityData activityData = HonamiStoryModel.Instance.GetActivityData();
		if (activityData != null)
		{
			string text = ActivityModel.Instance.GetRemainTimeText(activityData.EndRewardTime, "{0}") ?? string.Empty;
			if (item != null)
			{
				item.SetText(text, true);
			}
		}
	}

	private void OnScoreRewardTextCallBack(UUIText? item)
	{
		HonamiStoryActivityData activityData = HonamiStoryModel.Instance.GetActivityData();
		if (activityData != null)
		{
			int count = activityData.GetPermanentTaskIdsByState(EActivityTaskState.FinishedAndClaimed).Count;
			int permanentTaskTotalNum = activityData.GetPermanentTaskTotalNum();
			if (item != null)
			{
				item.SetText($"{count}/{permanentTaskTotalNum}", true);
			}
		}
	}

	private void OnPrepareTextCallBack(UUIText? item)
	{
		HonamiStoryBackpackData backPackData = HonamiStoryModel.Instance.GetBackPackData(1);
		if (backPackData != null)
		{
			int capacity = backPackData.GetCapacity();
			int occupy = backPackData.GetOccupy();
			if (backPackData.GetOverflowCapacity() > 0)
			{
				LguiUtil.Instance.SetLocalTextNew(item, "HonamiStory_OverflowCapacity", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { occupy, capacity }));
			}
			else if (item != null)
			{
				item.SetText($"{occupy}/{capacity}", true);
			}
		}
	}

	private void InitButtonShow()
	{
		int num = 11;
		for (int i = 5; i <= num; i++)
		{
			UUIItem item = GetItem(i);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
	}

	private void InitButtonConfigs()
	{
		if (ButtonConfigs.Count <= 0)
		{
			ButtonConfigs = new List<IHonamiStoryMainButtonConfig>
			{
				new HonamiStoryMainButtonConfig
				{
					Type = EHonamiStoryMainButtonFunctionType.Technology,
					ComponentId = EHonamiStoryMainComponent.TechnologyButton,
					FunctionId = EFunctionType.HonamiStoryTechFuncId,
					OnClickCallback = OnBtnTechnology,
					ShowRedDot = OnBtnTechRedDot
				},
				new HonamiStoryMainButtonConfig
				{
					Type = EHonamiStoryMainButtonFunctionType.Prepare,
					ComponentId = EHonamiStoryMainComponent.PrepareButton,
					OnClickCallback = OnBtnPrepare,
					SetTextCallback = OnPrepareTextCallBack,
					ShowRedDot = OnBtnPrepareRedDot,
					SpecialParamName = "Enter",
					SpecialSequenceName = "Acquire"
				},
				new HonamiStoryMainButtonConfig
				{
					Type = EHonamiStoryMainButtonFunctionType.Shop,
					ComponentId = EHonamiStoryMainComponent.ShopButton,
					FunctionId = EFunctionType.HonamiStoryShopFuncId,
					OnClickCallback = OnBtnShop,
					ShowRedDot = OnBtnShopRedDot
				},
				new HonamiStoryMainButtonConfig
				{
					Type = EHonamiStoryMainButtonFunctionType.MascotCollect,
					ComponentId = EHonamiStoryMainComponent.MascotCollectButton,
					FunctionId = EFunctionType.HonamiStoryMascotFuncId,
					OnClickCallback = OnBtnMascotCollect,
					ShowRedDot = OnBtnMascotCollectRedDot
				},
				new HonamiStoryMainButtonConfig
				{
					Type = EHonamiStoryMainButtonFunctionType.ItemCollect,
					ComponentId = EHonamiStoryMainComponent.ItemCollectButton,
					FunctionId = EFunctionType.HonamiStoryItemCollectFuncId,
					OnClickCallback = OnBtnItemCollect,
					ShowRedDot = OnBtnCollectRedDot
				},
				new HonamiStoryMainButtonConfig
				{
					Type = EHonamiStoryMainButtonFunctionType.ScoreReward,
					ComponentId = EHonamiStoryMainComponent.ScoreRewardButton,
					OnClickCallback = OnBtnScoreReward,
					SetTextCallback = OnScoreRewardTextCallBack,
					ShowRedDot = OnBtnScoreRewardRedDot
				},
				new HonamiStoryMainButtonConfig
				{
					Type = EHonamiStoryMainButtonFunctionType.LimitTask,
					ComponentId = EHonamiStoryMainComponent.LimitTaskButton,
					OnClickCallback = OnBtnLimitTask,
					ShowCallback = OnBtnLimitTaskCheckShow,
					SetTextCallback = OnLimitTaskTextCallBack,
					ShowRedDot = OnBtnLimitTaskRedDot
				}
			};
		}
	}

	[AsyncStateMachine(typeof(_003CCreateButtons_003Ed__64))]
	private UniTask CreateButtons()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateButtons_003Ed__64 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateButtons_003Ed__64>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool CheckButtonShow(EHonamiStoryMainButtonFunctionType buttonType)
	{
		bool flag = HonamiStoryUtil.CheckInMainQuest();
		if (flag)
		{
			if (flag)
			{
				return showWhenMainTask.Contains(buttonType);
			}
			return false;
		}
		return true;
	}
}

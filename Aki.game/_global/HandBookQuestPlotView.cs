using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Quest;
using Aki.TDConfigMgr.Quest.Fb;
using Aki.UniverseEditor.Interface.Fbs.Quest;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.FlatBuffers;
using UnrealEngine;

public class HandBookQuestPlotView : UiViewBase
{
	private class EChildType
	{
		public const int TitleItem = 0;

		public const int NodeScrollView = 1;

		public const int ScrollViewItem = 2;

		public const int PlotContent = 3;

		public const int PlotItem = 4;

		public const int LeftBtn = 5;

		public const int RightBtn = 6;

		public const int PlotNameText = 7;

		public const int PlotScrollView = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HandBookQuestPlotView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HandBookQuestPlotView handBookQuestPlotView = _003C_003E4__this;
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
					handBookQuestPlotView.HandBookPlotBaseItem = new HandBootPlotDynamicItem();
					handBookQuestPlotView.PlotListScrollView = new DynamicScrollView<HandBookQuestPlotList, HandBootPlotDynamicItem, HandBookPlotDynamicData>(handBookQuestPlotView.GetUIDynScrollViewComponent(8), handBookQuestPlotView.GetItem(4), handBookQuestPlotView.HandBookPlotBaseItem, handBookQuestPlotView.CreatePlotGrid);
					val2 = handBookQuestPlotView.PlotListScrollView.Init();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__24>(ref val, ref this);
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
				handBookQuestPlotView.HandBookQuestBaseItem = new HandBootQuestDynamicItem();
				handBookQuestPlotView.NodeScrollView = new DynamicScrollView<HandBookQuestPlotItem, HandBootQuestDynamicItem, HandBookQuestDynamicData>(handBookQuestPlotView.GetUIDynScrollViewComponent(1), handBookQuestPlotView.GetItem(2), handBookQuestPlotView.HandBookQuestBaseItem, handBookQuestPlotView.CreateNodeGrid);
				val2 = handBookQuestPlotView.NodeScrollView.Init();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__24>(ref val, ref this);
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

	protected DynamicScrollView<HandBookQuestPlotItem, HandBootQuestDynamicItem, HandBookQuestDynamicData>? NodeScrollView;

	protected DynamicScrollView<HandBookQuestPlotList, HandBootPlotDynamicItem, HandBookPlotDynamicData>? PlotListScrollView;

	private PopupCaptionItem? PopupCaptionItem;

	private HandBootQuestDynamicItem? HandBookQuestBaseItem;

	private HandBootPlotDynamicItem? HandBookPlotBaseItem;

	private List<HandBookPlotDynamicData> HandBookPlotDynamicDataList = new List<HandBookPlotDynamicData>();

	private readonly Dictionary<int, Dictionary<int, int>> OptionChose = new Dictionary<int, Dictionary<int, int>>();

	private int[]? ConfigIdList;

	private int CurrentSelectIndex;

	public int NeedScrollIndex;

	private int JumpToTalkId;

	private bool IsClickNodeItemWaitScroll;

	private CacheLru<int, IPlotHandBookItem>? PlotHandBookFbLruInternal;

	private string SelectNodeText = "";

	private bool IsRefreshingView;

	private string TalkTagString = "";

	private readonly Dictionary<string, List<IPlotHandBookNode>> NodeToTidMap = new Dictionary<string, List<IPlotHandBookNode>>();

	private List<string> NodeTextList = new List<string>();

	private readonly Dictionary<int, int> TalkItemMap = new Dictionary<int, int>();

	private List<int> NavigationFocusData = new List<int>();

	private CacheLru<int, IPlotHandBookItem> PlotHandBookFbLru => PlotHandBookFbLruInternal ?? (PlotHandBookFbLruInternal = new CacheLru<int, IPlotHandBookItem>(50, (Func<int, IPlotHandBookItem>)LoadPlotHandBookFromFb));

	private IPlotHandBookItem? LoadPlotHandBookFromFb(int questId)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		ByteBuffer val = FbFileLoader.LoadBytes($"{UBlueprintPathsLibrary.ProjectContentDir()}Aki/Config/UniverseEditorConfig/PlotHandBooks/{questId}.bytes");
		if (val == null)
		{
			return null;
		}
		return IPlotHandBookItem.Create(IPlotHandBookItem.Create((Nullable)IPlotHandBookItem.GetRootAsIPlotHandBookItem(val)));
	}

	public HandBookQuestPlotView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIDynScrollViewComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIText)),
			(8, typeof(UUIDynScrollViewComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(5, new Action(OnClickLeftBtn)),
			(6, new Action(OnClickRightBtn))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__24))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		TalkTagString = ConfigMultiTextLang.GetLocalTextNew("ColonTag", (string)null) ?? "";
		TalkTagString += " ";
		PopupCaptionItem = new PopupCaptionItem(GetItem(0));
		PopupCaptionItem.SetCloseCallBack(OnBtnCloseClick);
		PopupCaptionItem.SetHelpBtnActive(state: false);
		HandBookQuestViewOpenParam handBookQuestViewOpenParam = OpenParam as HandBookQuestViewOpenParam;
		ConfigIdList = handBookQuestViewOpenParam.ConfigIdList;
		CurrentSelectIndex = handBookQuestViewOpenParam.Index;
		RefreshView();
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Emit(EEventName.OnPhotoSelect, ConfigIdList[CurrentSelectIndex]);
		HandBookQuestPlotTalkAudioUtil.ClearCurPlayAudio();
	}

	private void RefreshView()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		int num = ConfigIdList?.Length ?? 0;
		if (CurrentSelectIndex >= num || CurrentSelectIndex < 0)
		{
			Log.Instance.Error((ELogModule)186, (ELogAuthor)5, "HandBookPlot_剧情图鉴选择任务出错", new ReadOnlySpan<(string, object)>(("index:", (object)CurrentSelectIndex)));
			return;
		}
		UUIButtonComponent? button = GetButton(5);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(CurrentSelectIndex > 0);
		}
		UUIButtonComponent? button2 = GetButton(6);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(CurrentSelectIndex + 1 < num);
		}
		int id = ConfigIdList[CurrentSelectIndex];
		Nullable plotHandBookConfig = HandBookConfig.Instance.GetPlotHandBookConfig(id);
		if (!plotHandBookConfig.HasValue)
		{
			return;
		}
		HandBookModel instance = HandBookModel.Instance;
		PhotographHandBook value = plotHandBookConfig.Value;
		HandBookEntry handBookInfo = instance.GetHandBookInfo((EHandBookTabType)value.Type, id);
		PlotType val;
		if (handBookInfo == null || !handBookInfo.IsRead)
		{
			value = plotHandBookConfig.Value;
			int type = value.Type;
			Nullable plotTypeConfig = HandBookConfig.Instance.GetPlotTypeConfig(type);
			int? num2;
			if (!plotTypeConfig.HasValue)
			{
				num2 = null;
			}
			else
			{
				val = plotTypeConfig.GetValueOrDefault();
				num2 = val.Type;
			}
			int? num3 = num2;
			HandBookController.Instance.SendIllustratedReadRequest((EHandBookTabType)num3.Value, id);
		}
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text = GetText(7);
		value = plotHandBookConfig.Value;
		instance2.SetLocalTextNew(text, value.Descrtption);
		QuestNewModel instance3 = QuestNewModel.Instance;
		value = plotHandBookConfig.Value;
		IQuest questConfig = instance3.GetQuestConfig(value.QuestId);
		string title = ((!string.IsNullOrEmpty((questConfig != null) ? questConfig.TidName : null)) ? PublicUtil.Instance.GetConfigTextByKey(questConfig.TidName) : "");
		PopupCaptionItem.SetTitle(title);
		HandBookConfig instance4 = HandBookConfig.Instance;
		value = plotHandBookConfig.Value;
		Nullable plotTypeConfig2 = instance4.GetPlotTypeConfig(value.Type);
		HandBookConfig instance5 = HandBookConfig.Instance;
		val = plotTypeConfig2.Value;
		Nullable questTab = instance5.GetQuestTab(val.Type);
		PopupCaptionItem? popupCaptionItem = PopupCaptionItem;
		HandBookQuestTab value2 = questTab.Value;
		popupCaptionItem.SetTitleIcon(value2.Icon);
		List<IPlotHandBookNode> list = new List<IPlotHandBookNode>();
		value = plotHandBookConfig.Value;
		int[] array = value.ShowQuestList();
		foreach (int num4 in array)
		{
			IPlotHandBookItem val2 = PlotHandBookFbLru.Get(num4);
			if (val2 == null)
			{
				Log.Instance.Error((ELogModule)186, (ELogAuthor)5, "HandBookPlot_剧情图鉴获取任务对应剧情配置出错", new ReadOnlySpan<(string, object)>(("questId:", (object)num4)));
				return;
			}
			if (val2.Nodes != null)
			{
				list.AddRange(val2.Nodes);
			}
		}
		NodeToTidMap.Clear();
		NodeTextList = new List<string>();
		string text2 = "";
		foreach (IPlotHandBookNode item in list)
		{
			string text3 = (item.IsHideUi ? "" : item.TidTip);
			List<IPlotHandBookNode> value6;
			if (text3 == "")
			{
				if (text2 == "")
				{
					string text4 = ((questConfig != null) ? questConfig.TidName : null) ?? "";
					if (!NodeToTidMap.TryGetValue(text4, out List<IPlotHandBookNode> value3))
					{
						value3 = new List<IPlotHandBookNode>();
						value3.Add(item);
						text2 = text4;
						NodeToTidMap[text4] = value3;
						continue;
					}
				}
				if (NodeToTidMap.TryGetValue(text2, out List<IPlotHandBookNode> value4))
				{
					value4.Add(item);
				}
			}
			else if (text2 != "" && text3 != "" && PublicUtil.Instance.GetConfigTextByKey(text2) == PublicUtil.Instance.GetConfigTextByKey(text3))
			{
				if (NodeToTidMap.TryGetValue(text2, out List<IPlotHandBookNode> value5))
				{
					value5.Add(item);
				}
			}
			else if (!NodeToTidMap.TryGetValue(text3, out value6))
			{
				value6 = new List<IPlotHandBookNode>();
				value6.Add(item);
				text2 = text3;
				NodeToTidMap[text3] = value6;
			}
			else
			{
				value6.Add(item);
			}
		}
		List<HandBookQuestDynamicData> list2 = new List<HandBookQuestDynamicData>();
		foreach (string key in NodeToTidMap.Keys)
		{
			HandBookQuestDynamicData handBookQuestDynamicData = new HandBookQuestDynamicData();
			handBookQuestDynamicData.TidText = key;
			list2.Add(handBookQuestDynamicData);
			NodeTextList.Add(key);
		}
		NodeScrollView.RefreshByData(list2.ToArray());
		string tidText = list2[0].TidText;
		RefreshByTidText(keepPosition: false, tidText);
	}

	private HandBookQuestPlotItem CreateNodeGrid(HandBookQuestDynamicData data, UUIItem uiItem, int index)
	{
		HandBookQuestPlotItem handBookQuestPlotItem = new HandBookQuestPlotItem();
		handBookQuestPlotItem.BindClickCallback(OnClickNodeItem);
		handBookQuestPlotItem.BindIsSelectFunction(IsNodeSelect);
		return handBookQuestPlotItem;
	}

	private HandBookQuestPlotList CreatePlotGrid(HandBookPlotDynamicData data, UUIItem uiItem, int index)
	{
		HandBookQuestPlotList handBookQuestPlotList = new HandBookQuestPlotList();
		handBookQuestPlotList.BindClickOptionToggleBack(OnClickOption);
		handBookQuestPlotList.BindOnRefreshNode(OnNodeSelectRefresh);
		return handBookQuestPlotList;
	}

	private void OnBtnCloseClick()
	{
		CloseMe();
	}

	private void OnClickNodeItem(string tidText, UUIExtendToggle? toggle = null)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (IsClickNodeItemWaitScroll)
		{
			return;
		}
		int index = 0;
		int count = HandBookPlotDynamicDataList.Count;
		for (int i = 0; i < count; i++)
		{
			if (HandBookPlotDynamicDataList[i].NodeText == tidText)
			{
				index = i;
			}
		}
		OnNodeSelectRefresh(tidText);
		IsClickNodeItemWaitScroll = true;
		if (Info.Instance.IsInGamepad())
		{
			PlotListScrollView?.ScrollToItemIndexByOffset(index);
		}
		else
		{
			PlotListScrollView?.ScrollToItemIndex(index);
		}
		PlotListScrollView?.BindLateUpdate((float deltaTime) =>
		{
			IsClickNodeItemWaitScroll = false;
			PlotListScrollView?.UnBindLateUpdate();
		});
	}

	private void RefreshByTidText(bool keepPosition = true, string? tidText = null)
	{
		HandBookPlotDynamicDataList = new List<HandBookPlotDynamicData>();
		HandlePlotList();
		PlotListScrollView?.RefreshByData(HandBookPlotDynamicDataList.ToArray(), keepPosition);
		IsRefreshingView = true;
		PlotListScrollView?.BindLateUpdate((float deltaTime) =>
		{
			IsRefreshingView = false;
			if (!string.IsNullOrEmpty(tidText))
			{
				OnNodeSelectRefresh(tidText);
			}
			LateUpdate();
		});
	}

	private void HandlePlotList()
	{
		int num = 0;
		foreach (KeyValuePair<string, List<IPlotHandBookNode>> item2 in NodeToTidMap)
		{
			string key = item2.Key;
			List<IPlotHandBookNode> value = item2.Value;
			HandBookPlotDynamicData item = new HandBookPlotDynamicData
			{
				NodeText = key,
				BelongToNode = key
			};
			HandBookPlotDynamicDataList.Add(item);
			foreach (IPlotHandBookNode item3 in value)
			{
				if (!string.IsNullOrEmpty(((IFlowIndex)item3.Flow).FlowListName))
				{
					List<ActionInfo> flowStateActions = FlowConfig.Instance.GetFlowStateActions(((IFlowIndex)item3.Flow).FlowListName, ((IFlowIndex)item3.Flow).FlowId, item3.Flow.StateId);
					if (flowStateActions != null)
					{
						bool flowStateUseConditionalText = FlowConfig.Instance.GetFlowStateUseConditionalText(((IFlowIndex)item3.Flow).FlowListName, ((IFlowIndex)item3.Flow).FlowId, item3.Flow.StateId);
						HandlePlotActions(flowStateActions, num++, key, flowStateUseConditionalText);
					}
				}
			}
		}
	}

	private void HandlePlotActions(List<ActionInfo> plotActions, int flowIndex, string tidText, bool useConditionalText)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Invalid comparison between Unknown and I4
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Invalid comparison between Unknown and I4
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Invalid comparison between Unknown and I4
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		JumpToTalkId = 0;
		foreach (ActionInfo plotAction in plotActions)
		{
			if ((int)plotAction.Name == 57 || (int)plotAction.Name != 87)
			{
				continue;
			}
			List<ITalkItem> talkItems = ((ShowTalk)plotAction.Params).TalkItems;
			int num = 0;
			TalkItemMap.Clear();
			foreach (ITalkItem item in talkItems)
			{
				TalkItemMap[item.Id] = num++;
				if (JumpToTalkId < 0)
				{
					return;
				}
				if (JumpToTalkId != 0)
				{
					int? num2 = null;
					if (TalkItemMap.TryGetValue(JumpToTalkId, out var value))
					{
						num2 = value;
					}
					int num3 = TalkItemMap[item.Id];
					if (!num2.HasValue || num2 > num3)
					{
						continue;
					}
				}
				if ((int)item.Type.GetValueOrDefault() == 4)
				{
					continue;
				}
				if ((int)item.Type.GetValueOrDefault() == 5)
				{
					if (item.Actions != null && HandleChildAction(item.Actions, item.Id))
					{
						return;
					}
					continue;
				}
				JumpToTalkId = 0;
				if (((item.WhoId.HasValue && item.WhoId != 0) || !string.IsNullOrEmpty(item.TidTalk)) && (int)item.Type.GetValueOrDefault() != 1)
				{
					HandBookPlotDynamicData handBookPlotDynamicData = new HandBookPlotDynamicData();
					handBookPlotDynamicData.BelongToNode = tidText;
					Nullable val = (item.WhoId.HasValue ? ConfigSpeakerById.GetConfig(item.WhoId.Value, true) : ((Nullable)null));
					string text = "";
					if (val.HasValue)
					{
						PublicUtil instance = PublicUtil.Instance;
						Speaker value2 = val.Value;
						text = instance.GetConfigTextByTable(ETableText.SpeakerName, value2.Id) ?? "";
					}
					text = PublicUtil.Instance.ReplaceFixedText(text, useConditionalText);
					if (text != " " && text != "")
					{
						text += TalkTagString;
					}
					handBookPlotDynamicData.TalkOwnerName = text;
					if (item.PlayVoice.HasValue && item.PlayVoice.Value)
					{
						Nullable config = ConfigPlotAudioById.GetConfig(item.TidTalk, true);
						handBookPlotDynamicData.PlotAudio = config;
					}
					string flowConfigLocalText = PublicUtil.Instance.GetFlowConfigLocalText(item.TidTalk);
					handBookPlotDynamicData.TalkText = flowConfigLocalText;
					handBookPlotDynamicData.PlotId = flowIndex;
					handBookPlotDynamicData.TalkItemId = item.Id;
					HandBookPlotDynamicDataList.Add(handBookPlotDynamicData);
				}
				if (item.Options != null && item.Options.Count > 0)
				{
					int num4 = 0;
					if (OptionChose.TryGetValue(flowIndex, out Dictionary<int, int> value3) && value3.TryGetValue(item.Id, out var value4))
					{
						num4 = value4;
					}
					ITalkOption val2 = item.Options[num4];
					HandleChildAction(val2.Actions, item.Id);
					HandleOptions(item.Options, num4, tidText, flowIndex, item.Id);
				}
				if (item.Actions != null && HandleChildAction(item.Actions, item.Id))
				{
					return;
				}
			}
		}
	}

	private bool HandleChildAction(List<ActionInfo>? actions, int talkItemId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (actions == null)
		{
			return false;
		}
		foreach (ActionInfo action in actions)
		{
			if ((int)action.Name == 33 || (int)action.Name == 32)
			{
				return true;
			}
			if ((int)action.Name == 39)
			{
				int talkId = ((JumpTalk)action.Params).TalkId;
				int? num = null;
				if (TalkItemMap.TryGetValue(talkId, out var value))
				{
					num = value;
				}
				int num2 = TalkItemMap[talkItemId];
				if (num.HasValue && num.Value <= num2)
				{
					JumpToTalkId = -1;
					break;
				}
				JumpToTalkId = talkId;
			}
		}
		return false;
	}

	private void HandleOptions(List<ITalkOption> options, int choseIndex, string tidText, int flowIndex, int talkItemId)
	{
		HandBookPlotDynamicData handBookPlotDynamicData = new HandBookPlotDynamicData();
		handBookPlotDynamicData.BelongToNode = tidText;
		handBookPlotDynamicData.OptionTalker = true;
		HandBookPlotDynamicDataList.Add(handBookPlotDynamicData);
		for (int i = 0; i < options.Count; i++)
		{
			ITalkOption talkOption = options[i];
			HandBookPlotDynamicData handBookPlotDynamicData2 = new HandBookPlotDynamicData();
			handBookPlotDynamicData2.BelongToNode = tidText;
			handBookPlotDynamicData2.OptionIndex = i;
			handBookPlotDynamicData2.TalkOption = talkOption;
			handBookPlotDynamicData2.IsChoseOption = choseIndex == i;
			handBookPlotDynamicData2.PlotId = flowIndex;
			handBookPlotDynamicData2.TalkItemId = talkItemId;
			HandBookPlotDynamicDataList.Add(handBookPlotDynamicData2);
		}
	}

	private void LateUpdate()
	{
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		if (NavigationFocusData.Count > 0)
		{
			HandBookQuestPlotList[] array = PlotListScrollView?.GetScrollItemItems();
			if (array == null)
			{
				return;
			}
			HandBookQuestPlotList[] array2 = array;
			foreach (HandBookQuestPlotList data in array2)
			{
				if (data.OptionData?.TalkOption != null && data.OptionData?.PlotId == NavigationFocusData[0] && data.OptionData?.TalkItemId == NavigationFocusData[1] && data.OptionData?.OptionIndex == NavigationFocusData[2])
				{
					TimerSystem.Instance.Next((TTimerAction)((float _) =>
					{
						UiNavigationNewController.Instance.SetNavigationFocusForView(((ULGUIBehaviour)data.GetOptionToggle()).GetRootComponent());
					}), (Stat)null, (string)null);
					NavigationFocusData = new List<int>();
					break;
				}
			}
		}
		else
		{
			PlotListScrollView?.UnBindLateUpdate();
		}
	}

	private void OnClickOption(int plotId, int talkItemId, int optionIndex, UUIExtendToggle toggle)
	{
		if (!OptionChose.TryGetValue(plotId, out Dictionary<int, int> value))
		{
			value = new Dictionary<int, int>();
			value[talkItemId] = optionIndex;
		}
		else
		{
			value[talkItemId] = optionIndex;
		}
		OptionChose[plotId] = value;
		NavigationFocusData = new List<int> { plotId, talkItemId, optionIndex };
		NeedScrollIndex = PlotListScrollView?.GetDisplayGridStartIndex() ?? 0;
		RefreshByTidText();
		HandBookQuestPlotTalkAudioUtil.ClearCurPlayAudio();
	}

	private void OnClickLeftBtn()
	{
		HandBookQuestPlotTalkAudioUtil.ClearCurPlayAudio();
		CurrentSelectIndex--;
		OptionChose.Clear();
		RefreshView();
	}

	private void OnClickRightBtn()
	{
		HandBookQuestPlotTalkAudioUtil.ClearCurPlayAudio();
		CurrentSelectIndex++;
		OptionChose.Clear();
		RefreshView();
	}

	private void OnNodeSelectRefresh(string tidText)
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		if (IsClickNodeItemWaitScroll || SelectNodeText == tidText || IsRefreshingView)
		{
			return;
		}
		SelectNodeText = tidText;
		HandBookQuestPlotItem[] scrollItemItems = NodeScrollView.GetScrollItemItems();
		bool flag = false;
		HandBookQuestPlotItem[] array = scrollItemItems;
		foreach (HandBookQuestPlotItem handBookQuestPlotItem in array)
		{
			if (handBookQuestPlotItem?.GetTidText() == tidText)
			{
				handBookQuestPlotItem.SetToggleState((EToggleState)1);
				UiNavigationNewController.Instance.SetNavigationFocusForViewSameGroup(((ULGUIBehaviour)handBookQuestPlotItem.GetToggleItem()).GetRootComponent());
				flag = true;
			}
			else
			{
				handBookQuestPlotItem.SetToggleState((EToggleState)0);
			}
		}
		if (flag)
		{
			return;
		}
		int num = 0;
		using (Dictionary<string, List<IPlotHandBookNode>>.KeyCollection.Enumerator enumerator = NodeToTidMap.Keys.GetEnumerator())
		{
			while (enumerator.MoveNext() && !(enumerator.Current == tidText))
			{
				num++;
			}
		}
		DynamicScrollView<HandBookQuestPlotItem, HandBootQuestDynamicItem, HandBookQuestDynamicData>? nodeScrollView = NodeScrollView;
		if (nodeScrollView != null)
		{
			UniTaskExtensions.ContinueWith(nodeScrollView.ScrollToItemIndex(num), (Action)(() =>
			{
				NodeScrollView?.GetScrollItemFromIndex(0)?.SetToggleState((EToggleState)1);
			}));
		}
	}

	private bool IsNodeSelect(string tidText)
	{
		return SelectNodeText == tidText;
	}
}

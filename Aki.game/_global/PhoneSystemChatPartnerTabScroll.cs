using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.PhoneMessage;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhoneSystemChatPartnerTabScroll
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnsureChildBuiltForPartnerAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnsureChildBuiltForPartnerAsync_003Ed__31>(ref val2, ref this);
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

	private readonly MultiTemplateScrollView ScrollView;

	private List<ChatPartnerTabItemData> PartnerDataList = new List<ChatPartnerTabItemData>();

	private List<IMultiTemplateGridData> DataList = new List<IMultiTemplateGridData>();

	private readonly Dictionary<int, int> PartnerIndexMap = new Dictionary<int, int>();

	private readonly Dictionary<int, int> ShortMsgIndexMap = new Dictionary<int, int>();

	private int ExpandedPartnerId;

	private int SelectedPartnerId;

	private int SelectedShortMsgId;

	private Action<int>? OnPartnerClick;

	private Action<int, TogChatTalkItem>? OnChatItemClick;

	public PhoneSystemChatPartnerTabScroll(UUIMultiTemplateScrollViewComponent scrollViewComponent)
	{
		ScrollView = new MultiTemplateScrollView(scrollViewComponent);
	}

	public void SetOnPartnerClick(Action<int> callback)
	{
		OnPartnerClick = callback;
	}

	public void SetOnChatItemClick(Action<int, TogChatTalkItem> callback)
	{
		OnChatItemClick = callback;
	}

	public void RefreshByData(List<ChatPartnerTabItemData> dataList, int scrollToPartnerId = 0)
	{
		PartnerDataList = dataList;
		if (ExpandedPartnerId != 0 && !ContainsPartner(ExpandedPartnerId))
		{
			ExpandedPartnerId = 0;
		}
		RebuildAndRefresh(scrollToPartnerId);
	}

	private bool ContainsPartner(int partnerId)
	{
		for (int i = 0; i < PartnerDataList.Count; i++)
		{
			if (PartnerDataList[i].ChatPartnerId == partnerId)
			{
				return true;
			}
		}
		return false;
	}

	private void RebuildAndRefresh(int scrollToPartnerId = 0)
	{
		DataList = new List<IMultiTemplateGridData>();
		PartnerIndexMap.Clear();
		ShortMsgIndexMap.Clear();
		for (int i = 0; i < PartnerDataList.Count; i++)
		{
			ChatPartnerTabItemData chatPartnerTabItemData = PartnerDataList[i];
			int chatPartnerId = chatPartnerTabItemData.ChatPartnerId;
			chatPartnerTabItemData.OnClickPartner = OnPartnerClick;
			chatPartnerTabItemData.IsExpandedProvider = IsPartnerExpanded;
			chatPartnerTabItemData.IsSelectedPartnerProvider = IsPartnerSelected;
			chatPartnerTabItemData.SelectedShortMsgIdProvider = GetSelectedShortMsgId;
			PartnerIndexMap[chatPartnerId] = DataList.Count;
			DataList.Add(new ChatPartnerMultiTemplateData
			{
				Data = chatPartnerTabItemData
			});
			if (chatPartnerId == ExpandedPartnerId)
			{
				AppendMessageGrids(chatPartnerId);
			}
		}
		MultiTemplateScrollViewRefreshContext multiTemplateScrollViewRefreshContext = new MultiTemplateScrollViewRefreshContext(DataList);
		if (scrollToPartnerId != 0 && PartnerIndexMap.TryGetValue(scrollToPartnerId, out var value))
		{
			multiTemplateScrollViewRefreshContext.ScrollToGridIndex = value;
		}
		ScrollView.RefreshByData(multiTemplateScrollViewRefreshContext);
	}

	private void AppendMessageGrids(int partnerId)
	{
		List<PhoneMsgShortMsgData> allPhoneMsgShortMsgDataByChatPartnerId = PhoneMsgModel.Instance.GetAllPhoneMsgShortMsgDataByChatPartnerId(partnerId);
		if (allPhoneMsgShortMsgDataByChatPartnerId == null)
		{
			return;
		}
		int count = allPhoneMsgShortMsgDataByChatPartnerId.Count;
		for (int i = 0; i < count; i++)
		{
			PhoneMsgShortMsgData phoneMsgShortMsgData = allPhoneMsgShortMsgDataByChatPartnerId[i];
			if (PhoneMsgModel.Instance.IsThisMessageCanShow(phoneMsgShortMsgData.ShortMsgId))
			{
				ChatTalkTabItemData chatTalkTabItemData = new ChatTalkTabItemData(phoneMsgShortMsgData);
				chatTalkTabItemData.OnClickChatItem = OnChatItemClick;
				chatTalkTabItemData.IsSelectedProvider = IsShortMsgSelected;
				ShortMsgIndexMap[phoneMsgShortMsgData.ShortMsgId] = DataList.Count;
				DataList.Add(new ChatTalkMultiTemplateData
				{
					Data = chatTalkTabItemData
				});
			}
		}
	}

	private bool IsPartnerExpanded(int partnerId)
	{
		return ExpandedPartnerId == partnerId;
	}

	private bool IsPartnerSelected(int partnerId)
	{
		return SelectedPartnerId == partnerId;
	}

	private bool IsShortMsgSelected(int shortMsgId)
	{
		return SelectedShortMsgId == shortMsgId;
	}

	private int GetSelectedShortMsgId()
	{
		return SelectedShortMsgId;
	}

	public int GetDataCount()
	{
		return DataList.Count;
	}

	public int GetGridIndexByPartnerId(int partnerId)
	{
		if (!PartnerIndexMap.TryGetValue(partnerId, out var value))
		{
			return -1;
		}
		return value;
	}

	public int GetGridIndexByShortMsgId(int shortMsgId)
	{
		if (!ShortMsgIndexMap.TryGetValue(shortMsgId, out var value))
		{
			return -1;
		}
		return value;
	}

	public int GetPartnerIdByComponent(UUISelectableComponent component)
	{
		if (component == null)
		{
			return 0;
		}
		int gridIndexByChildComponent = ScrollView.ScrollView.GetGridIndexByChildComponent(component);
		if (gridIndexByChildComponent < 0)
		{
			return 0;
		}
		foreach (KeyValuePair<int, int> item in PartnerIndexMap)
		{
			if (item.Value == gridIndexByChildComponent)
			{
				return item.Key;
			}
		}
		return 0;
	}

	public TogChatPartner? GetProxyByPartnerId(int partnerId)
	{
		int gridIndexByPartnerId = GetGridIndexByPartnerId(partnerId);
		if (gridIndexByPartnerId < 0)
		{
			return null;
		}
		return ScrollView.GetProxyByGridIndex(gridIndexByPartnerId) as TogChatPartner;
	}

	public TogChatTalkItem? GetChatItemProxyByShortMsgId(int shortMsgId)
	{
		int gridIndexByShortMsgId = GetGridIndexByShortMsgId(shortMsgId);
		if (gridIndexByShortMsgId < 0)
		{
			return null;
		}
		return ScrollView.GetProxyByGridIndex(gridIndexByShortMsgId) as TogChatTalkItem;
	}

	public void SetSelectedShortMsgId(int shortMsgId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		SelectedShortMsgId = shortMsgId;
		Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(shortMsgId);
		if (phoneMsgConfig.HasValue)
		{
			ShortMessage value = phoneMsgConfig.Value;
			SelectedPartnerId = value.WhichChat;
		}
	}

	public void SelectPartner(int partnerId)
	{
		ExpandedPartnerId = partnerId;
		SelectedPartnerId = partnerId;
		RebuildAndRefresh();
		RelocateNavigationFocusToPartner(partnerId);
	}

	public void DeselectPartner()
	{
		int expandedPartnerId = ExpandedPartnerId;
		ExpandedPartnerId = 0;
		SelectedPartnerId = 0;
		RebuildAndRefresh();
		if (expandedPartnerId != 0)
		{
			RelocateNavigationFocusToPartner(expandedPartnerId);
		}
	}

	private void RelocateNavigationFocusToPartner(int partnerId)
	{
		int gridIndexByPartnerId = GetGridIndexByPartnerId(partnerId);
		if (gridIndexByPartnerId < 0)
		{
			return;
		}
		UUISelectableComponent navigationComponentByGridIndex = ScrollView.ScrollView.GetNavigationComponentByGridIndex(gridIndexByPartnerId);
		if (navigationComponentByGridIndex != null && ((UnrealObject)navigationComponentByGridIndex).IsValid())
		{
			UUIItem rootComponent = ((ULGUIBehaviour)navigationComponentByGridIndex).GetRootComponent();
			if (rootComponent != null && ((UnrealObject)rootComponent).IsValid())
			{
				UiNavigationNewController.Instance.SetNavigationFocusForView(rootComponent, checkDirty: true);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CEnsureChildBuiltForPartnerAsync_003Ed__31))]
	public UniTask EnsureChildBuiltForPartnerAsync(int partnerId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CEnsureChildBuiltForPartnerAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnsureChildBuiltForPartnerAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ScrollToPartner(int partnerId)
	{
		int gridIndexByPartnerId = GetGridIndexByPartnerId(partnerId);
		if (gridIndexByPartnerId >= 0)
		{
			ScrollView.ScrollView.ScrollToGridIndexLater(gridIndexByPartnerId, true);
		}
	}

	public void TryScrollToPartner(int partnerId)
	{
		int gridIndexByPartnerId = GetGridIndexByPartnerId(partnerId);
		if (gridIndexByPartnerId >= 0)
		{
			ScrollView.ScrollView.TryScrollToGridIndex(gridIndexByPartnerId, true);
		}
	}

	public bool IsPartnerDisplaying(int partnerId)
	{
		int gridIndexByPartnerId = GetGridIndexByPartnerId(partnerId);
		if (gridIndexByPartnerId < 0)
		{
			return false;
		}
		return ScrollView.IsGridDisplaying(gridIndexByPartnerId);
	}

	public void RefreshPartnerChatText(int partnerId, int shortMsgId, EGetLastChatTextType type)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		TogChatTalkItem chatItemProxyByShortMsgId = GetChatItemProxyByShortMsgId(shortMsgId);
		if (chatItemProxyByShortMsgId != null)
		{
			chatItemProxyByShortMsgId.ShortMsgId = shortMsgId;
			UniTaskExtensions.Forget(chatItemProxyByShortMsgId.RefreshShowChatText(type));
		}
	}

	public void SetAllDisplayingBlackMark(bool isEnable)
	{
		int startDisplayGridIndex = ScrollView.ScrollView.GetStartDisplayGridIndex();
		int endDisplayGridIndex = ScrollView.ScrollView.GetEndDisplayGridIndex();
		if (startDisplayGridIndex < 0 || endDisplayGridIndex < 0)
		{
			return;
		}
		for (int i = startDisplayGridIndex; i <= endDisplayGridIndex; i++)
		{
			if (i >= 0 && i < DataList.Count)
			{
				ISyncGridProxy proxyByGridIndex = ScrollView.GetProxyByGridIndex(i);
				if (proxyByGridIndex is TogChatPartner togChatPartner)
				{
					togChatPartner.SetChangeAlpha(isEnable);
				}
				else if (proxyByGridIndex is TogChatTalkItem togChatTalkItem)
				{
					togChatTalkItem.SetChangeAlpha(isEnable);
				}
			}
		}
	}
}

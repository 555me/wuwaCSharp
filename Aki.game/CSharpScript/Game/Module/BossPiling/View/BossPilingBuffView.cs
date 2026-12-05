using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.BossPiling.View.Item;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BossPiling.View;

public class BossPilingBuffView(UiViewInfo info) : UiViewBase(info)
{
	private enum EDefine
	{
		CaptionItem,
		MultiSvList,
		PanelListTitle,
		PanelItem,
		DetailItem,
		PanelNone,
		PanelContent
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BossPilingBuffView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BossPilingBuffView bossPilingBuffView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					bossPilingBuffView.CaptionItem = new PopupCaptionItem(bossPilingBuffView.GetItem(0));
					bossPilingBuffView.CaptionItem.SetCloseCallBack(bossPilingBuffView.OnClickedClose);
					bossPilingBuffView.CaptionItem.SetHelpBtnActive(state: false);
					bossPilingBuffView.DetailPanel = new BossPilingBuffTipsPanel();
					UniTask val = bossPilingBuffView.DetailPanel.CreateThenShowByActorAsync(((UActorComponent)bossPilingBuffView.GetItem(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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
				bossPilingBuffView.MultiScroll = new MultiTemplateScrollView(bossPilingBuffView.GetMultiTemplateScrollViewComponent(1));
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

	protected BossPilingBuffViewInfo DataInfo;

	protected PopupCaptionItem CaptionItem;

	protected BossPilingBuffTipsPanel DetailPanel;

	protected MultiTemplateScrollView MultiScroll;

	protected int CurSelect = -1;

	protected BossPilingBuffCountInfo CurInfo;

	protected LevelSequencePlayer LevelSequence;

	private List<IMultiTemplateGridData> ScrollDataList = new List<IMultiTemplateGridData>();

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIMultiTemplateScrollViewComponent));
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
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		LevelSequence = new LevelSequencePlayer(GetRootItem());
		DataInfo = OpenParam as BossPilingBuffViewInfo;
		Dictionary<int, List<BossPilingBuffCountInfo>> buffList = BossPilingModel.Instance.GetBuffList(DataInfo.LevelId, DataInfo.InGame);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(buffList.Count == 0);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(buffList.Count > 0);
		}
		DetailPanel.SetUiActive(buffList.Count > 0);
		if (buffList.Count != 0)
		{
			InitScrollDataList(buffList);
			MultiTemplateScrollViewRefreshContext multiTemplateScrollViewRefreshContext = new MultiTemplateScrollViewRefreshContext(ScrollDataList);
			multiTemplateScrollViewRefreshContext.ScrollToGridIndex = 0;
			MultiScroll.RefreshByData(multiTemplateScrollViewRefreshContext);
			RefreshTips();
		}
	}

	protected void InitScrollDataList(Dictionary<int, List<BossPilingBuffCountInfo>> buffMap)
	{
		foreach (var (data, list2) in buffMap)
		{
			BossPilingBuffTitleItemData item = new BossPilingBuffTitleItemData(data);
			ScrollDataList.Add(item);
			foreach (BossPilingBuffCountInfo item2 in list2)
			{
				if (CurSelect == -1)
				{
					CurSelect = item2.BuffId;
					CurInfo = item2;
				}
				BossPilingBuffItemData bossPilingBuffItemData = new BossPilingBuffItemData(item2);
				bossPilingBuffItemData.OnToggleClicked = OnToggleClicked;
				bossPilingBuffItemData.IsSelectedCb = IsSelectedCb;
				ScrollDataList.Add(bossPilingBuffItemData);
			}
		}
	}

	protected void RefreshTips()
	{
		LevelSequence.PlayOrReplaySequenceByName("Switch");
		DetailPanel.Refresh(CurInfo);
	}

	private void OnToggleClicked(BossPilingBuffCountInfo buffInfo)
	{
		CurSelect = buffInfo.BuffId;
		CurInfo = buffInfo;
		RefreshTips();
		for (int i = 0; i < ScrollDataList.Count; i++)
		{
			MultiScroll.RefreshProxyDirectly(i);
		}
	}

	private bool IsSelectedCb(int buffId)
	{
		return buffId == CurSelect;
	}

	private void OnClickedClose()
	{
		CloseMe();
	}
}

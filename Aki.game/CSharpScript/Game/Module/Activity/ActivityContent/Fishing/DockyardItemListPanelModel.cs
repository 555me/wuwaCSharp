using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public abstract class DockyardItemListPanelModel
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDragClickAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardItemBlockOriginalData data;

		public DockyardItemListPanelModel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardItemListPanelModel dockyardItemListPanelModel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0090;
				}
				bool flag;
				if (data.IncId != dockyardItemListPanelModel.InSelectedBlockId)
				{
					flag = true;
					if (dockyardItemListPanelModel.BackpackPanelModel != null)
					{
						val = dockyardItemListPanelModel.BackpackPanelModel.TrySetSelectedItemBlockConfirm().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDragClickAsync_003Ed__24>(ref val, ref this);
							return;
						}
						goto IL_0090;
					}
					goto IL_0098;
				}
				goto end_IL_000e;
				IL_0098:
				if (!flag)
				{
					dockyardItemListPanelModel.Panel.RefreshListItemStateByIncId(data.IncId);
				}
				else
				{
					dockyardItemListPanelModel.InSelectedBlockId = data.IncId;
					DockyardModel.Instance.AddListItemReadFlag(data.ItemId);
					dockyardItemListPanelModel.BackpackPanelModel?.WareHouseItemClick(data);
					dockyardItemListPanelModel.Panel.RefreshListItemRedDot(data.ItemId);
					dockyardItemListPanelModel.Panel.RefreshListItemStateByIncId(data.IncId);
				}
				goto end_IL_000e;
				IL_0090:
				flag = val.GetResult();
				goto IL_0098;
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

	private readonly Dictionary<int, DockyardItemBlockOriginalData> ShowItemMap = new Dictionary<int, DockyardItemBlockOriginalData>();

	public DockyardItemListPanel Panel { get; set; }

	protected IDockyardWareHouseInterface BackpackPanelModel { get; set; }

	public List<DockyardItemBlockOriginalData> ShowItemList { get; set; } = new List<DockyardItemBlockOriginalData>();

	public int InSelectedBlockId { get; set; } = -1;

	public IPanelComponentData ComponentData { get; set; } = new PanelComponentData
	{
		TitleText = "",
		GetCountText = null,
		HelpBtnId = 0,
		TimeText = ""
	};

	public void RegisterPanel(DockyardItemListPanel panel)
	{
		Panel = panel;
		OnInit();
	}

	public void RefreshShowItemList()
	{
		ShowItemMap.Clear();
		ShowItemList = GetShowItemList();
		foreach (DockyardItemBlockOriginalData showItem in ShowItemList)
		{
			ShowItemMap.Add(showItem.IncId, showItem);
		}
	}

	public void RegisterBackpackPanelModel(IDockyardWareHouseInterface backpackPanelModel)
	{
		BackpackPanelModel = backpackPanelModel;
	}

	[AsyncStateMachine(typeof(_003CDragClickAsync_003Ed__24))]
	private UniTask DragClickAsync(DockyardItemBlockOriginalData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CDragClickAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDragClickAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void DragClick(DockyardItemBlockOriginalData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		DragClickAsync(data);
	}

	public void DragBegin(DockyardItemBlockOriginalData data)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (CanClick(data.IncId))
		{
			InSelectedBlockId = data.IncId;
			DockyardModel.Instance.AddListItemReadFlag(data.ItemId);
			BackpackPanelModel?.WareHouseItemDragBegin(data);
			Panel.RefreshListItemRedDot(data.ItemId);
			Panel.RefreshListItemStateByIncId(data.IncId);
			Panel.RefreshListItem();
		}
	}

	private bool CanClick(int id)
	{
		if (id == InSelectedBlockId)
		{
			return false;
		}
		return BackpackPanelModel?.IsWareHouseItemCanClick(id) ?? true;
	}

	private bool DeleteSelectedItemBlock()
	{
		if (InSelectedBlockId == -1)
		{
			return false;
		}
		bool result = RemoveShowListData(InSelectedBlockId);
		InSelectedBlockId = -1;
		return result;
	}

	public void SetItemBlockToWareHouse(DockyardItemBlockOriginalData data)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		DeleteSelectedItemBlock();
		AddShowListData(data);
		Panel?.RefreshListItem();
	}

	public void DeleteItemBlockListFromWareHouse(List<int> incIdList)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		foreach (int incId in incIdList)
		{
			bool flag2 = RemoveShowListData(incId);
			flag |= flag2;
		}
		if (flag)
		{
			Panel?.RefreshListItem();
		}
	}

	public void DeleteSelectedItemBlockAndRefresh()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (DeleteSelectedItemBlock())
		{
			Panel?.RefreshListItem();
		}
	}

	public void ResetSelectedBlock()
	{
		InSelectedBlockId = -1;
	}

	public bool HasItemBlockInWareHouse(int incId)
	{
		return ShowItemMap.ContainsKey(incId);
	}

	private void AddShowListData(DockyardItemBlockOriginalData data)
	{
		ShowItemList.Insert(0, data);
		ShowItemMap.Add(data.IncId, data);
	}

	private bool RemoveShowListData(int id)
	{
		DockyardItemBlockOriginalData item = ShowItemMap[id];
		int num = ShowItemList.IndexOf(item);
		if (num >= 0)
		{
			ShowItemList.RemoveAt(num);
		}
		return ShowItemMap.Remove(id);
	}

	private bool CheckOpenFunction()
	{
		return FunctionModel.Instance.IsOpen(10076);
	}

	protected bool CheckSelectedInList()
	{
		int? num = BackpackPanelModel?.GetSelectedId();
		if (num == -1)
		{
			return false;
		}
		foreach (DockyardItemBlockOriginalData showItem in GetShowItemList())
		{
			if (showItem.IncId == num)
			{
				return true;
			}
		}
		return false;
	}

	public bool CanDragToListPanel(bool ignoreViewportCheck)
	{
		if (!ignoreViewportCheck && Panel != null && !Panel.CheckInViewport())
		{
			return false;
		}
		if (!CheckOtherCanDragCondition(fromDragResult: true))
		{
			return false;
		}
		if (!CheckOpenFunction() && !CheckSelectedInList())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_FishingBanMoveBack");
			return false;
		}
		return true;
	}

	public void RefreshDragTips(bool isInDrag, bool isInBackpack)
	{
		if (Panel != null)
		{
			bool flag = Panel.CheckInViewport() && CheckOtherCanDragCondition(fromDragResult: false);
			Panel.SetDragTipsActive((isInDrag && !isInBackpack) & flag);
		}
	}

	protected virtual bool CheckOtherCanDragCondition(bool fromDragResult)
	{
		return true;
	}

	public abstract List<DockyardItemBlockOriginalData> GetShowItemList();

	protected virtual void OnInit()
	{
	}
}

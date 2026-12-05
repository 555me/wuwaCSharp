using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingTechAreaItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int CoreNodeItem = 0;

		public const int ImportantNodeOneItem = 1;

		public const int ImportantNodeTwoItem = 2;

		public const int ImportantNodeThreeItem = 3;

		public const int SecondaryNodeOneItem = 4;

		public const int SecondaryNodeTwoItem = 5;

		public const int TitleSprite = 13;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FishingTechAreaItem _003C_003E4__this;

		private FishingTechNodeItem _003CcoreNodeItem_003E5__2;

		private FishingTechNodeItem _003CimportantNodeOneItem_003E5__3;

		private FishingTechNodeItem _003CimportantNodeTwoItem_003E5__4;

		private FishingTechNodeItem _003CimportantNodeThreeItem_003E5__5;

		private FishingTechSecondaryNodeItem _003CsecondaryNodeOneItem_003E5__6;

		private FishingTechSecondaryNodeItem _003CsecondaryNodeTwoItem_003E5__7;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FishingTechAreaItem fishingTechAreaItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					_003CcoreNodeItem_003E5__2 = new FishingTechNodeItem();
					list.Add(_003CcoreNodeItem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)fishingTechAreaItem.GetItem(0)).GetOwner()));
					_003CimportantNodeOneItem_003E5__3 = new FishingTechNodeItem();
					list.Add(_003CimportantNodeOneItem_003E5__3.CreateThenShowByActorAsync(((UActorComponent)fishingTechAreaItem.GetItem(1)).GetOwner()));
					_003CimportantNodeTwoItem_003E5__4 = new FishingTechNodeItem();
					list.Add(_003CimportantNodeTwoItem_003E5__4.CreateThenShowByActorAsync(((UActorComponent)fishingTechAreaItem.GetItem(2)).GetOwner()));
					_003CimportantNodeThreeItem_003E5__5 = new FishingTechNodeItem();
					list.Add(_003CimportantNodeThreeItem_003E5__5.CreateThenShowByActorAsync(((UActorComponent)fishingTechAreaItem.GetItem(3)).GetOwner()));
					_003CsecondaryNodeOneItem_003E5__6 = new FishingTechSecondaryNodeItem();
					list.Add(_003CsecondaryNodeOneItem_003E5__6.CreateThenShowByActorAsync(((UActorComponent)fishingTechAreaItem.GetItem(4)).GetOwner()));
					_003CsecondaryNodeTwoItem_003E5__7 = new FishingTechSecondaryNodeItem();
					list.Add(_003CsecondaryNodeTwoItem_003E5__7.CreateThenShowByActorAsync(((UActorComponent)fishingTechAreaItem.GetItem(5)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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
				fishingTechAreaItem.CoreAndImportantNodeItemList.Add(_003CcoreNodeItem_003E5__2);
				fishingTechAreaItem.CoreAndImportantNodeItemList.Add(_003CimportantNodeOneItem_003E5__3);
				fishingTechAreaItem.CoreAndImportantNodeItemList.Add(_003CimportantNodeTwoItem_003E5__4);
				fishingTechAreaItem.CoreAndImportantNodeItemList.Add(_003CimportantNodeThreeItem_003E5__5);
				fishingTechAreaItem.SecondaryNodeItemList.Add(_003CsecondaryNodeOneItem_003E5__6);
				fishingTechAreaItem.SecondaryNodeItemList.Add(_003CsecondaryNodeTwoItem_003E5__7);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcoreNodeItem_003E5__2 = null;
				_003CimportantNodeOneItem_003E5__3 = null;
				_003CimportantNodeTwoItem_003E5__4 = null;
				_003CimportantNodeThreeItem_003E5__5 = null;
				_003CsecondaryNodeOneItem_003E5__6 = null;
				_003CsecondaryNodeTwoItem_003E5__7 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcoreNodeItem_003E5__2 = null;
			_003CimportantNodeOneItem_003E5__3 = null;
			_003CimportantNodeTwoItem_003E5__4 = null;
			_003CimportantNodeThreeItem_003E5__5 = null;
			_003CsecondaryNodeOneItem_003E5__6 = null;
			_003CsecondaryNodeTwoItem_003E5__7 = null;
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

	private readonly List<FishingTechNodeItem> CoreAndImportantNodeItemList = new List<FishingTechNodeItem>();

	private readonly List<FishingTechSecondaryNodeItem> SecondaryNodeItemList = new List<FishingTechSecondaryNodeItem>();

	public Action<IFishingTechNode, UUIExtendToggle>? OnClickToggleBack;

	protected override void OnRegisterComponent()
	{
		int num = 7;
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
		span[num2] = (13, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshNodeList(IFishingTechNode[] nodeList)
	{
		int num = 0;
		int num2 = 0;
		foreach (IFishingTechNode fishingTechNode in nodeList)
		{
			if (fishingTechNode.NodeType == EFishingTechNodeType.Secondary)
			{
				SecondaryNodeItemList[num2++].RefreshNode(fishingTechNode);
			}
			else
			{
				CoreAndImportantNodeItemList[num++].RefreshNode(fishingTechNode);
			}
		}
		foreach (FishingTechNodeItem coreAndImportantNodeItem in CoreAndImportantNodeItemList)
		{
			coreAndImportantNodeItem.OnClickToggleBack = OnClickToggle;
		}
		foreach (FishingTechSecondaryNodeItem secondaryNodeItem in SecondaryNodeItemList)
		{
			secondaryNodeItem.OnClickToggleBack = OnClickToggle;
		}
	}

	public void FindAndSelectNode(IFishingTechNode node)
	{
		foreach (FishingTechNodeItem coreAndImportantNodeItem in CoreAndImportantNodeItemList)
		{
			if (coreAndImportantNodeItem.CurrentNode == node)
			{
				coreAndImportantNodeItem.SelectNode();
				return;
			}
		}
		foreach (FishingTechSecondaryNodeItem secondaryNodeItem in SecondaryNodeItemList)
		{
			if (secondaryNodeItem.CurrentNode == node)
			{
				secondaryNodeItem.SelectNode();
				break;
			}
		}
	}

	private void OnClickToggle(IFishingTechNode node, UUIExtendToggle toggle)
	{
		OnClickToggleBack?.Invoke(node, toggle);
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MutexGroupItem : GridProxyAbstract<IBabelTowerMutexGroupData>
{
	private class EBuffItemSubComponent
	{
		public const int GridLayout = 0;

		public const int ItemGroup = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MutexGroupItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MutexGroupItem mutexGroupItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)mutexGroupItem).OnBeforeStartAsync();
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
				UUIGridLayout gridLayout = mutexGroupItem.GetGridLayout(0);
				UUIItem item = mutexGroupItem.GetItem(1);
				if (gridLayout != null && item != null)
				{
					AActor owner = ((UActorComponent)item).GetOwner();
					AUIBaseActor val3 = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
					if (val3 != null)
					{
						mutexGroupItem.BuffLayout = new GenericLayout<SvBuffGridItem, int>((UUILayoutBase)(object)gridLayout, mutexGroupItem.CreateBuffItem, val3);
					}
				}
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

	public Action<int, UUIExtendToggle?>? OnBuffClick;

	private GenericLayout<SvBuffGridItem, int>? BuffLayout;

	private bool IsNecessary;

	private int CurrentDeTermId;

	private bool IsHandlingToggle;

	private BabelTowerSvBuffItem? ParentItem;

	public void SetParentItem(BabelTowerSvBuffItem parent)
	{
		ParentItem = parent;
	}

	public bool IsQuickSelectMode()
	{
		return ParentItem?.IsQuickSelectMode() ?? false;
	}

	public bool GetIsNecessary()
	{
		return IsNecessary;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIGridLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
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

	public override void Refresh(IBabelTowerMutexGroupData data, bool isSelected, int gridIndex)
	{
		IsNecessary = data.IsNecessary == true;
		List<int> deTermList = data.DeTermList;
		BuffLayout?.RefreshByData(deTermList, () =>
		{
			List<SvBuffGridItem> layoutItemList = BuffLayout.GetLayoutItemList();
			foreach (SvBuffGridItem item in layoutItemList)
			{
				item.SuppressToggleCallback(suppress: true);
			}
			foreach (SvBuffGridItem item2 in layoutItemList)
			{
				IBabelTowerSelectInfo valueOrDefault = BabelTowerModel.Instance.DeTermSelectInfo.GetValueOrDefault(item2.BuffId);
				if (valueOrDefault != null && valueOrDefault.State == EBabelTowerDeTermState.Lock)
				{
					item2.SetToggleState((EToggleState)2);
					item2.SetCanClickCallBack(() => true);
				}
				else if ((valueOrDefault != null && valueOrDefault.State == EBabelTowerDeTermState.Select) || (valueOrDefault != null && valueOrDefault.State == EBabelTowerDeTermState.StaticSelect))
				{
					item2.SetToggleState((EToggleState)1);
					item2.SetCanClickCallBack(() =>
					{
						if (IsNecessary)
						{
							ScrollingTipsController.Instance.ShowTipsByTextId("BabelTowerNecessaryDeTerm");
							return false;
						}
						return true;
					});
				}
				else
				{
					item2.SetToggleState((EToggleState)0);
					item2.SetCanClickCallBack(() =>
					{
						if (IsNecessary)
						{
							ScrollingTipsController.Instance.ShowTipsByTextId("BabelTowerNecessaryDeTerm");
							return false;
						}
						return true;
					});
				}
			}
			foreach (SvBuffGridItem item3 in layoutItemList)
			{
				item3.SuppressToggleCallback(suppress: false);
			}
			CurrentDeTermId = data.CurrentDeTermId.GetValueOrDefault();
			RefreshItemColor();
		});
	}

	public void HandleToggle(int deTermId, UUIExtendToggle? toggle)
	{
		if (!IsNecessary && !IsHandlingToggle)
		{
			IsHandlingToggle = true;
			int currentDeTermId = CurrentDeTermId;
			if (deTermId != 0)
			{
				BabelTowerSelectInfo value = new BabelTowerSelectInfo
				{
					State = EBabelTowerDeTermState.Normal,
					SelectIndex = BabelTowerModel.Instance.DeTermSelectIndex++
				};
				BabelTowerModel.Instance.DeTermSelectInfo[currentDeTermId] = value;
				BabelTowerSelectInfo value2 = new BabelTowerSelectInfo
				{
					State = EBabelTowerDeTermState.Select,
					SelectIndex = BabelTowerModel.Instance.DeTermSelectIndex++
				};
				BabelTowerModel.Instance.DeTermSelectInfo[deTermId] = value2;
			}
			else
			{
				BabelTowerSelectInfo value3 = new BabelTowerSelectInfo
				{
					State = EBabelTowerDeTermState.Normal,
					SelectIndex = BabelTowerModel.Instance.DeTermSelectIndex++
				};
				BabelTowerModel.Instance.DeTermSelectInfo[currentDeTermId] = value3;
			}
			CurrentDeTermId = deTermId;
			IsHandlingToggle = false;
			EventSystem.Instance.Emit(EEventName.BabelTowerRefreshLevelInfo);
			ParentItem?.NotifyDeTermToggle(deTermId);
		}
	}

	private void RefreshItemColor()
	{
		List<SvBuffGridItem> list = BuffLayout?.GetLayoutItemList();
		if (list == null)
		{
			return;
		}
		foreach (SvBuffGridItem item in list)
		{
			IBabelTowerSelectInfo? valueOrDefault = BabelTowerModel.Instance.DeTermSelectInfo.GetValueOrDefault(item.BuffId);
			bool flag = valueOrDefault != null && valueOrDefault.State == EBabelTowerDeTermState.Normal;
			item.UseChangeColor(flag && CurrentDeTermId != 0);
		}
	}

	private SvBuffGridItem CreateBuffItem()
	{
		SvBuffGridItem svBuffGridItem = new SvBuffGridItem();
		svBuffGridItem.SetParentItem(this);
		svBuffGridItem.OnClickCallBack = OnBuffItemClick;
		return svBuffGridItem;
	}

	private void OnBuffItemClick(int deTermId, UUIExtendToggle? toggle)
	{
		HandleToggle(deTermId, toggle);
	}

	public SvBuffGridItem? GetBuffItemById(int deTermId)
	{
		List<SvBuffGridItem> list = BuffLayout?.GetLayoutItemList();
		if (list == null)
		{
			return null;
		}
		foreach (SvBuffGridItem item in list)
		{
			if (item.BuffId == deTermId)
			{
				return item;
			}
		}
		return null;
	}
}

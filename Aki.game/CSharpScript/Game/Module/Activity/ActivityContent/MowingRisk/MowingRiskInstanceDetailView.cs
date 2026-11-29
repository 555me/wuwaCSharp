using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class MowingRiskInstanceDetailView : UiPanelBase
{
	private static class EComponent
	{
		public const int TitleText = 0;

		public const int RecommendElementItem = 1;

		public const int RecommendElementIconItem = 2;

		public const int ContentText = 3;

		public const int HelperButton = 4;

		public const int AttributeLayout = 5;

		public const int AttributeGridItem = 6;

		public const int LeftButtonItem = 7;

		public const int RightButtonItem = 8;

		public const int LockItem = 9;

		public const int AddRootItem = 10;

		public const int RecommendTitleText = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MowingRiskInstanceDetailView _003C_003E4__this;

		private MowingRiskInstanceDetailLockItem _003Ctemp_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MowingRiskInstanceDetailView mowingRiskInstanceDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mowingRiskInstanceDetailView.AttributeLayout = new GenericLayout<MowingRiskInstanceDetailAttributeGridItem, IMowingRiskInstanceDetailAttributeItemData>((UUILayoutBase)(object)mowingRiskInstanceDetailView.GetVerticalLayout(5), mowingRiskInstanceDetailView.CreateAttributeItem);
					mowingRiskInstanceDetailView.LeftButton = new ButtonItem(mowingRiskInstanceDetailView.GetItem(7));
					mowingRiskInstanceDetailView.RightButton = new ButtonItem(mowingRiskInstanceDetailView.GetItem(8));
					mowingRiskInstanceDetailView.LeftButton.SetFunction(mowingRiskInstanceDetailView.OnClickLeft);
					mowingRiskInstanceDetailView.RightButton.SetFunction(mowingRiskInstanceDetailView.OnClickRight);
					mowingRiskInstanceDetailView.RightButton.SetLocalTextNew("PrefabTextItem_2770983895_Text");
					_003Ctemp_003E5__2 = new MowingRiskInstanceDetailLockItem();
					MowingRiskInstanceDetailLockItem mowingRiskInstanceDetailLockItem = _003Ctemp_003E5__2;
					UUIItem? item = mowingRiskInstanceDetailView.GetItem(9);
					UniTask val = mowingRiskInstanceDetailLockItem.CreateByActorAsync((item != null) ? ((UActorComponent)item).GetOwner() : null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
				mowingRiskInstanceDetailView.LockItem = _003Ctemp_003E5__2;
				UUIText? text = mowingRiskInstanceDetailView.GetText(11);
				if (text != null)
				{
					((UUIItem)text).SetUIActive(false);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctemp_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctemp_003E5__2 = null;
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
	private struct _003CRefreshExternalByDataAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MowingRiskInstanceDetailView _003C_003E4__this;

		public IMowingRiskInstanceDetailData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MowingRiskInstanceDetailView mowingRiskInstanceDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					LguiUtil.Instance.SetLocalTextNew(mowingRiskInstanceDetailView.GetText(0), data.TitleTextId);
					LguiUtil.Instance.SetLocalTextNew(mowingRiskInstanceDetailView.GetText(3), data.ContentTextId);
					UniTask val = mowingRiskInstanceDetailView.AttributeLayout.RefreshByDataAsync(data.AttributeList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshExternalByDataAsync_003Ed__13>(ref val2, ref this);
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
				mowingRiskInstanceDetailView.RefreshLockItem(data.LockData);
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

	private GenericLayout<MowingRiskInstanceDetailAttributeGridItem, IMowingRiskInstanceDetailAttributeItemData> AttributeLayout;

	private ButtonItem LeftButton;

	private ButtonItem RightButton;

	private MowingRiskInstanceDetailLockItem LockItem;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIVerticalLayout));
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
		span[num2] = (11, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(ClickHelper));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	private void ClickHelper()
	{
		UiManager.Instance.OpenView(EUiViewName.InstanceDungeonMonsterPreView, InstanceDungeonEntranceModel.Instance.SelectInstanceId);
	}

	private MowingRiskInstanceDetailAttributeGridItem CreateAttributeItem()
	{
		return new MowingRiskInstanceDetailAttributeGridItem();
	}

	private void OnClickLeft(int _)
	{
	}

	private void OnClickRight(int _)
	{
		EventSystem.Instance.Emit(EEventName.OnClickEnterInstanceSingle);
	}

	private void RefreshLockItem(IMowingRiskInstanceDetailLockItemData data)
	{
		if (data != null)
		{
			RightButton.SetUiActive(visibility: false);
			LockItem.SetUiActive(visibility: true);
			LockItem.RefreshExternalByData(data);
		}
		else
		{
			RightButton.SetUiActive(visibility: true);
			LockItem.SetUiActive(visibility: false);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshExternalByDataAsync_003Ed__13))]
	public UniTask RefreshExternalByDataAsync(IMowingRiskInstanceDetailData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshExternalByDataAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshExternalByDataAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshLockItemExternalByData(IMowingRiskInstanceDetailLockItemData data)
	{
		RefreshLockItem(data);
	}
}

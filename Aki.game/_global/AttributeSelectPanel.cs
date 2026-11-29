using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class AttributeSelectPanel : UiPanelBase
{
	private enum EComponent
	{
		Layout,
		LayoutItem,
		TextTitle
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshByDataAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AttributeSelectPanel _003C_003E4__this;

		public IRefineAttrItemData[] dataList;

		public int? chosenIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AttributeSelectPanel attributeSelectPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = attributeSelectPanel.Layout.RefreshByDataAsync(dataList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshByDataAsync_003Ed__7>(ref val2, ref this);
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
				if (chosenIndex.HasValue)
				{
					attributeSelectPanel.Layout.SelectGridProxy(chosenIndex.Value);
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

	private GenericLayout<AttributeSelectGrid, IRefineAttrItemData>? Layout;

	public Action<IRefineAttrItemData>? CallBackClick;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIGridLayout)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		LguiUtil.Instance.TrySetLocalTextNew(GetText(2), "VisionRefineAttributeSelect");
		UUIGridLayout? gridLayout = GetGridLayout(0);
		Func<AttributeSelectGrid> gridProxyCreateFunction = InitAttributeItem;
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		Layout = new GenericLayout<AttributeSelectGrid, IRefineAttrItemData>((UUILayoutBase)(object)gridLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private AttributeSelectGrid InitAttributeItem()
	{
		return new AttributeSelectGrid
		{
			OnClickToggleCallBack = OnClickAttributeItem
		};
	}

	public void RefreshByData(IRefineAttrItemData[] dataList, int? chosenIndex = null)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshByDataAsync(dataList, chosenIndex));
	}

	[AsyncStateMachine(typeof(_003CRefreshByDataAsync_003Ed__7))]
	private UniTask RefreshByDataAsync(IRefineAttrItemData[] dataList, int? chosenIndex = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshByDataAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.dataList = dataList;
		obj.chosenIndex = chosenIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshByDataAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickAttributeItem(IRefineAttrItemData data, int index)
	{
		if (CallBackClick != null)
		{
			CallBackClick(data);
		}
		Layout.DeselectCurrentGridProxy();
		Layout.SelectGridProxy(index);
	}
}

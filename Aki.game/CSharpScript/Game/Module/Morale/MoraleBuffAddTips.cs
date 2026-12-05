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

namespace CSharpScript.Game.Module.Morale;

public class MoraleBuffAddTips : UiViewBase
{
	private class EChildType
	{
		public const int BtnMask = 0;

		public const int LayoutContainer = 1;

		public const int ItemInfoTemplate = 2;

		public const int ItemRoot = 3;

		public const int TextTitle = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleBuffAddTips _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleBuffAddTips moraleBuffAddTips = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					moraleBuffAddTips.InitDataParam();
					UniTask val = ((UiPanelBase)moraleBuffAddTips).OnBeforeStartAsync();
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
				UUILayoutBase layoutBase = moraleBuffAddTips.GetLayoutBase(1);
				AActor owner = ((UActorComponent)moraleBuffAddTips.GetItem(2)).GetOwner();
				AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
				moraleBuffAddTips.ItemLayout = new GenericLayout<MoraleBuffAddItem, IMoraleBuffAddItemData>(layoutBase, moraleBuffAddTips.CreateItem, gridActor);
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

	public GenericLayout<MoraleBuffAddItem, IMoraleBuffAddItemData> ItemLayout;

	public MoraleBuffAddTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUILayoutBase));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnMask));
		BtnBindInfo = list2;
	}

	private void InitDataParam()
	{
		_ = OpenParam;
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

	protected override void OnBeforeShow()
	{
		UpdateData();
	}

	private void OnBtnMask()
	{
		CloseMe();
	}

	private MoraleBuffAddItem CreateItem()
	{
		return new MoraleBuffAddItem();
	}

	public void UpdateData()
	{
		UpdatePos();
		UpdateTitle();
		UpdateList();
	}

	public void UpdatePos()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = (OpenParam as MoraleBuffAddTipsParams)?.ItemForLocation;
		if (val != null)
		{
			GetItem(3).SetUIRelativeLocation(((USceneComponent)val).RelativeLocation);
		}
	}

	public void UpdateTitle()
	{
		string text = (OpenParam as MoraleBuffAddTipsParams)?.TitleKey ?? "Morale_title_22";
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			text2.ShowTextNew(text);
		}
	}

	public void UpdateList()
	{
		List<IMoraleBuffAddItemData> data = (OpenParam as MoraleBuffAddTipsParams)?.DataList ?? MoraleModel.Instance.GetAllRoleAttrAddList();
		ItemLayout.RefreshByData(data);
	}
}

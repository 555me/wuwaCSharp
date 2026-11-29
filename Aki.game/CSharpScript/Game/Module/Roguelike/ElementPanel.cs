using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class ElementPanel : UiPanelBase
{
	private class EElementPanelCom
	{
		public const int TipToggle = 0;

		public const int TotalNumText = 1;

		public const int ElementsLayout = 2;

		public const int ElementItem = 3;

		public const int TipItem = 4;

		public const int AreaToggle = 5;

		public const int BtnMask = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ElementPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ElementPanel elementPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					elementPanel.TipPanel = new TipPanel();
					UniTask val = elementPanel.TipPanel.CreateThenShowByActorAsync(((UActorComponent)elementPanel.GetItem(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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

	private TipPanel TipPanel;

	private GenericLayout<ElementItem, ElementInfo> ElementLayout;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action<EToggleState>(AreaToggle));
		num++;
		span2[num] = (0, new Action<EToggleState>(TipToggle));
		num++;
		span2[num] = (6, new Action(BtnMask));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		ElementLayout = new GenericLayout<ElementItem, ElementInfo>((UUILayoutBase)(object)GetHorizontalLayout(2), CreateElementItem);
		GetExtendToggle(5).SetToggleState((EToggleState)0, true, false, false);
		GetItem(4).SetUIActive(false);
	}

	private ElementItem CreateElementItem()
	{
		return new ElementItem();
	}

	private void AreaToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state != 0)
		{
			if ((int)state == 1)
			{
				GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
				GetItem(4).SetUIActive(true);
			}
		}
		else
		{
			GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
			GetItem(4).SetUIActive(false);
		}
	}

	private void TipToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state != 0)
		{
			if ((int)state == 1)
			{
				GetExtendToggle(5).SetToggleState((EToggleState)1, false, false, false);
				GetItem(4).SetUIActive(true);
			}
		}
		else
		{
			GetExtendToggle(5).SetToggleState((EToggleState)0, false, false, false);
			GetItem(4).SetUIActive(false);
		}
	}

	private void BtnMask()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(5).SetToggleState((EToggleState)0, true, false, false);
	}

	public void Refresh(List<ElementInfo> elementInfoList)
	{
		RefreshInternal(elementInfoList, isPreview: false);
	}

	public void Refresh(RogueGainEntry? rogueGainEntry = null)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		List<ElementInfo> list = new List<ElementInfo>();
		Dictionary<EElementType, ElementInfo> item = RoguelikeModel.Instance.GetSortElementInfoArrayMap(rogueGainEntry?.ElementDict).Item2;
		RogueParam value = RoguelikeModel.Instance.GetParamConfigBySeasonId().Value;
		int[] array = value.ElementList();
		foreach (int num in array)
		{
			if (!item.TryGetValue((EElementType)num, out var value2))
			{
				value2 = new ElementInfo(num, 0);
			}
			list.Add(value2);
		}
		bool isPreview = rogueGainEntry != null && rogueGainEntry.ElementDict.Count > 0;
		RefreshInternal(list, isPreview);
	}

	private void RefreshInternal(List<ElementInfo> elementInfoArray, bool isPreview)
	{
		ElementLayout.RefreshByData(elementInfoArray);
		int num = 0;
		foreach (ElementInfo item in elementInfoArray)
		{
			if (item.ElementId != 7)
			{
				num += item.Count;
			}
		}
		if (!isPreview)
		{
			GetText(1).SetText(num.ToString(), true);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "RoguelikeView_17_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(num.ToString()));
		}
		TipPanel.UpdateNum(num);
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class PhantomElementItem : GridProxyAbstract<ElementInfo>
{
	private class EPhantomElementItemCom
	{
		public const int ElementItem = 0;

		public const int NumText = 1;

		public const int FinishSprite = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomElementItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomElementItem phantomElementItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomElementItem.ElementItem = new ElementItem();
					UniTask val = phantomElementItem.ElementItem.CreateThenShowByActorAsync(((UActorComponent)phantomElementItem.GetItem(0)).GetOwner());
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

	private ElementInfo ElementInfo;

	private ElementItem ElementItem;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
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

	public override void Refresh(ElementInfo data, bool isSelected, int gridIndex)
	{
		Update(data);
	}

	public void Update(ElementInfo elementInfo)
	{
		ElementInfo = elementInfo;
		ElementItem.Update(ElementInfo);
		RefreshPanel();
	}

	public bool RefreshPanel(Dictionary<int, int>? elementDict = null)
	{
		var (flag, flag2, num, num2, num3) = GetFinishInfo(elementDict);
		((UUIItem)GetSprite(2)).SetUIActive(flag);
		((UUIItem)GetText(1)).SetUIActive(!flag);
		GetItem(0).SetUIActive(!flag);
		string text = null;
		if (flag)
		{
			text = "RoguelikeView_Finish_Text";
		}
		else
		{
			text = ((!flag2) ? "RoguelikeView_NotFinish_Text" : "RoguelikeView_Preview_Text");
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(1), text, new _003C_003Ez__ReadOnlyArray<object>(new object[3] { num, num2, num3 }));
		return flag;
	}

	private (bool, bool, int, int, int) GetFinishInfo(Dictionary<int, int>? elementDict = null)
	{
		Dictionary<int, int> elementDict2 = RoguelikeModel.Instance.RogueInfo.ElementDict;
		int count = ElementInfo.Count;
		int num = (elementDict2.TryGetValue(ElementInfo.ElementId, out var value) ? value : 0);
		num += (elementDict2.TryGetValue(7, out var value2) ? value2 : 0);
		int num2 = 0;
		bool item = false;
		if (elementDict != null)
		{
			num2 = (elementDict.TryGetValue(ElementInfo.ElementId, out var value3) ? value3 : 0) + (elementDict.TryGetValue(7, out var value4) ? value4 : 0);
			if (ElementInfo.ElementId == 9)
			{
				foreach (int value5 in elementDict.Values)
				{
					num2 += value5;
				}
			}
			if (num2 > 0)
			{
				item = true;
			}
		}
		return (num + num2 >= count, item, num, count, num2);
	}
}

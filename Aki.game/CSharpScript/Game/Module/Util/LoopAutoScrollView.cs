using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public class LoopAutoScrollView<TItem, TData> where TItem : class, ILoopAutoScrollItem<TData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CReloadItems_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LoopAutoScrollView<TItem, TData> _003C_003E4__this;

		public IReadOnlyList<TData> data;

		private FVector2D _003Cpivot_003E5__2;

		private List<TItem> _003Citems_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LoopAutoScrollView<TItem, TData> loopAutoScrollView = _003C_003E4__this;
			try
			{
				Awaiter val4;
				if (num != 0)
				{
					loopAutoScrollView.Data = data;
					loopAutoScrollView.ItemLength = (loopAutoScrollView.Horizontal ? loopAutoScrollView.TemplateItem.GetWidth() : loopAutoScrollView.TemplateItem.GetHeight());
					_003Cpivot_003E5__2 = loopAutoScrollView.TemplateItem.GetPivot();
					loopAutoScrollView.TotalItemCount = loopAutoScrollView.CalcTotalItemCount();
					_003Citems_003E5__3 = loopAutoScrollView.Items;
					int count = _003Citems_003E5__3.Count;
					loopAutoScrollView.WindowStartIndex = 0;
					loopAutoScrollView.AccumulatedOffset = 0f;
					loopAutoScrollView.ActiveItems.Clear();
					List<UniTask> list = new List<UniTask>();
					for (int i = count; i < loopAutoScrollView.TotalItemCount; i++)
					{
						UUIItem val = LguiUtil.Instance.CopyItem(loopAutoScrollView.TemplateItem, (USceneComponent?)(object)loopAutoScrollView.Parent);
						TItem val2 = loopAutoScrollView.CreateFunction();
						list.Add(val2.CreateByActorAsync(((UActorComponent)val).GetOwner()));
						_003Citems_003E5__3.Add(val2);
					}
					if (list.Count <= 0)
					{
						goto IL_0163;
					}
					UniTask val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val4 = val3.GetAwaiter();
					if (!val4.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val4;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CReloadItems_003Ed__17>(ref val4, ref this);
						return;
					}
				}
				else
				{
					val4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val4.GetResult();
				goto IL_0163;
				IL_0163:
				for (int j = 0; j < loopAutoScrollView.TotalItemCount; j++)
				{
					TItem val5 = _003Citems_003E5__3[j];
					UUIItem rootItem = val5.GetRootItem();
					int num2 = j - 1;
					if (loopAutoScrollView.Horizontal)
					{
						float num3 = (_003Cpivot_003E5__2.X - 0.5f) * loopAutoScrollView.ItemLength;
						rootItem.SetAnchorOffsetX((float)num2 * loopAutoScrollView.ItemLength + num3);
					}
					else
					{
						float num4 = (_003Cpivot_003E5__2.Y - 0.5f) * loopAutoScrollView.ItemLength;
						rootItem.SetAnchorOffsetY((float)num2 * loopAutoScrollView.ItemLength + num4);
					}
					rootItem.SetUIActive(true);
					int index = (num2 + loopAutoScrollView.Data.Count) % loopAutoScrollView.Data.Count;
					val5.Refresh(loopAutoScrollView.Data[index]);
					loopAutoScrollView.ActiveItems.Add(val5);
				}
				for (int k = loopAutoScrollView.TotalItemCount; k < _003Citems_003E5__3.Count; k++)
				{
					_003Citems_003E5__3[k].GetRootItem().SetUIActive(false);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citems_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citems_003E5__3 = null;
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

	protected bool Horizontal = true;

	private readonly UUIItem Viewport;

	private readonly UUIItem TemplateItem;

	private IReadOnlyList<TData> Data = Array.Empty<TData>();

	private readonly List<TItem> Items = new List<TItem>();

	private readonly List<TItem> ActiveItems = new List<TItem>();

	private float Speed;

	private readonly int BufferCount = 2;

	private bool IsRunning;

	protected float ItemLength;

	private int WindowStartIndex;

	private float AccumulatedOffset;

	private int TickId = -1;

	private readonly Func<TItem> CreateFunction;

	private int TotalItemCount;

	private readonly UUIItem Parent;

	public LoopAutoScrollView(UUIItem viewport, UUIItem templateItem, UUIItem parent, Func<TItem> createFunction, bool isHorizontal = true)
	{
		Viewport = viewport;
		TemplateItem = templateItem;
		TemplateItem.SetUIActive(false);
		Parent = parent;
		CreateFunction = createFunction;
		Horizontal = isHorizontal;
	}

	[AsyncStateMachine(typeof(LoopAutoScrollView<, >._003CReloadItems_003Ed__17))]
	public UniTask ReloadItems(IReadOnlyList<TData> data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CReloadItems_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReloadItems_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void StartAutoScroll(float speed)
	{
		Speed = speed;
		StopAutoScroll();
		IsRunning = true;
		TickId = TickSystem.Instance.Add((Action<float>)OnTick, "LoopAutoScrollView", (ETickingGroup)0, true, 0, true).Id;
	}

	public void StopAutoScroll()
	{
		IsRunning = false;
		if (TickId != -1)
		{
			TickSystem.Instance.Remove(TickId);
			TickId = -1;
		}
	}

	private int CalcTotalItemCount()
	{
		return (int)Math.Ceiling((double)(Horizontal ? Viewport.GetWidth() : Viewport.GetHeight()) / (double)ItemLength) + BufferCount;
	}

	private void OnTick(float deltaTime)
	{
		if (!IsRunning || Speed == 0f || ActiveItems.Count <= 0)
		{
			return;
		}
		float num = 0f - Speed * deltaTime;
		foreach (TItem activeItem in ActiveItems)
		{
			UUIItem rootItem = activeItem.GetRootItem();
			if (Horizontal)
			{
				rootItem.SetAnchorOffsetX(rootItem.GetAnchorOffsetX() + num);
			}
			else
			{
				rootItem.SetAnchorOffsetY(rootItem.GetAnchorOffsetY() + num);
			}
		}
		AccumulatedOffset += num;
		if (Math.Abs(AccumulatedOffset) >= ItemLength)
		{
			int num2 = (int)Math.Floor(Math.Abs(AccumulatedOffset) / ItemLength);
			bool flag = AccumulatedOffset < 0f;
			for (int i = 0; i < num2; i++)
			{
				Recycle(flag);
			}
			float num3 = (float)(((!flag) ? 1 : (-1)) * num2) * ItemLength;
			AccumulatedOffset -= num3;
		}
	}

	private void Recycle(bool isForward)
	{
		if (TotalItemCount <= 0 || ActiveItems.Count <= 0 || Data.Count <= 0)
		{
			return;
		}
		int count = Data.Count;
		TItem val = null;
		int index;
		if (isForward)
		{
			val = ActiveItems[0];
			ActiveItems.RemoveAt(0);
			WindowStartIndex = (WindowStartIndex + 1) % count;
			index = (WindowStartIndex + TotalItemCount - BufferCount) % count;
			List<TItem> activeItems = ActiveItems;
			UUIItem rootItem = activeItems[activeItems.Count - 1].GetRootItem();
			UUIItem rootItem2 = val.GetRootItem();
			if (Horizontal)
			{
				rootItem2.SetAnchorOffsetX(rootItem.GetAnchorOffsetX() + ItemLength);
			}
			else
			{
				rootItem2.SetAnchorOffsetY(rootItem.GetAnchorOffsetY() + ItemLength);
			}
			ActiveItems.Add(val);
		}
		else
		{
			List<TItem> activeItems2 = ActiveItems;
			val = activeItems2[activeItems2.Count - 1];
			ActiveItems.RemoveAt(ActiveItems.Count - 1);
			WindowStartIndex = (WindowStartIndex - 1 + count) % count;
			index = WindowStartIndex;
			UUIItem rootItem3 = ActiveItems[0].GetRootItem();
			UUIItem rootItem4 = val.GetRootItem();
			if (Horizontal)
			{
				rootItem4.SetAnchorOffsetX(rootItem3.GetAnchorOffsetX() - ItemLength);
			}
			else
			{
				rootItem4.SetAnchorOffsetY(rootItem3.GetAnchorOffsetY() - ItemLength);
			}
			ActiveItems.Insert(0, val);
		}
		val?.Refresh(Data[index]);
	}
}

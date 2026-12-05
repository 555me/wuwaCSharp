using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolQuestColumnItem : GridProxyAbstract<SolarSchoolQuestColumnData>
{
	private class EComponents
	{
		public const int VerticalLayout = 0;

		public const int QuestArrowItem = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolQuestColumnItem _003C_003E4__this;

		public SolarSchoolQuestColumnData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolQuestColumnItem solarSchoolQuestColumnItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008d;
				}
				if (solarSchoolQuestColumnItem.ArrowLayout != null)
				{
					UniTask val2 = solarSchoolQuestColumnItem.ArrowLayout.RefreshByDataAsync(data.ArrowList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_008d;
				}
				goto end_IL_000e;
				IL_008d:
				val.GetResult();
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

	private GenericLayout<SolarSchoolQuestArrowItem, SolarSchoolQuestArrowItemData>? ArrowLayout;

	public Action<int>? ClickCallback { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIVerticalLayout verticalLayout = GetVerticalLayout(0);
		UUIItem? item = GetItem(1);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		AUIBaseActor val = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		if (verticalLayout != null && val != null)
		{
			ArrowLayout = new GenericLayout<SolarSchoolQuestArrowItem, SolarSchoolQuestArrowItemData>((UUILayoutBase)(object)verticalLayout, CreateQuestArrowItem, val, isRefreshAsync: true);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__8))]
	public override UniTask RefreshAsync(SolarSchoolQuestColumnData data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override object GetKey(SolarSchoolQuestColumnData data, int displayIndex)
	{
		return displayIndex;
	}

	public UUIItem? FindArrowItem(int questId)
	{
		return ArrowLayout?.GetLayoutItemByKey(questId)?.GetLocateItem();
	}

	public SolarSchoolQuestArrowItem? FindArrow(int questId)
	{
		return ArrowLayout?.GetLayoutItemByKey(questId);
	}

	public void StopAnimations()
	{
		if (ArrowLayout == null)
		{
			return;
		}
		foreach (SolarSchoolQuestArrowItem layoutItem in ArrowLayout.GetLayoutItemList())
		{
			layoutItem.StopAnimation();
		}
	}

	public bool TryRefreshQuest(int questId)
	{
		SolarSchoolQuestArrowItem solarSchoolQuestArrowItem = ArrowLayout?.GetLayoutItemByKey(questId);
		if (solarSchoolQuestArrowItem == null)
		{
			return false;
		}
		solarSchoolQuestArrowItem.RefreshNode();
		return true;
	}

	private SolarSchoolQuestArrowItem CreateQuestArrowItem()
	{
		return new SolarSchoolQuestArrowItem
		{
			ClickCallback = OnArrowClick
		};
	}

	private void OnArrowClick(int questId)
	{
		ClickCallback?.Invoke(questId);
	}
}

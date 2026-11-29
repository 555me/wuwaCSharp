using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkRoleInstancePanel : UiPanelBase
{
	private class EComponentDefine
	{
		public const int Item1 = 0;

		public const int Item2 = 1;

		public const int Item3 = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DreamLinkRoleInstancePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DreamLinkRoleInstancePanel dreamLinkRoleInstancePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < 3; i++)
					{
						DreamLinkRoleInstanceItem dreamLinkRoleInstanceItem = new DreamLinkRoleInstanceItem();
						dreamLinkRoleInstancePanel.RoleDungeonItemList.Add(dreamLinkRoleInstanceItem);
						dreamLinkRoleInstanceItem.Index = i;
						dreamLinkRoleInstanceItem.RefreshHandler = dreamLinkRoleInstancePanel.SetSelectItem;
						list.Add(dreamLinkRoleInstanceItem.CreateThenShowByActorAsync(((UActorComponent)dreamLinkRoleInstancePanel.GetItem(i)).GetOwner()));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val2, ref this);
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

	private readonly List<DreamLinkRoleInstanceItem> RoleDungeonItemList = new List<DreamLinkRoleInstanceItem>();

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(RogueRoleInstData[] dungeonList, int selectIndex)
	{
		for (int i = 0; i < RoleDungeonItemList.Count; i++)
		{
			if (i < dungeonList.Length)
			{
				RoleDungeonItemList[i].Refresh(dungeonList[i], i == selectIndex);
			}
		}
	}

	public Nullable GetScreenPositionByIndex(int index)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		DreamLinkRoleInstanceItem dreamLinkRoleInstanceItem = RoleDungeonItemList[index];
		if (dreamLinkRoleInstanceItem != null)
		{
			return dreamLinkRoleInstanceItem.GetRootItem().GetPositionInViewPort(true);
		}
		return null;
	}

	public Nullable GetLocationByIndex(int index)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		DreamLinkRoleInstanceItem dreamLinkRoleInstanceItem = RoleDungeonItemList[index];
		if (dreamLinkRoleInstanceItem != null)
		{
			FTransformDouble val = ((USceneComponent)dreamLinkRoleInstanceItem.GetRootItem()).D_K2_GetComponentToWorld();
			return val.GetLocation();
		}
		return null;
	}

	public void SetSelectItem(int index)
	{
		for (int i = 0; i < RoleDungeonItemList.Count; i++)
		{
			if (i != index)
			{
				RoleDungeonItemList[i].SetToggleState(isSelect: false);
			}
		}
	}
}

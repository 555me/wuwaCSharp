using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;

public class TabGridItem : GridProxyAbstract<MotorChallengePlayData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TabGridItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TabGridItem tabGridItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					tabGridItem.NormalToggle = new MenuTabToggleItem();
					tabGridItem.LockToggle = new MenuTabToggleItem();
					list.Add(tabGridItem.NormalToggle.CreateByActorAsync(((UActorComponent)tabGridItem.GetItem(0)).GetOwner()));
					list.Add(tabGridItem.LockToggle.CreateByActorAsync(((UActorComponent)tabGridItem.GetItem(1)).GetOwner()));
					tabGridItem.NormalToggle.OnChildToggleCallback = tabGridItem.OnChildToggleCallback;
					tabGridItem.LockToggle.OnChildToggleCallback = tabGridItem.OnChildToggleCallback;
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

	public Action<MotorChallengePlayData, MenuTabToggleItem>? OnChildToggleCallback;

	private MenuTabToggleItem NormalToggle;

	private MenuTabToggleItem LockToggle;

	private MotorChallengePlayData? Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem))
		};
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

	public void SetItemNewVisible(bool bVisible)
	{
		if (Data.IsUnlock)
		{
			NormalToggle.SetItemNewVisible(bVisible);
		}
	}

	public override void Refresh(MotorChallengePlayData data, bool isSelected, int gridIndex)
	{
		Data = data;
		if (data.IsUnlock)
		{
			NormalToggle.Refresh(data);
		}
		else
		{
			LockToggle.Refresh(data);
		}
		if (Data.IsUnlock)
		{
			NormalToggle.SetIsSelect(isSelected);
		}
		else
		{
			LockToggle.SetIsSelect(isSelected);
		}
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(data.IsUnlock);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(!data.IsUnlock);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		if (Data.IsUnlock)
		{
			NormalToggle.SetIsSelect(isSelect: true, fireEvent);
		}
		else
		{
			LockToggle.SetIsSelect(isSelect: true, fireEvent);
		}
	}
}

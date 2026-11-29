using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomInteract;

public class PhantomInteractRouletteTipsPanel : UiPanelBase
{
	private enum EComponent
	{
		ItemContent,
		ItemGrid,
		TxtPath
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomInteractRouletteTipsPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomInteractRouletteTipsPanel phantomInteractRouletteTipsPanel = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					UUIItem item = phantomInteractRouletteTipsPanel.GetItem(1);
					UUIItem item2 = phantomInteractRouletteTipsPanel.GetItem(0);
					item.SetUIActive(false);
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < 8; i++)
					{
						PhantomGridItem phantomGridItem = new PhantomGridItem();
						UUIItem val = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2);
						UniTask item3 = phantomGridItem.CreateByActorAsync(((UActorComponent)val).GetOwner());
						list.Add(item3);
						phantomInteractRouletteTipsPanel.GridItems.Add(phantomGridItem);
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				List<PhantomGridItem>.Enumerator enumerator = phantomInteractRouletteTipsPanel.GridItems.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						enumerator.Current.SetUiActive(visibility: true);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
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

	private const int GRID_COUNT = 8;

	private readonly List<PhantomGridItem> GridItems = new List<PhantomGridItem>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText))
		};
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

	public void Refresh()
	{
		PhantomInteractModel instance = PhantomInteractModel.Instance;
		for (int i = 0; i < GridItems.Count; i++)
		{
			PhantomGridItem phantomGridItem = GridItems[i];
			PhantomInteractItemData phantomInteractItemData = instance.InteractInfoData.EquippedVisionData[i];
			IPhantomInteractGridData phantomInteractGridData = null;
			if (instance.InteractInfoData.GridItemDataMap.TryGetValue(phantomInteractItemData.MonsterId, out PhantomInteractGridData value))
			{
				phantomInteractGridData = value;
			}
			phantomGridItem.SetIcon(phantomInteractGridData?.IconPath);
		}
	}
}

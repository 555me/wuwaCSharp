using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;
using CSharpScript.Game.Module.Map.Marks.SubPanel;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class PhantomArenaNpcMarkItemView : ConfigMarkItemView
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaNpcMarkItemView _003C_003E4__this;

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
			PhantomArenaNpcMarkItemView phantomArenaNpcMarkItemView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaNpcMarkItemView.PhantomArenaMapNpcUi = new PhantomArenaMapNpcUi();
					UniTask val = phantomArenaNpcMarkItemView.PhantomArenaMapNpcUi.CreateThenShowByResourceIdAsync("UiItem_SoundRemnantArenaNpc", phantomArenaNpcMarkItemView.RootItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__2>(ref val2, ref this);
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
				UUIItem? item = phantomArenaNpcMarkItemView.GetItem(0);
				if (item != null)
				{
					item.SetUIActive(true);
				}
				phantomArenaNpcMarkItemView.PhantomArenaMapNpcUi?.SetActive(visibility: false);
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

	private PhantomArenaMapNpcUi? PhantomArenaMapNpcUi;

	public PhantomArenaNpcMarkItemView(PhantomArenaNpcMarkItem markItem)
		: base(markItem)
	{
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__2))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		PhantomArenaMapNpcUi?.Destroy();
		base.OnBeforeDestroy();
	}

	protected override void OnSafeUpdate(Vector playerLocation, bool bDragging = false, bool bIsScale = false)
	{
		if (MapModel.Instance.IsExtraUiMarkType(Holder.MapType, Holder.MarkType))
		{
			UUIItem? item = GetItem(0);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			PhantomArenaMapNpcUi?.SetData(Holder.MarkId);
			PhantomArenaMapNpcUi?.SetActive(visibility: true);
		}
		else
		{
			UUIItem? item2 = GetItem(0);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
			PhantomArenaMapNpcUi?.SetActive(visibility: false);
		}
	}

	protected override MarkItemSelectHandle CreateSelectHandle(IMarkItemComponentContext markComponentContext)
	{
		return new PhantomArenaNpcMarkItemSelectHandle(markComponentContext);
	}

	public override UUIItem? GetIconItem()
	{
		return PhantomArenaMapNpcUi?.GetRootItem();
	}
}

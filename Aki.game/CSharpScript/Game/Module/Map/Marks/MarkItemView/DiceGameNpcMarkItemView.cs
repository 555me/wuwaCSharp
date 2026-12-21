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

public class DiceGameNpcMarkItemView : ConfigMarkItemView
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameNpcMarkItemView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameNpcMarkItemView diceGameNpcMarkItemView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					diceGameNpcMarkItemView.NpcUi = new DiceGameMapNpcUi();
					UniTask val = diceGameNpcMarkItemView.NpcUi.OnlyCreateByPathAsync(UiResourceConfig.Instance.GetResourcePath("UiItem_DiceMapNpc"), diceGameNpcMarkItemView.RootItem);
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
				diceGameNpcMarkItemView.AddChild(diceGameNpcMarkItemView.NpcUi);
				diceGameNpcMarkItemView.ApplyDisplayMode();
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

	private DiceGameMapNpcUi? NpcUi;

	private bool? LastIsDiceGameMap;

	private bool IsDiceGameMap => (Holder as DiceGameNpcMarkItem)?.IsDiceGameMap ?? false;

	public DiceGameNpcMarkItemView(DiceGameNpcMarkItem markItem)
		: base(markItem)
	{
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

	protected override void OnSafeUpdate(Vector playerLocation, bool bDragging = false, bool bIsScale = false)
	{
		ApplyDisplayMode();
		if (IsDiceGameMap)
		{
			NpcUi?.SetData(Holder.MarkId);
			NpcUi?.SetSelected(Holder.IsSelected);
		}
	}

	private void ApplyDisplayMode()
	{
		bool isDiceGameMap = IsDiceGameMap;
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(!isDiceGameMap);
		}
		DiceGameMapNpcUi? npcUi = NpcUi;
		if (npcUi != null)
		{
			UUIItem? rootItem = npcUi.GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetUIActive(isDiceGameMap);
			}
		}
		if (LastIsDiceGameMap.HasValue && LastIsDiceGameMap.Value != isDiceGameMap)
		{
			UpdateIcon();
		}
		LastIsDiceGameMap = isDiceGameMap;
	}

	protected override MarkItemSelectHandle CreateSelectHandle(IMarkItemComponentContext context)
	{
		return new DiceGameNpcMarkItemSelectHandle(context);
	}

	protected override MarkItemTrackHandle CreateTrackHandle(IMarkItemComponentContext context)
	{
		return new DiceGameNpcMarkItemTrackHandle(context);
	}

	public override UUIItem? GetIconItem()
	{
		if (!IsDiceGameMap)
		{
			return base.GetIconItem();
		}
		return NpcUi?.GetRootItem();
	}
}

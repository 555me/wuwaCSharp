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

public class ShipTowerAreaItem : GridProxyAbstract<ShipTowerAreaItemData>
{
	private static class EChildType
	{
		public const int ToggleRoot = 0;

		public const int TextName = 1;

		public const int TextDesc = 2;

		public const int TextTimeContent = 3;

		public const int SpriteFinish = 4;

		public const int ItemRedPoint = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerAreaItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerAreaItem shipTowerAreaItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)shipTowerAreaItem).OnBeforeStartAsync();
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

	private ShipTowerAreaItemData ItemData;

	public Action<ShipTowerAreaItemData>? ClickCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggleRoot)) };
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
		GetToggleRoot().bLockStateOnSelect = true;
	}

	public override void Refresh(ShipTowerAreaItemData data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.ShowTextNew(data.Name);
		}
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText(data.Desc, true);
		}
		UUIText? text3 = GetText(3);
		if (text3 != null)
		{
			text3.SetText(data.TimeContent ?? "", true);
		}
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(data.IsFinish == true);
		}
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(data.IsRedPoint == true);
		}
	}

	private void OnClickToggleRoot(EToggleState check)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)check == 1)
		{
			ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: false);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		GetToggleRoot().SetToggleState((EToggleState)1, false, false, false);
		ClickCallBack?.Invoke(ItemData);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		GetToggleRoot().SetToggleState((EToggleState)0, false, false, false);
	}

	private UUIExtendToggle GetToggleRoot()
	{
		return GetExtendToggle(0);
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ComBuffSubComponent : UiPanelBase
{
	private class EComBuffSubComponent
	{
		public const int Texture = 0;

		public const int BgSprite = 1;

		public const int Toggle = 2;

		public const int NiaItem = 3;

		public const int DailyItem = 4;

		public const int LockBtn = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ComBuffSubComponent _003C_003E4__this;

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
			ComBuffSubComponent comBuffSubComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)comBuffSubComponent).OnBeforeStartAsync();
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
				comBuffSubComponent.ImageSettingModule = new UiImageSettingModule();
				UUIItem? item = comBuffSubComponent.GetItem(4);
				if (item != null)
				{
					item.SetUIActive(false);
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

	private UiImageSettingModule? ImageSettingModule;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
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

	protected override void OnStart()
	{
		SetUiActive(visibility: true);
	}

	public UUIExtendToggle? GetBuffToggle()
	{
		return GetExtendToggle(2);
	}

	public override void SetActive(bool active)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		SetUiActive(active);
		UUIExtendToggle? extendToggle = GetExtendToggle(2);
		if (extendToggle != null)
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(active);
		}
	}

	public void SetToggleVisible(bool visible)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(2);
		if (extendToggle != null)
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(visible);
		}
	}

	public void SetTextureByPath(string path)
	{
		UUITexture texture = GetTexture(0);
		if (texture != null)
		{
			ImageSettingModule?.SetTextureByPathAsync(path, texture);
		}
	}

	public void UseChangeColor(bool use)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			bool flag = use;
			Nullable val = ((UUIItem)GetSprite(1)).changeColor;
			((UUIItem)sprite).SetChangeColor(flag, ref val);
		}
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			bool flag2 = use;
			Nullable val = ((UUIItem)GetTexture(0)).changeColor;
			((UUIItem)texture).SetChangeColor(flag2, ref val);
		}
	}

	public void SetLockActive(bool active)
	{
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(active);
		}
	}

	public void FlashHighlight()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			UUIItem? item2 = GetItem(3);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
		}), 0.15f * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f);
	}
}

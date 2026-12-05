using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Morale;

public class MoraleBuffItem : UiPanelBase
{
	private class EChildType
	{
		public const int SpriteStarActive = 0;

		public const int ToggleBuffRoot = 1;

		public const int ItemTempActive = 2;

		public const int ItemActive = 3;

		public const int ItemUnActive = 4;

		public const int TextureIcon = 5;

		public const int TextNum = 6;

		public const int ItemLock = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleBuffItem _003C_003E4__this;

		public MoraleBuffData data;

		public UUIItem item;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleBuffItem moraleBuffItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					moraleBuffItem.BuffData = data;
					UniTask val = moraleBuffItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__3>(ref val2, ref this);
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

	public MoraleBuffData BuffData;

	public Action<MoraleBuffData>? ClickCallback;

	[AsyncStateMachine(typeof(_003CInit_003Ed__3))]
	public UniTask Init(UUIItem item, MoraleBuffData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUITexture)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action<EToggleState>(OnToggleBuffRoot)) };
	}

	public void UpdateData()
	{
		UUIText? text = GetText(6);
		if (text != null)
		{
			text.SetText(BuffData.Config.LvStage.ToString(), true);
		}
		UpdateToggleState();
		UpdateState();
	}

	public void UpdateToggleState()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(BuffData.IsSelect ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(val, false, false, false);
		}
	}

	public void UpdateState()
	{
		switch (BuffData.GetActiveState())
		{
		case EMoraleBuffState.Active:
			SetStateActive();
			break;
		case EMoraleBuffState.TempActive:
			SetStateTempActive();
			break;
		case EMoraleBuffState.NotActive:
			SetStateNotActive();
			break;
		}
	}

	public void SetStateActive()
	{
		SetStarState(show: true);
		SetLockState(show: false);
		SetStateItemShow(3);
		SetIcon(BuffData.Config.IconPathActive);
		UseIconChangeColor(isUse: true);
	}

	public void SetStateTempActive()
	{
		SetStarState(show: true);
		SetLockState(show: false);
		SetStateItemShow(2);
		SetIcon(BuffData.Config.IconPathActive);
		UseIconChangeColor(isUse: true);
	}

	public void SetStateNotActive()
	{
		SetStarState(show: false);
		SetLockState(show: true);
		SetStateItemShow(4);
		SetIcon(BuffData.Config.IconPathNormal);
		UseIconChangeColor(isUse: false);
	}

	private void SetStarState(bool show)
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(show);
		}
	}

	private void SetLockState(bool show)
	{
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(show);
		}
	}

	private void SetStateItemShow(int index)
	{
		int[] array = new int[3] { 3, 2, 4 };
		foreach (int num in array)
		{
			UUIItem? item = GetItem(num);
			if (item != null)
			{
				item.SetUIActive(index == num);
			}
		}
	}

	private void SetIcon(string path)
	{
		UUITexture texture = GetTexture(5);
		SetTextureByPath(path, texture);
	}

	private void UseIconChangeColor(bool isUse)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(5);
		bool flag = isUse;
		Nullable val = ((UUIItem)texture).changeColor;
		((UUIItem)texture).SetChangeColor(flag, ref val);
	}

	private void OnToggleBuffRoot(EToggleState toggleState)
	{
		ClickCallback?.Invoke(BuffData);
	}
}

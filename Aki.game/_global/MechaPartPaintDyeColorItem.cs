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

public class MechaPartPaintDyeColorItem : GridProxyAbstract<MechaPartPaintDyeColorItemData>
{
	private enum EComponent
	{
		Toggle,
		ColorSprite,
		DefaultPnl,
		NormalPnl,
		LockPnl,
		BanPnl,
		PreviewSprite
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayUnlockAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaPartPaintDyeColorItem _003C_003E4__this;

		public int dyeColorId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaPartPaintDyeColorItem mechaPartPaintDyeColorItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a0;
				}
				if (mechaPartPaintDyeColorItem.SequencePlayer != null)
				{
					mechaPartPaintDyeColorItem.IsUnlockPlaying = true;
					mechaPartPaintDyeColorItem.UnlockingDyeColorId = dyeColorId;
					UniTask val2 = mechaPartPaintDyeColorItem.SequencePlayer.PlaySequenceAsync("Unlock", new CustomPromise<bool>(), blockClick: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayUnlockAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_00a0;
				}
				goto end_IL_000e;
				IL_00a0:
				val.GetResult();
				if (!mechaPartPaintDyeColorItem.IsDestroyOrDestroying)
				{
					mechaPartPaintDyeColorItem.IsUnlockPlaying = false;
					if (mechaPartPaintDyeColorItem.Data != null)
					{
						mechaPartPaintDyeColorItem.RefreshLockState(mechaPartPaintDyeColorItem.Data);
					}
				}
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

	private MechaPartPaintDyeColorItemData? Data;

	private bool IsBanned;

	private bool IsSelected;

	private bool IsPreviewSelected;

	private bool IsUnlockPlaying;

	private int UnlockingDyeColorId;

	private int? LockAnimDyeColorId;

	private UiSequencePlayer? SequencePlayer;

	private Action<MechaPartPaintDyeColorItemData>? ClickCallback;

	private Action<MechaPartPaintDyeColorItemData>? BannedClickCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUISprite))
		};
	}

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(GetRootItem());
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.bLockStateOnSelect = true;
			extendToggle.OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
			extendToggle.CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((FMulticastScriptDelegate)extendToggle.OnStateChange).Clear();
		}
		if (extendToggle != null)
		{
			((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		}
		SequencePlayer?.Clear();
		SequencePlayer = null;
		ClickCallback = null;
		BannedClickCallback = null;
	}

	public void SetClickCallback(Action<MechaPartPaintDyeColorItemData> callback)
	{
		ClickCallback = callback;
	}

	public void SetBannedClickCallback(Action<MechaPartPaintDyeColorItemData> callback)
	{
		BannedClickCallback = callback;
	}

	public override void Refresh(MechaPartPaintDyeColorItemData data, bool isSelected, int gridIndex)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		IsSelected = data.IsSelected;
		IsBanned = data.IsBanned;
		UUISprite sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetColor(string.IsNullOrEmpty(data.ColorValue) ? FColor.White : ((data.DyeColorId == 0) ? FColor.FromHex((data.ColorValue.Length == 6) ? (data.ColorValue + "FF") : data.ColorValue) : MechaSystemUtil.GetDyeColorDisplayColor((data.ColorValue.Length == 6) ? (data.ColorValue + "FF") : data.ColorValue)));
		}
		RefreshLockAnim((!data.IsBanned && !data.IsOwned) ? new int?(data.DyeColorId) : ((int?)null));
		if (data.IsNewUnlock)
		{
			data.IsNewUnlock = false;
			UniTaskExtensions.Forget(PlayUnlockAsync(data.DyeColorId));
		}
		else if (IsUnlockPlaying && UnlockingDyeColorId != data.DyeColorId)
		{
			StopUnlock();
		}
		RefreshLockState(data);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(data.IsSelected ? 1 : 0), false, false, false);
		}
		RefreshPreviewSelected(data.IsSelected && !data.IsOwned && !data.IsBanned);
	}

	private void RefreshLockState(MechaPartPaintDyeColorItemData data)
	{
		bool flag = data.IsOwned && !IsUnlockPlaying;
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(data.IsBanned);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(!data.IsBanned && !flag);
		}
		UUIItem? item3 = GetItem(2);
		if (item3 != null)
		{
			item3.SetUIActive((!data.IsBanned & flag) && data.IsDefault);
		}
		UUIItem? item4 = GetItem(3);
		if (item4 != null)
		{
			item4.SetUIActive((!data.IsBanned & flag) && !data.IsDefault && data.IsSelected);
		}
		RefreshLockAnim((!data.IsBanned && !data.IsOwned) ? new int?(data.DyeColorId) : ((int?)null));
	}

	private void RefreshLockAnim(int? lockedDyeColorId)
	{
		if (LockAnimDyeColorId != lockedDyeColorId)
		{
			LockAnimDyeColorId = lockedDyeColorId;
			if (lockedDyeColorId.HasValue)
			{
				SequencePlayer?.PlayOrReplaySequenceByName("Lock");
			}
			else
			{
				SequencePlayer?.StopSequenceByKey("Lock");
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlayUnlockAsync_003Ed__19))]
	private UniTask PlayUnlockAsync(int dyeColorId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayUnlockAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.dyeColorId = dyeColorId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayUnlockAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void StopUnlock()
	{
		IsUnlockPlaying = false;
		SequencePlayer?.StopSequenceByKey("Unlock", needEvent: false, toLastFrame: true);
	}

	private void RefreshPreviewSelected(bool isPreviewSelected)
	{
		if (IsPreviewSelected != isPreviewSelected)
		{
			IsPreviewSelected = isPreviewSelected;
			UUISprite? sprite = GetSprite(6);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(isPreviewSelected);
			}
			if (isPreviewSelected)
			{
				SequencePlayer?.PlayOrReplaySequenceByName("Sel");
			}
			else
			{
				SequencePlayer?.StopSequenceByKey("Sel");
			}
		}
	}

	private bool CanExecuteChange()
	{
		if (Data == null)
		{
			return false;
		}
		if (IsBanned)
		{
			BannedClickCallback?.Invoke(Data);
			return false;
		}
		return !IsSelected;
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && Data != null)
		{
			ClickCallback?.Invoke(Data);
		}
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MechaPartSelectItem : GridProxyAbstract<MechaPartSelectItemData>
{
	private enum EComponent
	{
		Toggle,
		QualitySprite,
		IconTexture,
		BanPnl,
		LockPnl,
		SelectPnl,
		PreviewPnl,
		ChromaPnl,
		DefaultPnl,
		DyePnl
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayUnlockAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaPartSelectItem _003C_003E4__this;

		public int partId;

		private int _003CanimVersion_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaPartSelectItem mechaPartSelectItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d5;
				}
				if (mechaPartSelectItem.SequencePlayer != null)
				{
					_003CanimVersion_003E5__2 = ++mechaPartSelectItem.UnlockAnimVersion;
					mechaPartSelectItem.IsUnlockPlaying = true;
					mechaPartSelectItem.UnlockingPartId = partId;
					mechaPartSelectItem.UnlockAnimPlayedCallback?.Invoke(partId);
					UniTask val2 = mechaPartSelectItem.SequencePlayer.PlaySequenceAsync("Unlock", new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayUnlockAsync_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_00d5;
				}
				goto end_IL_000e;
				IL_00d5:
				val.GetResult();
				if (!mechaPartSelectItem.IsDestroyOrDestroying && _003CanimVersion_003E5__2 == mechaPartSelectItem.UnlockAnimVersion)
				{
					mechaPartSelectItem.IsUnlockPlaying = false;
					if (mechaPartSelectItem.Data != null)
					{
						mechaPartSelectItem.RefreshLockState(mechaPartSelectItem.Data);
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

	private int PartId;

	private bool IsConflict;

	private bool IsEquipped;

	private int ConflictPartId;

	private MechaPartSelectItemData? Data;

	private bool IsUnlockPlaying;

	private int UnlockingPartId;

	private int UnlockAnimVersion;

	private int? LockAnimPartId;

	private UiSequencePlayer? SequencePlayer;

	private Action<int>? ClickCallback;

	private Action<int, int>? ConflictClickCallback;

	private Action<int>? UnlockAnimPlayedCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem))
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
		ConflictClickCallback = null;
		UnlockAnimPlayedCallback = null;
	}

	public void SetClickCallback(Action<int> callback)
	{
		ClickCallback = callback;
	}

	public void SetConflictClickCallback(Action<int, int> callback)
	{
		ConflictClickCallback = callback;
	}

	public void SetUnlockAnimPlayedCallback(Action<int> callback)
	{
		UnlockAnimPlayedCallback = callback;
	}

	public override void Refresh(MechaPartSelectItemData data, bool isSelected, int gridIndex)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		PartId = data.PartId;
		IsConflict = data.IsConflict;
		ConflictPartId = data.ConflictPartId;
		IsEquipped = data.IsEquipped;
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(data.PartId);
		object path;
		MechaPart valueOrDefault;
		if (!partConfig.HasValue)
		{
			path = null;
		}
		else
		{
			valueOrDefault = partConfig.GetValueOrDefault();
			path = valueOrDefault.QualityBg;
		}
		TrySetSpriteByPath((string?)path, GetSprite(1), setSize: false);
		object path2;
		if (!partConfig.HasValue)
		{
			path2 = null;
		}
		else
		{
			valueOrDefault = partConfig.GetValueOrDefault();
			path2 = valueOrDefault.Icon;
		}
		TrySetTextureByPath((string?)path2, GetTexture(2));
		RefreshLockAnim((!data.IsOwned) ? new int?(data.PartId) : ((int?)null));
		if (data.IsNewUnlock)
		{
			UniTaskExtensions.Forget(PlayUnlockAsync(data.PartId));
		}
		else if (IsUnlockPlaying && UnlockingPartId != data.PartId)
		{
			StopUnlock();
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(data.IsConflict);
		}
		RefreshLockState(data);
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(data.IsEquipped);
		}
		UUIItem? item3 = GetItem(8);
		if (item3 != null)
		{
			item3.SetUIActive(data.IsDefault);
		}
		SetSelected(isSelected);
	}

	private void RefreshLockState(MechaPartSelectItemData data)
	{
		bool flag = data.IsOwned && !IsUnlockPlaying;
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(flag && data.HasAppliedChroma);
		}
		UUIItem? item3 = GetItem(9);
		if (item3 != null)
		{
			item3.SetUIActive(flag && data.HasAppliedDye);
		}
		RefreshLockAnim((!data.IsOwned) ? new int?(data.PartId) : ((int?)null));
	}

	private void RefreshLockAnim(int? lockedPartId)
	{
		if (LockAnimPartId != lockedPartId)
		{
			LockAnimPartId = lockedPartId;
			if (lockedPartId.HasValue)
			{
				SequencePlayer?.PlayOrReplaySequenceByName("Lock");
			}
			else
			{
				SequencePlayer?.StopSequenceByKey("Lock");
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlayUnlockAsync_003Ed__23))]
	private UniTask PlayUnlockAsync(int partId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayUnlockAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.partId = partId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayUnlockAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void StopUnlock()
	{
		UnlockAnimVersion++;
		IsUnlockPlaying = false;
		SequencePlayer?.StopSequenceByKey("Unlock", needEvent: false, toLastFrame: true);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(isSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(isSelected: false);
	}

	private void SetSelected(bool isSelected)
	{
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(isSelected && !IsEquipped);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
	}

	private bool CanExecuteChange()
	{
		if (!IsConflict)
		{
			return true;
		}
		ConflictClickCallback?.Invoke(PartId, ConflictPartId);
		return false;
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ClickCallback?.Invoke(GridIndex);
		}
	}
}

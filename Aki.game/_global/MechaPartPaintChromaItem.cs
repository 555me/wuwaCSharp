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

public class MechaPartPaintChromaItem : GridProxyAbstract<MechaPartPaintChromaItemData>
{
	private enum EComponent
	{
		Toggle,
		ChromaText,
		ChromaTexture,
		NiagaraItem,
		NormalPnl,
		LockPnl,
		BanPnl,
		NotSupportPnl
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayUnlockAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaPartPaintChromaItem _003C_003E4__this;

		public int chromaId;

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
			MechaPartPaintChromaItem mechaPartPaintChromaItem = _003C_003E4__this;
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
				if (mechaPartPaintChromaItem.SequencePlayer != null)
				{
					mechaPartPaintChromaItem.IsUnlockPlaying = true;
					mechaPartPaintChromaItem.UnlockingChromaId = chromaId;
					UniTask val2 = mechaPartPaintChromaItem.SequencePlayer.PlaySequenceAsync("Unlock", new CustomPromise<bool>(), blockClick: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayUnlockAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_00a0;
				}
				goto end_IL_000e;
				IL_00a0:
				val.GetResult();
				if (!mechaPartPaintChromaItem.IsDestroyOrDestroying)
				{
					mechaPartPaintChromaItem.IsUnlockPlaying = false;
					if (mechaPartPaintChromaItem.Data != null)
					{
						mechaPartPaintChromaItem.RefreshLockState(mechaPartPaintChromaItem.Data);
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

	private int ChromaId;

	private bool Selectable;

	private bool IsSelected;

	private MechaPartPaintChromaItemData? Data;

	private bool IsUnlockPlaying;

	private int UnlockingChromaId;

	private int? LockAnimChromaId;

	private UiSequencePlayer? SequencePlayer;

	private Action<int>? ClickCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem))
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
	}

	public void SetClickCallback(Action<int> callback)
	{
		ClickCallback = callback;
	}

	public override void Refresh(MechaPartPaintChromaItemData data, bool isSelected, int gridIndex)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		ChromaId = data.ChromaId;
		IsSelected = data.IsSelected;
		Selectable = !data.IsBanned;
		if (data.IsReset)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "MechaDiy_PaintChromaReset");
		}
		else
		{
			Nullable chromaConfig = MechaSystemConfig.Instance.GetChromaConfig(data.ChromaId);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			object obj;
			MechaChroma valueOrDefault;
			if (!chromaConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = chromaConfig.GetValueOrDefault();
				obj = valueOrDefault.Name;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			instance.SetLocalTextNew(text, (string?)obj);
			object path;
			if (!chromaConfig.HasValue)
			{
				path = null;
			}
			else
			{
				valueOrDefault = chromaConfig.GetValueOrDefault();
				path = valueOrDefault.IconTexture;
			}
			TrySetTextureByPath((string?)path, GetTexture(2));
		}
		RefreshLockAnim((!data.IsBanned && !data.IsOwned) ? new int?(data.ChromaId) : ((int?)null));
		if (data.IsNewUnlock)
		{
			data.IsNewUnlock = false;
			UniTaskExtensions.Forget(PlayUnlockAsync(data.ChromaId));
		}
		else if (IsUnlockPlaying && UnlockingChromaId != data.ChromaId)
		{
			StopUnlock();
		}
		RefreshLockState(data);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(data.IsSelected ? 1 : 0), false, false, false);
		}
	}

	private void RefreshLockState(MechaPartPaintChromaItemData data)
	{
		bool isBanned = data.IsBanned;
		bool flag = !isBanned && (!data.IsOwned || IsUnlockPlaying);
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(isBanned);
		}
		UUIItem? item3 = GetItem(5);
		if (item3 != null)
		{
			item3.SetUIActive(flag);
		}
		UUIItem? item4 = GetItem(4);
		if (item4 != null)
		{
			item4.SetUIActive(!isBanned && !flag);
		}
		RefreshLockAnim((!isBanned && !data.IsOwned) ? new int?(data.ChromaId) : ((int?)null));
	}

	private void RefreshLockAnim(int? lockedChromaId)
	{
		if (LockAnimChromaId != lockedChromaId)
		{
			LockAnimChromaId = lockedChromaId;
			if (lockedChromaId.HasValue)
			{
				SequencePlayer?.PlayOrReplaySequenceByName("Lock");
			}
			else
			{
				SequencePlayer?.StopSequenceByKey("Lock");
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlayUnlockAsync_003Ed__17))]
	private UniTask PlayUnlockAsync(int chromaId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayUnlockAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.chromaId = chromaId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayUnlockAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void StopUnlock()
	{
		IsUnlockPlaying = false;
		SequencePlayer?.StopSequenceByKey("Unlock", needEvent: false, toLastFrame: true);
	}

	private bool CanExecuteChange()
	{
		if (Selectable)
		{
			return !IsSelected;
		}
		return false;
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ClickCallback?.Invoke(ChromaId);
		}
	}
}

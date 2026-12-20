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

public class MechaSceneItem : GridProxyAbstract<int>
{
	private enum EComponent
	{
		Toggle,
		SceneTexture,
		TagPnl,
		LockPnl,
		NameText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayUnlockAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSceneItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSceneItem mechaSceneItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b8;
				}
				if (mechaSceneItem.SequencePlayer != null && mechaSceneItem.SceneId.HasValue)
				{
					mechaSceneItem.IsUnlockPlaying = true;
					mechaSceneItem.RefreshLockState(mechaSceneItem.SceneId.Value);
					UniTask val2 = mechaSceneItem.SequencePlayer.PlaySequenceAsync("Unlock", new CustomPromise<bool>(), blockClick: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayUnlockAsync_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_00b8;
				}
				goto end_IL_000e;
				IL_00b8:
				val.GetResult();
				if (!mechaSceneItem.IsDestroyOrDestroying)
				{
					mechaSceneItem.IsUnlockPlaying = false;
					if (mechaSceneItem.SceneId.HasValue)
					{
						mechaSceneItem.RefreshLockState(mechaSceneItem.SceneId.Value);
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

	private int? SceneId;

	private bool IsUnlockPlaying;

	private UiSequencePlayer? SequencePlayer;

	public Action<int>? OnClickToggleBack { get; set; }

	public Func<int>? GetCurrentSceneId { get; set; }

	public Func<int, bool>? IsNewUnlockScene { get; set; }

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(GetRootItem());
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	public override void Refresh(int sceneId, bool isSelected, int gridIndex)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		SceneId = sceneId;
		GridIndex = gridIndex;
		DisplayIndex = gridIndex;
		Nullable mechaSceneConfig = MechaSystemConfig.Instance.GetMechaSceneConfig(sceneId);
		if (mechaSceneConfig.HasValue)
		{
			IsUnlockPlaying = IsNewUnlockScene?.Invoke(sceneId) ?? false;
			MechaScene value = mechaSceneConfig.Value;
			SetTextureByPath(value.SceneIcon, GetTexture(1));
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(sceneId == MechaSystemModel.Instance.GetCurrentSceneId());
			}
			RefreshLockState(sceneId);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(4);
			value = mechaSceneConfig.Value;
			instance.SetLocalTextNew(text, value.SceneName);
		}
	}

	private void RefreshLockState(int sceneId)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(IsUnlockPlaying || !MechaSystemModel.Instance.GetDiyData().IsSceneUnlocked(sceneId));
		}
	}

	[AsyncStateMachine(typeof(_003CPlayUnlockAsync_003Ed__21))]
	public UniTask PlayUnlockAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayUnlockAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayUnlockAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Clear()
	{
		SceneId = null;
	}

	public void SetToggleState(bool isSelected, bool fireEvent)
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), fireEvent, false, false);
	}

	public override object GetKey(int data, int displayIndex)
	{
		return data;
	}

	public override void OnDeselected(bool fireEvent)
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)0, false, false, false);
	}

	private bool CanExecuteChange()
	{
		if (!SceneId.HasValue)
		{
			return false;
		}
		return SceneId.Value != (GetCurrentSceneId?.Invoke() ?? 0);
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		if (SceneId.HasValue)
		{
			OnClickToggleBack?.Invoke(SceneId.Value);
		}
	}
}

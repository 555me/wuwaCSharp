using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotoLinkage;

public class MotorLinkageBackgroundItem : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorLinkageBackgroundItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorLinkageBackgroundItem motorLinkageBackgroundItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					motorLinkageBackgroundItem.StickerItemA = new MotorLinkageStickerItem();
					list.Add(motorLinkageBackgroundItem.StickerItemA.CreateThenShowByActorAsync(((UActorComponent)motorLinkageBackgroundItem.GetItem(0)).GetOwner()));
					motorLinkageBackgroundItem.StickerItemB = new MotorLinkageStickerItem();
					list.Add(motorLinkageBackgroundItem.StickerItemB.CreateThenShowByActorAsync(((UActorComponent)motorLinkageBackgroundItem.GetItem(2)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	private int IpId;

	private int SelectedIndex;

	private MotorLinkageStickerItem? StickerItemA;

	private MotorLinkageStickerItem? StickerItemB;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		StickerItemA.ClickToggleCallback = () =>
		{
			OnToggleClick(0);
		};
		StickerItemB.ClickToggleCallback = () =>
		{
			OnToggleClick(1);
		};
		RefreshToggle();
		SelectFirstIncompleteToggle();
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
	}

	protected override void OnBeforeShow()
	{
		Refresh();
	}

	public void Refresh(bool skipAnim = false)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		ActivityMotorLinkageConfig.Instance.GetIpConfig(IpId);
		RefreshToggle();
		if (!skipAnim)
		{
			LevelSequencePlayer?.PlaySequencePurely("Start");
		}
	}

	private void RefreshToggle()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		MotorLinkageIp ipConfig = ActivityMotorLinkageConfig.Instance.GetIpConfig(IpId);
		StickerItemA?.Refresh(ipConfig.IpStickerList(0));
		StickerItemB?.Refresh(ipConfig.IpStickerList(1));
	}

	public void SetIpId(int ipId)
	{
		IpId = ipId;
	}

	private void OnToggleClick(int index)
	{
		if (index == 0)
		{
			StickerItemB?.SetToggleSelect(isSelected: false);
		}
		else
		{
			StickerItemA?.SetToggleSelect(isSelected: false);
		}
		SelectedIndex = index;
		LevelSequencePlayer?.PlayOrReplaySequenceByName("Switch");
	}

	public void RefreshTexture()
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(SelectedIndex == 0);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(SelectedIndex == 1);
		}
	}

	private void SelectFirstIncompleteToggle()
	{
		if (StickerItemA != null && !StickerItemA.IsReceived())
		{
			StickerItemA.SetToggleSelect(isSelected: true, true);
		}
		else if (StickerItemB != null && !StickerItemB.IsReceived())
		{
			StickerItemB.SetToggleSelect(isSelected: true, true);
		}
		else
		{
			StickerItemA?.SetToggleSelect(isSelected: true, true);
		}
		RefreshTexture();
	}
}

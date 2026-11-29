using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleDiyFrameItem : GridProxyAbstract<MotorcycleDiyFrameItemData>
{
	private class EFrameItemComponent
	{
		public const int TogFrame = 0;

		public const int TexIcon = 1;

		public const int TexQuality1 = 2;

		public const int TexQuality2 = 3;

		public const int PnlSelect = 4;

		public const int Pnllock = 5;

		public const int NewItem = 6;

		public const int BanItem = 7;

		public const int PreviewItem = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleDiyFrameItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleDiyFrameItem motorcycleDiyFrameItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					motorcycleDiyFrameItem.SeqPlayer = new LevelSequencePlayer(motorcycleDiyFrameItem.RootItem);
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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

	private int FrameId;

	private LevelSequencePlayer? SeqPlayer;

	private EOutLookState? CurrentState;

	public Action<int, UUIExtendToggle, UUIItem>? OnClickToggleBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickItem)) };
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

	public override void Refresh(MotorcycleDiyFrameItemData data, bool isSelected, int gridIndex)
	{
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		bool flag = FrameId != data.ItemId;
		FrameId = data.ItemId;
		UUITexture texture = GetTexture(1);
		UUITexture texture2 = GetTexture(2);
		UUITexture texture3 = GetTexture(3);
		UUIItem item = GetItem(4);
		UUIItem item2 = GetItem(5);
		UUIItem item3 = GetItem(6);
		UUIItem item4 = GetItem(7);
		UUIItem item5 = GetItem(8);
		item.SetUIActive(false);
		item3.SetUIActive(false);
		item4.SetUIActive(false);
		item5.SetUIActive(false);
		bool flag2 = MotorcycleDiyModel.Instance.GetSelectedFrameId() == data.ItemId;
		EOutLookState frameState = MotorcycleDiyModel.Instance.GetFrameState(data.ItemId);
		bool flag3 = !CurrentState.HasValue || CurrentState.Value != frameState;
		CurrentState = frameState;
		switch (frameState)
		{
		case EOutLookState.IsLock:
			item5.SetUIActive(flag2);
			break;
		case EOutLookState.IsBan:
			item4.SetUIActive(true);
			break;
		case EOutLookState.IsEquipped:
			item.SetUIActive(true);
			break;
		}
		if (flag | flag3)
		{
			item2.SetUIActive(frameState == EOutLookState.IsLock);
			SeqPlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
			SeqPlayer?.PlayOrReplaySequenceByName("Lock");
			if (frameState != EOutLookState.IsEquipped && MotorcycleDiyModel.Instance.CheckRedDotInViewOpenCache(data.ItemId))
			{
				MotorcycleDiyModel.Instance.RemoveRedDotInViewOpenCache(data.ItemId);
				item2.SetUIActive(true);
				SeqPlayer.PlayOrReplaySequenceByName("Unlock");
			}
		}
		Nullable motorFrameConfig = MotorDiyConfig.Instance.GetMotorFrameConfig(data.ItemId);
		if (motorFrameConfig.HasValue)
		{
			MotorDiyConfig instance = MotorDiyConfig.Instance;
			MotorFrame value = motorFrameConfig.Value;
			Nullable motorQualityConfig = instance.GetMotorQualityConfig(value.QualityId);
			if (motorQualityConfig.HasValue)
			{
				value = motorFrameConfig.Value;
				SetTextureByPath(value.ModelIconPath, texture);
				MotorQuality value2 = motorQualityConfig.Value;
				SetTextureByPath(value2.FramePath, texture2);
				value2 = motorQualityConfig.Value;
				SetTextureByPath(value2.FrameShinePath, texture3);
				EToggleState val = (EToggleState)(flag2 ? 1 : 0);
				GetExtendToggle(0).SetToggleState(val, false, false, false);
			}
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		OnClickToggleCallBack();
	}

	private void OnClickItem(EToggleState toggleState)
	{
		OnClickToggleCallBack();
	}

	private void OnClickToggleCallBack()
	{
		if (FrameId != 0)
		{
			OnClickToggleBack?.Invoke(FrameId, GetExtendToggle(0), GetItem(6));
		}
	}
}

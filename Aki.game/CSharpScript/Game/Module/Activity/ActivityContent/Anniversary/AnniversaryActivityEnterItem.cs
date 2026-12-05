using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Anniversary;

public class AnniversaryActivityEnterItem : GridProxyAbstract<AnniversarySubActivityDataBase>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayUnlockSequence_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AnniversaryActivityEnterItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AnniversaryActivityEnterItem anniversaryActivityEnterItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					anniversaryActivityEnterItem.SetLockState(isLock: true);
					if (anniversaryActivityEnterItem.SequencePlayer == null)
					{
						goto IL_009a;
					}
					UniTask val = anniversaryActivityEnterItem.SequencePlayer.PlaySequenceAsync("Unlock", new CustomPromise<bool>());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayUnlockSequence_003Ed__11>(ref val2, ref this);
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
				goto IL_009a;
				IL_009a:
				anniversaryActivityEnterItem.SetLockState(isLock: false);
				if (anniversaryActivityEnterItem.Data != null)
				{
					(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)38) as ServerStorageSet)?.Add(anniversaryActivityEnterItem.Data.GetActivityId());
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

	protected AnniversarySubActivityDataBase? Data;

	private Action<int>? ClickCallback;

	public LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIItem)),
			(5, typeof(UUITexture)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUITexture)),
			(9, typeof(UUIText)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIText)),
			(13, typeof(UUIItem)),
			(14, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClick)) };
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
	}

	public void SetClickCallback(Action<int> callback)
	{
		ClickCallback = callback;
	}

	public override void Refresh(AnniversarySubActivityDataBase? data, bool isSelected, int gridIndex)
	{
		Refresh(data);
	}

	public void Refresh(AnniversarySubActivityDataBase? data)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			SetLockState(isLock: true);
			return;
		}
		Data = data;
		EAnniversaryActivityState currentState = data.GetCurrentState();
		bool flag = data.NeedPlayUnlockSequence();
		bool lockState = (currentState == EAnniversaryActivityState.Lock || currentState == EAnniversaryActivityState.Close) | flag;
		Nullable anniversaryEntranceById = AnniversaryActivityConfig.Instance.GetAnniversaryEntranceById((int)data.GetSubId());
		if (anniversaryEntranceById.HasValue)
		{
			AnniversaryEntrance value = anniversaryEntranceById.Value;
			SetTextureByPath(value.IconPath, GetTexture(3));
		}
		Nullable activityConfig = ActivityConfig.Instance.GetActivityConfig(data.GetActivityId());
		if (activityConfig.HasValue)
		{
			UUIText? text = GetText(12);
			if (text != null)
			{
				Activity value2 = activityConfig.Value;
				text.ShowTextNew(value2.Title);
			}
		}
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		SetLockState(lockState);
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUITexture? texture = GetTexture(5);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		RefreshRedDotItem();
		RefreshFinished();
		ChildUpdateStateInfo();
		OnTipsTimerTick();
	}

	public void OnTipsTimerTick()
	{
		if (Data?.GetCurrentState() == EAnniversaryActivityState.Lock)
		{
			RefreshTimeText();
		}
		else
		{
			ChildUpdateTips();
		}
	}

	public void RefreshTimeText()
	{
		if (Data == null)
		{
			return;
		}
		long getUnlockTime = Data.GetUnlockTime;
		double serverTime = TimeUtil.Instance.GetServerTime();
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(getUnlockTime > 0 && serverTime < (double)getUnlockTime);
		}
		if (getUnlockTime <= 0 || !(serverTime < (double)getUnlockTime))
		{
			return;
		}
		string text2 = TextConfig.Instance.GetMultiTextByKey("Activity_Anniversary2 _Countdown") ?? "";
		string remainTimeText = ActivityModel.Instance.GetRemainTimeText(getUnlockTime, text2);
		if (!string.IsNullOrEmpty(remainTimeText))
		{
			UUIText? text3 = GetText(1);
			if (text3 != null)
			{
				text3.SetText(remainTimeText, true);
			}
		}
	}

	private void OnClick()
	{
		if (Data != null)
		{
			ClickCallback?.Invoke((int)Data.GetSubId());
		}
	}

	[AsyncStateMachine(typeof(_003CPlayUnlockSequence_003Ed__11))]
	public UniTask PlayUnlockSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayUnlockSequence_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayUnlockSequence_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetLockState(bool isLock)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(isLock);
		}
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(isLock);
		}
		UUIItem? item3 = GetItem(11);
		if (item3 != null)
		{
			item3.SetUIActive(!isLock);
		}
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			((UUIBatchGeometryRenderable)texture).SetIsGray(isLock);
		}
	}

	public void RefreshRedDotItem()
	{
		bool valueOrDefault = Data?.GetActivityData()?.RedPointShowState == true;
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetUIActive(valueOrDefault);
		}
	}

	public void RefreshFinished()
	{
		bool valueOrDefault = Data?.GetActivityData()?.FinishShowState == true;
		UUITexture? texture = GetTexture(14);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(valueOrDefault);
		}
	}

	public virtual void ChildUpdateStateInfo()
	{
	}

	public virtual void ChildUpdateTips()
	{
	}
}

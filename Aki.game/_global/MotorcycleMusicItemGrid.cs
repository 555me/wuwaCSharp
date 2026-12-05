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

public class MotorcycleMusicItemGrid : GridProxyAbstract<IMusicUiData>
{
	private class EMusicComponents
	{
		public const int Tog = 0;

		public const int TxtListName = 1;

		public const int TxtListName1 = 2;

		public const int TogLike = 3;

		public const int UiItemTagNew = 4;

		public const int SpriteStatePlay = 5;

		public const int SpriteStatePlaying = 6;

		public const int SpriteLock = 7;

		public const int PanelPause = 8;

		public const int SprTimeLimit = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshMusicDurationAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int musicId;

		public MotorcycleMusicItemGrid _003C_003E4__this;

		private Awaiter<float> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleMusicItemGrid motorcycleMusicItemGrid = _003C_003E4__this;
			try
			{
				Awaiter<float> val;
				if (num != 0)
				{
					val = PhonographModel.Instance.GetMusicDuration(musicId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<float>, _003CRefreshMusicDurationAsync_003Ed__13>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				float result = val.GetResult();
				UUIText? text = motorcycleMusicItemGrid.GetText(2);
				if (text != null)
				{
					text.SetText(TimeUtil.Instance.GetTimeDataFormat((int)result), true);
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

	public Action<int>? OnClickCallback;

	public Action<int>? OnClickLikeCallback;

	private int Id = -1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIExtendToggle)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUISprite)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action<EToggleState>(OnExtendToggleTogDiscList)),
			(3, new Action<EToggleState>(OnExtendToggleTogLike))
		};
	}

	public override void OnSelected(bool fireEvent)
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)0, false, false, false);
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).OnUndeterminedClicked.Add((Action)OnTogLockClick);
	}

	private void OnTogLockClick()
	{
		if (Id != -1)
		{
			UiManager.Instance.OpenView(EUiViewName.MotorcycleMusicDetailView, Id);
		}
	}

	private void OnExtendToggleTogDiscList(EToggleState toggleState)
	{
		if (Id != -1 && MotorcycleMusicPlayerModel.Instance.IsMusicUnlock(Id))
		{
			OnClickCallback?.Invoke(Id);
		}
	}

	private void OnExtendToggleTogLike(EToggleState toggleState)
	{
		if (Id != -1)
		{
			if (!MotorcycleMusicPlayerModel.Instance.IsMusicUnlock(Id))
			{
				RefreshLikeToggle();
				UiManager.Instance.OpenView(EUiViewName.MotorcycleMusicDetailView, Id);
			}
			else
			{
				OnClickLikeCallback?.Invoke(Id);
			}
		}
	}

	private void RefreshLikeToggle()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(3);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(MotorcycleMusicPlayerModel.Instance.IsMusicFavorite(Id) ? 1 : 0), false, true, false);
		}
	}

	public override void Refresh(IMusicUiData data, bool isSelected, int gridIndex)
	{
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		Id = data.Id;
		int id = data.Id;
		Nullable val = PhonographConfig.Instance?.GetMusicById(id);
		if (val.HasValue)
		{
			Id = id;
			bool flag = MotorcycleMusicPlayerModel.Instance.IsMusicUnlock(id);
			bool flag2 = flag && MotorcycleMusicPlayerModel.Instance.GetCurPlayMusicId() == id;
			bool isPause = MotorcycleMusicPlayerModel.Instance.GetIsPause();
			RefreshLikeToggle();
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(MotorcycleMusicPlayerModel.Instance.IsMusicNew(Id));
			}
			GetExtendToggle(0).SetToggleStateForce((EToggleState)((MotorcycleMusicPlayerModel.Instance.GetCurPlayMusicId() == Id) ? 1 : 0), false, false, true);
			if (!flag)
			{
				GetExtendToggle(0).SetToggleStateForce((EToggleState)2, false, false, false);
			}
			UUISprite? sprite = GetSprite(7);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(!flag);
			}
			UUIItem? item2 = GetItem(6);
			if (item2 != null)
			{
				item2.SetUIActive(flag2 && !isPause);
			}
			UUIItem? item3 = GetItem(5);
			if (item3 != null)
			{
				item3.SetUIActive(flag && !flag2);
			}
			UUIItem? item4 = GetItem(8);
			if (item4 != null)
			{
				item4.SetUIActive(flag2 & isPause);
			}
			UUIText? text = GetText(1);
			if (text != null)
			{
				PhonographMusic value = val.Value;
				text.ShowTextNew(value.Title);
			}
			bool uIActive = MotorcycleMusicPlayerModel.Instance.IsTimeLimitMusic(Id);
			UUIItem? item5 = GetItem(9);
			if (item5 != null)
			{
				item5.SetUIActive(uIActive);
			}
			UUIItem val2 = ((ULGUIBehaviour)GetExtendToggle(3)).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(flag);
			}
			RefreshMusicDurationAsync(Id);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshMusicDurationAsync_003Ed__13))]
	private UniTask RefreshMusicDurationAsync(int musicId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshMusicDurationAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.musicId = musicId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshMusicDurationAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.GameMainView.DangoBrawl.Item;

public class DangoBrawlBattleBuffItem : GridProxyAbstract<DangoBrawlBattleBuffItemData>
{
	private enum EComp
	{
		TexBuffDisactive,
		TexBuffActive,
		TxtBuffNum,
		BtnBuffDetail,
		BuffDetailTips
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateBuffTips_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBattleBuffItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBattleBuffItem dangoBrawlBattleBuffItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoBrawlBattleBuffItem.BuffTips = new DangoBrawlSmallTips();
					UniTask val = dangoBrawlBattleBuffItem.BuffTips.CreateByActorAsync(((UActorComponent)dangoBrawlBattleBuffItem.GetItem(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateBuffTips_003Ed__14>(ref val2, ref this);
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
				dangoBrawlBattleBuffItem.BuffTips.SetUiActive(visibility: false);
				UUIButtonComponent? button = dangoBrawlBattleBuffItem.GetButton(3);
				if (button != null)
				{
					button.OnPointEnterCallBack.Bind((Action)dangoBrawlBattleBuffItem.OnBuffTipsPointEnter);
				}
				if (button != null)
				{
					button.OnPointExitCallBack.Bind((Action)dangoBrawlBattleBuffItem.OnBuffTipsPointExit);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadAllTextures_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBattleBuffItem _003C_003E4__this;

		public string grayIcon;

		public string icon;

		public string holdIcon;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBattleBuffItem dangoBrawlBattleBuffItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00df;
				}
				UUITexture texture = dangoBrawlBattleBuffItem.GetTexture(0);
				UUITextureTransitionComponent uiTextureTransitionComponent = dangoBrawlBattleBuffItem.GetUiTextureTransitionComponent(1);
				if (texture != null && uiTextureTransitionComponent != null)
				{
					UniTask val2 = UniTask.WhenAll(new UniTask[4]
					{
						dangoBrawlBattleBuffItem.SetTextureAsync(grayIcon, texture),
						dangoBrawlBattleBuffItem.SetTextureTransitionByPath(icon, uiTextureTransitionComponent, (EUISelectableSelectionState)0),
						dangoBrawlBattleBuffItem.SetTextureTransitionByPath(holdIcon, uiTextureTransitionComponent, (EUISelectableSelectionState)1),
						dangoBrawlBattleBuffItem.SetTextureTransitionByPath(holdIcon, uiTextureTransitionComponent, (EUISelectableSelectionState)2)
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadAllTextures_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_00df;
				}
				goto end_IL_000e;
				IL_00df:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBattleBuffItem _003C_003E4__this;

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
			DangoBrawlBattleBuffItem dangoBrawlBattleBuffItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = dangoBrawlBattleBuffItem.CreateBuffTips();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshInternal_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBattleBuffItem _003C_003E4__this;

		public DangoBrawlBattleBuffItemData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBattleBuffItem dangoBrawlBattleBuffItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010f;
				}
				dangoBrawlBattleBuffItem.CurBuffConfigId = data.ConfigId;
				Nullable buffConfigById = DangoBrawlConfig.Instance.GetBuffConfigById(data.ConfigId);
				if (buffConfigById.HasValue)
				{
					DangoBrawlSmallTips? buffTips = dangoBrawlBattleBuffItem.BuffTips;
					DangoBrawlBuff value;
					if (buffTips != null)
					{
						value = buffConfigById.Value;
						string title = value.Name ?? string.Empty;
						value = buffConfigById.Value;
						buffTips.Refresh(title, value.Desc ?? string.Empty);
					}
					value = buffConfigById.Value;
					string grayIcon = value.GrayIcon;
					value = buffConfigById.Value;
					string icon = value.Icon;
					value = buffConfigById.Value;
					UniTask val2 = dangoBrawlBattleBuffItem.LoadAllTextures(grayIcon, icon, value.HoldIcon);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshInternal_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_010f;
				}
				goto end_IL_000e;
				IL_010f:
				val.GetResult();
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

	public Action<int>? OnClickBuff;

	private int CurBuffConfigId;

	private int CurFloorValue;

	private bool IsBuffActivate;

	private LevelSequencePlayer? SeqPlayer;

	private DangoBrawlSmallTips? BuffTips;

	private TimerHandle? TipsHoverHideTimer;

	private const string SEQ_BUFF_ADD = "BuffUp";

	private const string SEQ_BUFF_UP = "BuffStart";

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITextureTransitionComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickBtnBuffDetail));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		UUITexture? texture = GetTexture(0);
		UUITextureTransitionComponent uiTextureTransitionComponent = GetUiTextureTransitionComponent(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		if (uiTextureTransitionComponent != null)
		{
			UUIItem val = ((ULGUIBehaviour)uiTextureTransitionComponent).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
			}
		}
		SeqPlayer = new LevelSequencePlayer(GetRootItem());
	}

	protected override void OnBeforeDestroy()
	{
		ClearBuffTipsHover();
	}

	[AsyncStateMachine(typeof(_003CCreateBuffTips_003Ed__14))]
	private UniTask CreateBuffTips()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBuffTips_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBuffTips_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ClearBuffTipsHover()
	{
		CancelTipsHoverHideTimer();
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			((FScriptDelegate)button.OnPointEnterCallBack).Unbind();
		}
		if (button != null)
		{
			((FScriptDelegate)button.OnPointExitCallBack).Unbind();
		}
	}

	private void SetBuffActive(bool isActivate)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		IsBuffActivate = isActivate;
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(!isActivate);
		}
		UUITextureTransitionComponent? uiTextureTransitionComponent = GetUiTextureTransitionComponent(1);
		if (uiTextureTransitionComponent != null)
		{
			UUIItem val = ((ULGUIBehaviour)uiTextureTransitionComponent).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(isActivate);
			}
		}
		if (!isActivate)
		{
			CloseBuffTips();
		}
	}

	private void SetBuffNum(int floorValue)
	{
		CurFloorValue = floorValue;
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText((floorValue <= 0) ? string.Empty : floorValue.ToString(), true);
		}
	}

	public override void Refresh(DangoBrawlBattleBuffItemData data, bool isSelected, int gridIndex)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		SeqPlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
		UniTaskExtensions.Forget(RefreshInternal(data));
		HandleBuffByOperation(data);
	}

	[AsyncStateMachine(typeof(_003CRefreshInternal_003Ed__19))]
	private UniTask RefreshInternal(DangoBrawlBattleBuffItemData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshInternal_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshInternal_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadAllTextures_003Ed__20))]
	private UniTask LoadAllTextures(string grayIcon, string icon, string holdIcon)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadAllTextures_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.grayIcon = grayIcon;
		obj.icon = icon;
		obj.holdIcon = holdIcon;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadAllTextures_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HandleBuffByOperation(DangoBrawlBattleBuffItemData data)
	{
		EDangoBrawlBuffVisualOp? operation = data.Operation;
		if (operation.HasValue)
		{
			if (operation.HasValue)
			{
				switch (operation.GetValueOrDefault())
				{
				case EDangoBrawlBuffVisualOp.Add:
					HandleBuffAdd(data);
					break;
				case EDangoBrawlBuffVisualOp.StackChange:
					HandleBuffStackChange(data);
					break;
				case EDangoBrawlBuffVisualOp.Remove:
					HandleBuffRemove(data);
					break;
				}
			}
		}
		else
		{
			SetBuffActive(data.IsActivate);
			SetBuffNum(data.FloorValue);
		}
	}

	private void HandleBuffAdd(DangoBrawlBattleBuffItemData data)
	{
		SetBuffActive(isActivate: true);
		SetBuffNum(data.FloorValue);
		SeqPlayer?.PlayLevelSequenceByName("BuffUp");
	}

	private void HandleBuffStackChange(DangoBrawlBattleBuffItemData data)
	{
		int curFloorValue = CurFloorValue;
		int floorValue = data.FloorValue;
		SetBuffNum(floorValue);
		if (floorValue > curFloorValue)
		{
			SeqPlayer?.PlayLevelSequenceByName("BuffStart");
		}
	}

	private void HandleBuffRemove(DangoBrawlBattleBuffItemData data)
	{
		SetBuffActive(isActivate: false);
		SetBuffNum(0);
	}

	public override object GetKey(DangoBrawlBattleBuffItemData data, int displayIndex)
	{
		return data.ConfigId;
	}

	private static bool CanHoverBuffTips()
	{
		return !Info.Instance.IsMobileInputModel();
	}

	private void OnBuffTipsPointEnter()
	{
		if (CanHoverBuffTips() && IsBuffActivate)
		{
			CancelTipsHoverHideTimer();
			BuffTips?.Show(locked: false);
		}
	}

	private void OnBuffTipsPointExit()
	{
		if (CanHoverBuffTips() && IsBuffActivate)
		{
			ScheduleTipsHoverHide();
		}
	}

	private void ScheduleTipsHoverHide()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		CancelTipsHoverHideTimer();
		TipsHoverHideTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			TipsHoverHideTimer = null;
			BuffTips?.Hide();
		}), 50f, (Stat)null, (string)null, true, 1f);
	}

	private void CancelTipsHoverHideTimer()
	{
		TimerHandle? tipsHoverHideTimer = TipsHoverHideTimer;
		if (tipsHoverHideTimer != null)
		{
			tipsHoverHideTimer.Remove();
		}
		TipsHoverHideTimer = null;
	}

	private void CloseBuffTips()
	{
		CancelTipsHoverHideTimer();
		DangoBrawlSmallTips? buffTips = BuffTips;
		if (buffTips != null && buffTips.GetActive())
		{
			BuffTips.Hide();
		}
	}

	private void OnClickBtnBuffDetail()
	{
		CloseBuffTips();
		OnClickBuff?.Invoke(CurBuffConfigId);
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sharphereal.UniTaskExtensions.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MoonSignIn;

internal class IllustratedUnLockItem : UiPanelBase
{
	private class EIllustratedUnLockItemDefine
	{
		public const int MoonTexture = 0;

		public const int MoonNameText = 1;

		public const int ShareBtn = 2;

		public const int StaticTitleText = 3;

		public const int MoonLabel1NameText = 4;

		public const int MoonLabel1DesText = 5;

		public const int MoonLabel2NameText = 6;

		public const int MoonLabel2DesText = 7;

		public const int MoonBuffNameText = 8;

		public const int MoonBuffTexture = 9;

		public const int MoonBuffUpItem = 10;

		public const int MoonDesText = 11;

		public const int BuffBtn = 12;

		public const int BuffTipsItem = 13;

		public const int BuffTipsText = 14;

		public const int BuffTipsCloseBtn = 15;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003COpenShareView_003Eb__6_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IllustratedUnLockItem _003C_003E4__this;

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
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IllustratedUnLockItem illustratedUnLockItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = illustratedUnLockItem.OpenShareViewAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COpenShareView_003Eb__6_0_003Ed>(ref val2, ref this);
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
				((ULGUIBehaviour)illustratedUnLockItem.GetButton(2)).RootUIComp.Get().SetUIActive(true);
				illustratedUnLockItem.SetNextAndBackBtnUiActive?.Invoke(obj: true);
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
	private struct _003COpenShareViewAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IllustratedUnLockItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<UTexture2D> _003C_003Eu__2;

		private Awaiter<int?> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IllustratedUnLockItem illustratedUnLockItem = _003C_003E4__this;
			try
			{
				if ((uint)num > 2u)
				{
					EventSystem.Instance.Emit(EEventName.OnPreparePhotoScreenShot, p1: false);
				}
				try
				{
					Awaiter val3;
					Awaiter<UTexture2D> val2;
					Awaiter<int?> val;
					UTexture2D result;
					PhotoSaveViewParam param;
					switch (num)
					{
					default:
					{
						UniTask val4 = illustratedUnLockItem.WaitFrame();
						val3 = val4.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenShareViewAsync_003Ed__7>(ref val3, ref this);
							return;
						}
						goto IL_0091;
					}
					case 0:
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0091;
					case 1:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00f3;
					case 2:
						{
							val = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_00f3:
						result = val2.GetResult();
						param = new PhotoSaveViewParam
						{
							ScreenShot = false,
							IsHiddenBattleView = false,
							HandBookPhotoData = null,
							BabelTowerSettlementViewData = null,
							PrepareFullScreenShot = true,
							GachaData = null,
							FragmentMemory = null,
							RoleSkinData = null,
							ExternalTexture = result,
							ShareId = 1
						};
						val = UiManager.Instance.OpenViewAsync(EUiViewName.PhotoSaveView, param).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenShareViewAsync_003Ed__7>(ref val, ref this);
							return;
						}
						break;
						IL_0091:
						val3.GetResult();
						val2 = ScreenShotManager.TakeFullScreenShotToTextureAsync().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture2D>, _003COpenShareViewAsync_003Ed__7>(ref val2, ref this);
							return;
						}
						goto IL_00f3;
					}
					val.GetResult();
				}
				catch (Exception ex)
				{
					if (ex != null)
					{
						Log.Instance.ErrorWithStack((ELogModule)17, (ELogAuthor)5, "打开分享界面异常", ex, new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
					}
					else
					{
						Log.Instance.Error((ELogModule)17, (ELogAuthor)5, "打开分享界面异常", new ReadOnlySpan<(string, object)>(("error", (object)ex)));
					}
				}
				finally
				{
					if (num < 0)
					{
						EventSystem.Instance.Emit(EEventName.OnPreparePhotoScreenShot, p1: true);
					}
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
	private struct _003CWaitFrame_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTaskEx.NextFrame();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitFrame_003Ed__8>(ref val2, ref this);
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

	public Action<bool>? SetNextAndBackBtnUiActive;

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickShareBtn));
		num++;
		span2[num] = (12, new Action(OnClickBuffBtn));
		num++;
		span2[num] = (15, new Action(OnClickBuffTipsCloseBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(false);
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIButtonComponent? button = GetButton(15);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
	}

	public void RefreshItem(int moonId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		Nullable phaseOfMoonById = MoonSignInConfig.Instance.GetPhaseOfMoonById(moonId);
		if (!phaseOfMoonById.HasValue)
		{
			return;
		}
		PhaseOfMoon value = phaseOfMoonById.Value;
		MoonPhaseSelect val = MoonSignInController.Instance.GetData()?.GetMoonPhaseSelect(moonId);
		if (val != null)
		{
			SetTextureByPath(value.Texture, GetTexture(0));
			SetTextureByPath(value.BuffTexture, GetTexture(9));
			LguiUtil.Instance.SetLocalTextNew(GetText(1), value.MoonName);
			LguiUtil.Instance.SetLocalTextNew(GetText(8), value.BuffName);
			LguiUtil.Instance.SetLocalTextNew(GetText(11), value.MoonDes);
			Nullable moonLabelById = MoonSignInConfig.Instance.GetMoonLabelById(val.Label1);
			Nullable moonLabelById2 = MoonSignInConfig.Instance.GetMoonLabelById(val.Label2);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(4);
			object obj;
			MoonLabel valueOrDefault;
			if (!moonLabelById.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = moonLabelById.GetValueOrDefault();
				obj = valueOrDefault.MoonLabelName;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			instance.SetLocalTextNew(text, (string?)obj);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(6);
			object obj2;
			if (!moonLabelById2.HasValue)
			{
				obj2 = null;
			}
			else
			{
				valueOrDefault = moonLabelById2.GetValueOrDefault();
				obj2 = valueOrDefault.MoonLabelName;
			}
			if (obj2 == null)
			{
				obj2 = string.Empty;
			}
			instance2.SetLocalTextNew(text2, (string?)obj2);
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text3 = GetText(5);
			object obj3;
			if (!moonLabelById.HasValue)
			{
				obj3 = null;
			}
			else
			{
				valueOrDefault = moonLabelById.GetValueOrDefault();
				obj3 = valueOrDefault.MoonText1;
			}
			if (obj3 == null)
			{
				obj3 = string.Empty;
			}
			instance3.SetLocalTextNew(text3, (string?)obj3);
			LguiUtil instance4 = LguiUtil.Instance;
			UUIText? text4 = GetText(7);
			object obj4;
			if (!moonLabelById2.HasValue)
			{
				obj4 = null;
			}
			else
			{
				valueOrDefault = moonLabelById2.GetValueOrDefault();
				obj4 = valueOrDefault.MoonText2;
			}
			if (obj4 == null)
			{
				obj4 = string.Empty;
			}
			instance4.SetLocalTextNew(text4, (string?)obj4);
			LguiUtil.Instance.SetLocalTextNew(GetText(14), value.BuffDes);
		}
	}

	private void OnClickShareBtn()
	{
		OpenShareView();
	}

	private void OpenShareView()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(false);
		SetNextAndBackBtnUiActive?.Invoke(obj: false);
		UiAsyncTask task = new UiAsyncTask("OpenShareView", [AsyncStateMachine(typeof(_003C_003COpenShareView_003Eb__6_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COpenShareView_003Eb__6_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COpenShareView_003Eb__6_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		UniTaskExtensions.Forget(RunAsyncTask(task));
	}

	[AsyncStateMachine(typeof(_003COpenShareViewAsync_003Ed__7))]
	private UniTask OpenShareViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenShareViewAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenShareViewAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitFrame_003Ed__8))]
	private UniTask WaitFrame()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitFrame_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitFrame_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickBuffBtn()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		GetItem(13).SetUIActive(true);
		UUIButtonComponent? button = GetButton(15);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
		}
	}

	private void OnClickBuffTipsCloseBtn()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		GetItem(13).SetUIActive(false);
		UUIButtonComponent? button = GetButton(15);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
	}

	public void RefreshShareBtn()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = ChannelController.Instance.CouldShare();
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(uIActive);
	}
}

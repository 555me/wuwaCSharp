using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;
using UnrealEngine.Extension;

public class FightPhotoSaveView(UiViewInfo info) : UiViewBase(info)
{
	private enum EComponents
	{
		BtnClose,
		ToggleShowPersonalInfo,
		BtnSave,
		ItemPhoto,
		TexturePhoto,
		ItemPersonalInfo,
		ItemLeftTop,
		ItemRightBottom,
		TextFinished,
		TextureHideUi,
		ItemHideUi,
		ItemHideBtn
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass11_0
	{
		public FightPhotoSaveView _003C_003E4__this;

		public CustomPromise<object> promise;

		internal void _003CCaptureForPreviewAndMissionAsync_003Eb__0(int width, int height, in TArray<FColor> colors)
		{
			UTexture2D val = ULGUIBPLibrary.CreateTexture2DFromColors(width, height, ref colors);
			if (val != null)
			{
				UUITexture? texture = _003C_003E4__this.GetTexture(4);
				if (texture != null)
				{
					((UUITextureBase)texture).SetTexture((UTexture)(object)val);
				}
			}
			else
			{
				Log.Instance.Error((ELogModule)294, (ELogAuthor)72, "战斗拍照预览：CreateTexture2DFromColors 返回 undefined", default(ReadOnlySpan<(string, object)>));
			}
			PhotographController.Instance.TrySaveFightPhoto(width, height, colors);
			PhotographController.Instance.FightPhotoLogReport();
			_003C_003E4__this.ExitCaptureMode();
			promise.SetResult((object)null);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCaptureForPreviewAndMissionAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FightPhotoSaveView _003C_003E4__this;

		private _003C_003Ec__DisplayClass11_0 _003C_003E8__1;

		private FVector2D _003CviewportSize_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<object> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0302: Unknown result type (might be due to invalid IL or missing references)
			//IL_030a: Unknown result type (might be due to invalid IL or missing references)
			//IL_039c: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_033d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0343: Expected Obj, but got Unknown
			//IL_0361: Unknown result type (might be due to invalid IL or missing references)
			//IL_0366: Unknown result type (might be due to invalid IL or missing references)
			//IL_036a: Unknown result type (might be due to invalid IL or missing references)
			//IL_036f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0384: Unknown result type (might be due to invalid IL or missing references)
			//IL_0386: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FightPhotoSaveView fightPhotoSaveView = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val2;
				Awaiter<object> val;
				UGameScreenshotTask val4;
				FOnTakeScreenshotCaptured_ScriptDelegate val5;
				UTexture2D val6;
				switch (num)
				{
				default:
					_003C_003E8__1 = new _003C_003Ec__DisplayClass11_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003CviewportSize_003E5__2 = UWidgetLayoutLibrary.GetViewportSize((UObject)(object)GlobalData.World);
					fightPhotoSaveView.EnterCaptureMode(showMark: false);
					val3 = fightPhotoSaveView.waitForNextTick();
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCaptureForPreviewAndMissionAsync_003Ed__11>(ref val2, ref this);
						return;
					}
					goto IL_00b6;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b6;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0133;
				case 2:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0195;
				case 3:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0319;
				case 4:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0133:
					val2.GetResult();
					val3 = fightPhotoSaveView.waitForNextTick();
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCaptureForPreviewAndMissionAsync_003Ed__11>(ref val2, ref this);
						return;
					}
					goto IL_0195;
					IL_00b6:
					val2.GetResult();
					if (Info.Instance.IsPs5Platform() || Info.Instance.IsXSXPlatform())
					{
						val3 = fightPhotoSaveView.waitForNextTick();
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCaptureForPreviewAndMissionAsync_003Ed__11>(ref val2, ref this);
							return;
						}
						goto IL_0133;
					}
					_003C_003E8__1.promise = new CustomPromise<object>();
					val4 = ScreenShotManager.PrepareTakeScreenshot("", 0f, 0f, _003CviewportSize_003E5__2.X, _003CviewportSize_003E5__2.Y, saveFile: false);
					if (val4 == null)
					{
						Log.Instance.Error((ELogModule)294, (ELogAuthor)72, "战斗拍照预览：PrepareTakeScreenshot 返回 undefined", default(ReadOnlySpan<(string, object)>));
						fightPhotoSaveView.ExitCaptureMode();
						_003C_003E8__1.promise.SetResult((object)null);
						val = _003C_003E8__1.promise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003CCaptureForPreviewAndMissionAsync_003Ed__11>(ref val, ref this);
							return;
						}
						goto IL_0319;
					}
					((FMulticastScriptDelegate)val4.OnTakeScreenshotCapturedDelegate).Clear();
					val5 = delegate(int width, int height, in TArray<FColor> colors)
					{
						UTexture2D val7 = ULGUIBPLibrary.CreateTexture2DFromColors(width, height, ref colors);
						if (val7 != null)
						{
							UUITexture? texture2 = _003C_003E8__1._003C_003E4__this.GetTexture(4);
							if (texture2 != null)
							{
								((UUITextureBase)texture2).SetTexture((UTexture)(object)val7);
							}
						}
						else
						{
							Log.Instance.Error((ELogModule)294, (ELogAuthor)72, "战斗拍照预览：CreateTexture2DFromColors 返回 undefined", default(ReadOnlySpan<(string, object)>));
						}
						PhotographController.Instance.TrySaveFightPhoto(width, height, colors);
						PhotographController.Instance.FightPhotoLogReport();
						_003C_003E8__1._003C_003E4__this.ExitCaptureMode();
						_003C_003E8__1.promise.SetResult((object)null);
					};
					val4.OnTakeScreenshotCapturedDelegate.Add(val5);
					val4.TakeScreenshot();
					val = _003C_003E8__1.promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003CCaptureForPreviewAndMissionAsync_003Ed__11>(ref val, ref this);
						return;
					}
					break;
					IL_0319:
					val.GetResult();
					goto end_IL_000e;
					IL_0195:
					val2.GetResult();
					val6 = ScreenShotManager.CreateTextureFromBuffer(0, 0, (int)_003CviewportSize_003E5__2.X, (int)_003CviewportSize_003E5__2.Y);
					if (val6 != null)
					{
						UUITexture? texture = fightPhotoSaveView.GetTexture(4);
						if (texture != null)
						{
							((UUITextureBase)texture).SetTexture((UTexture)(object)val6);
						}
					}
					else
					{
						Log.Instance.Error((ELogModule)294, (ELogAuthor)72, "战斗拍照预览：CreateTextureFromBuffer 返回 undefined", default(ReadOnlySpan<(string, object)>));
					}
					PhotographController.Instance.TrySaveFightPhotoFromBuffer(0, 0, (int)_003CviewportSize_003E5__2.X, (int)_003CviewportSize_003E5__2.Y);
					PhotographController.Instance.FightPhotoLogReport();
					fightPhotoSaveView.ExitCaptureMode();
					goto end_IL_000e;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FightPhotoSaveView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FightPhotoSaveView fightPhotoSaveView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0159;
					}
					List<UniTask> list = new List<UniTask>();
					fightPhotoSaveView.MarkItem = new PhotoSaveMarkItem();
					list.Add(fightPhotoSaveView.MarkItem.CreateThenShowByActorAsync(((UActorComponent)fightPhotoSaveView.GetItem(5)).GetOwner()));
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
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
				fightPhotoSaveView.IsShowPlayerName = LocalStorage.GetGlobal(ELocalStorageGlobalKey.PhotoAndShareShowPlayerName, defaultValue: true);
				EToggleState val3 = (EToggleState)(fightPhotoSaveView.IsShowPlayerName ? 1 : 0);
				UUIExtendToggle? extendToggle = fightPhotoSaveView.GetExtendToggle(1);
				if (extendToggle != null)
				{
					extendToggle.SetToggleState(val3, false, false, false);
				}
				fightPhotoSaveView.RefreshPhotoPanel();
				UUIText? text = fightPhotoSaveView.GetText(8);
				if (text != null)
				{
					((UUIItem)text).SetUIActive(PhotographController.Instance.IsSatisfyAllConditions());
				}
				fightPhotoSaveView.RefreshSaveButton();
				PhotographController.PrepareFightPhotoCapture();
				val2 = fightPhotoSaveView.CaptureForPreviewAndMissionAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
					return;
				}
				goto IL_0159;
				IL_0159:
				val.GetResult();
				PhotographController.OnFightPhotoCaptured();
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
	private struct _003CwaitForNextTick_003Ed__30 : IAsyncStateMachine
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
					UniTask val = GameUtils.WaitFrame();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CwaitForNextTick_003Ed__30>(ref val2, ref this);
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

	private string RelativeShotPath = "";

	private bool IsShowPlayerName;

	private int CurrentTakeWidth;

	private int CurrentTakeHeight;

	private TArray<FColor>? CurrentTakeColors;

	private PhotoSaveMarkItem? MarkItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUITexture)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUITexture)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnCloseBtnClick)),
			(2, new Action(OnClickedConfirmButton)),
			(1, new Action<EToggleState>(OnClickPersonalInfoShow))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshSaveButton()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Info.Instance.IsXSXPlatform();
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!flag);
		}
	}

	[AsyncStateMachine(typeof(_003CCaptureForPreviewAndMissionAsync_003Ed__11))]
	private UniTask CaptureForPreviewAndMissionAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCaptureForPreviewAndMissionAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCaptureForPreviewAndMissionAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeHide()
	{
		base.OnBeforeHide();
		PhotographController.OnFightPhotoSaveViewClose();
	}

	private void RefreshPhotoPanel()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(3);
		FVector2D viewportSize = UWidgetLayoutLibrary.GetViewportSize((UObject)(object)GlobalData.World);
		float viewportScale = UWidgetLayoutLibrary.GetViewportScale((UObject)(object)GlobalData.World);
		item.SetWidth(viewportSize.X / (viewportScale * 1.5f));
		item.SetHeight(viewportSize.Y / (viewportScale * 1.5f));
	}

	protected override void OnAfterShow()
	{
		MarkItem?.SetUiActive(IsShowPlayerName);
		UiViewSequence?.PlaySequence("ScreenShot", blockClick: true);
	}

	private void OnClickedConfirmButton()
	{
		Log.Instance.Info((ELogModule)294, (ELogAuthor)72, "点击保存截图按钮", default(ReadOnlySpan<(string, object)>));
		if (KuroSdkController.Instance.CheckPhotoPermission())
		{
			TakeScreenshot(isSaveFile: false, OnTakePhoto, OnIOSPhotoLibraryAuthorizationCompleted, OnPhotoCompressed);
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PhotoPermissionRequest);
		Action value = () =>
		{
			if (PhotographController.Instance.CouldRequestPhotoPermission())
			{
				LocalStorage.SetGlobal(ELocalStorageGlobalKey.RequestPhotoPermissionMinTime, TimeUtil.Instance.GetServerTime() + (double?)ConfigCommonParamById.GetIntConfig("PermissionRequestsTimeId"));
				KuroSdkController.Instance.RequestPhotoPermission(OnRequestPermissionCallback);
			}
			else
			{
				OnPhotoPermissionDenied();
			}
		};
		confirmBoxDataNew.FunctionMap.Add(1, OnPhotoPermissionDenied);
		confirmBoxDataNew.FunctionMap.Add(2, value);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void TakeScreenshot(bool isSaveFile, Action<int, int, TArray<FColor>?> onTakeScreenShotCallback, Action<bool>? onIOSPhotoLibraryAuthorizationCompleted = null, Action<TArray<byte>?>? onPhotoCompressed = null)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected Obj, but got Unknown
		string photoName = GetPhotoName();
		RelativeShotPath = GetRelativeShotPath(photoName);
		string storagePath = UBlueprintPathsLibrary.ProjectUserDir() + RelativeShotPath;
		FVector2D viewportSize = UWidgetLayoutLibrary.GetViewportSize((UObject)(object)GlobalData.World);
		bool isPs5 = Info.Instance.IsPs5Platform();
		int multiplier = (isPs5 ? 1 : GetFightSafeMultiplierScale(viewportSize));
		PhotographController.PrepareFightPhotoCapture();
		EnterCaptureMode(IsShowPlayerName);
		FOnTakeScreenshotCaptured_ScriptDelegate val3 = default;
		FOnTakeScreenshotCompressed_ScriptDelegate val7 = default;
		TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
		{
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Expected Obj, but got Unknown
			//IL_00a0: Expected Obj, but got Unknown
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Expected Obj, but got Unknown
			//IL_00ef: Expected Obj, but got Unknown
			UGameScreenshotTask val = ScreenShotManager.PrepareTakeScreenshot(storagePath, 0f, 0f, viewportSize.X, viewportSize.Y, isSaveFile, viewportSize.X, viewportSize.Y, multiplier);
			if (val == null)
			{
				Log.Instance.Error((ELogModule)294, (ELogAuthor)72, "战斗拍照保存：PrepareTakeScreenshot 返回 undefined", default(ReadOnlySpan<(string, object)>));
				ExitCaptureMode();
				PhotographController.OnFightPhotoCaptured();
			}
			else
			{
				FOnTakeScreenshotCaptured_ScriptDelegate val2 = val3;
				if (val2 == null)
				{
					val3 = delegate(int width, int height, in TArray<FColor> colors)
					{
						ExitCaptureMode();
						PhotographController.OnFightPhotoCaptured();
						onTakeScreenShotCallback(width, height, colors);
					};
					FOnTakeScreenshotCaptured_ScriptDelegate val4 = val3;
					val3 = val3;
					val2 = val4;
				}
				FOnTakeScreenshotCaptured_ScriptDelegate val5 = val2;
				val.OnTakeScreenshotCapturedDelegate.Add(val5);
				if (onIOSPhotoLibraryAuthorizationCompleted != null)
				{
					val.OnIOSPhotoLibraryAuthorizationCompletedDelegate.Add(onIOSPhotoLibraryAuthorizationCompleted);
				}
				if (onPhotoCompressed != null)
				{
					FOnTakeScreenshotCompressed_ScriptDelegate val6 = val7;
					if (val6 == null)
					{
						val7 = delegate(in TArray<byte> compressedBitmap)
						{
							onPhotoCompressed(compressedBitmap);
						};
						FOnTakeScreenshotCompressed_ScriptDelegate val8 = val7;
						val7 = val7;
						val6 = val8;
					}
					FOnTakeScreenshotCompressed_ScriptDelegate val9 = val6;
					val.OnTakeScreenshotCompressedDelegate.Add(val9);
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("isSaveFile", isSaveFile);
				buffer[1] = ("multiplier", multiplier);
				instance.Info((ELogModule)294, (ELogAuthor)72, "开始战斗拍照保存截图", (ReadOnlySpan<(string, object)>)buffer);
				if (isPs5)
				{
					val.TakeScreenshot();
				}
				else
				{
					val.TakeScreenshotHighRes(multiplier);
				}
			}
		}), (Stat)null, (string)null);
	}

	private void OnTakePhoto(int width, int height, TArray<FColor>? colors)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Invalid comparison between Unknown and I4
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Invalid comparison between Unknown and I4
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Invalid comparison between Unknown and I4
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Invalid comparison between Unknown and I4
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Invalid comparison between Unknown and I4
		CurrentTakeWidth = width;
		CurrentTakeHeight = height;
		CurrentTakeColors = colors;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("width", width);
		buffer[1] = ("height", height);
		buffer[2] = ("ColorSize", colors?.Num());
		instance.Info((ELogModule)294, (ELogAuthor)72, "截图完成，截图结果进行保存", (ReadOnlySpan<(string, object)>)buffer);
		ESourcePlatformType platformType = Info.Instance.PlatformType;
		if ((int)platformType <= 2)
		{
			if ((int)platformType != 1)
			{
				if ((int)platformType != 2)
				{
					goto IL_0296;
				}
				TArray<byte> val = new TArray<byte>();
				UKuroGameScreenshotBPLibrary.ConvertColorsToBitmap(width, height, ref colors, ref val);
				TArray<byte> val2 = val;
				Log instance2 = Log.Instance;
				(string, object) reference = ("bitmapSize", val2?.Num());
				instance2.Info((ELogModule)294, (ELogAuthor)72, "截图保存至Android相册", new ReadOnlySpan<(string, object)>(in reference));
				UKuroGameScreenshotBPLibrary.SaveColorArrayToAndroidAlbum(width, height, val2);
				GenericPromptController.Instance.ShowPromptByCode("SaveGalleryPathTips");
			}
			else
			{
				if (!UKuroGameScreenshotBPLibrary.IsPhotoLibraryAuthorized())
				{
					Log.Instance.Info((ELogModule)294, (ELogAuthor)72, "没有获得IOS相册权限，请求权限，请求完成后再次尝试截图", default(ReadOnlySpan<(string, object)>));
					ScreenShotManager.RequestIOSPhotoLibraryAuthorization();
					return;
				}
				Log instance3 = Log.Instance;
				(string, object) reference2 = ("colors", colors?.Num());
				instance3.Info((ELogModule)294, (ELogAuthor)72, "截图保存IOS相册", new ReadOnlySpan<(string, object)>(in reference2));
				UKuroGameScreenshotBPLibrary.SaveColorArrayToIosAlbum(width, height, colors);
				GenericPromptController.Instance.ShowPromptByCode("SaveGalleryPathTips");
			}
		}
		else if ((int)platformType != 8)
		{
			if ((int)platformType != 10)
			{
				goto IL_0296;
			}
			TArray<byte> val3 = new TArray<byte>();
			UKuroGameScreenshotBPLibrary.CompressConvertColorsToBitmap(CurrentTakeWidth, CurrentTakeHeight, ref CurrentTakeColors, ref val3);
			TArray<byte> val4 = val3;
			Log instance4 = Log.Instance;
			(string, object) reference3 = ("bitmapSize", val4?.Num());
			instance4.Info((ELogModule)230, (ELogAuthor)72, "截图保存至鸿蒙相册", new ReadOnlySpan<(string, object)>(in reference3));
			UKuroGameScreenshotBPLibrary.SaveColorArrayToOpenHarmonyAlbum(CurrentTakeWidth, CurrentTakeHeight, val4);
			GenericPromptController.Instance.ShowPromptByCode("SaveGalleryPathTips");
		}
		goto IL_031e;
		IL_0296:
		string photoName = GetPhotoName();
		RelativeShotPath = GetRelativeShotPath(photoName);
		UKuroGameScreenshotBPLibrary.SaveScreenshot(UBlueprintPathsLibrary.ProjectUserDir() + RelativeShotPath, width, height, ref colors);
		Log.Instance.Info((ELogModule)294, (ELogAuthor)72, "截图保存至游戏安装文件夹", new ReadOnlySpan<(string, object)>(("path", (object)RelativeShotPath)));
		if (!Platform.Instance.IsCloudGame())
		{
			GenericPromptController.Instance.ShowPromptByCode("SavePathTips", RelativeShotPath);
		}
		goto IL_031e;
		IL_031e:
		ClosePhotoSaveView();
	}

	private void OnIOSPhotoLibraryAuthorizationCompleted(bool isGranted)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("isGranted", isGranted);
		buffer[1] = ("width", CurrentTakeWidth);
		buffer[2] = ("height", CurrentTakeHeight);
		buffer[3] = ("colorsSize", CurrentTakeColors?.Num());
		instance.Info((ELogModule)294, (ELogAuthor)72, "允许权限后重新截图", (ReadOnlySpan<(string, object)>)buffer);
		if (!isGranted)
		{
			ClosePhotoSaveView();
			return;
		}
		if (CurrentTakeWidth <= 0 || CurrentTakeHeight <= 0 || CurrentTakeColors == null)
		{
			ClosePhotoSaveView();
			return;
		}
		UKuroGameScreenshotBPLibrary.SaveColorArrayToIosAlbum(CurrentTakeWidth, CurrentTakeHeight, CurrentTakeColors);
		GenericPromptController.Instance.ShowPromptByCode("SaveGalleryPathTips");
		ClosePhotoSaveView();
	}

	private void OnPhotoPermissionDenied()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		ESourcePlatformType platformType = Info.Instance.PlatformType;
		if ((int)platformType != 1)
		{
			if ((int)platformType == 2)
			{
				GenericPromptController.Instance.ShowPromptByCode("Privilege_album_Android");
			}
		}
		else
		{
			GenericPromptController.Instance.ShowPromptByCode("Privilege_album_IOS");
		}
	}

	private void OnPhotoCompressed(TArray<byte>? compressedBitmap)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		Log.Instance.Info((ELogModule)294, (ELogAuthor)72, "PS Test OnPhotoCompressed", default(ReadOnlySpan<(string, object)>));
		if ((int)Info.Instance.PlatformType == 8)
		{
			string photoName = GetPhotoName();
			UGameplayStatics.ExportPngPhotoFromData(ref compressedBitmap, photoName);
		}
	}

	private void OnRequestPermissionCallback(bool isAllowed)
	{
		if (isAllowed)
		{
			TakeScreenshot(isSaveFile: false, OnTakePhoto, OnIOSPhotoLibraryAuthorizationCompleted);
		}
		else
		{
			OnPhotoPermissionDenied();
		}
	}

	private int GetFightSafeMultiplierScale(FVector2D viewportSize)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		int num = 1;
		Nullable fightPhotoSetupConfigById = PhotographConfig.Instance.GetFightPhotoSetupConfigById(1);
		if (fightPhotoSetupConfigById.HasValue)
		{
			int? fightPhotoSetupOption = FightPhotoModel.Instance.GetFightPhotoSetupOption(EFightPhotoSetupOptionType.ImageQuality);
			int num2;
			if (!fightPhotoSetupOption.HasValue)
			{
				FightPhotoSetup value = fightPhotoSetupConfigById.Value;
				num2 = value.DefaultDropDownIndex;
			}
			else
			{
				num2 = fightPhotoSetupOption.GetValueOrDefault();
			}
			Nullable config = ConfigPhotoDropDownById.GetConfig(num2, true);
			if (config.HasValue)
			{
				PhotoDropDown value2 = config.Value;
				num = int.Parse(value2.Param()[0]);
			}
		}
		int? intConfig = ConfigCommonParamById.GetIntConfig("PhotoMaxAllowedResolution");
		if (intConfig.HasValue && intConfig > 0 && Math.Max(viewportSize.X, viewportSize.Y) * (float)num > (float?)intConfig)
		{
			num = 1;
		}
		return Math.Max(1, Math.Min(4, num));
	}

	private string GetPhotoName()
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		return TimeUtil.Instance.DateFormatString2(serverTime) + ".png";
	}

	private string GetRelativeShotPath(string photoName)
	{
		return PhotographModel.Instance.SavePath + photoName;
	}

	private void ClosePhotoSaveView()
	{
		CloseMe();
	}

	private void OnClickPersonalInfoShow(EToggleState toggleState)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		LocalStorage.SetGlobal(ELocalStorageGlobalKey.PhotoAndShareShowPlayerName, (int)toggleState == 1);
		IsShowPlayerName = (int)toggleState == 1;
		MarkItem?.SetUiActive((int)toggleState == 1);
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	private void EnterCaptureMode(bool showMark)
	{
		UUIItem? rootItem = GetRootItem();
		if (rootItem != null)
		{
			rootItem.SetUIActive(false);
		}
		ULGUIBPLibrary.ResetGlobalBlurUIItem(UObjectExtensions.GetWorld((UObject)(object)GlobalData.GameInstance));
		EventSystem.Instance.Emit(EEventName.OnPhotographViewCaptureMode, p1: true, showMark);
		EventSystem.Instance.Emit(EEventName.OnPreparePhotoScreenShot, p1: false);
	}

	private void ExitCaptureMode()
	{
		EventSystem.Instance.Emit(EEventName.OnPhotographViewCaptureMode, p1: false, p2: false);
		EventSystem.Instance.Emit(EEventName.OnPreparePhotoScreenShot, p1: true);
		UUIItem? rootItem = GetRootItem();
		if (rootItem != null)
		{
			rootItem.SetUIActive(true);
		}
	}

	[AsyncStateMachine(typeof(_003CwaitForNextTick_003Ed__30))]
	private UniTask waitForNextTick()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CwaitForNextTick_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CwaitForNextTick_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}

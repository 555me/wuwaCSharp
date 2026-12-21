using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCommonRootView;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.VisualNovel;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolVisualNovelView : SolarSchoolChildViewBase, IVisualNovelView
{
	private static class EComponents
	{
		public const int AutoButton = 0;

		public const int PlayingItem = 1;

		public const int PausedItem = 2;

		public const int ReviewButton = 3;

		public const int MenuButton = 4;

		public const int DialogueItem = 5;

		public const int AccelerateButton = 6;

		public const int HideUiButton = 7;

		public const int BlurItem = 8;

		public const int LowCgItem = 9;

		public const int LowCgTexture = 10;

		public const int MiddleCgItem = 11;

		public const int MiddleCgTexture = 12;

		public const int HighCgItem = 13;

		public const int HighCgTexture = 14;

		public const int HighCgSpine = 15;

		public const int UltraFastForwardButton = 16;

		public const int IntroduceItem = 17;

		public const int HighCgPrefabRootItem = 18;

		public const int OptionRootItem = 19;

		public const int OptionLayoutItem = 20;

		public const int OptionTemplateItem = 21;

		public const int HiddenUiItem = 22;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CApplyCgAsync_003Ed__126 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IVisualNovelCgBase cgConfig;

		public SolarSchoolVisualNovelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelView solarSchoolVisualNovelView = _003C_003E4__this;
			try
			{
				Awaiter val;
				switch (num)
				{
				default:
				{
					UniTask val2;
					if (cgConfig is IVisualNovelCgClean)
					{
						val2 = solarSchoolVisualNovelView.HideCgAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CApplyCgAsync_003Ed__126>(ref val, ref this);
							return;
						}
						goto IL_0088;
					}
					IVisualNovelCgBase val3 = cgConfig;
					IVisualNovelCgLoadImage val4 = (IVisualNovelCgLoadImage)(object)((val3 is IVisualNovelCgLoadImage) ? val3 : null);
					if (val4 != null)
					{
						val2 = solarSchoolVisualNovelView.ShowCgImageAsync(val4.ImageId);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CApplyCgAsync_003Ed__126>(ref val, ref this);
							return;
						}
						goto IL_0104;
					}
					IVisualNovelCgBase val5 = cgConfig;
					IVisualNovelCgLoadPrefab val6 = (IVisualNovelCgLoadPrefab)(object)((val5 is IVisualNovelCgLoadPrefab) ? val5 : null);
					if (val6 != null)
					{
						val2 = solarSchoolVisualNovelView.ShowCgPrefabAsync(val6);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CApplyCgAsync_003Ed__126>(ref val, ref this);
							return;
						}
						goto IL_017b;
					}
					Log.Instance.Error((ELogModule)356, (ELogAuthor)44, "SolarSchoolVisualNovelView 收到不支持的 CG 配置", new ReadOnlySpan<(string, object)>(("type", (object)((object)cgConfig).GetType().Name)));
					break;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0088;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0104;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_017b;
					}
					IL_0104:
					val.GetResult();
					break;
					IL_017b:
					val.GetResult();
					break;
					IL_0088:
					val.GetResult();
					break;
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
	private struct _003CCloseCenterTextViewAsync_003Ed__114 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelView solarSchoolVisualNovelView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0081;
				}
				int? num2 = solarSchoolVisualNovelView.ClearCenterTextView();
				if (num2.HasValue)
				{
					val = UiManager.Instance.CloseViewByIdAsync(num2.Value).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseCenterTextViewAsync_003Ed__114>(ref val, ref this);
						return;
					}
					goto IL_0081;
				}
				goto end_IL_000e;
				IL_0081:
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
	private struct _003CCompleteChoiceAsync_003Ed__160 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelView _003C_003E4__this;

		public int optionIndex;

		private int _003Cversion_003E5__2;

		private VisualNovelContext _003Ccontext_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelView solarSchoolVisualNovelView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003Cversion_003E5__2 = solarSchoolVisualNovelView.ChoiceVersion;
					_003Ccontext_003E5__3 = solarSchoolVisualNovelView.VisualNovelContext;
					if (_003Ccontext_003E5__3 != null)
					{
						val2 = _003Ccontext_003E5__3.WaitUntilResumedAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCompleteChoiceAsync_003Ed__160>(ref val, ref this);
							return;
						}
						goto IL_00a1;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a1;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0156;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0156:
					val.GetResult();
					if (_003Cversion_003E5__2 == solarSchoolVisualNovelView.ChoiceVersion && !solarSchoolVisualNovelView.WaitToDestroy && !solarSchoolVisualNovelView.IsDestroyOrDestroying)
					{
						solarSchoolVisualNovelView.GetItem(19).SetUIActive(false);
						goto IL_018e;
					}
					goto end_IL_000e;
					IL_018e:
					val2 = _003Ccontext_003E5__3.WaitUntilResumedAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCompleteChoiceAsync_003Ed__160>(ref val, ref this);
						return;
					}
					break;
					IL_00a1:
					val.GetResult();
					if (_003Cversion_003E5__2 == solarSchoolVisualNovelView.ChoiceVersion && !_003Ccontext_003E5__3.IsStopped && !solarSchoolVisualNovelView.WaitToDestroy && !solarSchoolVisualNovelView.IsDestroyOrDestroying)
					{
						_003Ccontext_003E5__3.Player.NotifyChoiceCommitted();
						if (solarSchoolVisualNovelView.NormalChoicesVisible)
						{
							solarSchoolVisualNovelView.NormalChoicesInteractive = false;
							val2 = solarSchoolVisualNovelView.PlaySequenceAsyncNoStopRunning("Option_Hide");
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCompleteChoiceAsync_003Ed__160>(ref val, ref this);
								return;
							}
							goto IL_0156;
						}
						goto IL_018e;
					}
					goto end_IL_000e;
				}
				val.GetResult();
				if (!_003Ccontext_003E5__3.IsStopped && _003Cversion_003E5__2 == solarSchoolVisualNovelView.ChoiceVersion && !solarSchoolVisualNovelView.WaitToDestroy && !solarSchoolVisualNovelView.IsDestroyOrDestroying)
				{
					solarSchoolVisualNovelView.ChoiceSelected?.Invoke(optionIndex);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccontext_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccontext_003E5__3 = null;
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
	private struct _003CGetOrOpenCenterTextViewAsync_003Ed__113 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<SolarSchoolVisualNovelCenterTextView> _003C_003Et__builder;

		public SolarSchoolVisualNovelView _003C_003E4__this;

		public bool prepareFirstScreen;

		private VisualNovelContext _003Ccontext_003E5__2;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelView solarSchoolVisualNovelView = _003C_003E4__this;
			SolarSchoolVisualNovelCenterTextView result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00df;
				}
				if (solarSchoolVisualNovelView.CenterTextView != null)
				{
					result = solarSchoolVisualNovelView.CenterTextView;
				}
				else
				{
					_003Ccontext_003E5__2 = solarSchoolVisualNovelView.VisualNovelContext;
					if (_003Ccontext_003E5__2 != null && !_003Ccontext_003E5__2.IsStopped && !solarSchoolVisualNovelView.WaitToDestroy && !solarSchoolVisualNovelView.IsDestroyOrDestroying)
					{
						val = UiManager.Instance.OpenViewAsync(EUiViewName.SolarSchoolVisualNovelCenterTextView, prepareFirstScreen ? ((object)true) : null).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CGetOrOpenCenterTextViewAsync_003Ed__113>(ref val, ref this);
							return;
						}
						goto IL_00df;
					}
					result = null;
				}
				goto end_IL_000e;
				IL_00df:
				int? result2 = val.GetResult();
				if (_003Ccontext_003E5__2.IsStopped || solarSchoolVisualNovelView.VisualNovelContext != _003Ccontext_003E5__2 || solarSchoolVisualNovelView.WaitToDestroy || solarSchoolVisualNovelView.IsDestroyOrDestroying)
				{
					if (result2.HasValue)
					{
						UiManager.Instance.CloseViewById(result2.Value);
					}
					result = null;
				}
				else if (!result2.HasValue)
				{
					Log.Instance.Error((ELogModule)356, (ELogAuthor)44, "打开 SolarSchoolVisualNovelCenterTextView 失败", default(ReadOnlySpan<(string, object)>));
					result = null;
				}
				else if (!(UiManager.Instance.GetView(result2.Value) is SolarSchoolVisualNovelCenterTextView solarSchoolVisualNovelCenterTextView))
				{
					UiManager.Instance.CloseViewById(result2.Value);
					Log.Instance.Error((ELogModule)356, (ELogAuthor)44, "SolarSchoolVisualNovelCenterTextView 类型不匹配", default(ReadOnlySpan<(string, object)>));
					result = null;
				}
				else
				{
					solarSchoolVisualNovelView.CenterTextViewId = result2.Value;
					solarSchoolVisualNovelView.CenterTextView = solarSchoolVisualNovelCenterTextView;
					solarSchoolVisualNovelCenterTextView.ContinueRequested += solarSchoolVisualNovelView.OnDialogueContinueRequested;
					solarSchoolVisualNovelCenterTextView.UltraFastForwardRequested += solarSchoolVisualNovelView.OnUltraFastForwardButtonClicked;
					solarSchoolVisualNovelCenterTextView.SetUltraFastForwardButtonVisible(solarSchoolVisualNovelView.UltraFastForwardButtonVisible && !solarSchoolVisualNovelView.IsUiHidden && !solarSchoolVisualNovelView.FullScreenChoicesVisible);
					result = solarSchoolVisualNovelCenterTextView;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccontext_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccontext_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CHideCgAsync_003Ed__134 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelView _003C_003E4__this;

		private int _003Cversion_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelView solarSchoolVisualNovelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (num != 1)
					{
						_003Cversion_003E5__2 = ++solarSchoolVisualNovelView.CgVersion;
						UniTask val;
						if (solarSchoolVisualNovelView.CgPrefabItem != null)
						{
							val = solarSchoolVisualNovelView.CgPrefabItem.PlayCloseAsync();
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHideCgAsync_003Ed__134>(ref val2, ref this);
								return;
							}
							goto IL_009a;
						}
						string text = solarSchoolVisualNovelView.CgDisplayType switch
						{
							ECgDisplayType.Low => "CG_Close1", 
							ECgDisplayType.Middle => "CG_Close2", 
							ECgDisplayType.High => "CG_Close3", 
							_ => null, 
						};
						if (text == null)
						{
							goto IL_015d;
						}
						val = solarSchoolVisualNovelView.PlaySequenceAsync(text);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHideCgAsync_003Ed__134>(ref val2, ref this);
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
					goto IL_015d;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_009a;
				IL_015d:
				if (_003Cversion_003E5__2 == solarSchoolVisualNovelView.CgVersion)
				{
					solarSchoolVisualNovelView.HideCgImmediately();
				}
				goto end_IL_000e;
				IL_009a:
				val2.GetResult();
				if (_003Cversion_003E5__2 == solarSchoolVisualNovelView.CgVersion)
				{
					solarSchoolVisualNovelView.HideCgImmediately();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CHideCharacterIntroductionAsync_003Ed__124 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelView _003C_003E4__this;

		public int version;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelView solarSchoolVisualNovelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = solarSchoolVisualNovelView.PlaySequenceAsync("Sidebar_Close");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHideCharacterIntroductionAsync_003Ed__124>(ref val2, ref this);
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
				if (version == solarSchoolVisualNovelView.CharacterIntroductionVersion && !solarSchoolVisualNovelView.CharacterIntroductionVisible)
				{
					solarSchoolVisualNovelView.CharacterIntroduceItem?.Hide();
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
	private struct _003CHideDialogueAsync_003Ed__120 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelView _003C_003E4__this;

		public int version;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelView solarSchoolVisualNovelView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0077;
				}
				if (solarSchoolVisualNovelView.DialogueItem != null)
				{
					UniTask val2 = solarSchoolVisualNovelView.DialogueItem.PlayCloseSequenceAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHideDialogueAsync_003Ed__120>(ref val, ref this);
						return;
					}
					goto IL_0077;
				}
				goto end_IL_000e;
				IL_0077:
				val.GetResult();
				if (version == solarSchoolVisualNovelView.DialogueVisibilityVersion && !solarSchoolVisualNovelView.DialogueVisible && !solarSchoolVisualNovelView.IsUiHidden)
				{
					solarSchoolVisualNovelView.DialogueItem.SetUiActive(visibility: false);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplement_003Ed__93 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelView _003C_003E4__this;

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
			SolarSchoolVisualNovelView solarSchoolVisualNovelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = solarSchoolVisualNovelView.EnsureOpeningPreparedAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplement_003Ed__93>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__89 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelView solarSchoolVisualNovelView = _003C_003E4__this;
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
						goto IL_01df;
					}
					AUIBaseActor? rootActor = solarSchoolVisualNovelView.RootActor;
					solarSchoolVisualNovelView.CgBlur = ((rootActor != null) ? ((AActor)rootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiBlur.StaticClass())) : null) as TsUiBlur;
					solarSchoolVisualNovelView.SetCgBlur(enabled: false);
					solarSchoolVisualNovelView.GetItem(19).SetUIActive(false);
					solarSchoolVisualNovelView.GetItem(21).SetUIActive(false);
					solarSchoolVisualNovelView.GetItem(22).SetUIActive(false);
					UUILayoutBase layoutBase = solarSchoolVisualNovelView.GetLayoutBase(20);
					AUIBaseActor gridActor = (AUIBaseActor)((UActorComponent)solarSchoolVisualNovelView.GetItem(21)).GetOwner();
					solarSchoolVisualNovelView.NormalChoiceLayout = new GenericLayout<SolarSchoolVisualNovelNormalChoiceItem, VisualNovelChoiceOption>(layoutBase, solarSchoolVisualNovelView.CreateNormalChoiceItem, gridActor);
					solarSchoolVisualNovelView.DialogueItem = new SolarSchoolVisualNovelDialogueItem();
					solarSchoolVisualNovelView.DialogueItem.ContinueRequested += solarSchoolVisualNovelView.OnDialogueContinueRequested;
					AActor owner = ((UActorComponent)solarSchoolVisualNovelView.GetItem(5)).GetOwner();
					AActor owner2 = ((UActorComponent)solarSchoolVisualNovelView.GetItem(17)).GetOwner();
					solarSchoolVisualNovelView.CharacterIntroduceItem = new SolarSchoolCharacterIntroduceItem();
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						solarSchoolVisualNovelView.DialogueItem.CreateByActorAsync(owner),
						solarSchoolVisualNovelView.CharacterIntroduceItem.CreateByActorAsync(owner2)
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__89>(ref val, ref this);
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
				val2 = solarSchoolVisualNovelView.EnsureOpeningPreparedAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__89>(ref val, ref this);
					return;
				}
				goto IL_01df;
				IL_01df:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnPlayingCloseSequenceAsync_003Ed__100 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelView solarSchoolVisualNovelView = _003C_003E4__this;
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
						goto IL_0166;
					}
					solarSchoolVisualNovelView.CgPrefabItem?.SetPaused(paused: false);
					solarSchoolVisualNovelView.DialogueItem?.SetPaused(paused: false);
					if (solarSchoolVisualNovelView.CgDisplayType == ECgDisplayType.None && solarSchoolVisualNovelView.CgPrefabItem == null)
					{
						goto IL_00ab;
					}
					val2 = solarSchoolVisualNovelView.HideCgAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingCloseSequenceAsync_003Ed__100>(ref val, ref this);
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
				goto IL_00ab;
				IL_0166:
				val.GetResult();
				goto end_IL_000e;
				IL_00ab:
				List<UniTask> list = new List<UniTask>(2)
				{
					solarSchoolVisualNovelView.PlaySequenceAsyncNoStopRunning("Close1"),
					solarSchoolVisualNovelView.CloseCenterTextViewAsync()
				};
				if (solarSchoolVisualNovelView.DialogueVisible && solarSchoolVisualNovelView.DialogueItem != null)
				{
					list.Add(solarSchoolVisualNovelView.DialogueItem.PlayCloseSequenceAsync());
				}
				if (!solarSchoolVisualNovelView.IsUiHidden && !solarSchoolVisualNovelView.FullScreenChoicesVisible)
				{
					list.Add(solarSchoolVisualNovelView.PlaySequenceAsyncNoStopRunning("Icon_Close"));
				}
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingCloseSequenceAsync_003Ed__100>(ref val, ref this);
					return;
				}
				goto IL_0166;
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
	private struct _003COnPlayingStartSequenceAsync_003Ed__91 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelView solarSchoolVisualNovelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>(1) { solarSchoolVisualNovelView.PlaySequenceAsyncNoStopRunning("Start1") };
					if (solarSchoolVisualNovelView.DialogueVisible && solarSchoolVisualNovelView.DialogueItem != null)
					{
						list.Add(solarSchoolVisualNovelView.DialogueItem.PlayStartSequenceAsync());
					}
					if (!solarSchoolVisualNovelView.IsUiHidden && !solarSchoolVisualNovelView.FullScreenChoicesVisible)
					{
						list.Add(solarSchoolVisualNovelView.PlaySequenceAsyncNoStopRunning("Icon_Start"));
					}
					if (solarSchoolVisualNovelView.SkipStartSequence)
					{
						solarSchoolVisualNovelView.SequencePlayer.StopSequenceByKey("Start", needEvent: true, toLastFrame: true);
						solarSchoolVisualNovelView.SequencePlayer.StopSequenceByKey("Start1", needEvent: true, toLastFrame: true);
						solarSchoolVisualNovelView.SequencePlayer.StopSequenceByKey("Icon_Start", needEvent: true, toLastFrame: true);
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingStartSequenceAsync_003Ed__91>(ref val2, ref this);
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
	private struct _003CPrepareFirstScreenAsync_003Ed__112 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelContext context;

		public SolarSchoolVisualNovelView _003C_003E4__this;

		private UniTask _003CprepareTask_003E5__2;

		private Awaiter<SolarSchoolVisualNovelCenterTextView?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Invalid comparison between Unknown and I4
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Invalid comparison between Unknown and I4
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelView solarSchoolVisualNovelView = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<SolarSchoolVisualNovelCenterTextView> val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01bd;
					}
					VisualNovelItem firstItem = context.GetFirstItem();
					_003CprepareTask_003E5__2 = ((firstItem != null) ? solarSchoolVisualNovelView.PrepareAsync(firstItem) : UniTask.CompletedTask);
					Nullable val2 = firstItem?.GetInitialBlackScreenType();
					solarSchoolVisualNovelView.SkipStartSequence = (firstItem != null && (int)firstItem.Type == 17) || val2.HasValue;
					if (firstItem == null || (int)firstItem.Type != 17)
					{
						if (val2.HasValue)
						{
							context.Effects.FinishEnterBlackScreen(val2.Value);
						}
						goto IL_0169;
					}
					solarSchoolVisualNovelView.DialogueItem?.HideDialogue();
					val3 = solarSchoolVisualNovelView.GetOrOpenCenterTextViewAsync(prepareFirstScreen: true).GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<SolarSchoolVisualNovelCenterTextView>, _003CPrepareFirstScreenAsync_003Ed__112>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				SolarSchoolVisualNovelCenterTextView result = val3.GetResult();
				if ((result == null || !result.IsShow) && !context.IsStopped && solarSchoolVisualNovelView.VisualNovelContext == context && !solarSchoolVisualNovelView.WaitToDestroy && !solarSchoolVisualNovelView.IsDestroyOrDestroying)
				{
					context.Player.Fail("第二索拉学院视觉小说首屏准备失败");
				}
				goto IL_0169;
				IL_01bd:
				val.GetResult();
				goto end_IL_000e;
				IL_0169:
				val = _003CprepareTask_003E5__2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareFirstScreenAsync_003Ed__112>(ref val, ref this);
					return;
				}
				goto IL_01bd;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CprepareTask_003E5__2 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CprepareTask_003E5__2 = default;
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
	private struct _003CShowCenterTextAsync_003Ed__110 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelDialogueItem dialogueItem;

		public SolarSchoolVisualNovelView _003C_003E4__this;

		public string text;

		public EVisualNovelPlaybackMode playbackMode;

		private VisualNovelContext _003Ccontext_003E5__2;

		private Awaiter<SolarSchoolVisualNovelCenterTextView?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelView solarSchoolVisualNovelView = _003C_003E4__this;
			try
			{
				Awaiter<SolarSchoolVisualNovelCenterTextView> val2;
				Awaiter val;
				SolarSchoolVisualNovelCenterTextView result;
				switch (num)
				{
				default:
					dialogueItem.HideDialogue();
					_003Ccontext_003E5__2 = solarSchoolVisualNovelView.VisualNovelContext;
					val2 = solarSchoolVisualNovelView.GetOrOpenCenterTextViewAsync().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<SolarSchoolVisualNovelCenterTextView>, _003CShowCenterTextAsync_003Ed__110>(ref val2, ref this);
						return;
					}
					goto IL_0090;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0090;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013f;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_013f:
					val.GetResult();
					goto end_IL_000e;
					IL_0090:
					result = val2.GetResult();
					if (_003Ccontext_003E5__2 != null && !_003Ccontext_003E5__2.IsStopped && solarSchoolVisualNovelView.VisualNovelContext == _003Ccontext_003E5__2 && !solarSchoolVisualNovelView.WaitToDestroy && !solarSchoolVisualNovelView.IsDestroyOrDestroying)
					{
						UniTask val3;
						if (result == null)
						{
							val3 = dialogueItem.ShowNarrationAsync(text, playbackMode);
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCenterTextAsync_003Ed__110>(ref val, ref this);
								return;
							}
							goto IL_013f;
						}
						result.SetPlaybackRate(solarSchoolVisualNovelView.PlaybackRate);
						result.SetPaused(solarSchoolVisualNovelView.IsPaused);
						result.SetInputLocked(solarSchoolVisualNovelView.IsInputLocked);
						val3 = result.ShowTextAsync(text, playbackMode);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCenterTextAsync_003Ed__110>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccontext_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccontext_003E5__2 = null;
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
	private struct _003CShowCgImageAsync_003Ed__129 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelView _003C_003E4__this;

		public int imageId;

		private VisualNovelCgImageAssets _003Cassets_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelView solarSchoolVisualNovelView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cd;
				}
				_003Cassets_003E5__2 = solarSchoolVisualNovelView.AssetCache?.GetCgImage(imageId);
				if (_003Cassets_003E5__2 != null)
				{
					UniTask val2 = solarSchoolVisualNovelView.HideCgAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCgImageAsync_003Ed__129>(ref val, ref this);
						return;
					}
					goto IL_00cd;
				}
				Log.Instance.Error((ELogModule)356, (ELogAuthor)44, "视觉小说静态 CG 没有可用的预加载资源", new ReadOnlySpan<(string, object)>(("imageId", (object)imageId)));
				goto end_IL_000e;
				IL_00cd:
				val.GetResult();
				switch (_003Cassets_003E5__2.Level)
				{
				case "Low":
					solarSchoolVisualNovelView.ShowCgImage(9, 10, _003Cassets_003E5__2.Texture, showBlur: true);
					solarSchoolVisualNovelView.CgDisplayType = ECgDisplayType.Low;
					solarSchoolVisualNovelView.PlaySequence("CG_Start1");
					break;
				case "Middle":
					solarSchoolVisualNovelView.ShowCgImage(11, 12, _003Cassets_003E5__2.Texture, showBlur: true);
					solarSchoolVisualNovelView.CgDisplayType = ECgDisplayType.Middle;
					solarSchoolVisualNovelView.PlaySequence("CG_Start2");
					break;
				case "High":
					solarSchoolVisualNovelView.ShowCgImage(13, 14, _003Cassets_003E5__2.Texture, showBlur: false);
					solarSchoolVisualNovelView.CgDisplayType = ECgDisplayType.High;
					solarSchoolVisualNovelView.ApplyDateVisibility();
					solarSchoolVisualNovelView.PlaySequence("CG_Start3");
					break;
				default:
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("imageId", imageId);
					buffer[1] = ("level", _003Cassets_003E5__2.Level);
					instance.Error((ELogModule)356, (ELogAuthor)44, "AvgCG 的 Level 配置不支持", (ReadOnlySpan<(string, object)>)buffer);
					break;
				}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cassets_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cassets_003E5__2 = null;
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
	private struct _003CShowCgPrefabAsync_003Ed__131 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelView _003C_003E4__this;

		public IVisualNovelCgLoadPrefab config;

		private SolarSchoolVisualNovelHighCgItem _003Citem_003E5__2;

		private int _003Cversion_003E5__3;

		private UUIItem _003CparentItem_003E5__4;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_032a: Unknown result type (might be due to invalid IL or missing references)
			//IL_032f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0337: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_030f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0311: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelView solarSchoolVisualNovelView = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val2;
				bool flag;
				Awaiter<bool> val;
				switch (num)
				{
				default:
					if (solarSchoolVisualNovelView.CgPrefabItem != null && solarSchoolVisualNovelView.CurrentCgPrefabId == config.PrefabId)
					{
						val3 = solarSchoolVisualNovelView.CgPrefabItem.PlayAnimationAsync(config.AnimationName);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCgPrefabAsync_003Ed__131>(ref val2, ref this);
							return;
						}
						goto IL_00aa;
					}
					_003Citem_003E5__2 = ((solarSchoolVisualNovelView.PreparedCgPrefabId == config.PrefabId) ? solarSchoolVisualNovelView.PreparedCgPrefabItem : null);
					if (_003Citem_003E5__2 != null)
					{
						solarSchoolVisualNovelView.PreparedCgPrefabItem = null;
						solarSchoolVisualNovelView.PreparedCgPrefabId = 0;
					}
					flag = _003Citem_003E5__2 == null;
					if (!flag)
					{
						val = _003Citem_003E5__2.WaitPreparedAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowCgPrefabAsync_003Ed__131>(ref val, ref this);
							return;
						}
						goto IL_015d;
					}
					goto IL_0169;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00aa;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015d;
				case 2:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0214;
				case 3:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0214:
					val2.GetResult();
					if (!solarSchoolVisualNovelView.WaitToDestroy && !solarSchoolVisualNovelView.IsDestroyOrDestroying)
					{
						_003Cversion_003E5__3 = solarSchoolVisualNovelView.CgVersion;
						UUIItem? item = solarSchoolVisualNovelView.GetItem(13);
						_003CparentItem_003E5__4 = solarSchoolVisualNovelView.GetItem(18);
						item.SetAlpha(1f);
						item.SetUIActive(true);
						_003CparentItem_003E5__4.SetAlpha(1f);
						_003CparentItem_003E5__4.SetUIActive(true);
						solarSchoolVisualNovelView.CgPrefabItem = _003Citem_003E5__2;
						solarSchoolVisualNovelView.CurrentCgPrefabId = config.PrefabId;
						solarSchoolVisualNovelView.ApplyDateVisibility();
						_003Citem_003E5__2.SetPlaybackRate(solarSchoolVisualNovelView.PlaybackRate);
						_003Citem_003E5__2.SetPaused(solarSchoolVisualNovelView.IsPaused);
						_003Citem_003E5__2.OpenParam = config.AnimationName;
						val = _003Citem_003E5__2.ShowAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowCgPrefabAsync_003Ed__131>(ref val, ref this);
							return;
						}
						break;
					}
					_003Citem_003E5__2.Destroy();
					goto end_IL_000e;
					IL_0169:
					if (!flag)
					{
						val3 = solarSchoolVisualNovelView.HideCgAsync();
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCgPrefabAsync_003Ed__131>(ref val2, ref this);
							return;
						}
						goto IL_0214;
					}
					_003Citem_003E5__2?.Destroy();
					Log.Instance.Error((ELogModule)356, (ELogAuthor)44, "视觉小说高级 CG 预制体没有预先创建", new ReadOnlySpan<(string, object)>(("prefabId", (object)config.PrefabId)));
					goto end_IL_000e;
					IL_015d:
					flag = !val.GetResult();
					goto IL_0169;
					IL_00aa:
					val2.GetResult();
					goto end_IL_000e;
				}
				val.GetResult();
				if (_003Cversion_003E5__3 == solarSchoolVisualNovelView.CgVersion && !solarSchoolVisualNovelView.WaitToDestroy && !solarSchoolVisualNovelView.IsDestroyOrDestroying)
				{
					solarSchoolVisualNovelView.CgDisplayType = ECgDisplayType.Prefab;
					solarSchoolVisualNovelView.CgMotion.SetItem(_003CparentItem_003E5__4);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003CparentItem_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
			_003CparentItem_003E5__4 = null;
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
	private struct _003CShowCharacterDialogueAsync_003Ed__109 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelItem item;

		public SolarSchoolVisualNovelDialogueItem dialogueItem;

		public string text;

		public EVisualNovelPlaybackMode playbackMode;

		public SolarSchoolVisualNovelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelView solarSchoolVisualNovelView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d0;
				}
				if (num != 1)
				{
					UniTask val2;
					if (item.SpeakerId == 0)
					{
						Log.Instance.Error((ELogModule)356, (ELogAuthor)44, "VisualNovelTalk 缺少说话人", new ReadOnlySpan<(string, object)>(("talkId", (object)item.Id)));
						val2 = dialogueItem.ShowNarrationAsync(text, playbackMode);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCharacterDialogueAsync_003Ed__109>(ref val, ref this);
							return;
						}
						goto IL_00d0;
					}
					string speakerName = ResolveSpeakerName(item.SpeakerId);
					VisualNovelAudioEvent voice = solarSchoolVisualNovelView.VisualNovelContext?.Audio.GetVoice(item.SpeakerId);
					val2 = dialogueItem.ShowCharacterDialogueAsync(item.SpeakerId, speakerName, text, playbackMode, voice);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCharacterDialogueAsync_003Ed__109>(ref val, ref this);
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
				goto end_IL_000e;
				IL_00d0:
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
	private struct _003CShowChoicesAsync_003Ed__152 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelChoiceData choiceData;

		public SolarSchoolVisualNovelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelView solarSchoolVisualNovelView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c2;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0127;
				}
				if (choiceData.Options.Count == 0)
				{
					solarSchoolVisualNovelView.CompleteChoiceWithError("SolarSchoolVisualNovelView 没有可显示的选项");
				}
				else
				{
					VisualNovelContext visualNovelContext = solarSchoolVisualNovelView.VisualNovelContext;
					if (visualNovelContext != null)
					{
						UniTask val2;
						if ((int)choiceData.OptionGroupType == 0)
						{
							val2 = solarSchoolVisualNovelView.ShowNormalChoicesAsync(choiceData);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowChoicesAsync_003Ed__152>(ref val, ref this);
								return;
							}
							goto IL_00c2;
						}
						val2 = solarSchoolVisualNovelView.ShowFullScreenChoicesAsync(choiceData, visualNovelContext);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowChoicesAsync_003Ed__152>(ref val, ref this);
							return;
						}
						goto IL_0127;
					}
					solarSchoolVisualNovelView.CompleteChoiceWithError("打开视觉小说选项界面时没有 VisualNovelContext");
				}
				goto end_IL_000e;
				IL_0127:
				val.GetResult();
				goto end_IL_000e;
				IL_00c2:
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
	private struct _003CShowFullScreenChoicesAsync_003Ed__154 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelView _003C_003E4__this;

		public VisualNovelChoiceData choiceData;

		public VisualNovelContext context;

		private int _003Cversion_003E5__2;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelView solarSchoolVisualNovelView = _003C_003E4__this;
			try
			{
				Awaiter<int?> val;
				if (num != 0)
				{
					_003Cversion_003E5__2 = ++solarSchoolVisualNovelView.ChoiceVersion;
					solarSchoolVisualNovelView.ChoiceData = choiceData;
					solarSchoolVisualNovelView.IsChoicePending = false;
					solarSchoolVisualNovelView.FullScreenChoicesVisible = true;
					solarSchoolVisualNovelView.ApplyControlButtonVisibility();
					SolarSchoolVisualNovelChoiceViewParam param = new SolarSchoolVisualNovelChoiceViewParam(choiceData, context, solarSchoolVisualNovelView.OnChoiceSelected, solarSchoolVisualNovelView.CanSelectChoice);
					val = UiManager.Instance.OpenViewAsync(EUiViewName.SolarSchoolVisualNovelChoiceView, param).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CShowFullScreenChoicesAsync_003Ed__154>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				int? result = val.GetResult();
				if (_003Cversion_003E5__2 != solarSchoolVisualNovelView.ChoiceVersion || solarSchoolVisualNovelView.WaitToDestroy || solarSchoolVisualNovelView.IsDestroyOrDestroying || context.IsStopped)
				{
					if (result.HasValue)
					{
						UiManager.Instance.CloseViewById(result.Value);
					}
				}
				else if (!result.HasValue)
				{
					solarSchoolVisualNovelView.HideChoices();
					solarSchoolVisualNovelView.CompleteChoiceWithError("打开 SolarSchoolVisualNovelChoiceView 失败");
				}
				else
				{
					solarSchoolVisualNovelView.ChoiceViewId = result;
					if (!(UiManager.Instance.GetView(result.Value) is SolarSchoolVisualNovelChoiceView choiceView))
					{
						solarSchoolVisualNovelView.HideChoices();
						solarSchoolVisualNovelView.CompleteChoiceWithError("SolarSchoolVisualNovelChoiceView 类型不匹配");
					}
					else
					{
						solarSchoolVisualNovelView.ChoiceView = choiceView;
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
	private struct _003CShowNormalChoicesAsync_003Ed__153 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelView _003C_003E4__this;

		public VisualNovelChoiceData choiceData;

		private UUIItem _003CrootItem_003E5__2;

		private int _003Cversion_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelView solarSchoolVisualNovelView = _003C_003E4__this;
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
						goto IL_015b;
					}
					solarSchoolVisualNovelView.HideChoices();
					GenericLayout<SolarSchoolVisualNovelNormalChoiceItem, VisualNovelChoiceOption>? normalChoiceLayout = solarSchoolVisualNovelView.NormalChoiceLayout;
					_003CrootItem_003E5__2 = solarSchoolVisualNovelView.GetItem(19);
					solarSchoolVisualNovelView.NormalChoicesVisible = true;
					solarSchoolVisualNovelView.ChoiceData = choiceData;
					_003Cversion_003E5__3 = solarSchoolVisualNovelView.ChoiceVersion;
					val2 = normalChoiceLayout.RefreshByDataAsync(choiceData.Options);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowNormalChoicesAsync_003Ed__153>(ref val, ref this);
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
				if (_003Cversion_003E5__3 == solarSchoolVisualNovelView.ChoiceVersion && !solarSchoolVisualNovelView.WaitToDestroy && !solarSchoolVisualNovelView.IsDestroyOrDestroying)
				{
					_003CrootItem_003E5__2.SetUIActive(!solarSchoolVisualNovelView.IsUiHidden);
					val2 = solarSchoolVisualNovelView.PlaySequenceAsyncNoStopRunning("Option_Show");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowNormalChoicesAsync_003Ed__153>(ref val, ref this);
						return;
					}
					goto IL_015b;
				}
				goto end_IL_000e;
				IL_015b:
				val.GetResult();
				if (_003Cversion_003E5__3 == solarSchoolVisualNovelView.ChoiceVersion && !solarSchoolVisualNovelView.WaitToDestroy && !solarSchoolVisualNovelView.IsDestroyOrDestroying)
				{
					solarSchoolVisualNovelView.NormalChoicesInteractive = true;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrootItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrootItem_003E5__2 = null;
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
	private struct _003CShowTextAsync_003Ed__106 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelView _003C_003E4__this;

		public VisualNovelItem item;

		public EVisualNovelPlaybackMode playbackMode;

		private VisualNovelContext _003Ccontext_003E5__2;

		private SolarSchoolVisualNovelDialogueItem _003CdialogueItem_003E5__3;

		private string _003Ctext_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_030a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Expected I4, but got Unknown
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelView solarSchoolVisualNovelView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003Ccontext_003E5__2 = solarSchoolVisualNovelView.VisualNovelContext;
					val2 = solarSchoolVisualNovelView.EnsureOpeningPreparedAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowTextAsync_003Ed__106>(ref val, ref this);
						return;
					}
					goto IL_008f;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008f;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0162;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d8;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_023b;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02aa;
				case 5:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0162:
					val.GetResult();
					val2 = solarSchoolVisualNovelView.ShowCharacterDialogueAsync(_003CdialogueItem_003E5__3, item, _003Ctext_003E5__4, playbackMode);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowTextAsync_003Ed__106>(ref val, ref this);
						return;
					}
					goto IL_01d8;
					IL_008f:
					val.GetResult();
					if (_003Ccontext_003E5__2 != null && !_003Ccontext_003E5__2.IsStopped && solarSchoolVisualNovelView.VisualNovelContext == _003Ccontext_003E5__2)
					{
						_003CdialogueItem_003E5__3 = solarSchoolVisualNovelView.DialogueItem;
						_003Ctext_003E5__4 = ResolveText(item);
						ETalkItemType type = item.Type;
						switch (type - 13)
						{
						case 0:
							goto IL_010b;
						case 2:
							goto IL_01e4;
						case 4:
							goto IL_02b3;
						case 1:
						case 3:
							break;
						}
					}
					goto end_IL_000e;
					IL_023b:
					val.GetResult();
					val2 = _003CdialogueItem_003E5__3.ShowNarrationAsync(_003Ctext_003E5__4, playbackMode);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowTextAsync_003Ed__106>(ref val, ref this);
						return;
					}
					goto IL_02aa;
					IL_01d8:
					val.GetResult();
					goto end_IL_000e;
					IL_02aa:
					val.GetResult();
					goto end_IL_000e;
					IL_02b3:
					val2 = solarSchoolVisualNovelView.ShowCenterTextAsync(_003CdialogueItem_003E5__3, _003Ctext_003E5__4, playbackMode);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowTextAsync_003Ed__106>(ref val, ref this);
						return;
					}
					break;
					IL_010b:
					val2 = solarSchoolVisualNovelView.CloseCenterTextViewAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowTextAsync_003Ed__106>(ref val, ref this);
						return;
					}
					goto IL_0162;
					IL_01e4:
					val2 = solarSchoolVisualNovelView.CloseCenterTextViewAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowTextAsync_003Ed__106>(ref val, ref this);
						return;
					}
					goto IL_023b;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccontext_003E5__2 = null;
				_003CdialogueItem_003E5__3 = null;
				_003Ctext_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccontext_003E5__2 = null;
			_003CdialogueItem_003E5__3 = null;
			_003Ctext_003E5__4 = null;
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

	private const string VIEW_START_SEQUENCE = "Start1";

	private const string VIEW_CLOSE_SEQUENCE = "Close1";

	private const string CHARACTER_INTRODUCTION_START_SEQUENCE = "Sidebar_Start";

	private const string CHARACTER_INTRODUCTION_CLOSE_SEQUENCE = "Sidebar_Close";

	private const string LOW_CG_START_SEQUENCE = "CG_Start1";

	private const string LOW_CG_CLOSE_SEQUENCE = "CG_Close1";

	private const string MIDDLE_CG_START_SEQUENCE = "CG_Start2";

	private const string MIDDLE_CG_CLOSE_SEQUENCE = "CG_Close2";

	private const string HIGH_CG_START_SEQUENCE = "CG_Start3";

	private const string HIGH_CG_CLOSE_SEQUENCE = "CG_Close3";

	private const string EYE_OPEN_SEQUENCE = "EyeOpen";

	private const string OPTION_SHOW_SEQUENCE = "Option_Show";

	private const string OPTION_HIDE_SEQUENCE = "Option_Hide";

	private const string INPUT_MASK_TAG = "VisualNovelUltraFastForward";

	private const string CONTROL_UI_START_SEQUENCE = "Icon_Start";

	private const string CONTROL_UI_CLOSE_SEQUENCE = "Icon_Close";

	private VisualNovelContext? VisualNovelContext;

	private UniTask OpeningTask = UniTask.CompletedTask;

	private bool SkipStartSequence;

	private VisualNovelAssetCache? AssetCache;

	private float PlaybackRate = 1f;

	private bool IsPaused;

	private bool IsInputLocked;

	private SolarSchoolVisualNovelDialogueItem? DialogueItem;

	private bool DialogueVisible;

	private int DialogueVisibilityVersion;

	private SolarSchoolVisualNovelCenterTextView? CenterTextView;

	private int? CenterTextViewId;

	private SolarSchoolCharacterIntroduceItem? CharacterIntroduceItem;

	private bool CharacterIntroductionVisible;

	private int CharacterIntroductionVersion;

	private readonly VisualNovelCgMotion CgMotion = new VisualNovelCgMotion();

	private SolarSchoolVisualNovelHighCgItem? CgPrefabItem;

	private SolarSchoolVisualNovelHighCgItem? PreparedCgPrefabItem;

	private TsUiBlur? CgBlur;

	private ECgDisplayType CgDisplayType;

	private int CurrentCgPrefabId;

	private int PreparedCgPrefabId;

	private int CgVersion;

	private VisualNovelScreenEffects? ScreenEffects;

	private VisualNovelChoiceData? ChoiceData;

	private int ChoiceVersion;

	private bool IsChoicePending;

	private int? ChoiceConfirmViewId;

	private GenericLayout<SolarSchoolVisualNovelNormalChoiceItem, VisualNovelChoiceOption>? NormalChoiceLayout;

	private bool NormalChoicesVisible;

	private bool NormalChoicesInteractive;

	private SolarSchoolVisualNovelChoiceView? ChoiceView;

	private int? ChoiceViewId;

	private bool FullScreenChoicesVisible;

	private bool AutoButtonVisible;

	private bool ReviewButtonVisible;

	private bool MenuButtonVisible;

	private bool AccelerateButtonVisible;

	private bool HideUiButtonVisible;

	private bool UltraFastForwardButtonVisible;

	private bool IsUltraFastForwardConfirmPending;

	private bool IsUiHidden;

	private readonly HashSet<EUiViewName> MenuViewNames = new HashSet<EUiViewName>
	{
		EUiViewName.SolarSchoolSettingView,
		EUiViewName.SolarSchoolGalleryView,
		EUiViewName.SolarSchoolSaveView,
		EUiViewName.SolarSchoolLimitTimeRewardView,
		EUiViewName.SolarSchoolNormalRewardView,
		EUiViewName.SolarSchoolQuestDetailView
	};

	private readonly HashSet<int> OpenedMenuViewIds = new HashSet<int>();

	private bool IsPausedByMenu;

	private bool IsFastForwardHeld;

	private bool ReplayFastForwardOnPlayerBind;

	public VisualNovelTransform CgTransform => CgMotion.Transform;

	public UUIItem? CgBlurRootItem
	{
		get
		{
			TsUiBlur? cgBlur = CgBlur;
			if (cgBlur == null || !cgBlur.EnableUiBlur)
			{
				return null;
			}
			return GetRootItem();
		}
	}

	public bool IsTyping
	{
		get
		{
			SolarSchoolVisualNovelCenterTextView? centerTextView = CenterTextView;
			if (centerTextView == null || !centerTextView.IsTyping)
			{
				return DialogueItem?.IsTyping ?? false;
			}
			return true;
		}
	}

	public event Action? ContinueRequested;

	public event Action<int>? ChoiceSelected;

	public event Action? AutoPlayRequested;

	public event Action? FastForwardStarted;

	public event Action? FastForwardEnded;

	public event Action? UltraFastForwardRequested;

	protected override void OnRegisterComponent()
	{
		int num = 23;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUITexture));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUITexture));
		num2++;
		span[num2] = (15, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUILayoutBase));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 5;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnAutoButtonClicked));
		num++;
		span2[num] = (3, new Action(OnReviewButtonClicked));
		num++;
		span2[num] = (4, new Action(OnMenuButtonClicked));
		num++;
		span2[num] = (7, new Action(OnHideUiButtonClicked));
		num++;
		span2[num] = (16, new Action(OnUltraFastForwardButtonClicked));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__89))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__89 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__89>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		SequencePlayer.BindOnStartSequenceEvent(OnSequenceStarted);
		UUIButtonComponent? button = GetButton(6);
		button.OnPointDownCallBack.Bind((Action)OnAccelerateButtonPressed);
		button.OnPointUpCallBack.Bind((Action)OnAccelerateButtonReleased);
		button.OnPointCancelCallBack.Bind((Action)OnAccelerateButtonReleased);
		((UUIItem)((UActorComponent)GetSpine(15)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()))).SetUIActive(false);
	}

	[AsyncStateMachine(typeof(_003COnPlayingStartSequenceAsync_003Ed__91))]
	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingStartSequenceAsync_003Ed__91 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingStartSequenceAsync_003Ed__91>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void OnReopen()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		EnsureOpeningPreparedAsync();
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplement_003Ed__93))]
	protected override UniTask OnBeforeShowAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplement_003Ed__93 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplement_003Ed__93>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override UniTask OnPlayingShowSequenceAsync()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (CgBlurRootItem != null)
		{
			((SolarSchoolRootView)RootView).RefreshUiBlurBehaviour();
		}
		if (SkipStartSequence)
		{
			SequencePlayer.StopSequenceByKey("ShowView", needEvent: true, toLastFrame: true);
		}
		return UniTask.CompletedTask;
	}

	protected override void OnBeforeShow()
	{
		SetSequencePlayback(VisualNovelContext?.PlaybackRate, VisualNovelContext?.IsPaused ?? false);
	}

	protected override void OnBeforeHide()
	{
		IsFastForwardHeld = false;
		ReplayFastForwardOnPlayerBind = false;
		SetSequencePlayback(null, paused: false);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<EUiViewName>(EEventName.OpenViewBegined, OnMenuViewOpening);
		EventSystem.Instance.Add<EUiViewName>(EEventName.OpenViewFail, OnMenuViewOpenFailed);
		EventSystem.Instance.Add<EUiViewName, UiViewBase>(EEventName.OnViewDone, OnMenuViewOpened);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnMenuViewClosed);
		OpenedMenuViewIds.RemoveWhere((int viewId) => UiManager.Instance.GetView(viewId) == null);
		TryResumeAfterMenuClosed();
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<EUiViewName>(EEventName.OpenViewBegined, OnMenuViewOpening);
		EventSystem.Instance.Remove<EUiViewName>(EEventName.OpenViewFail, OnMenuViewOpenFailed);
		EventSystem.Instance.Remove<EUiViewName, UiViewBase>(EEventName.OnViewDone, OnMenuViewOpened);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnMenuViewClosed);
	}

	private void ApplyContext(VisualNovelContext context)
	{
		if (VisualNovelContext != context)
		{
			IsUltraFastForwardConfirmPending = false;
		}
		ClearScreenEffects();
		ClearPresentFinished();
		ResetHiddenUiState();
		CloseCenterTextView();
		HideChoices();
		HideCharacterIntroduction();
		VisualNovelContext = context;
		ScreenEffects = new VisualNovelScreenEffects(this, VisualNovelContext);
		SetDialogueVisible(VisualNovelContext.DialogueVisible);
		SetAutoButtonVisible(VisualNovelContext.AutoButtonVisible);
		SetReviewButtonVisible(VisualNovelContext.ReviewButtonVisible);
		SetMenuButtonVisible(VisualNovelContext.MenuButtonVisible);
		SetAccelerateButtonVisible(VisualNovelContext.AccelerateButtonVisible);
		SetHideUiButtonVisible(VisualNovelContext.HideUiButtonVisible);
		SetUltraFastForwardButtonVisible(VisualNovelContext.UltraFastForwardButtonVisible);
		SetPlaybackMode(VisualNovelContext.PlaybackMode);
		SetPlaybackRate(VisualNovelContext.PlaybackRate);
		SetPaused(VisualNovelContext.IsPaused);
		SetInputLocked(VisualNovelContext.IsInputLocked);
		SetAssetCache(VisualNovelContext.Assets);
		HideCgImmediately();
		DestroyPreparedCgPrefab();
		ReplayFastForwardOnPlayerBind = true;
	}

	[AsyncStateMachine(typeof(_003COnPlayingCloseSequenceAsync_003Ed__100))]
	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingCloseSequenceAsync_003Ed__100 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingCloseSequenceAsync_003Ed__100>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		IsUltraFastForwardConfirmPending = false;
		IsFastForwardHeld = false;
		ReplayFastForwardOnPlayerBind = false;
		ClearScreenEffects();
		ScreenEffects = null;
		SetInputLocked(locked: false);
		CloseCenterTextView();
		HideChoices();
		UUIButtonComponent? button = GetButton(6);
		((FScriptDelegate)button.OnPointDownCallBack).Unbind();
		((FScriptDelegate)button.OnPointUpCallBack).Unbind();
		((FScriptDelegate)button.OnPointCancelCallBack).Unbind();
		if (DialogueItem != null)
		{
			DialogueItem.ContinueRequested -= OnDialogueContinueRequested;
		}
		ContinueRequested = null;
		ChoiceSelected = null;
		AutoPlayRequested = null;
		FastForwardStarted = null;
		FastForwardEnded = null;
		UltraFastForwardRequested = null;
		DialogueItem = null;
		CenterTextView = null;
		CharacterIntroduceItem = null;
		NormalChoiceLayout = null;
		HideCgImmediately();
		DestroyPreparedCgPrefab();
		(RootView as SolarSchoolRootView)?.SetVisualNovelDateVisible(visible: true);
		CgBlur = null;
		AssetCache = null;
		VisualNovelContext = null;
		PlaybackRate = 1f;
		IsPaused = false;
		IsInputLocked = false;
		CharacterIntroductionVisible = false;
		CharacterIntroductionVersion = 0;
		OpenedMenuViewIds.Clear();
		IsPausedByMenu = false;
		FullScreenChoicesVisible = false;
		IsUiHidden = false;
		AutoButtonVisible = false;
		ReviewButtonVisible = false;
		MenuButtonVisible = false;
		AccelerateButtonVisible = false;
		HideUiButtonVisible = false;
		UltraFastForwardButtonVisible = false;
		DialogueVisible = false;
		DialogueVisibilityVersion = 0;
		CgDisplayType = ECgDisplayType.None;
	}

	public void SetAssetCache(VisualNovelAssetCache assetCache)
	{
		AssetCache = assetCache;
		DialogueItem?.SetAssetCache(assetCache);
	}

	public void SetPlaybackRate(float playbackRate)
	{
		PlaybackRate = Math.Max(playbackRate, 0.01f);
		CenterTextView?.SetPlaybackRate(PlaybackRate);
		DialogueItem?.SetPlaybackRate(PlaybackRate);
		ChoiceView?.SetPlaybackRate(PlaybackRate);
		CgPrefabItem?.SetPlaybackRate(PlaybackRate);
		CgMotion.SetPlaybackRate(PlaybackRate);
		ScreenEffects?.SetPlaybackRate(PlaybackRate);
		SetSequencePlayback(PlaybackRate, IsPaused);
	}

	public void SetPaused(bool paused)
	{
		IsPaused = paused;
		CenterTextView?.SetPaused(paused);
		DialogueItem?.SetPaused(paused);
		ChoiceView?.SetPaused(paused);
		CgPrefabItem?.SetPaused(paused);
		CgMotion.SetPaused(paused);
		ScreenEffects?.SetPaused(paused);
		SetSequencePlayback(PlaybackRate, IsPaused);
	}

	public void SetAvatarConfig(int speakerId, IVisualNovelRoleConfig roleConfig)
	{
		DialogueItem?.SetAvatarConfig(speakerId, roleConfig);
	}

	[AsyncStateMachine(typeof(_003CShowTextAsync_003Ed__106))]
	public UniTask ShowTextAsync(VisualNovelItem item, EVisualNovelPlaybackMode playbackMode)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CShowTextAsync_003Ed__106 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj.playbackMode = playbackMode;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowTextAsync_003Ed__106>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ShowText(string content)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(DialogueItem.ShowNarrationAsync(content, EVisualNovelPlaybackMode.Manual));
	}

	public void CompleteTyping()
	{
		CenterTextView?.CompleteTyping();
		DialogueItem?.CompleteTyping();
	}

	[AsyncStateMachine(typeof(_003CShowCharacterDialogueAsync_003Ed__109))]
	private UniTask ShowCharacterDialogueAsync(SolarSchoolVisualNovelDialogueItem dialogueItem, VisualNovelItem item, string text, EVisualNovelPlaybackMode playbackMode)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CShowCharacterDialogueAsync_003Ed__109 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.dialogueItem = dialogueItem;
		obj.item = item;
		obj.text = text;
		obj.playbackMode = playbackMode;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowCharacterDialogueAsync_003Ed__109>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowCenterTextAsync_003Ed__110))]
	private UniTask ShowCenterTextAsync(SolarSchoolVisualNovelDialogueItem dialogueItem, string text, EVisualNovelPlaybackMode playbackMode)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CShowCenterTextAsync_003Ed__110 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.dialogueItem = dialogueItem;
		obj.text = text;
		obj.playbackMode = playbackMode;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowCenterTextAsync_003Ed__110>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UniTask EnsureOpeningPreparedAsync()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (!(OpenParam is VisualNovelContext { IsStopped: false } visualNovelContext))
		{
			return UniTask.CompletedTask;
		}
		if (VisualNovelContext == visualNovelContext)
		{
			return OpeningTask;
		}
		ApplyContext(visualNovelContext);
		UniTask val = PrepareFirstScreenAsync(visualNovelContext);
		OpeningTask = val.Preserve();
		return OpeningTask;
	}

	[AsyncStateMachine(typeof(_003CPrepareFirstScreenAsync_003Ed__112))]
	private UniTask PrepareFirstScreenAsync(VisualNovelContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareFirstScreenAsync_003Ed__112 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareFirstScreenAsync_003Ed__112>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetOrOpenCenterTextViewAsync_003Ed__113))]
	private UniTask<SolarSchoolVisualNovelCenterTextView?> GetOrOpenCenterTextViewAsync(bool prepareFirstScreen = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CGetOrOpenCenterTextViewAsync_003Ed__113 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<SolarSchoolVisualNovelCenterTextView>.Create();
		obj._003C_003E4__this = this;
		obj.prepareFirstScreen = prepareFirstScreen;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetOrOpenCenterTextViewAsync_003Ed__113>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseCenterTextViewAsync_003Ed__114))]
	private UniTask CloseCenterTextViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseCenterTextViewAsync_003Ed__114 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseCenterTextViewAsync_003Ed__114>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CloseCenterTextView()
	{
		int? num = ClearCenterTextView();
		if (num.HasValue)
		{
			UiManager.Instance.CloseViewById(num.Value);
		}
	}

	private int? ClearCenterTextView()
	{
		if (CenterTextView != null)
		{
			CenterTextView.ContinueRequested -= OnDialogueContinueRequested;
			CenterTextView.UltraFastForwardRequested -= OnUltraFastForwardButtonClicked;
		}
		CenterTextView = null;
		int? centerTextViewId = CenterTextViewId;
		CenterTextViewId = null;
		return centerTextViewId;
	}

	private static string ResolveText(VisualNovelItem item)
	{
		if (!string.IsNullOrEmpty(item.TextKey))
		{
			return PublicUtil.Instance.GetFlowConfigLocalText(item.TextKey) ?? item.TextKey;
		}
		if (!item.TextId.HasValue)
		{
			return string.Empty;
		}
		return $"[TextId: {item.TextId.Value}]";
	}

	private static string ResolveSpeakerName(int speakerId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSpeakerById.GetConfig(speakerId, true);
		if (!config.HasValue)
		{
			return string.Empty;
		}
		PublicUtil instance = PublicUtil.Instance;
		Speaker value = config.Value;
		return instance.GetConfigTextByTable(ETableText.SpeakerName, value.Id) ?? string.Empty;
	}

	public void SetDialogueVisible(bool visible)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (!visible)
		{
			CloseCenterTextView();
		}
		if (IsUiHidden || !IsShow)
		{
			DialogueVisible = visible;
			DialogueItem?.SetUiActive(IsUiHidden | visible);
		}
		else if (DialogueVisible != visible)
		{
			DialogueVisible = visible;
			int version = ++DialogueVisibilityVersion;
			if (visible)
			{
				DialogueItem?.SetUiActive(visibility: true);
				DialogueItem?.PlayStartSequence();
			}
			else
			{
				UniTaskExtensions.Forget(HideDialogueAsync(version));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CHideDialogueAsync_003Ed__120))]
	private UniTask HideDialogueAsync(int version)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CHideDialogueAsync_003Ed__120 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.version = version;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHideDialogueAsync_003Ed__120>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnDialogueContinueRequested()
	{
		if (IsUiHidden)
		{
			RestoreVisualNovelUi();
		}
		else if (!IsInputLocked)
		{
			ContinueRequested?.Invoke();
		}
	}

	public bool ShowCharacterIntroduction(int characterId)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolCharacterIntroduceItem characterIntroduceItem = CharacterIntroduceItem;
		Nullable role = SolarSchoolConfig.Instance.GetRole(characterId);
		if (!role.HasValue)
		{
			Log.Instance.Error((ELogModule)356, (ELogAuthor)44, "角色介绍找不到第二索拉角色配置", new ReadOnlySpan<(string, object)>(("characterId", (object)characterId)));
			return false;
		}
		SolarSchoolRole value = role.Value;
		characterIntroduceItem.Show(value.IntroductionName, value.IntroductionInfluenceName, value.IntroductionColor, value.Introduction);
		CharacterIntroductionVisible = true;
		if (IsUiHidden)
		{
			characterIntroduceItem.SetUiActive(visibility: false);
		}
		CharacterIntroductionVersion++;
		PlaySequence("Sidebar_Start");
		return true;
	}

	public void HideCharacterIntroduction()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (CharacterIntroductionVisible)
		{
			CharacterIntroductionVisible = false;
			UniTaskExtensions.Forget(HideCharacterIntroductionAsync(++CharacterIntroductionVersion));
		}
	}

	[AsyncStateMachine(typeof(_003CHideCharacterIntroductionAsync_003Ed__124))]
	private UniTask HideCharacterIntroductionAsync(int version)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CHideCharacterIntroductionAsync_003Ed__124 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.version = version;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHideCharacterIntroductionAsync_003Ed__124>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UniTask PrepareAsync(VisualNovelItem item)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.WhenAll(new UniTask[2]
		{
			PrepareCgPrefabAsync(item.CgConfig),
			ScreenEffects?.PrepareAsync(item) ?? UniTask.CompletedTask
		});
	}

	[AsyncStateMachine(typeof(_003CApplyCgAsync_003Ed__126))]
	public UniTask ApplyCgAsync(IVisualNovelCgBase cgConfig)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CApplyCgAsync_003Ed__126 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cgConfig = cgConfig;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CApplyCgAsync_003Ed__126>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UniTask PlayCgMoveAsync(VisualNovelCgMoveParameters parameters)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return CgMotion.MoveAsync(parameters);
	}

	public void SetCgTransform(VisualNovelTransform transform)
	{
		CgMotion.SetTransformImmediately(transform);
	}

	[AsyncStateMachine(typeof(_003CShowCgImageAsync_003Ed__129))]
	private UniTask ShowCgImageAsync(int imageId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowCgImageAsync_003Ed__129 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.imageId = imageId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowCgImageAsync_003Ed__129>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ShowCgImage(int itemIndex, int textureIndex, UTexture texture, bool showBlur)
	{
		((UUITextureBase)GetTexture(textureIndex)).SetTexture(texture);
		((UUIItem)GetTexture(textureIndex)).SetUIActive(true);
		GetItem(itemIndex).SetUIActive(true);
		CgMotion.SetItem(GetItem(itemIndex));
		SetCgBlur(showBlur);
	}

	[AsyncStateMachine(typeof(_003CShowCgPrefabAsync_003Ed__131))]
	private UniTask ShowCgPrefabAsync(IVisualNovelCgLoadPrefab config)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowCgPrefabAsync_003Ed__131 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.config = config;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowCgPrefabAsync_003Ed__131>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UniTask PrepareCgPrefabAsync(IVisualNovelCgBase? cgConfig)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		IVisualNovelCgLoadPrefab val = (IVisualNovelCgLoadPrefab)(object)((cgConfig is IVisualNovelCgLoadPrefab) ? cgConfig : null);
		int num = ((val != null) ? val.PrefabId : 0);
		if (CgPrefabItem != null && CurrentCgPrefabId == num)
		{
			num = 0;
		}
		if (PreparedCgPrefabId == num)
		{
			return UniTask.CompletedTask;
		}
		DestroyPreparedCgPrefab();
		if (num == 0)
		{
			return UniTask.CompletedTask;
		}
		string text = VisualNovelContext?.ConfigCenter.GetCgPrefabPath(num);
		if (string.IsNullOrEmpty(text))
		{
			Log.Instance.Error((ELogModule)356, (ELogAuthor)44, "视觉小说高级 CG 缺少预制体路径", new ReadOnlySpan<(string, object)>(("prefabId", (object)num)));
			return UniTask.CompletedTask;
		}
		SolarSchoolVisualNovelHighCgItem solarSchoolVisualNovelHighCgItem = (PreparedCgPrefabItem = new SolarSchoolVisualNovelHighCgItem());
		PreparedCgPrefabId = num;
		return solarSchoolVisualNovelHighCgItem.PrepareAsync(text, GetItem(18));
	}

	private void DestroyPreparedCgPrefab()
	{
		SolarSchoolVisualNovelHighCgItem? preparedCgPrefabItem = PreparedCgPrefabItem;
		PreparedCgPrefabItem = null;
		PreparedCgPrefabId = 0;
		preparedCgPrefabItem?.Destroy();
	}

	[AsyncStateMachine(typeof(_003CHideCgAsync_003Ed__134))]
	private UniTask HideCgAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHideCgAsync_003Ed__134 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHideCgAsync_003Ed__134>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HideCgImmediately()
	{
		CgVersion++;
		SolarSchoolVisualNovelHighCgItem? cgPrefabItem = CgPrefabItem;
		CgPrefabItem = null;
		CurrentCgPrefabId = 0;
		cgPrefabItem?.SetUiActive(visibility: false);
		cgPrefabItem?.Destroy();
		CgMotion.ClearItem();
		SetCgBlur(enabled: false);
		GetItem(9).SetUIActive(false);
		GetItem(11).SetUIActive(false);
		GetItem(13).SetUIActive(false);
		GetItem(18).SetUIActive(false);
		((UUIItem)GetTexture(10)).SetUIActive(false);
		((UUIItem)GetTexture(12)).SetUIActive(false);
		((UUIItem)GetTexture(14)).SetUIActive(false);
		CgDisplayType = ECgDisplayType.None;
		ApplyDateVisibility();
	}

	private void SetCgBlur(bool enabled)
	{
		GetItem(8).SetUIActive(enabled);
		if (CgBlur != null && CgBlur.EnableUiBlur != enabled)
		{
			CgBlur.EnableUiBlur = enabled;
			SolarSchoolRootView solarSchoolRootView = (SolarSchoolRootView)RootView;
			if (solarSchoolRootView.CurrentChildViewName == ECommonChildViewName.SolarSchoolVisualNovel)
			{
				solarSchoolRootView.RefreshUiBlurBehaviour();
			}
		}
	}

	public UniTask PlayScreenEffectAsync(string path, bool persistent)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ScreenEffects?.PlayAsync(path, persistent) ?? UniTask.CompletedTask;
	}

	public UniTask StopScreenEffectAsync(string path)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ScreenEffects?.StopAsync(path) ?? UniTask.CompletedTask;
	}

	public void CompleteScreenEffect(string path)
	{
		ScreenEffects?.Complete(path);
	}

	public UniTask PlayCustomScreenEffectAsync(EVisualNovelScreenEffectCustomType effectType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if ((int)effectType != 0)
		{
			if ((int)effectType == 1)
			{
				return PlayUiShakeAsync();
			}
			return UniTask.CompletedTask;
		}
		VisualNovelContext? visualNovelContext = VisualNovelContext;
		if (visualNovelContext != null && visualNovelContext.PlaybackMode == EVisualNovelPlaybackMode.Skip)
		{
			return UniTask.CompletedTask;
		}
		CompleteCustomScreenEffect(effectType);
		return PlaySequenceAsyncNoStopRunning("EyeOpen");
	}

	public void CompleteCustomScreenEffect(EVisualNovelScreenEffectCustomType effectType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		if ((int)effectType != 0)
		{
			if ((int)effectType == 1)
			{
				FinishUiShake();
			}
			return;
		}
		UiSequencePlayer sequencePlayer = SequencePlayer;
		if (sequencePlayer != null && sequencePlayer.IsSequenceInPlaying("EyeOpen"))
		{
			SequencePlayer.StopSequenceByKey("EyeOpen", needEvent: true, toLastFrame: true);
		}
	}

	public void ClearScreenEffects()
	{
		ScreenEffects?.Clear();
		FinishUiShake();
		CompleteCustomScreenEffect((EVisualNovelScreenEffectCustomType)0);
	}

	private UniTask PlayUiShakeAsync()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		VisualNovelContext? visualNovelContext = VisualNovelContext;
		if (visualNovelContext != null && visualNovelContext.PlaybackMode == EVisualNovelPlaybackMode.Skip)
		{
			FinishUiShake();
			return UniTask.CompletedTask;
		}
		return ((SolarSchoolRootView)RootView).PlayVisualNovelShakeAsync();
	}

	private void FinishUiShake()
	{
		((SolarSchoolRootView)RootView).FinishVisualNovelShake();
	}

	private void SetSequencePlayback(float? playbackRate, bool paused)
	{
		((SolarSchoolRootView)RootView).SetVisualNovelPlayback(playbackRate, paused);
		ApplySequencePlayback(RootActor, playbackRate ?? 1f, paused);
	}

	private void OnSequenceStarted(string sequenceName)
	{
		if (!IsHideOrHiding && !IsDestroyOrDestroying)
		{
			VisualNovelContext? visualNovelContext = VisualNovelContext;
			if (visualNovelContext != null && !visualNovelContext.IsStopped)
			{
				ApplySequencePlayback(RootActor, PlaybackRate, IsPaused);
			}
		}
	}

	internal static void ApplySequencePlayback(AUIBaseActor actor, float playbackRate, bool paused)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealObject)actor).IsValid())
		{
			return;
		}
		Enumerator<string, USequencePlayContext> enumerator = actor.PlayContextsByKey.Values.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.PlayInfo.PlaySetting.PlayRate = playbackRate;
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		UUIItem uIItem = actor.GetUIItem();
		if (uIItem == null)
		{
			return;
		}
		Enumerator<string, FSequenceInfo> enumerator2 = uIItem.LevelSequences.Keys.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				string current = enumerator2.Current;
				if (IsViewTransitionSequence(current))
				{
					continue;
				}
				ALevelSequenceActor sequencePlayerByKey = actor.GetSequencePlayerByKey(current);
				ULevelSequencePlayer val = ((sequencePlayerByKey != null) ? sequencePlayerByKey.SequencePlayer : null);
				if (val == null || !((UnrealObject)val).IsValid() || ((UMovieSceneSequencePlayer)val).IsStopped())
				{
					continue;
				}
				((UMovieSceneSequencePlayer)val).SetPlayRate(playbackRate);
				if (paused)
				{
					if (((UMovieSceneSequencePlayer)val).IsPlaying())
					{
						((UMovieSceneSequencePlayer)val).Pause();
					}
				}
				else if (((UMovieSceneSequencePlayer)val).IsPaused())
				{
					if (((UMovieSceneSequencePlayer)val).IsReversed())
					{
						((UMovieSceneSequencePlayer)val).PlayReverse();
					}
					else
					{
						((UMovieSceneSequencePlayer)val).Play();
					}
				}
			}
		}
		finally
		{
			((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
		}
	}

	private static bool IsViewTransitionSequence(string sequenceName)
	{
		switch (sequenceName)
		{
		case "Start":
		case "Close":
		case "ShowView":
		case "HideView":
			return true;
		default:
			return false;
		}
	}

	private void PlaySequence(string sequenceName)
	{
		SequencePlayer.PlayOrReplaySequenceByName(sequenceName);
	}

	private UniTask PlaySequenceAsync(string sequenceName)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		CustomPromise<bool> stopPromise = new CustomPromise<bool>();
		return SequencePlayer.PlaySequenceAsync(sequenceName, stopPromise);
	}

	private UniTask PlaySequenceAsyncNoStopRunning(string sequenceName)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		CustomPromise<bool> stopPromise = new CustomPromise<bool>();
		return SequencePlayer.PlaySequenceAsyncNoStopRunning(sequenceName, stopPromise);
	}

	[AsyncStateMachine(typeof(_003CShowChoicesAsync_003Ed__152))]
	public UniTask ShowChoicesAsync(VisualNovelChoiceData choiceData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowChoicesAsync_003Ed__152 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.choiceData = choiceData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowChoicesAsync_003Ed__152>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowNormalChoicesAsync_003Ed__153))]
	private UniTask ShowNormalChoicesAsync(VisualNovelChoiceData choiceData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowNormalChoicesAsync_003Ed__153 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.choiceData = choiceData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowNormalChoicesAsync_003Ed__153>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowFullScreenChoicesAsync_003Ed__154))]
	private UniTask ShowFullScreenChoicesAsync(VisualNovelChoiceData choiceData, VisualNovelContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CShowFullScreenChoicesAsync_003Ed__154 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.choiceData = choiceData;
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowFullScreenChoicesAsync_003Ed__154>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private SolarSchoolVisualNovelNormalChoiceItem CreateNormalChoiceItem()
	{
		return new SolarSchoolVisualNovelNormalChoiceItem
		{
			ChoiceSelected = OnChoiceSelected,
			CanSelect = CanSelectChoice
		};
	}

	private bool CanSelectChoice()
	{
		if (ChoiceData == null || IsChoicePending)
		{
			return false;
		}
		if (NormalChoicesVisible && !NormalChoicesInteractive)
		{
			return false;
		}
		if (!NormalChoicesVisible && !FullScreenChoicesVisible)
		{
			return false;
		}
		if (!IsPaused && !IsInputLocked && !IsUiHidden && !WaitToDestroy)
		{
			return !IsDestroyOrDestroying;
		}
		return false;
	}

	private void OnChoiceSelected(int optionIndex)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (optionIndex < 0)
		{
			ChoiceSelected?.Invoke(optionIndex);
		}
		else
		{
			if (!CanSelectChoice() || optionIndex >= ChoiceData.Options.Count)
			{
				return;
			}
			VisualNovelChoiceOption visualNovelChoiceOption = ChoiceData.Options[optionIndex];
			if (visualNovelChoiceOption.State != EVisualNovelChoiceState.Locked)
			{
				IsChoicePending = true;
				if (visualNovelChoiceOption.ConfirmBoxId.HasValue)
				{
					ShowChoiceConfirmation(optionIndex, visualNovelChoiceOption.ConfirmBoxId.Value);
				}
				else
				{
					UniTaskExtensions.Forget(CompleteChoiceAsync(optionIndex));
				}
			}
		}
	}

	private void ShowChoiceConfirmation(int optionIndex, int confirmationBoxId)
	{
		int version = ChoiceVersion;
		bool confirmed = false;
		bool closed = false;
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew((EConfirmBoxConfigId)confirmationBoxId);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			if (version == ChoiceVersion && !WaitToDestroy && !IsDestroyOrDestroying)
			{
				confirmed = true;
				UniTaskExtensions.Forget(CompleteChoiceAsync(optionIndex));
			}
		};
		confirmBoxDataNew.DestroyFunction = () =>
		{
			closed = true;
			if (version == ChoiceVersion)
			{
				ChoiceConfirmViewId = null;
				if (!confirmed)
				{
					IsChoicePending = false;
				}
			}
		};
		confirmBoxDataNew.FinishOpenFunction = (bool success, int viewId) =>
		{
			if (closed || version != ChoiceVersion || WaitToDestroy || IsDestroyOrDestroying)
			{
				if (success)
				{
					UiManager.Instance.CloseViewById(viewId);
				}
			}
			else if (!success)
			{
				OnChoiceConfirmationFailed();
			}
			else
			{
				ChoiceConfirmViewId = viewId;
			}
		};
		if (!ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew))
		{
			OnChoiceConfirmationFailed();
		}
	}

	private void OnChoiceConfirmationFailed()
	{
		IsChoicePending = false;
		Log.Instance.Error((ELogModule)356, (ELogAuthor)44, "视觉小说选项二次确认框打开失败", default(ReadOnlySpan<(string, object)>));
	}

	[AsyncStateMachine(typeof(_003CCompleteChoiceAsync_003Ed__160))]
	private UniTask CompleteChoiceAsync(int optionIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCompleteChoiceAsync_003Ed__160 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.optionIndex = optionIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCompleteChoiceAsync_003Ed__160>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CompleteChoiceWithError(string errorMessage)
	{
		Log.Instance.Error((ELogModule)356, (ELogAuthor)44, errorMessage, default(ReadOnlySpan<(string, object)>));
		ChoiceSelected?.Invoke(-1);
	}

	public void HideChoices()
	{
		int version = ++ChoiceVersion;
		ChoiceData = null;
		IsChoicePending = false;
		CloseChoiceConfirmation();
		HideNormalChoices();
		HideFullScreenChoices(version);
	}

	private void CloseChoiceConfirmation()
	{
		if (ChoiceConfirmViewId.HasValue)
		{
			int value = ChoiceConfirmViewId.Value;
			ChoiceConfirmViewId = null;
			UiManager.Instance.CloseViewById(value);
		}
	}

	private void HideNormalChoices()
	{
		NormalChoicesVisible = false;
		NormalChoicesInteractive = false;
		UiSequencePlayer sequencePlayer = SequencePlayer;
		if (sequencePlayer != null && sequencePlayer.IsSequenceInPlaying("Option_Show"))
		{
			SequencePlayer.StopSequenceByKey("Option_Show", needEvent: true, toLastFrame: true);
		}
		UiSequencePlayer sequencePlayer2 = SequencePlayer;
		if (sequencePlayer2 != null && sequencePlayer2.IsSequenceInPlaying("Option_Hide"))
		{
			SequencePlayer.StopSequenceByKey("Option_Hide", needEvent: true, toLastFrame: true);
		}
		GetItem(19).SetUIActive(false);
	}

	private void HideFullScreenChoices(int version)
	{
		if (ChoiceView != null)
		{
			ChoiceView.ChoiceSelected -= OnChoiceSelected;
			ChoiceView = null;
		}
		if (ChoiceViewId.HasValue)
		{
			int value = ChoiceViewId.Value;
			ChoiceViewId = null;
			UiManager.Instance.CloseViewById(value, (bool _) =>
			{
				if (version == ChoiceVersion && !WaitToDestroy && !IsDestroyOrDestroying)
				{
					FullScreenChoicesVisible = false;
					ApplyControlButtonVisibility();
				}
			});
		}
		else if (FullScreenChoicesVisible)
		{
			FullScreenChoicesVisible = false;
			if (!WaitToDestroy && !IsDestroyOrDestroying)
			{
				ApplyControlButtonVisibility();
			}
		}
	}

	public void SetAutoButtonVisible(bool visible)
	{
		SetControlButtonVisible(0, ref AutoButtonVisible, visible);
		if (!visible)
		{
			GetItem(1).SetUIActive(false);
			GetItem(2).SetUIActive(false);
		}
	}

	public void SetReviewButtonVisible(bool visible)
	{
		SetControlButtonVisible(3, ref ReviewButtonVisible, visible);
	}

	public void SetMenuButtonVisible(bool visible)
	{
		SetControlButtonVisible(4, ref MenuButtonVisible, visible);
	}

	public void SetAccelerateButtonVisible(bool visible)
	{
		SetControlButtonVisible(6, ref AccelerateButtonVisible, visible);
	}

	public void SetHideUiButtonVisible(bool visible)
	{
		SetControlButtonVisible(7, ref HideUiButtonVisible, visible);
	}

	public void SetUltraFastForwardButtonVisible(bool visible)
	{
		SetControlButtonVisible(16, ref UltraFastForwardButtonVisible, visible);
		CenterTextView?.SetUltraFastForwardButtonVisible(visible && !IsUiHidden && !FullScreenChoicesVisible);
	}

	private void SetControlButtonVisible(int componentIndex, ref bool currentVisible, bool visible)
	{
		currentVisible = visible;
		SetButtonUiActive(componentIndex, visible && !IsUiHidden && !FullScreenChoicesVisible);
	}

	private void ApplyControlButtonVisibility()
	{
		SetAllControlButtonsVisible(!IsUiHidden);
		if (VisualNovelContext != null)
		{
			ApplyPlaybackMode(VisualNovelContext.PlaybackMode);
		}
	}

	private void SetAllControlButtonsVisible(bool visible)
	{
		visible = visible && !FullScreenChoicesVisible;
		SetButtonUiActive(0, visible && AutoButtonVisible);
		SetButtonUiActive(3, visible && ReviewButtonVisible);
		SetButtonUiActive(4, visible && MenuButtonVisible);
		SetButtonUiActive(6, visible && AccelerateButtonVisible);
		SetButtonUiActive(7, visible && HideUiButtonVisible);
		SetButtonUiActive(16, visible && UltraFastForwardButtonVisible);
		CenterTextView?.SetUltraFastForwardButtonVisible(visible && UltraFastForwardButtonVisible);
		if (!visible)
		{
			GetItem(1).SetUIActive(false);
			GetItem(2).SetUIActive(false);
		}
	}

	public void SetPlaybackMode(EVisualNovelPlaybackMode playbackMode)
	{
		if (playbackMode == EVisualNovelPlaybackMode.Skip)
		{
			ScreenEffects?.CompleteAll();
			FinishUiShake();
			CompleteCustomScreenEffect((EVisualNovelScreenEffectCustomType)0);
		}
		ApplyPlaybackMode(playbackMode);
		if (ReplayFastForwardOnPlayerBind)
		{
			ReplayFastForwardOnPlayerBind = false;
			if (IsFastForwardHeld)
			{
				FastForwardStarted?.Invoke();
			}
		}
	}

	private void ApplyPlaybackMode(EVisualNovelPlaybackMode playbackMode)
	{
		if (IsUiHidden || FullScreenChoicesVisible)
		{
			GetItem(1).SetUIActive(false);
			GetItem(2).SetUIActive(false);
		}
		else
		{
			GetItem(1).SetUIActive(AutoButtonVisible && playbackMode != EVisualNovelPlaybackMode.Auto);
			GetItem(2).SetUIActive(AutoButtonVisible && playbackMode == EVisualNovelPlaybackMode.Auto);
		}
	}

	public void SetInputLocked(bool locked)
	{
		IsInputLocked = locked;
		UiLayer.Instance.SetShowMaskLayer("VisualNovelUltraFastForward", locked);
		((UUISelectableComponent)GetButton(0)).SetSelfInteractive(!locked);
		((UUISelectableComponent)GetButton(3)).SetSelfInteractive(!locked);
		((UUISelectableComponent)GetButton(4)).SetSelfInteractive(!locked);
		((UUISelectableComponent)GetButton(6)).SetSelfInteractive(!locked);
		((UUISelectableComponent)GetButton(7)).SetSelfInteractive(!locked);
		((UUISelectableComponent)GetButton(16)).SetSelfInteractive(!locked);
		CenterTextView?.SetInputLocked(locked);
		DialogueItem?.SetInputLocked(locked);
	}

	private void OnAutoButtonClicked()
	{
		if (!IsInputLocked)
		{
			AutoPlayRequested?.Invoke();
		}
	}

	private void OnReviewButtonClicked()
	{
		if (!IsInputLocked && !IsChoicePending && VisualNovelContext != null)
		{
			UiManager.Instance.OpenView(EUiViewName.SolarSchoolVisualNovelReviewView, VisualNovelContext);
		}
	}

	private void OnMenuButtonClicked()
	{
		if (!IsInputLocked && !IsChoicePending && VisualNovelContext != null)
		{
			UiManager.Instance.OpenView(EUiViewName.SolarSchoolSettingView);
		}
	}

	private void OnHideUiButtonClicked()
	{
		if (!IsInputLocked && !IsChoicePending && !IsUiHidden && (!NormalChoicesVisible || NormalChoicesInteractive))
		{
			IsUiHidden = true;
			VisualNovelContext?.SetAutoAdvanceMuted(muted: true);
			IsFastForwardHeld = false;
			ReplayFastForwardOnPlayerBind = false;
			FastForwardEnded?.Invoke();
			GetItem(22).SetUIActive(true);
			DialogueItem?.SetUiActive(visibility: true);
			DialogueItem?.SetContentVisible(visible: false);
			CharacterIntroduceItem?.SetUiActive(visibility: false);
			GetItem(19).SetUIActive(false);
			SetAllControlButtonsVisible(visible: false);
			ApplyDateVisibility();
		}
	}

	private void RestoreVisualNovelUi()
	{
		if (IsUiHidden)
		{
			IsUiHidden = false;
			GetItem(22).SetUIActive(false);
			DialogueItem?.SetContentVisible(visible: true);
			DialogueItem?.SetUiActive(DialogueVisible);
			CharacterIntroduceItem?.SetUiActive(CharacterIntroductionVisible);
			GetItem(19).SetUIActive(NormalChoicesVisible);
			ApplyControlButtonVisibility();
			ApplyDateVisibility();
			VisualNovelContext?.SetAutoAdvanceMuted(muted: false);
		}
	}

	private void ResetHiddenUiState()
	{
		GetItem(22).SetUIActive(false);
		if (IsUiHidden)
		{
			IsUiHidden = false;
			DialogueItem?.SetContentVisible(visible: true);
			ApplyDateVisibility();
			VisualNovelContext?.SetAutoAdvanceMuted(muted: false);
		}
	}

	private void ApplyDateVisibility()
	{
		bool flag = CgDisplayType == ECgDisplayType.High || CgPrefabItem != null;
		(RootView as SolarSchoolRootView)?.SetVisualNovelDateVisible(!IsUiHidden && !flag);
	}

	private void OnAccelerateButtonPressed()
	{
		if (!IsInputLocked)
		{
			IsFastForwardHeld = true;
			FastForwardStarted?.Invoke();
		}
	}

	private void OnAccelerateButtonReleased()
	{
		IsFastForwardHeld = false;
		if (!IsInputLocked)
		{
			FastForwardEnded?.Invoke();
		}
	}

	private void OnUltraFastForwardButtonClicked()
	{
		if (IsInputLocked || IsUltraFastForwardConfirmPending || WaitToDestroy || IsDestroyOrDestroying)
		{
			return;
		}
		if (NormalChoicesVisible || FullScreenChoicesVisible)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SolarSchool_CannotSkip");
			return;
		}
		VisualNovelContext context = VisualNovelContext;
		if (context == null || !context.IsReady || context.IsStopped || context.IsPaused)
		{
			return;
		}
		IsUltraFastForwardConfirmPending = true;
		PauseForMenu();
		bool closed = false;
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SolarSchoolVisualNovelSkipConfirm);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			CloseConfirmation(confirmed: true);
		};
		confirmBoxDataNew.DestroyFunction = () =>
		{
			CloseConfirmation(confirmed: false);
		};
		confirmBoxDataNew.FinishOpenFunction = (bool success, int viewId) =>
		{
			if (!success)
			{
				CloseConfirmation(confirmed: false);
			}
			else if (closed || VisualNovelContext != context || WaitToDestroy || IsDestroyOrDestroying)
			{
				UiManager.Instance.CloseViewById(viewId);
			}
		};
		if (!ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew))
		{
			CloseConfirmation(confirmed: false);
		}
		else
		{
			SolarSchoolGamePlayModel.Instance.LogReporter.ReportSkipClick(SolarSchoolVisualNovelEntry.CurrentFlowId);
		}
		void CloseConfirmation(bool confirmed)
		{
			if (!closed)
			{
				closed = true;
				if (VisualNovelContext == context)
				{
					IsUltraFastForwardConfirmPending = false;
					if (!WaitToDestroy && !IsDestroyOrDestroying)
					{
						TryResumeAfterMenuClosed();
						if (confirmed && !context.IsStopped && !context.IsPaused && !IsInputLocked && !NormalChoicesVisible && !FullScreenChoicesVisible && IsShowOrShowing)
						{
							UltraFastForwardRequested?.Invoke();
						}
					}
				}
			}
		}
	}

	private void OnMenuViewOpening(EUiViewName viewName)
	{
		if (MenuViewNames.Contains(viewName))
		{
			PauseForMenu();
		}
	}

	private void OnMenuViewOpenFailed(EUiViewName viewName)
	{
		if (MenuViewNames.Contains(viewName))
		{
			TryResumeAfterMenuClosed();
		}
	}

	private void OnMenuViewOpened(EUiViewName viewName, UiViewBase view)
	{
		if (MenuViewNames.Contains(viewName))
		{
			OpenedMenuViewIds.Add(view.GetViewId());
		}
	}

	private void OnMenuViewClosed(EUiViewName viewName, int viewId)
	{
		if (MenuViewNames.Contains(viewName))
		{
			OpenedMenuViewIds.Remove(viewId);
			TryResumeAfterMenuClosed();
		}
	}

	private void PauseForMenu()
	{
		VisualNovelContext visualNovelContext = VisualNovelContext;
		if (visualNovelContext != null && !visualNovelContext.IsStopped && !visualNovelContext.IsPaused)
		{
			IsPausedByMenu = true;
			visualNovelContext.Player.Pause();
		}
	}

	private void TryResumeAfterMenuClosed()
	{
		if (!IsPausedByMenu || IsUltraFastForwardConfirmPending || OpenedMenuViewIds.Count > 0)
		{
			return;
		}
		foreach (EUiViewName menuViewName in MenuViewNames)
		{
			if (UiManager.Instance.IsViewOpen(menuViewName))
			{
				return;
			}
		}
		IsPausedByMenu = false;
		VisualNovelContext visualNovelContext = VisualNovelContext;
		if (visualNovelContext != null && !visualNovelContext.IsStopped && visualNovelContext.IsPaused && SolarSchoolGamePlayModel.Instance.GetCurrentStateType() != ESolarSchoolStageStateType.GameExit)
		{
			visualNovelContext.Player.Resume();
		}
	}

	public SolarSchoolVisualNovelView()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
	}
}

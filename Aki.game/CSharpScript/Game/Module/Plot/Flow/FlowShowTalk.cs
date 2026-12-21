using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Gamepad;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Plot.PlotView;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Flow;

public class FlowShowTalk
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass30_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CSetBackgroundImage_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<object> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass30_0 _003C_003E4__this;

			public CSharpScript.Game.Module.Plot.PlotView.PlotView view;

			private _003C_003Ec__DisplayClass30_1 _003C_003E8__1;

			private Action _003CsetResult_003E5__2;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_010d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0112: Unknown result type (might be due to invalid IL or missing references)
				//IL_011a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0174: Unknown result type (might be due to invalid IL or missing references)
				//IL_0179: Unknown result type (might be due to invalid IL or missing references)
				//IL_0181: Unknown result type (might be due to invalid IL or missing references)
				//IL_0235: Unknown result type (might be due to invalid IL or missing references)
				//IL_023a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0242: Unknown result type (might be due to invalid IL or missing references)
				//IL_029c: Unknown result type (might be due to invalid IL or missing references)
				//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
				//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
				//IL_035d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0362: Unknown result type (might be due to invalid IL or missing references)
				//IL_036a: Unknown result type (might be due to invalid IL or missing references)
				//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
				//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
				//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
				//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
				//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
				//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
				//IL_0524: Unknown result type (might be due to invalid IL or missing references)
				//IL_0529: Unknown result type (might be due to invalid IL or missing references)
				//IL_0531: Unknown result type (might be due to invalid IL or missing references)
				//IL_05bf: Unknown result type (might be due to invalid IL or missing references)
				//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
				//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
				//IL_0657: Unknown result type (might be due to invalid IL or missing references)
				//IL_065c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0664: Unknown result type (might be due to invalid IL or missing references)
				//IL_004d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0057: Expected Obj, but got Unknown
				//IL_0074: Unknown result type (might be due to invalid IL or missing references)
				//IL_0079: Unknown result type (might be due to invalid IL or missing references)
				//IL_007a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0094: Expected I4, but got Unknown
				//IL_0552: Unknown result type (might be due to invalid IL or missing references)
				//IL_0559: Expected Obj, but got Unknown
				//IL_0581: Unknown result type (might be due to invalid IL or missing references)
				//IL_0586: Unknown result type (might be due to invalid IL or missing references)
				//IL_058a: Unknown result type (might be due to invalid IL or missing references)
				//IL_058f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0136: Unknown result type (might be due to invalid IL or missing references)
				//IL_013b: Unknown result type (might be due to invalid IL or missing references)
				//IL_013f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0144: Unknown result type (might be due to invalid IL or missing references)
				//IL_025e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0263: Unknown result type (might be due to invalid IL or missing references)
				//IL_0267: Unknown result type (might be due to invalid IL or missing references)
				//IL_026c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0386: Unknown result type (might be due to invalid IL or missing references)
				//IL_038b: Unknown result type (might be due to invalid IL or missing references)
				//IL_038f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0394: Unknown result type (might be due to invalid IL or missing references)
				//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
				//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
				//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
				//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
				//IL_0618: Unknown result type (might be due to invalid IL or missing references)
				//IL_061d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0621: Unknown result type (might be due to invalid IL or missing references)
				//IL_0626: Unknown result type (might be due to invalid IL or missing references)
				//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
				//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
				//IL_0416: Unknown result type (might be due to invalid IL or missing references)
				//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
				//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
				//IL_0159: Unknown result type (might be due to invalid IL or missing references)
				//IL_015b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0281: Unknown result type (might be due to invalid IL or missing references)
				//IL_0283: Unknown result type (might be due to invalid IL or missing references)
				//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
				//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
				//IL_0509: Unknown result type (might be due to invalid IL or missing references)
				//IL_050b: Unknown result type (might be due to invalid IL or missing references)
				//IL_063c: Unknown result type (might be due to invalid IL or missing references)
				//IL_063e: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
				//IL_044c: Unknown result type (might be due to invalid IL or missing references)
				//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
				//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
				//IL_0200: Unknown result type (might be due to invalid IL or missing references)
				//IL_0205: Unknown result type (might be due to invalid IL or missing references)
				//IL_047f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0484: Unknown result type (might be due to invalid IL or missing references)
				//IL_0488: Unknown result type (might be due to invalid IL or missing references)
				//IL_048d: Unknown result type (might be due to invalid IL or missing references)
				//IL_031f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0324: Unknown result type (might be due to invalid IL or missing references)
				//IL_0328: Unknown result type (might be due to invalid IL or missing references)
				//IL_032d: Unknown result type (might be due to invalid IL or missing references)
				//IL_021a: Unknown result type (might be due to invalid IL or missing references)
				//IL_021c: Unknown result type (might be due to invalid IL or missing references)
				//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
				//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
				//IL_0342: Unknown result type (might be due to invalid IL or missing references)
				//IL_0344: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass30_0 obj = _003C_003E4__this;
				object result;
				try
				{
					UniTask val2;
					Awaiter val;
					ITalkBackgroundSpineImage val3;
					ITalkBackground val4;
					ITalkBackgroundImage val5;
					ITalkBackground val6;
					ITalkBackgroundIcon val7;
					switch (num)
					{
					default:
					{
						_003C_003E8__1 = new _003C_003Ec__DisplayClass30_1();
						_003C_003E8__1.promise = new CustomPromise();
						_003CsetResult_003E5__2 = () =>
						{
							_003C_003E8__1.promise.SetResult();
						};
						ETalkBackgroundType type = obj.config.Type;
						switch ((int)type)
						{
						case 0:
							break;
						case 1:
							goto IL_019c;
						case 3:
							goto IL_02c4;
						case 2:
							goto IL_03ec;
						case 4:
							goto IL_054c;
						default:
							goto end_IL_000f;
						}
						EventSystem.Instance.Emit<bool, bool, string, Action>(EEventName.PlotViewBgFadePhoto, p1: false, p2: true, null, _003CsetResult_003E5__2);
						if (!_003C_003E8__1.promise.IsFulfilled)
						{
							val2 = _003C_003E8__1.promise.Promise;
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CSetBackgroundImage_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_0129;
						}
						goto IL_0130;
					}
					case 0:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0129;
					case 1:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0190;
					case 2:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0251;
					case 3:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02b8;
					case 4:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0379;
					case 5:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03e0;
					case 6:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_04d9;
					case 7:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0540;
					case 8:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_05db;
					case 9:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0673;
						}
						IL_054c:
						val3 = (ITalkBackgroundSpineImage)obj.config;
						PlotController.Instance.UpdateViewControl(bEnable: false);
						val2 = view.OpenChildView(val3.Id, val3.IsLoop == true);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 8);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CSetBackgroundImage_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_05db;
						IL_02b8:
						val.GetResult();
						break;
						IL_05db:
						val.GetResult();
						EventSystem.Instance.Emit<bool, bool, string, Action>(EEventName.PlotViewBgFadePhoto, p1: false, p2: true, null, _003CsetResult_003E5__2);
						if (_003C_003E8__1.promise.IsFulfilled)
						{
							break;
						}
						val2 = _003C_003E8__1.promise.Promise;
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 9);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CSetBackgroundImage_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_0673;
						IL_0258:
						val2 = view.CloseChildView();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CSetBackgroundImage_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_02b8;
						IL_0129:
						val.GetResult();
						goto IL_0130;
						IL_0673:
						val.GetResult();
						break;
						IL_03ec:
						PlotController.Instance.UpdateViewControl(bEnable: false);
						if (PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male)
						{
							EventSystem.Instance.Emit(EEventName.PlotViewBgFadePhoto, p1: true, p2: true, ((ITalkBackgroundImageByMcGender)obj.config).ImageAssetMale, _003CsetResult_003E5__2);
						}
						else if (PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female)
						{
							EventSystem.Instance.Emit(EEventName.PlotViewBgFadePhoto, p1: true, p2: true, ((ITalkBackgroundImageByMcGender)obj.config).ImageAssetFemale, _003CsetResult_003E5__2);
						}
						if (!_003C_003E8__1.promise.IsFulfilled)
						{
							val2 = _003C_003E8__1.promise.Promise;
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 6);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CSetBackgroundImage_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_04d9;
						}
						goto IL_04e0;
						IL_0379:
						val.GetResult();
						goto IL_0380;
						IL_0380:
						val2 = view.CloseChildView();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CSetBackgroundImage_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_03e0;
						IL_0251:
						val.GetResult();
						goto IL_0258;
						IL_0190:
						val.GetResult();
						break;
						IL_03e0:
						val.GetResult();
						break;
						IL_019c:
						val4 = obj.config;
						val5 = (ITalkBackgroundImage)(object)((val4 is ITalkBackgroundImage) ? val4 : null);
						PlotController.Instance.UpdateViewControl(bEnable: false);
						EventSystem.Instance.Emit(EEventName.PlotViewBgFadePhoto, p1: true, p2: true, (val5 != null) ? val5.ImageAsset : null, _003CsetResult_003E5__2);
						if (!_003C_003E8__1.promise.IsFulfilled)
						{
							val2 = _003C_003E8__1.promise.Promise;
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CSetBackgroundImage_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_0251;
						}
						goto IL_0258;
						IL_04d9:
						val.GetResult();
						goto IL_04e0;
						IL_04e0:
						val2 = view.CloseChildView();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 7);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CSetBackgroundImage_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_0540;
						IL_0130:
						val2 = view.CloseChildView();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CSetBackgroundImage_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_0190;
						IL_0540:
						val.GetResult();
						break;
						IL_02c4:
						val6 = obj.config;
						val7 = (ITalkBackgroundIcon)(object)((val6 is ITalkBackgroundIcon) ? val6 : null);
						PlotController.Instance.UpdateViewControl(bEnable: false);
						EventSystem.Instance.Emit(EEventName.PlotViewBgFadePhoto, p1: true, p2: false, (val7 != null) ? val7.ImageAsset : null, _003CsetResult_003E5__2);
						if (!_003C_003E8__1.promise.IsFulfilled)
						{
							val2 = _003C_003E8__1.promise.Promise;
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 4);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CSetBackgroundImage_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_0379;
						}
						goto IL_0380;
						end_IL_000f:
						break;
					}
					LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, $"FlowShowTalk_{obj._003C_003E4__this.Context.FlowListName}_{obj._003C_003E4__this.Context.FlowId}_{obj._003C_003E4__this.Context.FlowStateId}", null, 1f);
					result = null;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003E8__1 = null;
					_003CsetResult_003E5__2 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CsetResult_003E5__2 = null;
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

		public ITalkBackground config;

		public FlowShowTalk _003C_003E4__this;

		[AsyncStateMachine(typeof(_003C_003CSetBackgroundImage_003Eb__0_003Ed))]
		internal UniTask<object?> _003CSetBackgroundImage_003Eb__0(CSharpScript.Game.Module.Plot.PlotView.PlotView view)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CSetBackgroundImage_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = this;
			obj.view = view;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CSetBackgroundImage_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass30_1
	{
		public CustomPromise promise;

		internal void _003CSetBackgroundImage_003Eb__1()
		{
			promise.SetResult();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CHandleShowTalkItem_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlowShowTalk _003C_003E4__this;

		public ITalkItem talkItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlowShowTalk flowShowTalk = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (flowShowTalk.Level == EPlotLevel.LevelD)
					{
						PlotModel.Instance.PlotTemplate.StopLevelDMouthAnim();
					}
					Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[FlowShowTalk][Subtitle] 字幕显示", new ReadOnlySpan<(string, object)>(("id", (object)talkItem.Id)));
					flowShowTalk.Context.CurTalkId = talkItem.Id;
					flowShowTalk.Context.CurOptionId = -1;
					flowShowTalk.CurTalkSubtitleEnd = false;
					flowShowTalk.CurTalkItem = talkItem;
					flowShowTalk.CheckLastOption();
					flowShowTalk.LastSelectedOption = false;
					flowShowTalk.IsShowCompleted = false;
					val2 = flowShowTalk.SetBackgroundImage();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleShowTalkItem_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_0116;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0116;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017e;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0116:
					val.GetResult();
					val2 = flowShowTalk.SetTemplate(talkItem);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleShowTalkItem_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_017e;
					IL_017e:
					val.GetResult();
					val2 = flowShowTalk.ShowCenterTextView();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleShowTalkItem_003Ed__19>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				flowShowTalk.IsShowCompleted = true;
				if (flowShowTalk.CurTalkItem == null)
				{
					FlowController instance = FlowController.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("InvokeTalkId", talkItem.Id);
					buffer[1] = ("CurTalkSubtitleEnd", flowShowTalk.CurTalkSubtitleEnd);
					instance.LogError("HandleShowTalkItem 中await完成后CurTalkItem已被清空", buffer);
				}
				else
				{
					flowShowTalk.PlayMontage();
					flowShowTalk.ShowSubtitle();
					flowShowTalk.PlayStartActions();
					flowShowTalk.PlayGamepadShake(talkItem.GamepadShake);
					if (flowShowTalk.Context.IsBackground)
					{
						flowShowTalk.HandleShowTalkItemEnd();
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
	private struct _003CSetBackgroundImage_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlowShowTalk _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlowShowTalk flowShowTalk = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d6;
				}
				_003C_003Ec__DisplayClass30_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass30_0();
				CS_0024_003C_003E8__locals4._003C_003E4__this = _003C_003E4__this;
				ITalkItem? curTalkItem = flowShowTalk.CurTalkItem;
				CS_0024_003C_003E8__locals4.config = ((curTalkItem != null) ? curTalkItem.BackgroundConfig : null);
				if (CS_0024_003C_003E8__locals4.config != null && flowShowTalk.Level == EPlotLevel.LevelC && !flowShowTalk.Context.IsBackground)
				{
					val = PlotController.Instance.PlotViewManager.RunWithPlotView("SetBackgroundImage", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass30_0._003C_003CSetBackgroundImage_003Eb__0_003Ed))] (CSharpScript.Game.Module.Plot.PlotView.PlotView view) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0039: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass30_0._003C_003CSetBackgroundImage_003Eb__0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
						obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
						obj.view = view;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass30_0._003C_003CSetBackgroundImage_003Eb__0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					}).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSetBackgroundImage_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_00d6;
				}
				goto end_IL_000e;
				IL_00d6:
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
	private struct _003CSetTemplate_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlowShowTalk _003C_003E4__this;

		public ITalkItem talkItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlowShowTalk flowShowTalk = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0087;
				}
				if (flowShowTalk.Level == EPlotLevel.LevelC)
				{
					UniTask val2 = PlotModel.Instance.PlotTemplate.HandleTemplateShowTalk(talkItem);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetTemplate_003Ed__31>(ref val, ref this);
						return;
					}
					goto IL_0087;
				}
				goto end_IL_000e;
				IL_0087:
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
	private struct _003CShowCenterTextView_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlowShowTalk _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Expected Obj, but got Unknown
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Invalid comparison between Unknown and I4
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlowShowTalk flowShowTalk = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e5;
				}
				if (flowShowTalk.Level == EPlotLevel.LevelC && !flowShowTalk.Context.IsBackground)
				{
					UniTaskCompletionSource promise = new UniTaskCompletionSource();
					bool needShow = (int)flowShowTalk.CurTalkItem.Type.GetValueOrDefault() == 2;
					FlowController.Instance.EnableSkip(enable: false);
					PlotModel.Instance.CenterTextTransition(needShow, () =>
					{
						if (!needShow)
						{
							FlowController.Instance.EnableSkip(enable: true);
						}
						promise.TrySetResult();
					});
					UniTask task = promise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCenterTextView_003Ed__32>(ref val, ref this);
						return;
					}
					goto IL_00e5;
				}
				goto end_IL_000e;
				IL_00e5:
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

	public ShowTalk? CurShowTalk;

	public int CurTalkItemIndex;

	public FlowContext? Context;

	private EPlotLevel? Level;

	private ITalkItem? CurTalkItem;

	private int LastId = -1;

	private bool LastHasOption;

	private bool LastSelectedOption;

	private bool IsShowCompleted;

	private bool CurTalkSubtitleEnd;

	private bool CurOptionShowing;

	private bool IsPlayingStartActions;

	public bool IsShowingSubtitle;

	private IStopGamepadShake? StopGamepadShakeParams;

	private TimerHandle? DelayPlayGamepadShakeHandle;

	public void FinishShowTalk()
	{
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		long? ownerId = Context?.FlowIncId;
		CheckLastOption();
		LastHasOption = false;
		PlotModel.Instance.CenterTextTransition(enable: false);
		PlotModel.Instance.ClearOptionReadState();
		PlotModel.Instance.CurShowTalk = null;
		PlotModel.Instance.OptionEnable = true;
		PlotModel.Instance.PlotTemplate.OnFinishShowTalk();
		Context.CurTalkId = -1;
		CurTalkSubtitleEnd = false;
		CurOptionShowing = false;
		Context.CurOptionId = -1;
		Context.CurSubActionId = 0;
		Context.CurShowTalk = null;
		Context.CurShowTalkActionId = 0;
		CurTalkItemIndex = -1;
		CurShowTalk = null;
		Context = null;
		IsShowCompleted = false;
		IsShowingSubtitle = false;
		IsPlayingStartActions = false;
		PlotController.Instance.ClearUi(ownerId);
		FlowController.Instance.EnableSkip(enable: false);
		if (Level.HasValue && CheckPlotLevelInAbc())
		{
			CameraController.Instance.MainModel.FightCamera.LogicComponent.ExitCameraGuideAtOnce();
		}
		if (TimerSystem.Instance.Has(DelayPlayGamepadShakeHandle))
		{
			TimerSystem.Instance.Remove(DelayPlayGamepadShakeHandle);
		}
		if (StopGamepadShakeParams != null)
		{
			((ABasePlayerController)Global.CharacterController).StopKuroForceFeedback(StopGamepadShakeParams.GamepadShakeAsset, StopGamepadShakeParams.Tag);
			IStopGamepadShake? stopGamepadShakeParams = StopGamepadShakeParams;
			if (stopGamepadShakeParams != null)
			{
				UForceFeedbackComponent feedbackComponent = stopGamepadShakeParams.FeedbackComponent;
				if (((feedbackComponent != null) ? new bool?(((UnrealObject)feedbackComponent).IsValid()) : ((bool?)null)) == true)
				{
					StopGamepadShakeParams.FeedbackComponent.Stop();
				}
			}
		}
		Level = null;
		EventSystem.Instance.Emit(EEventName.PlotEndShowTalk);
		FlowController.Instance.RunNextAction();
	}

	public void Start(ShowTalk inShowTalk, FlowContext context)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Invalid comparison between Unknown and I4
		CurShowTalk = inShowTalk;
		Context = context;
		CurTalkItemIndex = -1;
		Level = PlotModel.Instance.PlotConfig.PlotLevel;
		PlotModel.Instance.ResetOptionReadState(inShowTalk);
		ShowTalk val = inShowTalk;
		List<ITalkItem> list = ((val != null) ? val.TalkItems : null);
		ITalkItem val2 = ((list != null && list.Count > 0) ? list[0] : null);
		if (Level == EPlotLevel.LevelC)
		{
			if (val2 != null)
			{
				ITalkBackground backgroundConfig = val2.BackgroundConfig;
				if (backgroundConfig != null)
				{
					_ = backgroundConfig.Type;
					if (0 == 0)
					{
						goto IL_015a;
					}
				}
			}
			if (val2 == null || (int)val2.Type.GetValueOrDefault() != 2)
			{
				LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, $"FlowShowTalk_{context.FlowListName}_{context.FlowId}_{context.FlowStateId}", null, 0f);
			}
		}
		goto IL_015a;
		IL_015a:
		PlotViewManager plotViewManager = PlotController.Instance.PlotViewManager;
		long flowIncId = context.FlowIncId;
		if (Level != EPlotLevel.LevelE && !context.IsBackground)
		{
			EUiViewName? plotViewName = PlotModel.Instance.PlotConfig.PlotViewName;
			if (plotViewName.HasValue)
			{
				EUiViewName valueOrDefault = plotViewName.GetValueOrDefault();
				if (plotViewManager.TryWaitForQueuedViewAfterClose(valueOrDefault, flowIncId, (bool result) =>
				{
					if (result && Context == context && context.FlowIncId == flowIncId && FlowController.Instance.GetCurrentContext() == context && !context.IsBackground && CurShowTalk == inShowTalk && CurTalkItemIndex == -1)
					{
						plotViewManager.EmitPlotStartShowTalk(inShowTalk);
						NextShowTalkItem();
					}
				}))
				{
					PlotModel.Instance.CurShowTalk = inShowTalk;
					return;
				}
			}
		}
		plotViewManager.EmitPlotStartShowTalk(CurShowTalk);
		PlotModel.Instance.CurShowTalk = inShowTalk;
		if (Level == EPlotLevel.LevelE || Context.IsBackground)
		{
			NextShowTalkItem();
			return;
		}
		PlotController.Instance.WaitViewCallback((bool result) =>
		{
			if (result)
			{
				NextShowTalkItem();
			}
		});
	}

	private void NextShowTalkItem()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (CurShowTalk == null)
		{
			FlowController.Instance.LogError("当前不在ShowTalk节点", default(ReadOnlySpan<(string, object)>));
			return;
		}
		CurTalkItemIndex++;
		if (CurShowTalk.TalkItems == null || CurTalkItemIndex >= CurShowTalk.TalkItems.Count)
		{
			FinishShowTalk();
			return;
		}
		ITalkItem talkItem = CurShowTalk.TalkItems[CurTalkItemIndex];
		UniTaskExtensions.Forget(HandleShowTalkItem(talkItem));
	}

	public void SwitchTalkItem(int inTalkId)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		int count = CurShowTalk.TalkItems.Count;
		for (int i = 0; i < count; i++)
		{
			ITalkItem val = CurShowTalk.TalkItems[i];
			if (val.Id == inTalkId)
			{
				CurTalkItemIndex = i;
				UniTaskExtensions.Forget(HandleShowTalkItem(val));
				return;
			}
		}
		FinishShowTalk();
	}

	[AsyncStateMachine(typeof(_003CHandleShowTalkItem_003Ed__19))]
	private UniTask HandleShowTalkItem(ITalkItem talkItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleShowTalkItem_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.talkItem = talkItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleShowTalkItem_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PlayStartActions()
	{
		if (!IsPlayingStartActions)
		{
			ITalkItem? curTalkItem = CurTalkItem;
			List<ActionInfo> list = ((curTalkItem != null) ? curTalkItem.IntroActions : null);
			if (list != null && list.Count != 0)
			{
				IsPlayingStartActions = true;
				FlowController.Instance.ExecuteSubActions(list, OnStartActionsCompleted);
			}
		}
	}

	private void OnStartActionsCompleted(bool result)
	{
		IsPlayingStartActions = false;
		HandleShowTalkItemEnd();
	}

	private void HandleShowTalkItemEnd(ITalkItem? config = null)
	{
		if (CurShowTalk != null && !CurTalkSubtitleEnd && !IsPlayingStartActions && !IsShowingSubtitle)
		{
			ITalkItem val = config ?? CurTalkItem;
			if (!IsShowCompleted)
			{
				FlowController instance = FlowController.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("InvokeTalkId", (val != null) ? new int?(val.Id) : ((int?)null));
				buffer[1] = ("HasConfig", config != null);
				instance.LogError("HandleShowTalkItemEnd 在 IsShowCompleted==false 时被调用，展示流程可能被提前打断", buffer);
			}
			Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[FlowShowTalk][Subtitle] 字幕完成", new ReadOnlySpan<(string, object)>(("id", (object)val.Id)));
			CurTalkSubtitleEnd = true;
			CurTalkItem = null;
			PlotController.Instance.PlotViewManager.OnSubmitSubtitle();
			FlowController.Instance.ExecuteSubActions(val.Actions, OnTalkActionCompleted);
		}
	}

	private void OnTalkActionCompleted(bool result)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		if (!result)
		{
			return;
		}
		ITalkItem val = CurShowTalk.TalkItems[CurTalkItemIndex];
		if (Level == EPlotLevel.LevelE)
		{
			NextShowTalkItem();
		}
		else if (Level == EPlotLevel.LevelD && val.TimeLimitOptionGroup == null)
		{
			NextShowTalkItem();
		}
		else if ((int)val.Type.GetValueOrDefault() == 3)
		{
			CurOptionShowing = true;
			PlotController.Instance.ShowSystemOption(val, SelectOption);
		}
		else if (val.Options != null && val.Options.Count > 0)
		{
			Context.CurOptionId = -1;
			CurOptionShowing = true;
			if (Context.IsBackground)
			{
				int recommendedOption = FlowController.Instance.GetRecommendedOption(val);
				List<ActionInfo> actions = val.Options[recommendedOption].Actions;
				HandleShowTalkItemOption(recommendedOption, actions);
			}
			else
			{
				PlotController.Instance.PlotViewManager.ShowPlotSubtitleOptions();
			}
		}
		else
		{
			NextShowTalkItem();
		}
	}

	public void HandleShowTalkItemOption(int optionId, List<ActionInfo> inActions)
	{
		if (Context?.CurShowTalk != null && Context.CurOptionId == -1 && CurOptionShowing)
		{
			LastSelectedOption = true;
			Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[FlowShowTalk][Subtitle] 选择选项", new ReadOnlySpan<(string, object)>(("index", (object)optionId)));
			Context.CurOptionId = optionId;
			CurOptionShowing = false;
			PlotController.Instance.PlotViewManager.OnSelectedOptions();
			FlowController.Instance.SelectOption(Context.CurTalkId, optionId);
			FlowController.Instance.ExecuteSubActions(inActions, OnOptionActionCompleted);
		}
	}

	public void OnOptionActionCompleted(bool result)
	{
		if (result)
		{
			NextShowTalkItem();
		}
	}

	public void Skip()
	{
		if (CurTalkItemIndex == -1)
		{
			NextShowTalkItem();
		}
		else if (CurTalkItemIndex < CurShowTalk.TalkItems.Count)
		{
			if (CurOptionShowing)
			{
				ITalkItem val = CurShowTalk.TalkItems[CurTalkItemIndex];
				int recommendedOption = FlowController.Instance.GetRecommendedOption(val);
				HandleShowTalkItemOption(recommendedOption, val.Options[recommendedOption].Actions);
			}
			else if (!CurTalkSubtitleEnd && IsShowCompleted)
			{
				SubmitSubtitleInternal(CurShowTalk.TalkItems[CurTalkItemIndex]);
			}
		}
		else
		{
			FinishShowTalk();
		}
	}

	private void CheckLastOption()
	{
		if (LastHasOption && !LastSelectedOption)
		{
			FlowController.Instance.LogError("遗漏选项C级", ("Miss TalkItem Id", (object)LastId));
		}
		ShowTalk? curShowTalk = CurShowTalk;
		if (((curShowTalk != null) ? curShowTalk.TalkItems : null) != null && CurTalkItemIndex < CurShowTalk.TalkItems.Count)
		{
			LastHasOption = CurShowTalk.TalkItems[CurTalkItemIndex].Options != null && CurShowTalk.TalkItems[CurTalkItemIndex].Options.Count > 0;
			LastId = CurShowTalk.TalkItems[CurTalkItemIndex].Id;
		}
	}

	private void PlayMontage()
	{
		FlowContext? context = Context;
		if (context == null || !context.IsBackground)
		{
			PlotModel.Instance.HandlePlayMontage(CurTalkItem.Montage);
		}
	}

	private void PlayGamepadShake(IGamepadShakeInTalk? config)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		FlowContext? context = Context;
		if ((context == null || !context.IsBackground) && config != null && Level == EPlotLevel.LevelC)
		{
			DelayPlayGamepadShakeHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				StopGamepadShakeParams = new StopGamepadShakeImpl();
				UniTaskExtensions.Forget(GamepadController.Instance.TriggerGamepadShakeEvent(config.Options, StopGamepadShakeParams));
			}), (float)(int)(config.DelayTime * 1000f), (Stat)null, (string)null, true, 1f);
		}
	}

	[AsyncStateMachine(typeof(_003CSetBackgroundImage_003Ed__30))]
	private UniTask SetBackgroundImage()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSetBackgroundImage_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetBackgroundImage_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetTemplate_003Ed__31))]
	private UniTask SetTemplate(ITalkItem talkItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetTemplate_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.talkItem = talkItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetTemplate_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowCenterTextView_003Ed__32))]
	private UniTask ShowCenterTextView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowCenterTextView_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowCenterTextView_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ShowSubtitle()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Invalid comparison between Unknown and I4
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		if (Context.IsBackground)
		{
			return;
		}
		IsShowingSubtitle = true;
		if (Level == EPlotLevel.LevelE && PlotController.Instance.ShowTipsView(CurTalkItem, Context.PromptStyle.Value, Context.UiParam))
		{
			return;
		}
		if (Level == EPlotLevel.LevelC)
		{
			ITalkItem? curTalkItem = CurTalkItem;
			if (curTalkItem != null && (int)curTalkItem.Type.GetValueOrDefault() == 2)
			{
				PlotModel.Instance.ShowTalkCenterText((ITalkItemCenterText)CurTalkItem, () =>
				{
					SubmitSubtitle(null);
				});
				return;
			}
		}
		PlotController.Instance.PlotViewManager.UpdatePlotSubtitle(CurTalkItem);
	}

	private void SubmitSubtitleInternal(ITalkItem? config = null)
	{
		IsShowingSubtitle = false;
		HandleShowTalkItemEnd(config);
	}

	public void SubmitSubtitle(ITalkItem? config)
	{
		if (Context != null && !Context.IsBackground)
		{
			SubmitSubtitleInternal(config);
		}
	}

	public void SelectOption(int optionId, List<ActionInfo> inActions)
	{
		if (Context != null && !Context.IsBackground)
		{
			HandleShowTalkItemOption(optionId, inActions);
		}
	}

	public bool CheckPlotLevelInAbc()
	{
		if (Level != EPlotLevel.LevelA && Level != EPlotLevel.LevelB)
		{
			return Level == EPlotLevel.LevelC;
		}
		return true;
	}
}

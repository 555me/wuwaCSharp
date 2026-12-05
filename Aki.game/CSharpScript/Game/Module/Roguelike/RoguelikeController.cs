using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.RougeActivity;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonViewModel;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.SubLevelLoading;
using CSharpScript.Game.Module.Weather;
using CSharpScript.Game.Ui;
using CSharpScript.Game.World.Controller;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Roguelike;

[Controller(0)]
public class RoguelikeController : UiControllerBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass58_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRoguelikeSubLevelNotify_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass58_0 _003C_003E4__this;

			private _003C_003Ec__DisplayClass58_1 _003C_003E8__1;

			private Vector _003Cpos_003E5__2;

			private Rotator _003Crotation_003E5__3;

			private Awaiter _003C_003Eu__1;

			private Awaiter<bool> _003C_003Eu__2;

			private void MoveNext()
			{
				//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
				//IL_0153: Unknown result type (might be due to invalid IL or missing references)
				//IL_0158: Unknown result type (might be due to invalid IL or missing references)
				//IL_0160: Unknown result type (might be due to invalid IL or missing references)
				//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
				//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
				//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
				//IL_0293: Unknown result type (might be due to invalid IL or missing references)
				//IL_0298: Unknown result type (might be due to invalid IL or missing references)
				//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
				//IL_034f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0354: Unknown result type (might be due to invalid IL or missing references)
				//IL_035c: Unknown result type (might be due to invalid IL or missing references)
				//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
				//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
				//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
				//IL_042b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0430: Unknown result type (might be due to invalid IL or missing references)
				//IL_0438: Unknown result type (might be due to invalid IL or missing references)
				//IL_0115: Unknown result type (might be due to invalid IL or missing references)
				//IL_011a: Unknown result type (might be due to invalid IL or missing references)
				//IL_011e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0123: Unknown result type (might be due to invalid IL or missing references)
				//IL_018c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0191: Unknown result type (might be due to invalid IL or missing references)
				//IL_0195: Unknown result type (might be due to invalid IL or missing references)
				//IL_019a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0311: Unknown result type (might be due to invalid IL or missing references)
				//IL_0316: Unknown result type (might be due to invalid IL or missing references)
				//IL_031a: Unknown result type (might be due to invalid IL or missing references)
				//IL_031f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0379: Unknown result type (might be due to invalid IL or missing references)
				//IL_037e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0382: Unknown result type (might be due to invalid IL or missing references)
				//IL_0387: Unknown result type (might be due to invalid IL or missing references)
				//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
				//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
				//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
				//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
				//IL_0239: Unknown result type (might be due to invalid IL or missing references)
				//IL_0243: Expected Obj, but got Unknown
				//IL_0255: Unknown result type (might be due to invalid IL or missing references)
				//IL_025a: Unknown result type (might be due to invalid IL or missing references)
				//IL_025e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0263: Unknown result type (might be due to invalid IL or missing references)
				//IL_0138: Unknown result type (might be due to invalid IL or missing references)
				//IL_013a: Unknown result type (might be due to invalid IL or missing references)
				//IL_01af: Unknown result type (might be due to invalid IL or missing references)
				//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
				//IL_0334: Unknown result type (might be due to invalid IL or missing references)
				//IL_0336: Unknown result type (might be due to invalid IL or missing references)
				//IL_039c: Unknown result type (might be due to invalid IL or missing references)
				//IL_039e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0413: Unknown result type (might be due to invalid IL or missing references)
				//IL_0415: Unknown result type (might be due to invalid IL or missing references)
				//IL_0278: Unknown result type (might be due to invalid IL or missing references)
				//IL_027a: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass58_0 obj = _003C_003E4__this;
				bool result;
				try
				{
					UniTask val3;
					Awaiter val;
					Awaiter<bool> val2;
					switch (num)
					{
					default:
					{
						_003C_003E8__1 = new _003C_003Ec__DisplayClass58_1();
						SubLevelLoadingModel.Instance.ScreenEffect = EScreenEffectType.ScreenEffectBlack;
						(string[], string[]) tuple = obj._003C_003E4__this.FilterSameSubLevel(obj.notify);
						_003C_003E8__1.unloads = tuple.Item1;
						_003C_003E8__1.newLoads = tuple.Item2;
						if (_003C_003E8__1.unloads.Length == 0 && _003C_003E8__1.newLoads.Length == 0)
						{
							val3 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.RogueSubLevelLoading, ELoadingPerform.CameraFade, "RoguelikeSubLevelNotify");
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRoguelikeSubLevelNotify_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_0108;
						}
						_003Cpos_003E5__2 = Vector.Create((double)obj.notify.X, (double)obj.notify.Y, (double)obj.notify.Z);
						_003Crotation_003E5__3 = new Rotator(0f, obj.notify.A, 0f);
						val3 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.RogueSubLevelLoading, ELoadingPerform.CameraFade, "RoguelikeSubLevelNotify");
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRoguelikeSubLevelNotify_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_02af;
					}
					case 0:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0108;
					case 1:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_016f;
					case 2:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01e6;
					case 3:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02af;
					case 4:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_036b;
					case 5:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03d3;
					case 6:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_01e6:
						val.GetResult();
						result = true;
						goto end_IL_000e;
						IL_036b:
						val2.GetResult();
						val3 = obj._003C_003E4__this.RoguelikeGotoNextRoomRequest();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRoguelikeSubLevelNotify_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_03d3;
						IL_02af:
						val.GetResult();
						_003C_003E8__1.promise = new CustomPromise<bool>();
						SubLevelController.Instance.ChangeSubLevel(_003C_003E8__1.unloads, _003C_003E8__1.newLoads, EScreenEffectType.ScreenEffectNone, _003Cpos_003E5__2, _003Crotation_003E5__3, (bool flag) =>
						{
							if (!flag)
							{
								Log instance = Log.Instance;
								_003C_003Ey__InlineArray2<(string, object)> buffer = default;
								buffer[0] = ("unloads", _003C_003E8__1.unloads);
								buffer[1] = ("newLoads", _003C_003E8__1.newLoads);
								instance.Error((ELogModule)217, (ELogAuthor)8, "肉鸽副本子关卡加载失败", (ReadOnlySpan<(string, object)>)buffer);
							}
							else
							{
								_003C_003E8__1.promise.SetResult(true);
							}
						});
						val2 = _003C_003E8__1.promise.Promise.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CRoguelikeSubLevelNotify_003Eb__0_003Ed>(ref val2, ref this);
							return;
						}
						goto IL_036b;
						IL_0108:
						val.GetResult();
						val3 = obj._003C_003E4__this.RoguelikeGotoNextRoomRequest();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRoguelikeSubLevelNotify_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_016f;
						IL_03d3:
						val.GetResult();
						val3 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.RogueSubLevelLoading, "RoguelikeSubLevelNotify", 1f);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 6);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRoguelikeSubLevelNotify_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						break;
						IL_016f:
						val.GetResult();
						val3 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.RogueSubLevelLoading, "RoguelikeSubLevelNotify", 1f);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRoguelikeSubLevelNotify_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_01e6;
					}
					val.GetResult();
					result = true;
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003E8__1 = null;
					_003Cpos_003E5__2 = null;
					_003Crotation_003E5__3 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Cpos_003E5__2 = null;
				_003Crotation_003E5__3 = null;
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

		public RoguelikeController _003C_003E4__this;

		public RoguelikeSubLevelNotify notify;

		[AsyncStateMachine(typeof(_003C_003CRoguelikeSubLevelNotify_003Eb__0_003Ed))]
		internal UniTask<bool> _003CRoguelikeSubLevelNotify_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRoguelikeSubLevelNotify_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRoguelikeSubLevelNotify_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass58_1
	{
		public string[] unloads;

		public string[] newLoads;

		public CustomPromise<bool> promise;

		internal void _003CRoguelikeSubLevelNotify_003Eb__1(bool result)
		{
			if (!result)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("unloads", unloads);
				buffer[1] = ("newLoads", newLoads);
				instance.Error((ELogModule)217, (ELogAuthor)8, "肉鸽副本子关卡加载失败", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				promise.SetResult(true);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenBuffSelectViewById_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int index;

		public RoguelikeController _003C_003E4__this;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeController roguelikeController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0152;
				}
				RoguelikeChooseData roguelikeChooseDataById = RoguelikeModel.Instance.GetRoguelikeChooseDataById(index);
				if (roguelikeChooseDataById == null)
				{
					Log.Instance.Error((ELogModule)217, (ELogAuthor)8, "没有肉鸽界面数据!", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else
				{
					EUiViewName? viewNameByGainType = roguelikeController.GetViewNameByGainType(roguelikeChooseDataById.RoguelikeGainDataType.Value);
					if (!viewNameByGainType.HasValue || !UiManager.Instance.IsViewOpen(viewNameByGainType.Value))
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("BindId:", index);
						buffer[1] = ("Data:", roguelikeChooseDataById);
						instance.Info((ELogModule)217, (ELogAuthor)35, "肉鸽选择界面数据:", (ReadOnlySpan<(string, object)>)buffer);
						val = UiManager.Instance.OpenViewAsync(viewNameByGainType.Value, roguelikeChooseDataById).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenBuffSelectViewById_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_0152;
					}
					result = true;
				}
				goto end_IL_000e;
				IL_0152:
				result = val.GetResult().HasValue;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003COpenBuffSelectViewByIdAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int index;

		public RoguelikeController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Expected Obj, but got Unknown
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Invalid comparison between Unknown and I4
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeController roguelikeController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				Awaiter<IMessage> val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0158;
					}
					RoguelikeChooseData roguelikeChooseDataById = RoguelikeModel.Instance.GetRoguelikeChooseDataById(index);
					if (roguelikeChooseDataById != null)
					{
						goto IL_00fa;
					}
					RoguelikeChooseDataRequest val2 = RoguelikeChooseDataRequest.Create();
					val2.Index = RoguelikeModel.Instance.CurIndex;
					val2.Layer = RoguelikeModel.Instance.CurRoomCount;
					if (roguelikeChooseDataById != null && (int)roguelikeChooseDataById.RoguelikeGainDataType.GetValueOrDefault() == 2)
					{
						val2.Index = -1;
					}
					val3 = Net.Instance.CallAsync((ERequestMessageId)25554, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003COpenBuffSelectViewByIdAsync_003Ed__14>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoguelikeChooseDataResponse val4 = (RoguelikeChooseDataResponse)val3.GetResult();
				RoguelikeModel.Instance.SetRoguelikeChooseData(new _003C_003Ez__ReadOnlySingleElementList<RoguelikeChooseData>(val4.RoguelikeChooseData));
				goto IL_00fa;
				IL_0158:
				val.GetResult();
				goto end_IL_000e;
				IL_00fa:
				val = roguelikeController.OpenBuffSelectViewById(index).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenBuffSelectViewByIdAsync_003Ed__14>(ref val, ref this);
					return;
				}
				goto IL_0158;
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
	private struct _003COpenRoguelikeAchieveView_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IRoguelikeAchieveViewInfo viewInfo;

		private Awaiter<List<RogueArchiveInfoData>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<List<RogueArchiveInfoData>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0090;
				}
				RogueSeasonData val2 = ActivityRogueController.Instance.GetCurrentActivityData()?.SeasonData;
				if (val2 != null)
				{
					int seasonId = val2.SeasonId;
					val = Instance.RogueArchiveListRequest(seasonId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<RogueArchiveInfoData>>, _003COpenRoguelikeAchieveView_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_0090;
				}
				goto end_IL_0007;
				IL_0090:
				List<RogueArchiveInfoData> result = val.GetResult();
				List<RoguelikeAchieveSlotData> list = new List<RoguelikeAchieveSlotData>();
				bool flag = false;
				List<RogueArchiveInfoData>.Enumerator enumerator = result.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						RogueArchiveInfoData current = enumerator.Current;
						bool? flag2 = current?.HasData;
						if (flag2 == true)
						{
							flag = true;
						}
						if (viewInfo.Mode != ERoguelikeAchieveViewMode.UseArchive || flag2 == true)
						{
							list.Add(new RoguelikeAchieveSlotData(current.Index, current));
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				if (viewInfo.Mode == ERoguelikeAchieveViewMode.UseArchive && !flag)
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("Rogue_HintText_NoRecord");
				}
				else
				{
					RoguelikeAchieveViewModel roguelikeAchieveViewModel = new RoguelikeAchieveViewModel();
					roguelikeAchieveViewModel.Init(viewInfo);
					roguelikeAchieveViewModel.ArchiveSlotList = list;
					roguelikeAchieveViewModel.InstId = RoguelikeModel.Instance.GetBossChallengeInstId();
					UiManager.Instance.OpenView(EUiViewName.RoguelikeAchieveView, roguelikeAchieveViewModel);
				}
				end_IL_0007:;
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
	private struct _003COpenRoguelikeActivityView_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					CustomPromise<bool> openUiPromise = new CustomPromise<bool>();
					UiManager.Instance.OpenView(EUiViewName.RoguelikeActivityView, null, (bool success, int _) =>
					{
						openUiPromise.SetResult(success);
					});
					val = openUiPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenRoguelikeActivityView_003Ed__8>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CRogueArchiveListRequest_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<RogueArchiveInfoData>> _003C_003Et__builder;

		public int seasonId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			List<RogueArchiveInfoData> result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RogueArchiveListRequest val = RogueArchiveListRequest.Create();
					val.SeasonId = seasonId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)28324, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRogueArchiveListRequest_003Ed__44>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RogueArchiveListResponse val3 = (RogueArchiveListResponse)val2.GetResult();
				if (val3 == null)
				{
					result = new List<RogueArchiveInfoData>();
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 26762);
					result = new List<RogueArchiveInfoData>();
				}
				else
				{
					List<RogueArchiveInfoData> list = new List<RogueArchiveInfoData>();
					for (int i = 0; i < val3.ArchiveInfos.Count; i++)
					{
						RogueArchiveInfo archiveInfo = val3.ArchiveInfos[i];
						RogueArchiveInfoData rogueArchiveInfoData = new RogueArchiveInfoData();
						rogueArchiveInfoData.Update(archiveInfo);
						rogueArchiveInfoData.Index = i;
						list.Add(rogueArchiveInfoData);
					}
					result = list;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CRoguelikeAchieveSaveRecordRequest_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int slotId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RogueArchiveSaveRequest val = RogueArchiveSaveRequest.Create();
					val.SlotId = slotId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)20091, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRoguelikeAchieveSaveRecordRequest_003Ed__42>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RogueArchiveSaveResponse val3 = (RogueArchiveSaveResponse)val2.GetResult();
				if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 29633);
					result = false;
				}
				else
				{
					EventSystem.Instance.Emit(EEventName.RoguelikeArchiveSaved, slotId);
					result = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CRoguelikeGiveUpGainRequest_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int bindId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Expected Obj, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RoguelikeGiveUpGainRequest val = RoguelikeGiveUpGainRequest.Create();
					val.BindId = bindId;
					val.Layer = RoguelikeModel.Instance.CurRoomCount;
					val2 = Net.Instance.CallAsync((ERequestMessageId)29402, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRoguelikeGiveUpGainRequest_003Ed__62>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoguelikeGiveUpGainResponse val3 = (RoguelikeGiveUpGainResponse)val2.GetResult();
				if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 29402);
				}
				else
				{
					EventSystem.Instance.Emit(EEventName.RoguelikeCloseGainSelectView);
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
	private struct _003CRoguelikeGotoNextRoomRequest_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Expected Obj, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Expected Obj, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RoguelikeGotoNextRoomRequest val = new RoguelikeGotoNextRoomRequest();
					val2 = Net.Instance.CallAsync((ERequestMessageId)20444, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRoguelikeGotoNextRoomRequest_003Ed__61>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoguelikeGotoNextRoomResponse val3 = (RoguelikeGotoNextRoomResponse)val2.GetResult();
				if (val3 == null || (int)val3.ErrorCode != 0)
				{
					Log.Instance.Error((ELogModule)217, (ELogAuthor)8, "肉鸽副本进入下个房间失败", default(ReadOnlySpan<(string, object)>));
				}
				else if (RoguelikeModel.Instance.CheckInRoguelike())
				{
					GenericPromptController.Instance.ShowPromptByItsType(EPromptSubViewType.RoguelikePrompt);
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
	private struct _003CRoguelikeInstExtraInfoRequest_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<RogueInstExtraInfoResponse> _003C_003Et__builder;

		public int? seasonId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Expected Obj, but got Unknown
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueInstExtraInfoResponse result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RogueInstExtraInfoRequest val = RogueInstExtraInfoRequest.Create();
					val.SeasonId = seasonId ?? ActivityRogueController.Instance.GetCurrentActivityData().SeasonData.SeasonId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)28775, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRoguelikeInstExtraInfoRequest_003Ed__40>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RogueInstExtraInfoResponse val3 = (RogueInstExtraInfoResponse)val2.GetResult();
				if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 28775);
					result = null;
				}
				else
				{
					result = val3;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CRoguelikeLastInfoRequestAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<RoguelikeLastInfoResponse> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Expected Obj, but got Unknown
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeLastInfoResponse result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RoguelikeLastInfoRequest val = RoguelikeLastInfoRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)17013, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRoguelikeLastInfoRequestAsync_003Ed__25>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoguelikeLastInfoResponse val3 = (RoguelikeLastInfoResponse)val2.GetResult();
				result = ((val3 != null) ? val3 : null);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CRoguelikePopularEntriesChangeRequest_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int instanceId;

		public List<int> entries;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Expected Obj, but got Unknown
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RoguelikePopularEntriesChangeRequest val = RoguelikePopularEntriesChangeRequest.Create();
					val.InstId = instanceId;
					val.Entries.AddRange((IEnumerable<int>)entries);
					val.SeasonId = ActivityRogueController.Instance.GetCurrentActivityData().SeasonData.SeasonId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)24745, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRoguelikePopularEntriesChangeRequest_003Ed__66>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoguelikePopularEntriesChangeResponse val3 = (RoguelikePopularEntriesChangeResponse)val2.GetResult();
				if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 24745);
				}
				EventSystem.Instance.Emit(EEventName.RoguelikePopularEntriesChange, (IReadOnlyList<int>)entries);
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
	private struct _003CRoguelikePopularEntriesInfoRequest_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<RoguelikePopularEntriesInfoResponse> _003C_003Et__builder;

		public int instanceId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Expected Obj, but got Unknown
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikePopularEntriesInfoResponse result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RoguelikePopularEntriesInfoRequest val = RoguelikePopularEntriesInfoRequest.Create();
					val.InstId = instanceId;
					val.SeasonId = ActivityRogueController.Instance.GetCurrentActivityData().SeasonData.SeasonId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)26192, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRoguelikePopularEntriesInfoRequest_003Ed__64>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoguelikePopularEntriesInfoResponse val3 = (RoguelikePopularEntriesInfoResponse)val2.GetResult();
				if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 26192);
					result = val3;
				}
				else
				{
					result = val3;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CRoguelikeRoleRoomSelectRequest_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int roomId;

		public int index;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Expected Obj, but got Unknown
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RoguelikeRoleRoomSelectRequest val = RoguelikeRoleRoomSelectRequest.Create();
					val.RoleRoomId = roomId;
					val.Index = index;
					val2 = Net.Instance.CallAsync((ERequestMessageId)18165, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRoguelikeRoleRoomSelectRequest_003Ed__34>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoguelikeRoleRoomSelectResponse val3 = (RoguelikeRoleRoomSelectResponse)val2.GetResult();
				if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 15944);
					result = false;
				}
				else
				{
					result = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CRoguelikeSeasonRewardReceiveRequest_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int? seasonId;

		public List<int> indexList;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Expected Obj, but got Unknown
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RoguelikeSeasonRewardReceiveRequest val = RoguelikeSeasonRewardReceiveRequest.Create();
					val.SeasonId = seasonId.GetValueOrDefault();
					val.Index.AddRange((IEnumerable<int>)indexList);
					val2 = Net.Instance.CallAsync((ERequestMessageId)20035, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRoguelikeSeasonRewardReceiveRequest_003Ed__35>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoguelikeSeasonRewardReceiveResponse val3 = (RoguelikeSeasonRewardReceiveResponse)val2.GetResult();
				if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 18258);
					result = false;
				}
				else
				{
					result = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CRoguelikeStartRequest_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool isContinue;

		public int instanceId;

		public List<int> roleIds;

		public int hotEntryGroupId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Expected Obj, but got Unknown
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RoguelikeStartRequest val = RoguelikeStartRequest.Create();
					val.ContinueLastProgress = isContinue;
					val.InstId = instanceId;
					val.RoleIds.AddRange((IEnumerable<int>)roleIds);
					val.SelectHotEntryGroupId = hotEntryGroupId;
					val.SeasonId = ActivityRogueController.Instance.GetCurrentActivityData().SeasonData.SeasonId;
					RoguelikeModel.Instance.CurDungeonId = instanceId;
					BlackScreenController.Instance.AddBlackScreen("None", "LeaveScene");
					val2 = Net.Instance.CallAsync((ERequestMessageId)22052, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRoguelikeStartRequest_003Ed__37>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoguelikeStartResponse val3 = (RoguelikeStartResponse)val2.GetResult();
				BlackScreenController.Instance.RemoveBlackScreen("None", "LeaveScene");
				if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 22991);
					InstanceDungeonEntranceController.Instance.RevertEntranceFlowStep();
					result = false;
				}
				else
				{
					InstanceDungeonModel.Instance.LastEnterRoleList = roleIds;
					EventSystem.Instance.Emit(EEventName.EnterInstanceDungeon);
					result = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CRoguelikeTalentInfoRequest_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int seasonId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Expected Obj, but got Unknown
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RoguelikeTalentInfoRequest val = RoguelikeTalentInfoRequest.Create();
					val.SeasonId = seasonId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)17548, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRoguelikeTalentInfoRequest_003Ed__33>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoguelikeTalentInfoResponse val3 = (RoguelikeTalentInfoResponse)val2.GetResult();
				if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 29814);
				}
				else
				{
					IEnumerator<int> enumerator = val3.TalentSkillDict.Keys.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							RoguelikeModel.Instance.SetRoguelikeSkillData(current, val3.TalentSkillDict[current]);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					EventSystem.Instance.Emit(EEventName.RoguelikeDataUpdate);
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
	private struct _003CRoguelikeTalentLevelUpRequest_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int skillId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Expected Obj, but got Unknown
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RoguelikeTalentLevelUpRequest val = RoguelikeTalentLevelUpRequest.Create();
					val.SkillId = skillId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)29178, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRoguelikeTalentLevelUpRequest_003Ed__36>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoguelikeTalentLevelUpResponse val3 = (RoguelikeTalentLevelUpResponse)val2.GetResult();
				if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 24087);
				}
				else
				{
					RoguelikeModel.Instance.SetRoguelikeSkillData(skillId, val3.Level);
					EventSystem.Instance.Emit(EEventName.RoguelikeTalentLevelUp, skillId);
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
	private struct _003CRoguelikeTokenReceiveRequest_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int seasonId;

		public int id;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Expected Obj, but got Unknown
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RoguelikeTokenReceiveRequest val = RoguelikeTokenReceiveRequest.Create();
					val.SeasonId = seasonId;
					val.Id = id;
					val2 = Net.Instance.CallAsync((ERequestMessageId)18099, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRoguelikeTokenReceiveRequest_003Ed__63>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoguelikeTokenReceiveResponse val3 = (RoguelikeTokenReceiveResponse)val2.GetResult();
				if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 18099);
					result = false;
				}
				else
				{
					result = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CRoguelikeTrialRoleInfoRequest_003Ed__65 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<RoguelikeTrialRoleInfoResponse> _003C_003Et__builder;

		public List<int> instanceIdList;

		private RoguelikeTrialRoleInfoResponse _003Cresponse_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Expected Obj, but got Unknown
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeTrialRoleInfoResponse result2;
			try
			{
				Awaiter val;
				Awaiter<IMessage> val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0198;
					}
					RoguelikeTrialRoleInfoRequest val2 = RoguelikeTrialRoleInfoRequest.Create();
					val2.SeasonId = ActivityRogueController.Instance.GetCurrentActivityData().SeasonData.SeasonId;
					val2.InstIds.AddRange((IEnumerable<int>)instanceIdList);
					val3 = Net.Instance.CallAsync((ERequestMessageId)19261, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRoguelikeTrialRoleInfoRequest_003Ed__65>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				IMessage result = val3.GetResult();
				_003Cresponse_003E5__2 = (RoguelikeTrialRoleInfoResponse)result;
				if ((int)_003Cresponse_003E5__2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(_003Cresponse_003E5__2.ErrorCode, 19261);
				}
				List<int> list = new List<int>();
				IEnumerator<RogueInstRoleData> enumerator = _003Cresponse_003E5__2.RogueInstRoleDatas.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						RogueInstRoleData current = enumerator.Current;
						list.AddRange((IEnumerable<int>)current.ValidTrialRoleIds);
					}
				}
				finally
				{
					if (num < 0)
					{
						enumerator?.Dispose();
					}
				}
				UniTask val4 = RoleController.Instance.RobotRolePropRequest(list.ToArray());
				val = val4.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRoguelikeTrialRoleInfoRequest_003Ed__65>(ref val, ref this);
					return;
				}
				goto IL_0198;
				IL_0198:
				val.GetResult();
				result2 = _003Cresponse_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cresponse_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cresponse_003E5__2 = null;
			_003C_003Et__builder.SetResult(result2);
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

	private bool? IsFromRogueToNormal = false;

	public string CurrentFlowListName = "";

	public int CurrentFlowId;

	public int CurrentStateId;

	public int RandomEventIndex;

	private static RoguelikeController? _Instance;

	public static RoguelikeController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnCloseLoadingView, (Action)OnCloseLoading);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnCloseLoadingView, (Action)OnCloseLoading);
	}

	public void OnCloseLoading()
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		if (RoguelikeModel.Instance.ShowRewardList != null && RoguelikeModel.Instance.ShowRewardList.Count > 0)
		{
			IsFromRogueToNormal = false;
			List<RewardItemData> showRewardList = RoguelikeModel.Instance.ShowRewardList;
			RoguelikeModel.Instance.ShowRewardList = null;
			List<IRewardExploreConfirmButton> list = new List<IRewardExploreConfirmButton>();
			RewardExploreConfirmButtonData item = new RewardExploreConfirmButtonData
			{
				ButtonTextId = "ConfirmBox_45_ButtonText_1",
				DescriptionTextId = null,
				DescriptionArgs = null,
				IsTimeDownCloseView = false,
				IsClickedCloseView = false,
				OnClickedCallback = (int index) =>
				{
					if (UiManager.Instance.IsViewShow(EUiViewName.ExploreRewardView))
					{
						UiManager.Instance.CloseView(EUiViewName.ExploreRewardView, (bool success) =>
						{
							//IL_0004: Unknown result type (might be due to invalid IL or missing references)
							//IL_0028: Unknown result type (might be due to invalid IL or missing references)
							if (success)
							{
								UniTaskExtensions.ContinueWith<bool>(OpenRoguelikeActivityView(), (Action<bool>)((bool task) =>
								{
									//IL_0022: Unknown result type (might be due to invalid IL or missing references)
									//IL_0027: Unknown result type (might be due to invalid IL or missing references)
									//IL_0054: Unknown result type (might be due to invalid IL or missing references)
									//IL_0059: Unknown result type (might be due to invalid IL or missing references)
									//IL_007f: Unknown result type (might be due to invalid IL or missing references)
									//IL_0084: Unknown result type (might be due to invalid IL or missing references)
									//IL_0095: Unknown result type (might be due to invalid IL or missing references)
									//IL_009a: Unknown result type (might be due to invalid IL or missing references)
									//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
									//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
									//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
									//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
									Nullable paramConfigBySeasonId = RoguelikeModel.Instance.GetParamConfigBySeasonId();
									if (paramConfigBySeasonId.HasValue)
									{
										RogueParam value = paramConfigBySeasonId.Value;
										if (value.DungeonList() != null && RoguelikeModel.Instance != null && RoguelikeModel.Instance.CurDungeonId.HasValue)
										{
											value = paramConfigBySeasonId.Value;
											int num = Array.IndexOf(value.DungeonList(), RoguelikeModel.Instance.CurDungeonId.Value);
											int num2 = num + 1;
											if (num != -1)
											{
												value = paramConfigBySeasonId.Value;
												if (num2 < value.DungeonListLength)
												{
													InstanceDungeonConfig instance = InstanceDungeonConfig.Instance;
													value = paramConfigBySeasonId.Value;
													Nullable config = instance.GetConfig(value.DungeonList()[num2]);
													if (config.HasValue)
													{
														InstanceDungeonEntranceModel instance2 = InstanceDungeonEntranceModel.Instance;
														InstanceDungeon value2 = config.Value;
														if (instance2.CheckInstanceUnlock(value2.Id))
														{
															value2 = config.Value;
															string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value2.MapName, (string)null);
															UiManager.Instance.OpenView(EUiViewName.RoguelikeUnlockTips, localTextNew);
														}
													}
												}
											}
											RoguelikeModel.Instance.CurDungeonId = null;
										}
									}
								}));
							}
						});
					}
				}
			};
			list.Add(item);
			ItemRewardController.Instance.OpenExploreRewardView(3010, isSuccess: true, showRewardList, null, null, list);
		}
		else if (IsFromRogueToNormal == true)
		{
			IsFromRogueToNormal = false;
			OpenRoguelikeActivityView();
		}
		CurrentFlowId = 0;
		CurrentFlowListName = "";
		CurrentStateId = 0;
	}

	[AsyncStateMachine(typeof(_003COpenRoguelikeActivityView_003Ed__8))]
	public UniTask<bool> OpenRoguelikeActivityView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COpenRoguelikeActivityView_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenRoguelikeActivityView_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddOpenViewCheckFunction()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.RoguelikeActivityView, CheckCanOpen, "RoguelikeController.CheckCanOpen");
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.RoguelikeInstanceView, CheckCanOpen, "RoguelikeController.CheckCanOpen");
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.RoguelikeMemoryPlaceView, CheckCanOpen, "RoguelikeController.CheckCanOpen");
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.RoguelikeSelectRoleView, CheckCanOpen, "RoguelikeController.CheckCanOpen");
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.RoguelikeTokenOverView, CheckCanOpen, "RoguelikeController.CheckCanOpen");
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.RoguelikeSkillView, CheckCanOpen, "RoguelikeController.CheckCanOpen");
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.RoguelikeExitTips, CheckCanOpenExitTips, "RoguelikeController.CheckCanOpenExitTips");
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.RoguelikeEntranceView, CheckCanOpen, "RoguelikeController.CheckCanOpen");
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.RoguelikeAchieveView, CheckCanOpenAchieve, "RoguelikeController.CheckCanOpen");
	}

	protected override void OnRemoveOpenViewCheckFunction()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.RoguelikeActivityView, CheckCanOpen);
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.RoguelikeInstanceView, CheckCanOpen);
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.RoguelikeMemoryPlaceView, CheckCanOpen);
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.RoguelikeSelectRoleView, CheckCanOpen);
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.RoguelikeTokenOverView, CheckCanOpen);
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.RogueInfoView, CheckCanOpen);
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.RoguelikeSkillView, CheckCanOpen);
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.RoguelikeEntranceView, CheckCanOpen);
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.RoguelikeAchieveView, CheckCanOpenAchieve);
	}

	public bool CheckCanOpen(EUiViewName viewName, object openParam)
	{
		if (!RoguelikeModel.Instance.CheckRogueIsOpen())
		{
			ScrollingTipsController.Instance.ShowTipsById("Rogue_Function_Not_Open_Tip");
			return false;
		}
		if (GameModeModel.Instance.IsMulti)
		{
			ScrollingTipsController.Instance.ShowTipsById("Rogue_Multi_Tip");
			return false;
		}
		if (IsFromRogueToNormal == true)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Rogue_Function_Instance_End_Tip");
			return false;
		}
		return true;
	}

	private bool CheckCanOpenAchieve(EUiViewName viewName, object openParam)
	{
		if (!RoguelikeModel.Instance.CheckRogueIsOpen())
		{
			ScrollingTipsController.Instance.ShowTipsById("Rogue_Function_Not_Open_Tip");
			return false;
		}
		if (GameModeModel.Instance.IsMulti)
		{
			ScrollingTipsController.Instance.ShowTipsById("Rogue_Multi_Tip");
			return false;
		}
		return true;
	}

	public bool CheckCanOpenExitTips(EUiViewName viewName, object openParam)
	{
		if (IsFromRogueToNormal == true)
		{
			ScrollingTipsController.Instance.ShowTipsById("Rogue_Function_Instance_End_Tip");
			return false;
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003COpenBuffSelectViewByIdAsync_003Ed__14))]
	public UniTask OpenBuffSelectViewByIdAsync(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenBuffSelectViewByIdAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenBuffSelectViewByIdAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenBuffSelectViewById_003Ed__15))]
	public UniTask<bool> OpenBuffSelectViewById(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenBuffSelectViewById_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenBuffSelectViewById_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public EUiViewName? GetViewNameByGainType(RoguelikeGainDataType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected I4, but got Unknown
		switch (type - 1)
		{
		case 0:
			if (!RoguelikeConfig.Instance.GetRoguePhantomConfig(RoguelikeModel.Instance.RogueInfo.PhantomEntry.ConfigId).HasValue)
			{
				return EUiViewName.RoguePhantomSelectView;
			}
			return EUiViewName.RoguePhantomReplaceView;
		case 2:
			return EUiViewName.RoleReplaceView;
		case 3:
			return EUiViewName.CommonSelectView;
		case 4:
			return EUiViewName.RoleBuffSelectView;
		case 1:
			return EUiViewName.RogueShopView;
		case 5:
			return EUiViewName.RoguelikeRandomEventView;
		case 7:
			return EUiViewName.RoguelikeSelectSpecialView;
		default:
			Log.Instance.Error((ELogModule)217, (ELogAuthor)8, "当前增益类型没有对应的界面数据", new ReadOnlySpan<(string, object)>(("type", (object)((object)type/*cast due to constrained. prefix*/).ToString())));
			return null;
		}
	}

	public void RoguelikeCurrencyNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RoguelikeCurrencyNotify val = (RoguelikeCurrencyNotify)msg;
		RoguelikeModel.Instance.RoguelikeCurrencyDictMap.Clear();
		foreach (int key in val.CurrencyDict.Keys)
		{
			RoguelikeModel.Instance.SetRoguelikeCurrency(key, val.CurrencyDict[key]);
		}
		EventSystem.Instance.Emit(EEventName.RoguelikeCurrencyUpdate);
		EventSystem.Instance.Emit(EEventName.PayShopGoodsBuy);
	}

	public void RoguelikeCurrencyUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		RoguelikeCurrencyUpdateNotify val = (RoguelikeCurrencyUpdateNotify)msg;
		Nullable paramConfigBySeasonId = RoguelikeModel.Instance.GetParamConfigBySeasonId();
		if (!paramConfigBySeasonId.HasValue)
		{
			return;
		}
		foreach (int key in val.CurrencyUpdateDict.Keys)
		{
			int num = key;
			int num2 = val.CurrencyUpdateDict[key];
			RoguelikeModel.Instance.UpdateRoguelikeCurrency(num, num2);
			RogueParam value = paramConfigBySeasonId.Value;
			if (num == value.InsideCurrency && num2 > 0)
			{
				ItemHintController instance = ItemHintController.Instance;
				value = paramConfigBySeasonId.Value;
				instance.AddRoguelikeItemList(value.InsideCurrency, num2);
			}
		}
		EventSystem.Instance.Emit(EEventName.RoguelikeCurrencyUpdate);
	}

	private void OnRoguelikeEventGainNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RoguelikeEventGainNotify notify = (RoguelikeEventGainNotify)msg;
		RoguelikeEventGainNotify(notify);
	}

	public void RoguelikeEventGainNotify(RoguelikeEventGainNotify notify, Action<bool?>? callback = null)
	{
		List<RogueGainEntry> list = new List<RogueGainEntry>();
		if (notify.RogueGainEntryList.Count > 0)
		{
			foreach (RogueGainEntry rogueGainEntry in notify.RogueGainEntryList)
			{
				list.Add(new RogueGainEntry(rogueGainEntry));
			}
			UiManager.Instance.OpenView(EUiViewName.RogueEventResultViewOneByOne, new EventResult(list, callback));
		}
		else if (notify.RogueGainEntryList2.Count > 0)
		{
			foreach (RogueGainEntry item in notify.RogueGainEntryList2)
			{
				list.Add(new RogueGainEntry(item));
			}
			UiManager.Instance.OpenView(EUiViewName.RogueEventResultViewAll, new EventResult(list, callback));
		}
		else
		{
			callback?.Invoke(null);
		}
	}

	public void RoguelikeGainDataUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RoguelikeGainDataUpdateNotify notify = (RoguelikeGainDataUpdateNotify)msg;
		if (RoguelikeModel.Instance.RogueInfo != null)
		{
			RoguelikeModel.Instance.RogueInfo.Update(notify);
		}
	}

	public void RoguelikeChooseDataNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RoguelikeChooseDataNotify val = (RoguelikeChooseDataNotify)msg;
		RoguelikeModel.Instance.SetRoguelikeChooseData((IReadOnlyList<RoguelikeChooseData>)val.RoguelikeChooseDataList);
		EventSystem.Instance.Emit(EEventName.RoguelikeChooseDataNotify);
	}

	public void RoguelikeTalentUnlockNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RoguelikeTalentUnlockNotify val = (RoguelikeTalentUnlockNotify)msg;
		RoguelikeModel.Instance.SetRoguelikeSkillData(val.SkillId, 0);
	}

	public void RoguelikeRefreshGainRequest(int bindId)
	{
		RoguelikeRefreshGainRequest val = RoguelikeRefreshGainRequest.Create();
		val.BindId = bindId;
		val.Layer = RoguelikeModel.Instance.CurRoomCount;
		Net.Instance.Call((ERequestMessageId)20860, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			RoguelikeRefreshGainResponse val2 = (RoguelikeRefreshGainResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				string[] array = new string[val2.ErrorParams.Count];
				val2.ErrorParams.CopyTo(array, 0);
				ErrorCodeController.Instance.OpenErrorCodeScrollingTipsView(val2.ErrorCode, array);
			}
			else
			{
				RoguelikeModel.Instance.SetRoguelikeChooseData(new _003C_003Ez__ReadOnlySingleElementList<RoguelikeChooseData>(val2.RoguelikeChooseData));
				EventSystem.Instance.Emit(EEventName.RoguelikeRefreshGain, val2.RoguelikeChooseData.Index);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRoguelikeLastInfoRequestAsync_003Ed__25))]
	public UniTask<RoguelikeLastInfoResponse?> RoguelikeLastInfoRequestAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRoguelikeLastInfoRequestAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<RoguelikeLastInfoResponse>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRoguelikeLastInfoRequestAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void EnterCurrentRogueEntrance()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		RogueSeasonData seasonData = ActivityRogueController.Instance.GetCurrentActivityData().SeasonData;
		if (seasonData == null)
		{
			Log.Instance.Error((ELogModule)217, (ELogAuthor)35, "打开副本选择界面时肉鸽赛季数据为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Nullable rogueSeasonConfigById = RoguelikeConfig.Instance.GetRogueSeasonConfigById(seasonData.SeasonId);
		InstanceDungeonEntranceController instance = InstanceDungeonEntranceController.Instance;
		RogueSeason value = rogueSeasonConfigById.Value;
		UniTaskExtensions.Forget<bool>(instance.EnterEntrance(value.InstanceDungeonEntrance));
	}

	public void OpenRoguelikeInstanceView()
	{
		RoguelikeDungeonViewModel param = new RoguelikeDungeonViewModel();
		UiManager.Instance.OpenView(EUiViewName.InstanceDungeonEntranceView, param);
	}

	public void OpenRogueInfoView(RoguelikeInfo? rogueInfo = null, bool checkLimit = true, bool showCurrency = true, ERogueInfoViewPage defaultPage = ERogueInfoViewPage.Overview)
	{
		if (checkLimit)
		{
			if (!RoguelikeModel.Instance.CheckRogueIsOpen())
			{
				ScrollingTipsController.Instance.ShowTipsById("Rogue_Function_Not_Open_Tip");
				return;
			}
			if (GameModeModel.Instance.IsMulti)
			{
				ScrollingTipsController.Instance.ShowTipsById("Rogue_Multi_Tip");
				return;
			}
			if (IsFromRogueToNormal == true)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Rogue_Function_Instance_End_Tip");
				return;
			}
		}
		RogueInfoViewModel rogueInfoViewModel = new RogueInfoViewModel(rogueInfo ?? RoguelikeModel.Instance.RogueInfo);
		rogueInfoViewModel.ShowCurrency = showCurrency;
		rogueInfoViewModel.DefaultPage = defaultPage;
		UiManager.Instance.OpenView(EUiViewName.RogueInfoView, rogueInfoViewModel);
	}

	[AsyncStateMachine(typeof(_003COpenRoguelikeAchieveView_003Ed__29))]
	public UniTask OpenRoguelikeAchieveView(IRoguelikeAchieveViewInfo viewInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenRoguelikeAchieveView_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.viewInfo = viewInfo;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenRoguelikeAchieveView_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OpenRoguelikeSelectRoleView(int instanceId)
	{
		UiManager.Instance.OpenView(EUiViewName.RoguelikeEntranceView, instanceId);
	}

	public void OpenRoguelikeSkillView(int seasonId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith(RoguelikeTalentInfoRequest(seasonId), (Action)(() =>
		{
			UiManager.Instance.OpenView(EUiViewName.RoguelikeSkillView, seasonId);
		}));
	}

	private void OpenRoguelikeBossChallengeResultView(int instId, RogueTowerTrialResultInfo resultInfo)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		RogueSeasonData val = ActivityRogueController.Instance.GetCurrentActivityData()?.SeasonData;
		RogueTowerTrialResultInfo val2 = resultInfo;
		if (val2 != null)
		{
			_ = val2.HistoryMaxKills;
			if (true && val != null)
			{
				int historyMaxKills = resultInfo.HistoryMaxKills;
				val.TowerTrialBestClearCount = historyMaxKills;
			}
		}
		if (resultInfo == null)
		{
			if (RoguelikeModel.Instance.CheckInRoguelike())
			{
				InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon();
			}
			return;
		}
		IRewardExploreConfirmButton rewardExploreConfirmButton = new RewardExploreConfirmButtonData
		{
			ButtonTextId = "Rogue_TowerResult_Exit",
			DescriptionTextId = null,
			IsTimeDownCloseView = false,
			IsClickedCloseView = true,
			OnClickedCallback = (int _) =>
			{
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				IsFromRogueToNormal = RoguelikeModel.Instance.CheckInRoguelike();
				InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon();
			}
		};
		IRewardExploreConfirmButton rewardExploreConfirmButton2 = new RewardExploreConfirmButtonData
		{
			ButtonTextId = "Rogue_TowerResult_Retry",
			DescriptionTextId = null,
			IsTimeDownCloseView = false,
			IsClickedCloseView = true,
			OnClickedCallback = (int _) =>
			{
				RoguelikeBossChallengeStartRequest(instId, resultInfo.SlotId);
			}
		};
		ExploreRewardViewData exploreRewardViewData = new ExploreRewardViewData
		{
			ConfigId = 3032,
			IsSuccess = true
		};
		int num = 2;
		List<IRewardExploreConfirmButton> list = new List<IRewardExploreConfirmButton>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<IRewardExploreConfirmButton> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = rewardExploreConfirmButton;
		num2++;
		span[num2] = rewardExploreConfirmButton2;
		exploreRewardViewData.ButtonInfoList = list;
		exploreRewardViewData.IsBagFull = false;
		ExploreRewardViewData exploreRewardViewData2 = exploreRewardViewData;
		IRoguelikeBossChallengeData roguelikeBossChallengeData = new RoguelikeBossChallengeData
		{
			IsNewRecord = resultInfo.IsNewRecord,
			PassTime = resultInfo.TotalCostTime,
			InstId = instId,
			BossTotalCount = resultInfo.MaxCount,
			FinishedBossIdList = (IReadOnlyList<int>)resultInfo.Ids,
			CurrentBossId = resultInfo.ChallengingBossId
		};
		exploreRewardViewData2.RoguelikeBossChallengeData = roguelikeBossChallengeData;
		ItemRewardController.Instance.OpenExploreRewardViewNew(exploreRewardViewData2);
	}

	[AsyncStateMachine(typeof(_003CRoguelikeTalentInfoRequest_003Ed__33))]
	public UniTask RoguelikeTalentInfoRequest(int seasonId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRoguelikeTalentInfoRequest_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.seasonId = seasonId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRoguelikeTalentInfoRequest_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRoguelikeRoleRoomSelectRequest_003Ed__34))]
	public UniTask<bool> RoguelikeRoleRoomSelectRequest(int roomId, int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRoguelikeRoleRoomSelectRequest_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.roomId = roomId;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRoguelikeRoleRoomSelectRequest_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRoguelikeSeasonRewardReceiveRequest_003Ed__35))]
	public UniTask<bool> RoguelikeSeasonRewardReceiveRequest(List<int> indexList, int? seasonId = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRoguelikeSeasonRewardReceiveRequest_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.indexList = indexList;
		obj.seasonId = seasonId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRoguelikeSeasonRewardReceiveRequest_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRoguelikeTalentLevelUpRequest_003Ed__36))]
	public UniTask RoguelikeTalentLevelUpRequest(int skillId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRoguelikeTalentLevelUpRequest_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.skillId = skillId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRoguelikeTalentLevelUpRequest_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRoguelikeStartRequest_003Ed__37))]
	public UniTask<bool> RoguelikeStartRequest(bool isContinue, int instanceId, List<int> roleIds, int hotEntryGroupId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		_003CRoguelikeStartRequest_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.isContinue = isContinue;
		obj.instanceId = instanceId;
		obj.roleIds = roleIds;
		obj.hotEntryGroupId = hotEntryGroupId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRoguelikeStartRequest_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RoguelikeQuitRequest()
	{
		if (IsFromRogueToNormal == true)
		{
			return;
		}
		bool isGuideDungeon = RoguelikeModel.Instance.CheckIsGuideDungeon();
		RoguelikeQuitRequest val = RoguelikeQuitRequest.Create();
		Net.Instance.Call((ERequestMessageId)18528, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			RoguelikeQuitResponse val2 = (RoguelikeQuitResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 18512);
			}
			IsFromRogueToNormal = !isGuideDungeon;
			InstanceDungeonModel.Instance.ClearInstanceDungeonInfo();
		}), 0);
	}

	public void RoguelikeResultRequest(int instId, Action<bool>? callback = null)
	{
		if (IsFromRogueToNormal == true)
		{
			callback?.Invoke(obj: false);
			return;
		}
		RoguelikeResultRequest val = RoguelikeResultRequest.Create();
		val.InstId = instId;
		Net.Instance.Call((ERequestMessageId)20242, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			RoguelikeResultResponse val2 = (RoguelikeResultResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 15568);
				callback?.Invoke(obj: false);
			}
			else
			{
				RoguelikeResultInfo roguelikeResultInfo = val2.RoguelikeResultInfo;
				if (TryExitRoguelikeWithoutSettleView(roguelikeResultInfo))
				{
					callback?.Invoke(obj: false);
				}
				else
				{
					IsFromRogueToNormal = RoguelikeModel.Instance.CheckInRoguelike();
					UiManager.Instance.OpenView(EUiViewName.RoguelikeSettleView, roguelikeResultInfo);
					callback?.Invoke(obj: true);
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRoguelikeInstExtraInfoRequest_003Ed__40))]
	public UniTask<RogueInstExtraInfoResponse> RoguelikeInstExtraInfoRequest(int? seasonId = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRoguelikeInstExtraInfoRequest_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<RogueInstExtraInfoResponse>.Create();
		obj.seasonId = seasonId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRoguelikeInstExtraInfoRequest_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RogueChooseDataResultRequest(EPerkType perkType)
	{
		RogueGainEntry selectRogueGainEntry = RoguelikeModel.Instance.CurrentRogueGainEntry;
		RogueGainEntry oldRogueGainEntry = null;
		if (perkType == EPerkType.Phantom)
		{
			oldRogueGainEntry = RoguelikeModel.Instance.RogueInfo.PhantomEntry;
		}
		else if (perkType == EPerkType.Role)
		{
			oldRogueGainEntry = RoguelikeModel.Instance.RogueInfo.RoleEntry;
		}
		else if (perkType == EPerkType.Shop)
		{
			oldRogueGainEntry = RoguelikeModel.Instance.RogueInfo.PhantomEntry;
			int shopItemCoinId = selectRogueGainEntry.ShopItemCoinId;
			if (RoguelikeModel.Instance.GetRoguelikeCurrency(shopItemCoinId) < ((selectRogueGainEntry.CurrentPrice == 0) ? new int?(selectRogueGainEntry.OriginalPrice) : selectRogueGainEntry.CurrentPrice).Value)
			{
				ScrollingTipsController.Instance.ShowTipsById("RoguelikeShopNotEnoughCurrency");
				return;
			}
		}
		else
		{
			oldRogueGainEntry = RoguelikeModel.Instance.RogueInfo.PhantomEntry;
		}
		RoguelikeChooseDataResultRequest request = RoguelikeChooseDataResultRequest.Create();
		request.Index = (selectRogueGainEntry?.Index).GetValueOrDefault();
		request.BindId = (selectRogueGainEntry?.BindId).GetValueOrDefault();
		request.Layer = RoguelikeModel.Instance.CurRoomCount;
		if (perkType == EPerkType.Event)
		{
			request.BindId = -2;
		}
		Net.Instance.Call((ERequestMessageId)18731, (IMessage)(object)request, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Invalid comparison between Unknown and I4
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			RoguelikeChooseDataResultResponse val = (RoguelikeChooseDataResultResponse)msg;
			if ((int)val.ErrorCode == 1100238)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorCode, 18731, (IReadOnlyList<string>?)val.ErrorParams, showToScreen: false);
			}
			else if ((int)val.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorCode, 18731, (IReadOnlyList<string>?)val.ErrorParams);
			}
			else
			{
				RoguelikeChooseData roguelikeChooseDataById = RoguelikeModel.Instance.GetRoguelikeChooseDataById(request.BindId);
				roguelikeChooseDataById.IsSelect = val.IsSelect;
				RogueGainEntry p = null;
				if (perkType == EPerkType.Phantom)
				{
					p = RoguelikeModel.Instance.RogueInfo.PhantomEntry;
				}
				else if (perkType == EPerkType.Role)
				{
					p = RoguelikeModel.Instance.RogueInfo.RoleEntry;
				}
				else if (perkType == EPerkType.Shop)
				{
					selectRogueGainEntry.IsSell = true;
					p = selectRogueGainEntry;
				}
				else if (perkType == EPerkType.Event)
				{
					if (val.RoguelikeChooseDataNotify.RoguelikeChooseDataList.Count <= 0)
					{
						roguelikeChooseDataById.RogueGainEntryList = new List<RogueGainEntry>();
					}
					else
					{
						foreach (RoguelikeChooseData roguelikeChooseData in val.RoguelikeChooseDataNotify.RoguelikeChooseDataList)
						{
							RoguelikeModel.Instance.SetRoguelikeChooseData(new _003C_003Ez__ReadOnlySingleElementList<RoguelikeChooseData>(roguelikeChooseData));
						}
					}
				}
				else if (perkType == EPerkType.Special)
				{
					p = selectRogueGainEntry;
				}
				EventSystem.Instance.Emit<RogueGainEntry, RogueGainEntry, bool, int, RoguelikeChooseDataResultResponse>(EEventName.RoguelikeChooseDataResult, p, oldRogueGainEntry, p3: true, request.BindId, val);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRoguelikeAchieveSaveRecordRequest_003Ed__42))]
	public UniTask<bool> RoguelikeAchieveSaveRecordRequest(int slotId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRoguelikeAchieveSaveRecordRequest_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.slotId = slotId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRoguelikeAchieveSaveRecordRequest_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RoguelikeAchieveGiveUpRequest(Action<bool>? callback = null)
	{
		RogueTowerTrialGiveUpTempArchiveRequest val = RogueTowerTrialGiveUpTempArchiveRequest.Create();
		Net.Instance.Call((ERequestMessageId)20363, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			RogueTowerTrialGiveUpTempArchiveResponse val2 = (RogueTowerTrialGiveUpTempArchiveResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 25299);
				callback?.Invoke(obj: false);
			}
			else
			{
				callback?.Invoke(obj: true);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRogueArchiveListRequest_003Ed__44))]
	public UniTask<List<RogueArchiveInfoData>> RogueArchiveListRequest(int seasonId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRogueArchiveListRequest_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<List<RogueArchiveInfoData>>.Create();
		obj.seasonId = seasonId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRogueArchiveListRequest_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RoguelikeBossChallengeStartRequest(int instId, int slotId, Action<bool>? callback = null)
	{
		RogueTowerTrialStartRequest val = RogueTowerTrialStartRequest.Create();
		val.InstId = instId;
		val.SlotId = slotId;
		Net.Instance.Call((ERequestMessageId)24725, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			RogueTowerTrialStartResponse val2 = (RogueTowerTrialStartResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 23092);
				callback?.Invoke(obj: false);
			}
			else
			{
				callback?.Invoke(obj: true);
			}
		}), 0);
	}

	public void RoguelikeBossChallengeSelectBossRequest(int id, Action<bool>? callback = null)
	{
		RogueTowerTrialSelectBossRequest val = RogueTowerTrialSelectBossRequest.Create();
		val.Id = id;
		Net.Instance.Call((ERequestMessageId)22870, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			RogueTowerTrialSelectBossResponse val2 = (RogueTowerTrialSelectBossResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 28302);
				callback?.Invoke(obj: false);
			}
			else
			{
				callback?.Invoke(obj: true);
			}
		}), 0);
	}

	public void RoguelikeBossChallengeResultRequest(int instId, Action<bool>? callback = null)
	{
		RogueTowerTrialResultRequest val = RogueTowerTrialResultRequest.Create();
		val.InstId = instId;
		Net.Instance.Call((ERequestMessageId)19883, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			RogueTowerTrialResultResponse val2 = (RogueTowerTrialResultResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 19217);
				OpenRoguelikeBossChallengeResultView(instId, null);
				callback?.Invoke(obj: false);
			}
			else
			{
				OpenRoguelikeBossChallengeResultView(instId, val2.RogueTowerTrialResultInfo);
				callback?.Invoke(obj: true);
			}
		}), 0);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)29131, (Action<IMessage, CallbackStatus>)RoguelikeSubLevelNotify);
		Net.Instance.Register((ENotifyMessageId)15467, (Action<IMessage, CallbackStatus>)OnRogueInfoNotify);
		Net.Instance.Register((ENotifyMessageId)26262, (Action<IMessage, CallbackStatus>)RoguelikeChooseDataNotify);
		Net.Instance.Register((ENotifyMessageId)18663, (Action<IMessage, CallbackStatus>)RoguelikeRoomInfoNotify);
		Net.Instance.Register((ENotifyMessageId)22995, (Action<IMessage, CallbackStatus>)RoguelikeResultNotify);
		Net.Instance.Register((ENotifyMessageId)17875, (Action<IMessage, CallbackStatus>)RoguelikeTalentUnlockNotify);
		Net.Instance.Register((ENotifyMessageId)29861, (Action<IMessage, CallbackStatus>)RoguelikeCurrencyNotify);
		Net.Instance.Register((ENotifyMessageId)24300, (Action<IMessage, CallbackStatus>)RoguelikeCurrencyUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)17169, (Action<IMessage, CallbackStatus>)OnRoguelikeEventGainNotify);
		Net.Instance.Register((ENotifyMessageId)22913, (Action<IMessage, CallbackStatus>)RoguelikeGainDataUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)26103, (Action<IMessage, CallbackStatus>)RoguelikeRoleRoomNotify);
		Net.Instance.Register((ENotifyMessageId)24206, (Action<IMessage, CallbackStatus>)OnRogueBlackFlowerNotify);
		Net.Instance.Register((ENotifyMessageId)16751, (Action<IMessage, CallbackStatus>)OnRogueTowerTrialSelectBossNotify);
		Net.Instance.Register((ENotifyMessageId)20375, (Action<IMessage, CallbackStatus>)OnRogueTowerTrialResultNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)29131);
		Net.Instance.UnRegister((ENotifyMessageId)15467);
		Net.Instance.UnRegister((ENotifyMessageId)26262);
		Net.Instance.UnRegister((ENotifyMessageId)18663);
		Net.Instance.UnRegister((ENotifyMessageId)22995);
		Net.Instance.UnRegister((ENotifyMessageId)17875);
		Net.Instance.UnRegister((ENotifyMessageId)29861);
		Net.Instance.UnRegister((ENotifyMessageId)24300);
		Net.Instance.UnRegister((ENotifyMessageId)17169);
		Net.Instance.UnRegister((ENotifyMessageId)26103);
		Net.Instance.UnRegister((ENotifyMessageId)22913);
		Net.Instance.UnRegister((ENotifyMessageId)16751);
		Net.Instance.UnRegister((ENotifyMessageId)20375);
	}

	private void OnRogueBlackFlowerNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		RogueBlackFlowerNotify notify = (RogueBlackFlowerNotify)msg;
		RogueSeasonData val = ActivityRogueController.Instance.GetCurrentActivityData()?.SeasonData;
		if (val == null)
		{
			Log.Instance.Error((ELogModule)217, (ELogAuthor)35, "领取黒石花奖励失败，赛季数据不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int num = val.BlackFlowerMaxCount - val.BlackFlowerUseCount;
		if (num <= 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("RogueBlackFlowerRewardNoCount");
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RogueBlackFlower);
		confirmBoxDataNew.FunctionMap[1] = () =>
		{
			RogueBlackFlowerRequest(notify.EntityConfigId, isReceive: false);
		};
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			RogueBlackFlowerRequest(notify.EntityConfigId, isReceive: true);
		};
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("RogueBlackFlowerRewardTip", (string)null);
		confirmBoxDataNew.Tip = StringUtils.Format(localTextNew, new string[2]
		{
			num.ToString(),
			val.BlackFlowerMaxCount.ToString()
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void RoguelikeRoleRoomNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RoguelikeRoleRoomNotify val = (RoguelikeRoleRoomNotify)msg;
		RoguelikeCharacterSelectOpenParam param = new RoguelikeCharacterSelectOpenParam
		{
			Index = val.Index,
			RoomIdList = new List<int>((IEnumerable<int>)val.RoleRoomIds)
		};
		UiManager.Instance.OpenView(EUiViewName.RogueCharacterRoomSelectView, param);
	}

	private void RoguelikeResultNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		RoguelikeResultNotify val = (RoguelikeResultNotify)msg;
		RoguelikeResultInfo resultInfo = val.RoguelikeResultInfo;
		if (TryExitRoguelikeWithoutSettleView(resultInfo))
		{
			return;
		}
		IsFromRogueToNormal = !RoguelikeModel.Instance.CheckIsGuideDungeon();
		if (resultInfo.IsDeadTrigger)
		{
			TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				UiManager.Instance.OpenView(EUiViewName.RoguelikeSettleView, resultInfo);
			}), 2000f, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.RoguelikeSettleView, resultInfo);
		}
	}

	private bool TryExitRoguelikeWithoutSettleView(RoguelikeResultInfo resultInfo)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (resultInfo.InstId != 0)
		{
			return false;
		}
		if (RoguelikeModel.Instance.CheckInRoguelike())
		{
			InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon();
		}
		return true;
	}

	private void RoguelikeRoomInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		RoguelikeRoomInfoNotify val = (RoguelikeRoomInfoNotify)msg;
		RoguelikeModel.Instance.CurRoomCount = val.CurLayer;
		RoguelikeModel.Instance.TotalRoomCount = val.MaxLayer;
		RoguelikeModel.Instance.CurRoomId = val.RoguelikeRoomId;
		Nullable roguelikeRoomPoolConfig = RoguelikeConfig.Instance.GetRoguelikeRoomPoolConfig(val.RoguelikeRoomId);
		Nullable roguelikeRoomTypeConfigById = RoguelikeConfig.Instance.GetRoguelikeRoomTypeConfigById(val.RoguelikeRoomTypeId);
		RoguelikeModel instance = RoguelikeModel.Instance;
		object curRoomTypeId;
		RogueRoomType valueOrDefault;
		if (!roguelikeRoomTypeConfigById.HasValue)
		{
			curRoomTypeId = null;
		}
		else
		{
			valueOrDefault = roguelikeRoomTypeConfigById.GetValueOrDefault();
			curRoomTypeId = valueOrDefault.RoomType;
		}
		instance.CurRoomTypeId = (string?)curRoomTypeId;
		RoguelikeModel instance2 = RoguelikeModel.Instance;
		int? num;
		if (!roguelikeRoomTypeConfigById.HasValue)
		{
			num = null;
		}
		else
		{
			valueOrDefault = roguelikeRoomTypeConfigById.GetValueOrDefault();
			num = valueOrDefault.RoomTipsType;
		}
		instance2.CurRoomType = (Nullable)num;
		object obj;
		RogueRoomPool valueOrDefault2;
		if (!roguelikeRoomPoolConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault2 = roguelikeRoomPoolConfig.GetValueOrDefault();
			obj = valueOrDefault2.RoomsMusicState;
		}
		if (!StringUtils.IsEmpty((string)obj))
		{
			RoguelikeModel instance3 = RoguelikeModel.Instance;
			object curRoomMusicState;
			if (!roguelikeRoomPoolConfig.HasValue)
			{
				curRoomMusicState = null;
			}
			else
			{
				valueOrDefault2 = roguelikeRoomPoolConfig.GetValueOrDefault();
				curRoomMusicState = valueOrDefault2.RoomsMusicState;
			}
			instance3.CurRoomMusicState = (string)curRoomMusicState;
		}
		else
		{
			RoguelikeModel instance4 = RoguelikeModel.Instance;
			object curRoomMusicState2;
			if (!roguelikeRoomTypeConfigById.HasValue)
			{
				curRoomMusicState2 = null;
			}
			else
			{
				valueOrDefault = roguelikeRoomTypeConfigById.GetValueOrDefault();
				curRoomMusicState2 = valueOrDefault.RoomsMusicState;
			}
			instance4.CurRoomMusicState = (string)curRoomMusicState2;
		}
		if (val.SkyBoxId != 0)
		{
			WeatherModel.Instance.GetWorldWeatherActor().ChangeWeather(val.SkyBoxId, 0f);
		}
		else
		{
			WeatherController.Instance.StopWeather();
		}
		Log instance5 = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("RoomId", val.RoguelikeRoomId);
		buffer[1] = ("RoomTypeId", val.RoguelikeRoomTypeId);
		ref(string, object) reference = ref buffer[2];
		object item;
		if (!roguelikeRoomTypeConfigById.HasValue)
		{
			item = null;
		}
		else
		{
			valueOrDefault = roguelikeRoomTypeConfigById.GetValueOrDefault();
			item = valueOrDefault.RoomType;
		}
		reference = ("RoomType", item);
		buffer[3] = ("Progress", val.CurLayer + "/" + val.MaxLayer);
		instance5.Info((ELogModule)217, (ELogAuthor)38, "[经典肉鸽] 房间信息变更", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void OnRogueInfoNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		RoguelikeInfoNotify val = (RoguelikeInfoNotify)msg;
		if (val.RoguelikeInstInfo != null)
		{
			RoguelikeModel.Instance.RogueModeType = val.ModeType;
			RoguelikeModel.Instance.RogueInfo = new RoguelikeInfo(val.RoguelikeInstInfo);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Mode", val.ModeType);
			ref(string, object) reference = ref buffer[1];
			RogueGainEntry roleEntry = val.RoguelikeInstInfo.RoleEntry;
			reference = ("Role", (roleEntry != null) ? new int?(roleEntry.ConfigId) : ((int?)null));
			instance.Info((ELogModule)217, (ELogAuthor)38, "[经典肉鸽] 进入玩法", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void OnRogueTowerTrialSelectBossNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueTowerTrialSelectBossNotify val = (RogueTowerTrialSelectBossNotify)msg;
		if (UiManager.Instance.GetViewByName(EUiViewName.RoguelikeBossChallengeView) != null)
		{
			UiManager.Instance.CloseView(EUiViewName.RoguelikeBossChallengeView);
		}
		UiManager.Instance.OpenView(EUiViewName.RoguelikeBossChallengeView, new List<RogueTowerTrialBossInfo>((IEnumerable<RogueTowerTrialBossInfo>)val.BossInfos));
	}

	private void OnRogueTowerTrialResultNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueTowerTrialResultNotify val = (RogueTowerTrialResultNotify)msg;
		int instanceId = InstanceDungeonEntranceModel.Instance.InstanceId;
		OpenRoguelikeBossChallengeResultView(instanceId, val.RogueTowerTrialResultInfo);
	}

	private void RoguelikeSubLevelNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass58_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass58_0();
		CS_0024_003C_003E8__locals3._003C_003E4__this = this;
		CS_0024_003C_003E8__locals3.notify = (RoguelikeSubLevelNotify)msg;
		AsyncTask task = new AsyncTask("RoguelikeSubLevelChangeTask", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass58_0._003C_003CRoguelikeSubLevelNotify_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass58_0._003C_003CRoguelikeSubLevelNotify_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass58_0._003C_003CRoguelikeSubLevelNotify_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		TaskSystem.Instance.AddTask(task);
		TaskSystem.Instance.Run();
	}

	private (string[], string[]) FilterSameSubLevel(RoguelikeSubLevelNotify notify)
	{
		HashSet<string> loadSet = new HashSet<string>((IEnumerable<string>)notify.LoadSubLevels, StringComparer.Ordinal);
		HashSet<string> unloadSet = new HashSet<string>((IEnumerable<string>)notify.UnLoadSubLevels, StringComparer.Ordinal);
		return (NoLinq.WhereToArray<string>((IEnumerable<string>)notify.UnLoadSubLevels, (Func<string, bool>)((string item) => !loadSet.Contains(item))), NoLinq.WhereToArray<string>((IEnumerable<string>)notify.LoadSubLevels, (Func<string, bool>)((string item) => !unloadSet.Contains(item))));
	}

	private void RogueBlackFlowerRequest(int entityId, bool isReceive)
	{
		RogueBlackFlowerRequest val = RogueBlackFlowerRequest.Create();
		val.EntityConfigId = entityId;
		val.Ret = isReceive;
		Net.Instance.Call((ERequestMessageId)24506, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			RogueBlackFlowerResponse val2 = (RogueBlackFlowerResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 19376);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRoguelikeGotoNextRoomRequest_003Ed__61))]
	private UniTask RoguelikeGotoNextRoomRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRoguelikeGotoNextRoomRequest_003Ed__61 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRoguelikeGotoNextRoomRequest_003Ed__61>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRoguelikeGiveUpGainRequest_003Ed__62))]
	public UniTask RoguelikeGiveUpGainRequest(int bindId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRoguelikeGiveUpGainRequest_003Ed__62 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.bindId = bindId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRoguelikeGiveUpGainRequest_003Ed__62>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRoguelikeTokenReceiveRequest_003Ed__63))]
	public UniTask<bool> RoguelikeTokenReceiveRequest(int seasonId, int id)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRoguelikeTokenReceiveRequest_003Ed__63 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.seasonId = seasonId;
		obj.id = id;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRoguelikeTokenReceiveRequest_003Ed__63>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRoguelikePopularEntriesInfoRequest_003Ed__64))]
	public UniTask<RoguelikePopularEntriesInfoResponse> RoguelikePopularEntriesInfoRequest(int instanceId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRoguelikePopularEntriesInfoRequest_003Ed__64 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<RoguelikePopularEntriesInfoResponse>.Create();
		obj.instanceId = instanceId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRoguelikePopularEntriesInfoRequest_003Ed__64>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRoguelikeTrialRoleInfoRequest_003Ed__65))]
	public UniTask<RoguelikeTrialRoleInfoResponse> RoguelikeTrialRoleInfoRequest(List<int> instanceIdList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRoguelikeTrialRoleInfoRequest_003Ed__65 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<RoguelikeTrialRoleInfoResponse>.Create();
		obj.instanceIdList = instanceIdList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRoguelikeTrialRoleInfoRequest_003Ed__65>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRoguelikePopularEntriesChangeRequest_003Ed__66))]
	public UniTask RoguelikePopularEntriesChangeRequest(int instanceId, List<int> entries)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRoguelikePopularEntriesChangeRequest_003Ed__66 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.instanceId = instanceId;
		obj.entries = entries;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRoguelikePopularEntriesChangeRequest_003Ed__66>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public Action<bool?>? CreateCloseViewCallBack(RoguelikeChooseDataResultResponse notify, Action<bool?>? finishCallback = null)
	{
		RogueViewPackage rogueViewPackage = notify.RogueViewPackage;
		RepeatedField<RogueViewGroup> val = ((rogueViewPackage != null) ? rogueViewPackage.RogueViewGroups : null);
		if (val == null || val.Count <= 0)
		{
			finishCallback?.Invoke(null);
			return null;
		}
		List<RogueViewUnit> rogueUnits = new List<RogueViewUnit>();
		foreach (RogueViewGroup item in val)
		{
			if (item.RogueViewUnit != null)
			{
				rogueUnits.Add(item.RogueViewUnit);
			}
			if (item.ChildRogueViewUnits.Count > 0)
			{
				continue;
			}
			foreach (RogueViewUnit childRogueViewUnit in item.ChildRogueViewUnits)
			{
				rogueUnits.Add(childRogueViewUnit);
			}
		}
		if (rogueUnits.Count <= 0)
		{
			finishCallback?.Invoke(null);
			return null;
		}
		int index = 0;
		Action<bool?> callback = null;
		callback = (bool? result) =>
		{
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Invalid comparison between Unknown and I4
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Invalid comparison between Unknown and I4
			if (result == false)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("index", index);
				buffer[1] = ("notify", notify);
				instance.Error((ELogModule)217, (ELogAuthor)8, "CreateCloseViewCallBack err", (ReadOnlySpan<(string, object)>)buffer);
			}
			if (index >= rogueUnits.Count)
			{
				finishCallback?.Invoke(null);
			}
			else
			{
				RogueViewUnit val2 = rogueUnits[index++];
				DataOneofCase dataCase = val2.DataCase;
				if ((int)dataCase != 1)
				{
					if ((int)dataCase == 2)
					{
						ItemRewardController.Instance.OnItemObtainNotify(val2.ItemObtainNotify, callback);
					}
				}
				else
				{
					RoguelikeEventGainNotify(val2.RoguelikeEventGainNotify, callback);
				}
			}
		};
		return callback;
	}

	public static RoguelikeController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new RoguelikeController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoguelikeController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

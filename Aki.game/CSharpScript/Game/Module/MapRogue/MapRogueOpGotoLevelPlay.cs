using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.SubLevelLoading;
using CSharpScript.Game.Ui;
using CSharpScript.Game.World.Controller;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueOpGotoLevelPlay : MapRogueOp
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COnRogueSubLevelNotify_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass10_0 _003C_003E4__this;

			private _003C_003Ec__DisplayClass10_1 _003C_003E8__1;

			private Vector _003Cpos_003E5__2;

			private Rotator _003Crotation_003E5__3;

			private Awaiter _003C_003Eu__1;

			private Awaiter<bool> _003C_003Eu__2;

			private void MoveNext()
			{
				//IL_011f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0124: Unknown result type (might be due to invalid IL or missing references)
				//IL_012c: Unknown result type (might be due to invalid IL or missing references)
				//IL_018f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0194: Unknown result type (might be due to invalid IL or missing references)
				//IL_019c: Unknown result type (might be due to invalid IL or missing references)
				//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
				//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
				//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
				//IL_033a: Unknown result type (might be due to invalid IL or missing references)
				//IL_033f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0347: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c1: Expected Obj, but got Unknown
				//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
				//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
				//IL_0304: Unknown result type (might be due to invalid IL or missing references)
				//IL_0308: Unknown result type (might be due to invalid IL or missing references)
				//IL_030d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0104: Unknown result type (might be due to invalid IL or missing references)
				//IL_0106: Unknown result type (might be due to invalid IL or missing references)
				//IL_0217: Unknown result type (might be due to invalid IL or missing references)
				//IL_021c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0151: Unknown result type (might be due to invalid IL or missing references)
				//IL_0156: Unknown result type (might be due to invalid IL or missing references)
				//IL_015a: Unknown result type (might be due to invalid IL or missing references)
				//IL_015f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0322: Unknown result type (might be due to invalid IL or missing references)
				//IL_0324: Unknown result type (might be due to invalid IL or missing references)
				//IL_0259: Unknown result type (might be due to invalid IL or missing references)
				//IL_025e: Unknown result type (might be due to invalid IL or missing references)
				//IL_026a: Unknown result type (might be due to invalid IL or missing references)
				//IL_026f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0273: Unknown result type (might be due to invalid IL or missing references)
				//IL_0278: Unknown result type (might be due to invalid IL or missing references)
				//IL_023e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0243: Unknown result type (might be due to invalid IL or missing references)
				//IL_0174: Unknown result type (might be due to invalid IL or missing references)
				//IL_0176: Unknown result type (might be due to invalid IL or missing references)
				//IL_028d: Unknown result type (might be due to invalid IL or missing references)
				//IL_028f: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass10_0 obj = _003C_003E4__this;
				bool result;
				try
				{
					UniTask val3;
					Awaiter val;
					Awaiter<bool> val2;
					GameModePromise loadTeamPromise;
					List<UniTask> list;
					switch (num)
					{
					default:
						_003C_003E8__1 = new _003C_003Ec__DisplayClass10_1();
						_003C_003E8__1.CS_0024_003C_003E8__locals1 = obj;
						SubLevelLoadingModel.Instance.ScreenEffect = EScreenEffectType.ScreenEffectBlack;
						_003C_003E8__1.unloads = obj.notify.UnLoadSubLevels;
						_003C_003E8__1.newLoads = obj.notify.LoadSubLevels;
						_003Cpos_003E5__2 = Vector.Create((double)obj.notify.X, (double)obj.notify.Y, (double)obj.notify.Z);
						_003Crotation_003E5__3 = new Rotator(0f, obj.notify.A, 0f);
						val3 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.RogueSubLevelLoading, ELoadingPerform.CameraFade, "MapRogueOpGotoLevelPlay_OnRogueSubLevelNotify", 0f);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnRogueSubLevelNotify_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_013b;
					case 0:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_013b;
					case 1:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01ab;
					case 2:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02c4;
					case 3:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_01ab:
						val2.GetResult();
						goto IL_01b3;
						IL_013b:
						val.GetResult();
						loadTeamPromise = SceneTeamModel.Instance.LoadTeamPromise;
						if (loadTeamPromise != null)
						{
							val2 = loadTeamPromise.Promise.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003COnRogueSubLevelNotify_003Eb__0_003Ed>(ref val2, ref this);
								return;
							}
							goto IL_01ab;
						}
						goto IL_01b3;
						IL_01b3:
						list = new List<UniTask>();
						_003C_003E8__1.subLevelPromise = new CustomPromise<bool>();
						SubLevelController.Instance.ChangeSubLevel((IList<string>)_003C_003E8__1.unloads, (IList<string>)_003C_003E8__1.newLoads, EScreenEffectType.ScreenEffectNone, _003Cpos_003E5__2, _003Crotation_003E5__3, (bool flag) =>
						{
							if (!flag)
							{
								Log instance = Log.Instance;
								_003C_003Ey__InlineArray2<(string, object)> buffer = default;
								buffer[0] = ("unloads", _003C_003E8__1.unloads);
								buffer[1] = ("newLoads", _003C_003E8__1.newLoads);
								instance.Error((ELogModule)218, (ELogAuthor)35, "常驻肉鸽子关卡切换失败", (ReadOnlySpan<(string, object)>)buffer);
								_003C_003E8__1.CS_0024_003C_003E8__locals1._003C_003E4__this.OpExecuteClientId = 0;
								_003C_003E8__1.CS_0024_003C_003E8__locals1._003C_003E4__this.Execute(_003C_003E8__1.CS_0024_003C_003E8__locals1.gameInfo);
							}
							else
							{
								_003C_003E8__1.subLevelPromise.SetResult(true);
							}
						});
						list.Add(UniTask<bool>.op_Implicit(_003C_003E8__1.subLevelPromise.Promise));
						if (BattleLinkModel.Instance.CheckInNewBattleLink())
						{
							list.Add(UniTask<bool>.op_Implicit(BattleLinkModel.Instance.PreloadTeamRoleRes().Promise));
						}
						list.Add(UniTask<bool>.op_Implicit(UiManager.Instance.CloseViewAsync(EUiViewName.RogueBattleTeamEditView)));
						val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnRogueSubLevelNotify_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_02c4;
						IL_02c4:
						val.GetResult();
						obj._003C_003E4__this.OpExecuteClientId = 1;
						obj._003C_003E4__this.Execute(obj.gameInfo);
						val3 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.RogueSubLevelLoading, "MapRogueOpGotoLevelPlay_OnRogueSubLevelNotify", 1f);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnRogueSubLevelNotify_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						break;
					}
					val.GetResult();
					result = true;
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

		public RogueResSubLevelData notify;

		public MapRogueOpGotoLevelPlay _003C_003E4__this;

		public MapRogueGameInfo gameInfo;

		[AsyncStateMachine(typeof(_003C_003COnRogueSubLevelNotify_003Eb__0_003Ed))]
		internal UniTask<bool> _003COnRogueSubLevelNotify_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnRogueSubLevelNotify_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnRogueSubLevelNotify_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_1
	{
		public RepeatedField<string> unloads;

		public RepeatedField<string> newLoads;

		public CustomPromise<bool> subLevelPromise;

		public _003C_003Ec__DisplayClass10_0 CS_0024_003C_003E8__locals1;

		internal void _003COnRogueSubLevelNotify_003Eb__1(bool result)
		{
			if (!result)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("unloads", unloads);
				buffer[1] = ("newLoads", newLoads);
				instance.Error((ELogModule)218, (ELogAuthor)35, "常驻肉鸽子关卡切换失败", (ReadOnlySpan<(string, object)>)buffer);
				CS_0024_003C_003E8__locals1._003C_003E4__this.OpExecuteClientId = 0;
				CS_0024_003C_003E8__locals1._003C_003E4__this.Execute(CS_0024_003C_003E8__locals1.gameInfo);
			}
			else
			{
				subLevelPromise.SetResult(true);
			}
		}
	}

	public int SelectIndex = -1;

	public override int StepSize { get; set; } = 1;

	public override string ToString()
	{
		return $"[LevelPlay] IncId:{IncId} Step:{CurrentStep}";
	}

	protected override void OnStartExecute(MapRogueGameInfo gameInfo)
	{
		if (Data.RogueGotoLevelPlayOp.CanSkipBattle && gameInfo.IsSkipBattle)
		{
			OpExecuteClientId = 2;
			ExecuteOp();
		}
		else if (Data.RogueGotoLevelPlayOp.IsFormation)
		{
			UiManager.Instance.OpenView(EUiViewName.RogueBattleTeamEditView, IncId);
		}
		else
		{
			Execute(gameInfo);
		}
	}

	protected override void OnExecute(MapRogueGameInfo gameInfo)
	{
		OnRogueSubLevelNotify(Data.RogueGotoLevelPlayOp.RogueResSubLevelData, gameInfo);
	}

	protected override void OnFinish(MapRogueGameInfo gameInfo)
	{
	}

	private void OnRogueSubLevelNotify(RogueResSubLevelData notify, MapRogueGameInfo gameInfo)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass10_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass10_0();
		CS_0024_003C_003E8__locals4.notify = notify;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.gameInfo = gameInfo;
		AsyncTask task = new AsyncTask("RogueBattleSubLevelNotify", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass10_0._003C_003COnRogueSubLevelNotify_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass10_0._003C_003COnRogueSubLevelNotify_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass10_0._003C_003COnRogueSubLevelNotify_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		TaskSystem.Instance.AddTask(task);
		TaskSystem.Instance.Run();
	}
}

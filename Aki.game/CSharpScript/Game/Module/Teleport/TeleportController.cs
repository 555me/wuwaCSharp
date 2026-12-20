using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.Teleport;

[TickController(0)]
public class TeleportController : ControllerBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CTeleportPlayerInternal_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass5_0 _003C_003E4__this;

			private Awaiter<bool> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_014f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0154: Unknown result type (might be due to invalid IL or missing references)
				//IL_015c: Unknown result type (might be due to invalid IL or missing references)
				//IL_01be: Unknown result type (might be due to invalid IL or missing references)
				//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
				//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
				//IL_022d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0232: Unknown result type (might be due to invalid IL or missing references)
				//IL_023a: Unknown result type (might be due to invalid IL or missing references)
				//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
				//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
				//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
				//IL_0323: Unknown result type (might be due to invalid IL or missing references)
				//IL_0328: Unknown result type (might be due to invalid IL or missing references)
				//IL_0330: Unknown result type (might be due to invalid IL or missing references)
				//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
				//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
				//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
				//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
				//IL_0263: Unknown result type (might be due to invalid IL or missing references)
				//IL_0180: Unknown result type (might be due to invalid IL or missing references)
				//IL_0185: Unknown result type (might be due to invalid IL or missing references)
				//IL_0189: Unknown result type (might be due to invalid IL or missing references)
				//IL_018e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0111: Unknown result type (might be due to invalid IL or missing references)
				//IL_0116: Unknown result type (might be due to invalid IL or missing references)
				//IL_011a: Unknown result type (might be due to invalid IL or missing references)
				//IL_011f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0212: Unknown result type (might be due to invalid IL or missing references)
				//IL_0214: Unknown result type (might be due to invalid IL or missing references)
				//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
				//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
				//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
				//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
				//IL_0276: Unknown result type (might be due to invalid IL or missing references)
				//IL_027b: Unknown result type (might be due to invalid IL or missing references)
				//IL_027f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0284: Unknown result type (might be due to invalid IL or missing references)
				//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
				//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
				//IL_0134: Unknown result type (might be due to invalid IL or missing references)
				//IL_0136: Unknown result type (might be due to invalid IL or missing references)
				//IL_0308: Unknown result type (might be due to invalid IL or missing references)
				//IL_030a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0299: Unknown result type (might be due to invalid IL or missing references)
				//IL_029b: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass5_0 obj = _003C_003E4__this;
				bool result;
				try
				{
					TeleportCore teleportCore = default;
					if ((uint)num > 4u)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("TeleportMode", obj.teleportContext.TeleportMode);
						buffer[1] = ("isInVehicle", obj.isInVehicle);
						instance.Info((ELogModule)203, (ELogAuthor)40, "Teleport:执行传送Task", (ReadOnlySpan<(string, object)>)buffer);
						GameModeModel.Instance.RemoveLoadMapHandle("TeleportPlayerGuard");
						teleportCore = obj.teleportContext.TeleportCore;
						bool flag = false;
					}
					try
					{
						Awaiter<bool> val;
						bool flag;
						switch (num)
						{
						default:
							switch (obj.teleportContext.TeleportMode)
							{
							case ETeleportMode.Loading:
								break;
							case ETeleportMode.NoLoading:
								goto IL_01e8;
							case ETeleportMode.Auto:
								goto IL_0257;
							default:
								goto IL_034a;
							}
							if (obj._003C_003E4__this.CheckNeedFakeTeleport(obj.teleportContext.ServerReason))
							{
								val = teleportCore.FakeTeleportPlayerWithLoading().GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CTeleportPlayerInternal_003Eb__0_003Ed>(ref val, ref this);
									return;
								}
								goto IL_016b;
							}
							val = teleportCore.TeleportPlayerWithLoading(obj.isInVehicle).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CTeleportPlayerInternal_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_01da;
						case 0:
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_016b;
						case 1:
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_01da;
						case 2:
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0249;
						case 3:
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_02d0;
						case 4:
							{
								val = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								num = (_003C_003E1__state = -1);
								goto IL_033f;
							}
							IL_034a:
							Log.Instance.Error((ELogModule)203, (ELogAuthor)80, "TeleportPlayerInternal失败, 不支持的传送类型", new ReadOnlySpan<(string, object)>(("TeleportMode", (object)obj.teleportContext.TeleportMode)));
							flag = false;
							break;
							IL_0257:
							if (obj._003C_003E4__this.QueryCanTeleportNoLoading(obj.teleportContext.TargetPosition))
							{
								val = teleportCore.TeleportPlayerNoLoading(obj.isInVehicle).GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 3);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CTeleportPlayerInternal_003Eb__0_003Ed>(ref val, ref this);
									return;
								}
								goto IL_02d0;
							}
							val = teleportCore.TeleportPlayerWithLoading(obj.isInVehicle).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 4);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CTeleportPlayerInternal_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_033f;
							IL_01e8:
							val = teleportCore.TeleportPlayerNoLoading(obj.isInVehicle).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CTeleportPlayerInternal_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_0249;
							IL_0249:
							flag = val.GetResult();
							break;
							IL_02d0:
							flag = val.GetResult();
							break;
							IL_016b:
							flag = val.GetResult();
							break;
							IL_01da:
							flag = val.GetResult();
							break;
							IL_033f:
							flag = val.GetResult();
							break;
						}
						result = flag;
					}
					finally
					{
						if (num < 0)
						{
							TeleportModel.Instance.RemoveContext(obj.teleportContext);
							TeleportModel.Instance.IsSkillBlocked = false;
							obj._003C_003E4__this.HandleCacheServerTeleportNotify();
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

		public TeleportContext teleportContext;

		public bool isInVehicle;

		public TeleportController _003C_003E4__this;

		[AsyncStateMachine(typeof(_003C_003CTeleportPlayerInternal_003Eb__0_003Ed))]
		internal UniTask<bool> _003CTeleportPlayerInternal_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CTeleportPlayerInternal_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CTeleportPlayerInternal_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTeleportElevatorAndPlayerSeparately_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ITeleportContext param;

		private TeleportContext _003CteleportContext_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				bool flag;
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "==========传送玩家(电梯): 开始==========", default(ReadOnlySpan<(string, object)>));
					_003CteleportContext_003E5__2 = TeleportModel.Instance.CreateContext(param);
					flag = false;
				}
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = _003CteleportContext_003E5__2.TeleportCore.TeleportElevatorAndPlayerSeparately().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTeleportElevatorAndPlayerSeparately_003Ed__6>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					flag = val.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						TeleportModel.Instance.RemoveContext(_003CteleportContext_003E5__2);
					}
				}
				Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "==========传送玩家(电梯): 完成==========", default(ReadOnlySpan<(string, object)>));
				result = flag;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CteleportContext_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CteleportContext_003E5__2 = null;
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
	private struct _003CTeleportPlayer_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ITeleportContext param;

		public TeleportController _003C_003E4__this;

		private TeleportContext _003CteleportContext_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportController teleportController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013d;
				}
				if (TeleportModel.Instance.IsTeleport)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("ClientReason", param.ClientReason);
					buffer[1] = ("ServerReason", param.ServerReason);
					instance.Warn((ELogModule)203, (ELogAuthor)80, "传送玩家失败, 当前正在传送中", (ReadOnlySpan<(string, object)>)buffer);
					result = false;
				}
				else
				{
					Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "==========传送玩家: 开始==========", default(ReadOnlySpan<(string, object)>));
					_003CteleportContext_003E5__2 = TeleportModel.Instance.CreateContext(param);
					if (_003CteleportContext_003E5__2 != null)
					{
						val = teleportController.TeleportPlayerInternal(_003CteleportContext_003E5__2, isInVehicle: false).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTeleportPlayer_003Ed__3>(ref val, ref this);
							return;
						}
						goto IL_013d;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_013d:
				bool result2 = val.GetResult();
				Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "==========传送玩家: 完成==========", new ReadOnlySpan<(string, object)>(("TeleportContextId", (object)_003CteleportContext_003E5__2.TeleportContextId)));
				result = result2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CteleportContext_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CteleportContext_003E5__2 = null;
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
	private struct _003CTeleportPlayerInVehicle_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ITeleportContext param;

		public TeleportController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportController teleportController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012b;
				}
				if (TeleportModel.Instance.IsTeleport)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("ClientReason", param.ClientReason);
					buffer[1] = ("ServerReason", param.ServerReason);
					instance.Warn((ELogModule)203, (ELogAuthor)80, "传送玩家(载具状态)失败, 当前正在传送中", (ReadOnlySpan<(string, object)>)buffer);
					result = false;
				}
				else
				{
					Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "==========传送玩家(载具状态): 开始==========", default(ReadOnlySpan<(string, object)>));
					TeleportContext teleportContext = TeleportModel.Instance.CreateContext(param);
					if (teleportContext != null)
					{
						val = teleportController.TeleportPlayerInternal(teleportContext, isInVehicle: true).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTeleportPlayerInVehicle_003Ed__4>(ref val, ref this);
							return;
						}
						goto IL_012b;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_012b:
				bool result2 = val.GetResult();
				Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "==========传送玩家(载具状态): 完成==========", default(ReadOnlySpan<(string, object)>));
				result = result2;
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
	private struct _003CTeleportPlayerInternal_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public TeleportContext teleportContext;

		public bool isInVehicle;

		public TeleportController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					_003C_003Ec__DisplayClass5_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass5_0();
					CS_0024_003C_003E8__locals4.teleportContext = teleportContext;
					CS_0024_003C_003E8__locals4.isInVehicle = isInVehicle;
					CS_0024_003C_003E8__locals4._003C_003E4__this = _003C_003E4__this;
					GameModeModel.Instance.AddLoadMapHandle("TeleportPlayerGuard");
					AsyncTask asyncTask = new AsyncTask("TeleportPlayerInternal", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass5_0._003C_003CTeleportPlayerInternal_003Eb__0_003Ed))] () =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass5_0._003C_003CTeleportPlayerInternal_003Eb__0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
						obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass5_0._003C_003CTeleportPlayerInternal_003Eb__0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					}, null, null, new TaskInterruptOptions(ETaskPriority.High));
					TaskSystem.Instance.AddTask(asyncTask);
					TaskSystem.Instance.Run();
					val = asyncTask.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTeleportPlayerInternal_003Ed__5>(ref val, ref this);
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
	private struct _003CTeleportToPositionNoLoading_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string reason;

		public FVectorDouble targetPosition;

		public Nullable targetRotation;

		public bool bNeedRestoreCamera;

		public TeleportController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportController teleportController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a1;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0206;
				}
				TsBaseCharacter? baseCharacter = Global.BaseCharacter;
				if (baseCharacter != null && ((UnrealObject)baseCharacter).IsValid())
				{
					EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
					bool? flag;
					if (getCurrentEntity == null)
					{
						flag = null;
					}
					else
					{
						WorldEntity? entity = getCurrentEntity.Entity;
						flag = ((entity == null) ? ((bool?)null) : ((Entity)entity).GetComponent<CharacterDriveVehicleComponent>()?.IsDriver);
					}
					bool? flag2 = flag;
					if (flag2 == true)
					{
						Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "无加载传送: 传送时正在驾驶载具, 切换为载具传送接口", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
					}
					ITeleportContextParam param = new ITeleportContextParam
					{
						ClientReason = reason,
						TargetPosition = targetPosition,
						TargetRotation = (IRotator?)(object)targetRotation,
						NeedRestoreCamera = bNeedRestoreCamera,
						TeleportMode = ETeleportMode.NoLoading
					};
					if (flag2 == true)
					{
						val = teleportController.TeleportPlayerInVehicle(param).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTeleportToPositionNoLoading_003Ed__13>(ref val, ref this);
							return;
						}
						goto IL_01a1;
					}
					val = teleportController.TeleportPlayer(param).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTeleportToPositionNoLoading_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_0206;
				}
				Log.Instance.Error((ELogModule)203, (ELogAuthor)80, "无加载传送: 失败, 找不到当前玩家", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
				result = false;
				goto end_IL_000e;
				IL_0206:
				bool result2 = val.GetResult();
				goto IL_020f;
				IL_020f:
				result = result2;
				goto end_IL_000e;
				IL_01a1:
				result2 = val.GetResult();
				goto IL_020f;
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

	private const int STREAMING_SOURCE_RADIUS_TELEPORT_NO_LOADING = 3000;

	private TeleportNotify? TeleportPlayerNotifyCache;

	private TeleportVehicleNotify? TeleportVehicleNotifyCache;

	private static TeleportController? _Instance;

	public static TeleportController Instance => _Instance;

	[AsyncStateMachine(typeof(_003CTeleportPlayer_003Ed__3))]
	public UniTask<bool> TeleportPlayer(ITeleportContext param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTeleportPlayer_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTeleportPlayer_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTeleportPlayerInVehicle_003Ed__4))]
	public UniTask<bool> TeleportPlayerInVehicle(ITeleportContext param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTeleportPlayerInVehicle_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTeleportPlayerInVehicle_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTeleportPlayerInternal_003Ed__5))]
	private UniTask<bool> TeleportPlayerInternal(TeleportContext teleportContext, bool isInVehicle)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CTeleportPlayerInternal_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.teleportContext = teleportContext;
		obj.isInVehicle = isInVehicle;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTeleportPlayerInternal_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTeleportElevatorAndPlayerSeparately_003Ed__6))]
	public UniTask<bool> TeleportElevatorAndPlayerSeparately(ITeleportContext param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTeleportElevatorAndPlayerSeparately_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTeleportElevatorAndPlayerSeparately_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool QueryCanTeleportNoLoading(FVectorDouble targetPosition)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null || !((UnrealObject)baseCharacter).IsValid())
		{
			Log.Instance.Warn((ELogModule)203, (ELogAuthor)80, "查询是否可以无加载传送: 失败, 找不到当前玩家", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (!GameModeModel.Instance.UseWorldPartition)
		{
			return true;
		}
		UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UWorldPartitionSubsystem.StaticClass()));
		UWorldSubsystem obj = ((subsystem is UWorldPartitionSubsystem) ? subsystem : null);
		FWorldPartitionStreamingQuerySource val = new FWorldPartitionStreamingQuerySource();
		val.Location = targetPosition.ToVector();
		val.bUseGridLoadingRange = false;
		val.Radius = 3000f;
		TArray<FWorldPartitionStreamingQuerySource> val2 = new TArray<FWorldPartitionStreamingQuerySource>();
		val2.Add(val);
		int num = 0;
		int num2 = 0;
		return ((UWorldPartitionSubsystem)obj).IsStreamingCompleted((EWorldPartitionRuntimeCellState)2, ref val2, false, ref num, ref num2, true, false);
	}

	private bool CheckNeedFakeTeleport(Nullable serverReason)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		if (((int)serverReason.GetValueOrDefault() == 7 || (int)serverReason.GetValueOrDefault() == 10 || (int)serverReason.GetValueOrDefault() == 6) && AutoRunModel.Instance.IsInLogicTreeGmMode())
		{
			return true;
		}
		if ((int)serverReason.GetValueOrDefault() == 4 && PlotModel.Instance.IsInHighLevelPlot())
		{
			return true;
		}
		return false;
	}

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)17553, (Action<IMessage, CallbackStatus>)OnTeleportNotify);
		Net.Instance.Register((ENotifyMessageId)23142, (Action<IMessage, CallbackStatus>)OnTeleportVehicleNotify);
		Net.Instance.Register((ENotifyMessageId)26831, (Action<IMessage, CallbackStatus>)OnTeleportFlowNotify);
		return true;
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)17553);
		Net.Instance.UnRegister((ENotifyMessageId)23142);
		Net.Instance.UnRegister((ENotifyMessageId)26831);
		return true;
	}

	protected override void OnTick(float delta)
	{
		TeleportContext teleportContext = TeleportModel.Instance.TeleportContext;
		if (teleportContext != null && teleportContext.Seamless == true)
		{
			teleportContext.Treadmill?.Tick(delta);
			teleportContext.PostProcess?.Tick(delta);
			teleportContext.KeepMovementMode?.Tick(delta);
		}
		if (!TeleportModel.Instance.IsTeleport)
		{
			HandleCacheServerTeleportNotify();
		}
	}

	private void HandleCacheServerTeleportNotify()
	{
		if (TeleportPlayerNotifyCache != null)
		{
			OnTeleportNotify((IMessage?)(object)TeleportPlayerNotifyCache, null);
		}
		else if (TeleportVehicleNotifyCache != null)
		{
			OnTeleportVehicleNotify((IMessage?)(object)TeleportVehicleNotifyCache, null);
		}
	}

	[AsyncStateMachine(typeof(_003CTeleportToPositionNoLoading_003Ed__13))]
	public UniTask<bool> TeleportToPositionNoLoading(FVectorDouble targetPosition, Nullable targetRotation, string reason, bool bNeedRestoreCamera = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CTeleportToPositionNoLoading_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.targetPosition = targetPosition;
		obj.targetRotation = targetRotation;
		obj.reason = reason;
		obj.bNeedRestoreCamera = bNeedRestoreCamera;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTeleportToPositionNoLoading_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnTeleportNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		TeleportNotify val = (TeleportNotify)msg;
		FVectorDouble targetPosition = ((val.Position != null) ? Vector.Create((IVector)(object)val.Position).ToUeVector(false) : Vector.ZeroVectorDouble);
		FRotator val2 = ((val.Rotation != null) ? Rotator.Create(val.Rotation.Y, val.Rotation.Z, val.Rotation.X).ToUeRotator() : Rotator.ZeroRotator);
		Vector targetGravityDirect = ((val.GravityDirection != null) ? Vector.Create((IVector)(object)val.GravityDirection) : Vector.DownVectorProxy);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("Context", val.GameCtx);
		buffer[1] = ("Pos", val.Position);
		buffer[2] = ("Rot", val.Rotation);
		buffer[3] = ("Gravity", val.GravityDirection);
		buffer[4] = ("Reason", val.Reason);
		instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 收到传送协议", (ReadOnlySpan<(string, object)>)buffer);
		if (TeleportModel.Instance.IsTeleport)
		{
			TeleportPlayerNotifyCache = val;
			Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 传送中再次收到传送协议, 缓存", new ReadOnlySpan<(string, object)>(("SeverTeleportReason", (object)val.Reason)));
			return;
		}
		TeleportPlayerNotifyCache = null;
		ITeleportContextParam teleportContextParam = new ITeleportContextParam
		{
			ClientReason = "OnTeleportNotify",
			TargetPosition = targetPosition,
			TargetRotation = (IRotator?)(object)val2,
			TargetGravityDirect = (IVector?)(object)targetGravityDirect,
			TeleportMode = ETeleportMode.Loading,
			ServerReason = val.Reason,
			TransitionConfigId = val.TransferEffectId,
			Option = val.TransitionOption,
			DisableAutoFade = val.DisableAutoFadeInScreen,
			IsBanMapSound = val.IsBanMapSound
		};
		GameCtxPb gameCtx = val.GameCtx;
		int? teleportCfgId;
		if (gameCtx == null)
		{
			teleportCfgId = null;
		}
		else
		{
			TransferCtxPb transferCtxPb = gameCtx.TransferCtxPb;
			teleportCfgId = ((transferCtxPb != null) ? new int?(transferCtxPb.TeleportId) : ((int?)null));
		}
		teleportContextParam.TeleportCfgId = teleportCfgId;
		teleportContextParam.GameCtx = val.GameCtx;
		TeleportPlayer(teleportContextParam);
	}

	private void OnTeleportFlowNotify(IMessage? __msg, CallbackStatus? status)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		TeleportFlowNotify message = (TeleportFlowNotify)__msg;
		Log.Instance.Info((ELogModule)203, (ELogAuthor)46, "收到上线播放CG请求", new ReadOnlySpan<(string, object)>(("Name", (object)message.FlowName)));
		LevelLoadingController.Instance.OpenLoading(ELoadingReason.LoadingTeleport, ELoadingPerform.FadeLoading, null, null);
		GameModeModel.Instance.PlayTravelMp4 = true;
		LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.CG, ELoadingPerform.CG, null, message.FlowName, (Action)(() =>
		{
			TeleportFlowEndRequest val = TeleportFlowEndRequest.Create();
			val.FlowName = message.FlowName;
			if (string.IsNullOrEmpty(message.FlowName))
			{
				Log.Instance.Error((ELogModule)203, (ELogAuthor)46, "收到的CG名称不存在", new ReadOnlySpan<(string, object)>(("Name", (object)message.FlowName)));
			}
			Net.Instance.Call((ERequestMessageId)25361, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? callbackStatus) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected Obj, but got Unknown
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				TeleportFlowEndResponse val2 = (TeleportFlowEndResponse)msg;
				if (val2 == null || (int)val2.Code != 0)
				{
					Log.Instance.Info((ELogModule)203, (ELogAuthor)46, "播放CG完成请求失败", new ReadOnlySpan<(string, object)>(("ErrorCode", (object)val2.Code)));
				}
				TeleportModel.Instance.TeleportContext?.CgTeleportCompleted?.SetResult(value: true);
				GameModeModel.Instance.VideoStartPromise?.SetResult(value: true);
				LevelLoadingController.Instance.CloseLoading(ELoadingReason.CG);
				LevelLoadingController.Instance.CloseLoading(ELoadingReason.LoadingTeleport);
			}), 0);
		}), false);
	}

	private void OnTeleportVehicleNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		TeleportVehicleNotify val = (TeleportVehicleNotify)msg;
		if (val.Location == null)
		{
			Log.Instance.Error((ELogModule)203, (ELogAuthor)19, "传送载具：目标位置错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		long creatureDataId = MathUtils.Instance.LongToNumber(val.Vehicle);
		bool flag = val.PsgPlayerIds.Count > 0;
		FVectorDouble val2 = new FVectorDouble((double)val.Location.X, (double)val.Location.Y, (double)val.Location.Z);
		Rotator rotation = val.Rotation;
		float num = ((rotation != null) ? rotation.Pitch : 0f);
		Rotator rotation2 = val.Rotation;
		float num2 = ((rotation2 != null) ? rotation2.Yaw : 0f);
		Rotator rotation3 = val.Rotation;
		Rotator val3 = Rotator.Create(num, num2, (rotation3 != null) ? rotation3.Roll : 0f);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Position", val2);
		buffer[1] = ("Rotation", val3);
		buffer[2] = ("Reason", val.Reason);
		instance.Info((ELogModule)203, (ELogAuthor)80, "OnTeleportVehicleNotify", (ReadOnlySpan<(string, object)>)buffer);
		if (!flag)
		{
			SetEntityLocation(creatureDataId, (IVector)(object)val2, val3, (IVector)(object)Vector.DownVectorProxy);
			return;
		}
		if (TeleportModel.Instance.IsTeleport)
		{
			TeleportVehicleNotifyCache = val;
			return;
		}
		if (!IsPlayerInVehicle())
		{
			TeleportVehicleNotifyCache = val;
			return;
		}
		TeleportVehicleNotifyCache = null;
		Instance.TeleportPlayerInVehicle(new ITeleportContextParam
		{
			ClientReason = "OnTeleportVehicleNotify",
			TargetPosition = val2,
			TargetRotation = (IRotator?)(object)val3.ToUeRotator(),
			TeleportMode = (val.NoLoading ? ETeleportMode.Auto : ETeleportMode.Loading),
			ServerReason = val.Reason,
			Option = val.TransitionOption
		});
	}

	private bool IsPlayerInVehicle()
	{
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
		}
		BaseActorComponent baseActorComponent = (BaseActorComponent)obj;
		if (baseActorComponent == null)
		{
			return false;
		}
		if (((EntityComponent)baseActorComponent).Entity.CheckGetComponent<CharacterDriveVehicleComponent>().VehicleEntity == null)
		{
			return false;
		}
		return true;
	}

	private void SetEntityLocation(long creatureDataId, IVector targetPosition, Rotator targetRotation, IVector targetGravityDirection)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle entity = CreatureModel.Instance.GetEntity(creatureDataId);
		if (entity == null || !entity.Valid)
		{
			Log.Instance.Info((ELogModule)203, (ELogAuthor)49, "传送载具：实体已无效", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)creatureDataId)));
			return;
		}
		BaseActorComponent actorComponent = CharacterController.Instance.GetActorComponent(entity);
		actorComponent.SetActorRotation(targetRotation.ToUeRotator(), "ResetLocationForZRangeNotify");
		((Entity)entity.Entity).GetComponent<BaseGravityComponent>()?.SetGravityByPriority(0, targetGravityDirection, clearGround: true, -1f, withoutRotate: true);
		Vector val = Vector.Create(targetPosition);
		CharacterActorComponent component = ((Entity)entity.Entity).GetComponent<CharacterActorComponent>();
		if (component != null)
		{
			component.FixBornLocation("ResetLocationForZRangeNotify", showLog: true, val, bUseTeleportTo: false, ignoreHalfHeight: true);
		}
		else
		{
			actorComponent.SetActorLocation(val.ToUeVector(false), "ResetLocationForZRangeNotify", sweep: false);
		}
		actorComponent.MoveComp?.SetForceSpeed((IVector)(object)Vector.ZeroVectorProxy);
		((Entity)entity.Entity).GetComponent<BaseMovementSyncComponent>()?.ClearReplaySamples();
		EventSystem.Instance.EmitWithTarget(entity.Entity, EEventName.TeleportChangeLocation);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("CreatureDataId", entity.CreatureDataId);
		buffer[1] = ("PbDataId", entity.PbDataId);
		buffer[2] = ("EntityId", ((ObjectBase)entity.Entity).Id);
		buffer[3] = ("Location", ((object)val).ToString());
		instance.Info((ELogModule)203, (ELogAuthor)80, "传送载具：设置载具实体位置", (ReadOnlySpan<(string, object)>)buffer);
	}

	protected override bool OnLeaveLevel()
	{
		TeleportContext teleportContext = TeleportModel.Instance.TeleportContext;
		if (teleportContext == null)
		{
			return true;
		}
		if (teleportContext.CheckStreamingCompletedTimerId != null)
		{
			if (TimerSystem.GameplayTimeInstance.Has(teleportContext.CheckStreamingCompletedTimerId))
			{
				TimerSystem.GameplayTimeInstance.Remove(teleportContext.CheckStreamingCompletedTimerId);
			}
			teleportContext.CheckStreamingCompletedTimerId = null;
		}
		teleportContext.VoxelStreamingCompleted?.SetResult(value: true);
		teleportContext.StreamingCompleted?.SetResult(value: true);
		return true;
	}

	public static TeleportController GetOrCreateInstance()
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
		_Instance = new TeleportController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TeleportController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

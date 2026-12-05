using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.Flow;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Plot.Avg;

public class PlotAvg
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAvgCharacterEnterAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PlotAvg _003C_003E4__this;

		public AvgTalkerEnterActionContext context;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotAvg plotAvg = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0114;
				}
				if (!plotAvg.CharacterMap.ContainsKey(context.CharacterId))
				{
					PlotAvgCharacter value = new PlotAvgCharacter
					{
						TalkerId = context.CharacterId,
						Position = context.Position,
						AnimationType = context.AnimationType,
						Direction = PlotAvgUtils.GetSpineDirectionByPosition(context.Position)
					};
					plotAvg.CharacterMap.Add(context.CharacterId, value);
					UniTask val2 = plotAvg.PlayCharacterEnterPerformAsync(context);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAvgCharacterEnterAsync_003Ed__2>(ref val, ref this);
						return;
					}
					goto IL_0114;
				}
				Log.Instance.Error((ELogModule)112, (ELogAuthor)44, "[PlotAvg] 角色进场失败，角色已存在", default(ReadOnlySpan<(string, object)>));
				result = false;
				goto end_IL_000e;
				IL_0114:
				val.GetResult();
				result = true;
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
	private struct _003CAvgCharacterEnterOrChangeAnim_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotAvg _003C_003E4__this;

		public AvgTalkerEnterActionContext context;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotAvg plotAvg = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ac;
				}
				if (!plotAvg.CharacterMap.ContainsKey(context.CharacterId))
				{
					val = plotAvg.AvgCharacterEnterAsync(context).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAvgCharacterEnterOrChangeAnim_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_00ac;
				}
				plotAvg.ChangeCharacterAnim(context.CharacterId, context.AnimationType, context.IsLoop);
				goto end_IL_000e;
				IL_00ac:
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
	private struct _003CAvgCharacterExitAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PlotAvg _003C_003E4__this;

		public int characterId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotAvg plotAvg = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a5;
				}
				if (plotAvg.CharacterMap.ContainsKey(characterId))
				{
					UniTask val2 = plotAvg.PlayCharacterExitPerformAsync(characterId);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAvgCharacterExitAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_00a5;
				}
				Log.Instance.Error((ELogModule)112, (ELogAuthor)44, "[PlotAvg] 角色退场失败，角色不存在", default(ReadOnlySpan<(string, object)>));
				result = false;
				goto end_IL_000e;
				IL_00a5:
				val.GetResult();
				plotAvg.CharacterMap.Remove(characterId);
				result = true;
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
	private struct _003CAvgCharacterMoveAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotAvg _003C_003E4__this;

		public AvgTalkerMoveActionContext context;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotAvg plotAvg = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ec;
				}
				if (!plotAvg.CharacterMap.TryGetValue(context.CharacterId, out PlotAvgCharacter value))
				{
					Log.Instance.Error((ELogModule)112, (ELogAuthor)44, "[PlotAvg] 角色移动失败，角色不存在", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					EAvgRolePosition targetPosition = context.TargetPosition;
					if (targetPosition != value.Position)
					{
						value.Position = targetPosition;
						UniTask val2 = plotAvg.PlayCharacterMovePerformAsync(context);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAvgCharacterMoveAsync_003Ed__8>(ref val, ref this);
							return;
						}
						goto IL_00ec;
					}
					Log.Instance.Error((ELogModule)112, (ELogAuthor)44, "[PlotAvg] 角色移动失败，目标位置与当前位置相同", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_00ec:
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
	private struct _003CPlayCharacterEnterPerformAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotAvg _003C_003E4__this;

		public AvgTalkerEnterActionContext context;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotAvg plotAvg = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009a;
				}
				if (plotAvg.PerformHandler != null)
				{
					UniTask val2 = plotAvg.PerformHandler.PlayCharacterEnterPerformAsync(context);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCharacterEnterPerformAsync_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_009a;
				}
				Log.Instance.Error((ELogModule)112, (ELogAuthor)44, "[PlotAvg] PerformHandler 未设置，跳过角色进场表现", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_009a:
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
	private struct _003CPlayCharacterExitPerformAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotAvg _003C_003E4__this;

		public int characterId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotAvg plotAvg = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009a;
				}
				if (plotAvg.PerformHandler != null)
				{
					UniTask val2 = plotAvg.PerformHandler.PlayCharacterExitPerformAsync(characterId);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCharacterExitPerformAsync_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_009a;
				}
				Log.Instance.Error((ELogModule)112, (ELogAuthor)44, "[PlotAvg] PerformHandler 未设置，跳过角色退场表现", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_009a:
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
	private struct _003CPlayCharacterMovePerformAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotAvg _003C_003E4__this;

		public AvgTalkerMoveActionContext context;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotAvg plotAvg = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009a;
				}
				if (plotAvg.PerformHandler != null)
				{
					UniTask val2 = plotAvg.PerformHandler.PlayCharacterMovePerformAsync(context);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCharacterMovePerformAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_009a;
				}
				Log.Instance.Error((ELogModule)112, (ELogAuthor)44, "[PlotAvg] PerformHandler 未设置，跳过角色移动表现", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_009a:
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

	private readonly Dictionary<int, PlotAvgCharacter> CharacterMap = new Dictionary<int, PlotAvgCharacter>();

	private IPlotAvgPerformHandler? PerformHandler;

	[AsyncStateMachine(typeof(_003CAvgCharacterEnterAsync_003Ed__2))]
	public UniTask<bool> AvgCharacterEnterAsync(AvgTalkerEnterActionContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAvgCharacterEnterAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAvgCharacterEnterAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayCharacterEnterPerformAsync_003Ed__3))]
	private UniTask PlayCharacterEnterPerformAsync(AvgTalkerEnterActionContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCharacterEnterPerformAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCharacterEnterPerformAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetPerformHandler(IPlotAvgPerformHandler handler)
	{
		PerformHandler = handler;
	}

	public void ClearPerformHandler()
	{
		PerformHandler = null;
	}

	[AsyncStateMachine(typeof(_003CAvgCharacterExitAsync_003Ed__6))]
	public UniTask<bool> AvgCharacterExitAsync(int characterId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAvgCharacterExitAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.characterId = characterId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAvgCharacterExitAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayCharacterExitPerformAsync_003Ed__7))]
	private UniTask PlayCharacterExitPerformAsync(int characterId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCharacterExitPerformAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.characterId = characterId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCharacterExitPerformAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAvgCharacterMoveAsync_003Ed__8))]
	public UniTask AvgCharacterMoveAsync(AvgTalkerMoveActionContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAvgCharacterMoveAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAvgCharacterMoveAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayCharacterMovePerformAsync_003Ed__9))]
	private UniTask PlayCharacterMovePerformAsync(AvgTalkerMoveActionContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCharacterMovePerformAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCharacterMovePerformAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ChangeCharacterAnim(int characterId, EAvgRoleAnimationType animationType, bool isLoop)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (!CharacterMap.TryGetValue(characterId, out PlotAvgCharacter value))
		{
			Log.Instance.Error((ELogModule)112, (ELogAuthor)44, "[PlotAvg] 角色动画失败，角色不存在", default(ReadOnlySpan<(string, object)>));
		}
		else if (value.AnimationType != animationType)
		{
			value.AnimationType = animationType;
			if (PerformHandler == null)
			{
				Log.Instance.Error((ELogModule)112, (ELogAuthor)44, "[PlotAvg] PerformHandler 未设置，跳过角色动画表现", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				PerformHandler.ChangeCharacterAnim(characterId, animationType, isLoop);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CAvgCharacterEnterOrChangeAnim_003Ed__11))]
	public UniTask AvgCharacterEnterOrChangeAnim(AvgTalkerEnterActionContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAvgCharacterEnterOrChangeAnim_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAvgCharacterEnterOrChangeAnim_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnPlotEnd()
	{
		ClearPerformHandler();
		CharacterMap.Clear();
	}

	public PlotAvgCharacter? GetCharacter(int characterId)
	{
		return CharacterMap.GetValueOrDefault(characterId);
	}

	public PlotAvgCharacter? GetCharacterByPosition(EAvgRolePosition position)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		foreach (PlotAvgCharacter value in CharacterMap.Values)
		{
			if (value.Position == position)
			{
				return value;
			}
		}
		return null;
	}

	public HashSet<int> CollectCharacters(string flowListName, int flowId, int stateId)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		HashSet<int> hashSet = new HashSet<int>();
		List<ActionInfo> flowStateActions = FlowConfig.Instance.GetFlowStateActions(flowListName, flowId, stateId);
		if (flowStateActions == null)
		{
			return hashSet;
		}
		ShowTalk val = null;
		foreach (ActionInfo item in flowStateActions)
		{
			if ((int)item.Name == 85)
			{
				ActionParams val2 = item.Params;
				val = (ShowTalk)(object)((val2 is ShowTalk) ? val2 : null);
				break;
			}
		}
		if (val == null)
		{
			return hashSet;
		}
		List<ITalkItem> talkItems = val.TalkItems;
		if (talkItems == null)
		{
			return hashSet;
		}
		foreach (ITalkItem item2 in talkItems)
		{
			CollectCharactersFromAvgTalk(item2, hashSet);
			CollectCharactersFromActions(item2, hashSet);
		}
		return hashSet;
	}

	public void CollectCharactersFromAvgTalk(ITalkItem talkItem, HashSet<int> characterIdSet)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if ((int)talkItem.Type.GetValueOrDefault() == 7)
		{
			ITalkItemAvgTalk val = (ITalkItemAvgTalk)(object)((talkItem is ITalkItemAvgTalk) ? talkItem : null);
			if (val != null && ((ITalkItem)val).WhoId.HasValue && ((ITalkItem)val).WhoId.Value != 0)
			{
				characterIdSet.Add(((ITalkItem)val).WhoId.Value);
			}
		}
	}

	public void CollectCharactersFromActions(ITalkItem talkItem, HashSet<int> characterIdSet)
	{
		if (talkItem.IntroActions != null)
		{
			foreach (ActionInfo introAction in talkItem.IntroActions)
			{
				CollectCharactersFromAction(introAction, characterIdSet);
			}
		}
		if (talkItem.Actions == null)
		{
			return;
		}
		foreach (ActionInfo action in talkItem.Actions)
		{
			CollectCharactersFromAction(action, characterIdSet);
		}
	}

	public void CollectCharactersFromAction(ActionInfo actionInfo, HashSet<int> characterIdSet)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		if ((int)actionInfo.Name == 390)
		{
			AvgPlayRoleAction avgPlayRoleAction = (AvgPlayRoleAction)actionInfo.Params;
			CollectCharactersFromRoleActions(avgPlayRoleAction, characterIdSet);
		}
	}

	public void CollectCharactersFromRoleActions(AvgPlayRoleAction avgPlayRoleAction, HashSet<int> characterIdSet)
	{
		foreach (IAvgPlayRoleActionItem roleAction in avgPlayRoleAction.RoleActionList)
		{
			if (roleAction.PositionConfig.HasValue)
			{
				characterIdSet.Add(roleAction.RoleId);
			}
		}
	}
}

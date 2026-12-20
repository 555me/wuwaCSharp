using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.Platform;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SubLevel
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnLevelLoad_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ULevelStreaming level;

		public SubLevel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SubLevel subLevel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_016a;
				}
				if (level == null)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("LinkId", subLevel.LinkId);
					buffer[1] = ("Level", subLevel.Path);
					instance.Error((ELogModule)84, (ELogAuthor)3, "SubLevelController:加载的子关卡不存在", (ReadOnlySpan<(string, object)>)buffer);
					subLevel.LoadPromise.SetResult(value: true);
				}
				else
				{
					subLevel.Level = level;
					subLevel.InnerVisible = subLevel.LoadVisibleParam;
					if (!subLevel.DependOnBeginPlayLogic)
					{
						ULevel loadedLevel = level.GetLoadedLevel();
						UKuroSubLevelVisibleSubsystem subSystem = UKuroSubLevelVisibleSubsystem.GetSubSystem((UGameInstance)(object)GlobalData.GameInstance);
						subSystem.AddLevel(subLevel.LinkId, loadedLevel);
						subSystem.SetOneFrameExecuteCount(Platform.Instance.IsPcPlatform() ? 1000 : 200);
						UniTask val2 = subLevel.SetLevelVisible(subLevel.VisibleAfterLoad, "OnLevelLoad", bWaitingLoading: false);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnLevelLoad_003Ed__13>(ref val, ref this);
							return;
						}
						goto IL_016a;
					}
					subLevel.LoadState = ELoadLevelType.Done;
					subLevel.LoadPromise.SetResult(value: true);
				}
				goto end_IL_000e;
				IL_016a:
				val.GetResult();
				subLevel.LoadState = ELoadLevelType.Done;
				subLevel.LoadPromise.SetResult(value: true);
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
	private struct _003CSetLevelVisible_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SubLevel _003C_003E4__this;

		public bool bVisible;

		public string reason;

		public bool bWaitingLoading;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SubLevel subLevel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val2;
				Awaiter val;
				UniTask val3;
				switch (num)
				{
				default:
				{
					if (subLevel.Level != null && subLevel.Level.IsLevelLoaded())
					{
						if (bWaitingLoading && subLevel.LoadState == ELoadLevelType.Loading)
						{
							val2 = subLevel.LoadPromise.Promise.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSetLevelVisible_003Ed__14>(ref val2, ref this);
								return;
							}
							goto IL_014c;
						}
						goto IL_0154;
					}
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("path", subLevel.Path);
					buffer[1] = ("LinkId", subLevel.LinkId);
					buffer[2] = ("bVisible", bVisible);
					buffer[3] = ("reason", reason);
					instance.Error((ELogModule)84, (ELogAuthor)19, "SetLevelVisible:失败,Level未加载完毕", (ReadOnlySpan<(string, object)>)buffer);
					goto end_IL_000e;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014c;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c9;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01c9:
					val.GetResult();
					goto end_IL_000e;
					IL_014c:
					val2.GetResult();
					goto IL_0154;
					IL_0154:
					if (subLevel.DependOnBeginPlayLogic)
					{
						val3 = subLevel.SetLevelVisibleWithBeginPlay(subLevel.Level, bVisible, reason);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetLevelVisible_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_01c9;
					}
					val3 = subLevel.SetLevelVisibleNoBeginPlay(bVisible, reason);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetLevelVisible_003Ed__14>(ref val, ref this);
						return;
					}
					break;
				}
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
	private struct _003CSetLevelVisibleNoBeginPlay_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SubLevel _003C_003E4__this;

		public bool bVisible;

		public string reason;

		private bool _003CbSuccess_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SubLevel subLevel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c7;
				}
				if (subLevel.InnerVisible != bVisible)
				{
					subLevel.InnerVisible = bVisible;
					UKuroSubLevelVisibleSubsystem subSystem = UKuroSubLevelVisibleSubsystem.GetSubSystem((UGameInstance)(object)GlobalData.GameInstance);
					subLevel.SetLevelVisiblePromise = new CustomPromise<bool>();
					_003CbSuccess_003E5__2 = subSystem.SetLevelActorsVisible(subLevel.LinkId, bVisible, subLevel.FinishDelegate);
					val = subLevel.SetLevelVisiblePromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSetLevelVisibleNoBeginPlay_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_00c7;
				}
				goto end_IL_000e;
				IL_00c7:
				val.GetResult();
				if (!_003CbSuccess_003E5__2)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("path", subLevel.Path);
					buffer[1] = ("LinkId", subLevel.LinkId);
					buffer[2] = ("bVisible", bVisible);
					buffer[3] = ("reason", reason);
					instance.Error((ELogModule)84, (ELogAuthor)19, "SetLevelVisibleNoBeginPlay:失败,Actors为空", (ReadOnlySpan<(string, object)>)buffer);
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
	private struct _003CSetLevelVisibleWithBeginPlay_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ULevelStreaming level;

		public bool bVisible;

		public SubLevel _003C_003E4__this;

		private Action _003ConFinishFunc_003E5__2;

		private FLevelStreamingVisibilityStatus _003Cdelegate_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SubLevel subLevel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f4;
				}
				if (level.IsLevelVisible() != bVisible)
				{
					CustomPromise<bool> setLevelVisiblePromise = new CustomPromise<bool>();
					_003ConFinishFunc_003E5__2 = () =>
					{
						setLevelVisiblePromise.SetResult(true);
					};
					_003Cdelegate_003E5__3 = (bVisible ? level.OnLevelShown : level.OnLevelHidden);
					_003Cdelegate_003E5__3.Add(_003ConFinishFunc_003E5__2);
					level.SetShouldBeVisible(bVisible);
					val = setLevelVisiblePromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSetLevelVisibleWithBeginPlay_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_00f4;
				}
				goto end_IL_000e;
				IL_00f4:
				val.GetResult();
				_003Cdelegate_003E5__3.Remove(_003ConFinishFunc_003E5__2);
				subLevel.InnerVisible = bVisible;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003ConFinishFunc_003E5__2 = null;
				_003Cdelegate_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003ConFinishFunc_003E5__2 = null;
			_003Cdelegate_003E5__3 = null;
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

	public ELoadLevelType LoadState;

	public ULevelStreaming? Level;

	public int LinkId;

	public int UnLoadLinkId;

	public readonly bool DependOnBeginPlayLogic;

	public readonly GameModePromise LoadPromise = new GameModePromise();

	public readonly GameModePromise UnLoadPromise = new GameModePromise();

	private bool InnerVisible;

	public readonly string Path;

	public readonly bool VisibleAfterLoad;

	private CustomPromise<bool>? SetLevelVisiblePromise;

	private FSetVisibleFinishDelegate FinishDelegate;

	public bool LoadVisibleParam
	{
		get
		{
			if (DependOnBeginPlayLogic)
			{
				return VisibleAfterLoad;
			}
			return true;
		}
	}

	public bool IsVisible
	{
		get
		{
			if (DependOnBeginPlayLogic)
			{
				ULevelStreaming? level = Level;
				if (level == null)
				{
					return false;
				}
				return level.IsLevelVisible();
			}
			return InnerVisible;
		}
	}

	public SubLevel(string path, bool visibleAfterLoad)
	{
		Path = path;
		VisibleAfterLoad = visibleAfterLoad;
		FinishDelegate = DelegateUtils.ToManualReleaseDelegate<FSetVisibleFinishDelegate>((Delegate)new Action<int>(SetLevelVisibleFinished));
		if (Path.Contains("_Audio"))
		{
			DependOnBeginPlayLogic = true;
		}
	}

	public void Dispose()
	{
		if (SetLevelVisiblePromise != null && SetLevelVisiblePromise.IsPending)
		{
			SetLevelVisiblePromise.SetResult(false);
		}
		SetLevelVisiblePromise = null;
		UKuroSubLevelVisibleSubsystem subSystem = UKuroSubLevelVisibleSubsystem.GetSubSystem((UGameInstance)(object)GlobalData.GameInstance);
		if (subSystem != null)
		{
			subSystem.RemoveLevel(LinkId);
		}
		Level = null;
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<int>(SetLevelVisibleFinished));
	}

	[AsyncStateMachine(typeof(_003COnLevelLoad_003Ed__13))]
	public UniTask OnLevelLoad(ULevelStreaming? level)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnLevelLoad_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.level = level;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnLevelLoad_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetLevelVisible_003Ed__14))]
	public UniTask SetLevelVisible(bool bVisible, string reason, bool bWaitingLoading = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSetLevelVisible_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.bVisible = bVisible;
		obj.reason = reason;
		obj.bWaitingLoading = bWaitingLoading;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetLevelVisible_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetLevelVisibleWithBeginPlay_003Ed__20))]
	private UniTask SetLevelVisibleWithBeginPlay(ULevelStreaming level, bool bVisible, string reason)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSetLevelVisibleWithBeginPlay_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.level = level;
		obj.bVisible = bVisible;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetLevelVisibleWithBeginPlay_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetLevelVisibleNoBeginPlay_003Ed__21))]
	private UniTask SetLevelVisibleNoBeginPlay(bool bVisible, string reason)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSetLevelVisibleNoBeginPlay_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.bVisible = bVisible;
		obj.reason = reason;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetLevelVisibleNoBeginPlay_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetLevelVisibleFinished(int linkId)
	{
		if (linkId == LinkId)
		{
			SetLevelVisiblePromise?.SetResult(true);
		}
	}
}

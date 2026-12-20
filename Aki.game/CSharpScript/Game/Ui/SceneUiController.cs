using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Camera;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

[Controller(0)]
public class SceneUiController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseAndReleaseAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SceneUiController _003C_003E4__this;

		public ASceneUiAnchorActor anchor;

		public Action onClosed;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SceneUiController sceneUiController = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = sceneUiController.DestroyAnchorUiAsync(anchor, playCloseSequence: true);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseAndReleaseAsync_003Ed__24>(ref val2, ref this);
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
				finally
				{
					if (num < 0)
					{
						onClosed();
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
	private struct _003CDestroyAnchorUiAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SceneUiController _003C_003E4__this;

		public ASceneUiAnchorActor anchor;

		public bool playCloseSequence;

		private SceneUiView _003Cview_003E5__2;

		private HashSet<SceneUiView> _003CclosingSet_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SceneUiController sceneUiController = _003C_003E4__this;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_00da;
				}
				_003Cview_003E5__2 = sceneUiController.AnchorViewMap.GetValueOrDefault((AActor)(object)anchor);
				sceneUiController.AnchorViewMap.Remove((AActor)(object)anchor);
				sceneUiController.AnchorViewNameMap.Remove((AActor)(object)anchor);
				if (!playCloseSequence)
				{
					sceneUiController.SkipClosingViews((AActor)(object)anchor);
					SceneUiView sceneUiView = _003Cview_003E5__2;
					if (sceneUiView != null)
					{
						UniTaskExtensions.Forget<bool>(sceneUiView.DestroyAsync());
					}
				}
				else if (_003Cview_003E5__2 != null)
				{
					if (!sceneUiController.ClosingViewMap.TryGetValue((AActor)(object)anchor, out _003CclosingSet_003E5__3))
					{
						_003CclosingSet_003E5__3 = new HashSet<SceneUiView>();
						sceneUiController.ClosingViewMap[(AActor)(object)anchor] = _003CclosingSet_003E5__3;
					}
					_003CclosingSet_003E5__3.Add(_003Cview_003E5__2);
					goto IL_00da;
				}
				goto end_IL_000e;
				IL_00da:
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						if (num == 1)
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_01b2;
						}
						_003Cview_003E5__2.LastHide = true;
						val = _003Cview_003E5__2.HideAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDestroyAnchorUiAsync_003Ed__22>(ref val, ref this);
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
					val = _003Cview_003E5__2.DestroyAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDestroyAnchorUiAsync_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_01b2;
					IL_01b2:
					val.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						_003CclosingSet_003E5__3.Remove(_003Cview_003E5__2);
						if (_003CclosingSet_003E5__3.Count == 0 && sceneUiController.ClosingViewMap.GetValueOrDefault((AActor)(object)anchor) == _003CclosingSet_003E5__3)
						{
							sceneUiController.ClosingViewMap.Remove((AActor)(object)anchor);
						}
					}
				}
				Log.Instance.Info((ELogModule)167, (ELogAuthor)75, "[SceneUiController]界面已带动效销毁", new ReadOnlySpan<(string, object)>(("view", (object)_003Cview_003E5__2.GetType().Name)));
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cview_003E5__2 = null;
				_003CclosingSet_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cview_003E5__2 = null;
			_003CclosingSet_003E5__3 = null;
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
	private struct _003CEnsureCreatedAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<SceneUiView> _003C_003Et__builder;

		public string viewName;

		public ASceneUiAnchorActor anchor;

		public SceneUiController _003C_003E4__this;

		public object param;

		private SceneUiInfo _003Cinfo_003E5__2;

		private SceneUiView _003Cview_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_029e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SceneUiController sceneUiController = _003C_003E4__this;
			SceneUiView result;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_0182;
				}
				SceneUiView valueOrDefault = default;
				if (string.IsNullOrEmpty(viewName))
				{
					Log.Instance.Error((ELogModule)167, (ELogAuthor)75, "[SceneUiController]viewName为空", new ReadOnlySpan<(string, object)>(("anchor", (object)((UnrealUObject)anchor).GetName())));
					result = null;
				}
				else
				{
					Log.Instance.Info((ELogModule)167, (ELogAuthor)75, "[SceneUiController]请求打开/加载界面", new ReadOnlySpan<(string, object)>(("viewName", (object)viewName)));
					if (sceneUiController.CreatingAnchorSet.Contains((AActor)(object)anchor))
					{
						Log.Instance.Warn((ELogModule)167, (ELogAuthor)75, "[SceneUiController]界面创建中, 忽略本次请求", new ReadOnlySpan<(string, object)>(("viewName", (object)viewName)));
						result = null;
					}
					else
					{
						valueOrDefault = sceneUiController.AnchorViewMap.GetValueOrDefault((AActor)(object)anchor);
						if (valueOrDefault != null && sceneUiController.AnchorViewNameMap.GetValueOrDefault((AActor)(object)anchor) == viewName)
						{
							result = valueOrDefault;
						}
						else
						{
							_003Cinfo_003E5__2 = SceneUiStorage.Instance.Get(viewName);
							if (_003Cinfo_003E5__2?.CreateView != null)
							{
								sceneUiController.CreatingAnchorSet.Add((AActor)(object)anchor);
								goto IL_0182;
							}
							Log.Instance.Error((ELogModule)167, (ELogAuthor)75, "[SceneUiController]界面未在SceneUiDefine注册", new ReadOnlySpan<(string, object)>(("viewName", (object)viewName)));
							result = null;
						}
					}
				}
				goto end_IL_000e;
				IL_0182:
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
							goto IL_02ba;
						}
						if (valueOrDefault == null)
						{
							goto IL_01f8;
						}
						val2 = sceneUiController.DestroyAnchorUiAsync(anchor, playCloseSequence: true);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnsureCreatedAsync_003Ed__20>(ref val, ref this);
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
					goto IL_01f8;
					IL_02ba:
					val.GetResult();
					Log.Instance.Info((ELogModule)167, (ELogAuthor)75, "[SceneUiController]界面创建完成", new ReadOnlySpan<(string, object)>(("viewName", (object)viewName)));
					if (sceneUiController.AnchorViewMap.GetValueOrDefault((AActor)(object)anchor) != _003Cview_003E5__3)
					{
						Log.Instance.Warn((ELogModule)167, (ELogAuthor)75, "[SceneUiController]加载期间界面已被销毁", new ReadOnlySpan<(string, object)>(("viewName", (object)viewName)));
						result = null;
					}
					else if (!((UnrealObject)anchor).IsValid())
					{
						sceneUiController.DestroyAnchorUi(anchor, playCloseSequence: false);
						Log.Instance.Warn((ELogModule)167, (ELogAuthor)75, "[SceneUiController]加载期间锚点已销毁", new ReadOnlySpan<(string, object)>(("viewName", (object)viewName)));
						result = null;
					}
					else
					{
						_003Cview_003E5__3.AttachToAnchor((AActor)(object)anchor);
						sceneUiController.UpdateViewFacing(_003Cview_003E5__3);
						result = _003Cview_003E5__3;
					}
					goto end_IL_0182;
					IL_01f8:
					_003Cview_003E5__3 = _003Cinfo_003E5__2.CreateView();
					_003Cview_003E5__3.OpenParam = param;
					sceneUiController.AnchorViewMap[(AActor)(object)anchor] = _003Cview_003E5__3;
					sceneUiController.AnchorViewNameMap[(AActor)(object)anchor] = viewName;
					val2 = _003Cview_003E5__3.CreateByResourceIdAsync(_003Cinfo_003E5__2.ResourceId);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnsureCreatedAsync_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_02ba;
					end_IL_0182:;
				}
				finally
				{
					if (num < 0)
					{
						sceneUiController.CreatingAnchorSet.Remove((AActor)(object)anchor);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cinfo_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cinfo_003E5__2 = null;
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
	private struct _003COpenAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SceneUiController _003C_003E4__this;

		public ASceneUiAnchorActor anchor;

		public string viewName;

		public object param;

		private Awaiter<SceneUiView?> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SceneUiController sceneUiController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				Awaiter<SceneUiView> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_013b;
					}
					val2 = sceneUiController.EnsureCreatedAsync(anchor, viewName, param).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<SceneUiView>, _003COpenAsync_003Ed__19>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				SceneUiView result = val2.GetResult();
				if (result != null)
				{
					result.OpenParam = param;
					result.SetFaceCamera(anchor.bLockFaceCamera);
					val = result.ShowAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_013b;
				}
				Log.Instance.Warn((ELogModule)167, (ELogAuthor)75, "[SceneUiController]界面创建失败", new ReadOnlySpan<(string, object)>(("viewName", (object)viewName)));
				goto end_IL_000e;
				IL_013b:
				val.GetResult();
				Log.Instance.Info((ELogModule)167, (ELogAuthor)75, "[SceneUiController]界面显示完成", new ReadOnlySpan<(string, object)>(("viewName", (object)viewName)));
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

	private readonly Dictionary<AActor, SceneUiView> AnchorViewMap = new Dictionary<AActor, SceneUiView>();

	private readonly Dictionary<AActor, string> AnchorViewNameMap = new Dictionary<AActor, string>();

	private readonly HashSet<AActor> CreatingAnchorSet = new HashSet<AActor>();

	private readonly Dictionary<AActor, HashSet<SceneUiView>> ClosingViewMap = new Dictionary<AActor, HashSet<SceneUiView>>();

	private USceneUiAnchorSubsystem? SubscribedSubsystem;

	private int? TickerId;

	private static SceneUiController? _Instance;

	public static SceneUiController Instance => _Instance;

	protected override bool OnInit()
	{
		TickerId = TickSystem.Instance.Add((Action<float>)PostUpdateTick, "SceneUiController", (ETickingGroup)5, true, 0, false)?.Id;
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		Unsubscribe();
		ClearAll();
		return true;
	}

	protected override bool OnClear()
	{
		Unsubscribe();
		ClearAll();
		if (TickerId.HasValue)
		{
			TickSystem.Instance.Remove(TickerId.Value);
			TickerId = null;
		}
		return true;
	}

	private void PostUpdateTick(float delta)
	{
		EnsureSubscribed();
		UpdateAllFacing();
	}

	private void EnsureSubscribed()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (SubscribedSubsystem != null && ((UnrealObject)SubscribedSubsystem).IsValid())
		{
			return;
		}
		if (SubscribedSubsystem != null)
		{
			SubscribedSubsystem = null;
			ClearAll();
		}
		UWorld world = GlobalData.World;
		if (world != null && ((UnrealObject)world).IsValid())
		{
			UWorldSubsystem worldSubsystem = USubsystemBlueprintLibrary.GetWorldSubsystem((UObject)(object)world, TSubclassOf<UWorldSubsystem>.op_Implicit(USceneUiAnchorSubsystem.StaticClass()));
			USceneUiAnchorSubsystem val = (USceneUiAnchorSubsystem)(object)((worldSubsystem is USceneUiAnchorSubsystem) ? worldSubsystem : null);
			if (val != null && ((UnrealObject)val).IsValid())
			{
				val.OnPreloadRequest.Add((Action<ASceneUiAnchorActor, string>)OnPreloadRequest);
				val.OnOpenRequest.Add((Action<ASceneUiAnchorActor, string, string>)OnOpenRequest);
				val.OnOpenWithMapRequest.Add((Action<ASceneUiAnchorActor, string>)OnOpenWithMapRequest);
				val.OnHideRequest.Add((Action<ASceneUiAnchorActor>)OnHideRequest);
				val.OnCloseRequest.Add((Action<ASceneUiAnchorActor>)OnCloseRequest);
				val.OnAnchorEndPlay.Add((Action<ASceneUiAnchorActor>)OnAnchorEndPlay);
				SubscribedSubsystem = val;
				Log.Instance.Info((ELogModule)167, (ELogAuthor)75, "[SceneUiController]已订阅SceneUiAnchorSubsystem", default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	private void Unsubscribe()
	{
		USceneUiAnchorSubsystem subscribedSubsystem = SubscribedSubsystem;
		SubscribedSubsystem = null;
		if (subscribedSubsystem != null && ((UnrealObject)subscribedSubsystem).IsValid())
		{
			subscribedSubsystem.OnPreloadRequest.Remove((Action<ASceneUiAnchorActor, string>)OnPreloadRequest);
			subscribedSubsystem.OnOpenRequest.Remove((Action<ASceneUiAnchorActor, string, string>)OnOpenRequest);
			subscribedSubsystem.OnOpenWithMapRequest.Remove((Action<ASceneUiAnchorActor, string>)OnOpenWithMapRequest);
			subscribedSubsystem.OnHideRequest.Remove((Action<ASceneUiAnchorActor>)OnHideRequest);
			subscribedSubsystem.OnCloseRequest.Remove((Action<ASceneUiAnchorActor>)OnCloseRequest);
			subscribedSubsystem.OnAnchorEndPlay.Remove((Action<ASceneUiAnchorActor>)OnAnchorEndPlay);
		}
	}

	private void ClearAll()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		HashSet<SceneUiView>[] array = new HashSet<SceneUiView>[ClosingViewMap.Count];
		ClosingViewMap.Values.CopyTo(array, 0);
		HashSet<SceneUiView>[] array2 = array;
		SceneUiView[] array4;
		foreach (HashSet<SceneUiView> obj in array2)
		{
			SceneUiView[] array3 = new SceneUiView[obj.Count];
			obj.CopyTo(array3, 0);
			array4 = array3;
			for (int j = 0; j < array4.Length; j++)
			{
				array4[j].SkipPlayingSequence();
			}
		}
		ClosingViewMap.Clear();
		SceneUiView[] array5 = new SceneUiView[AnchorViewMap.Count];
		AnchorViewMap.Values.CopyTo(array5, 0);
		array4 = array5;
		for (int i = 0; i < array4.Length; i++)
		{
			UniTaskExtensions.Forget<bool>(array4[i].DestroyAsync());
		}
		AnchorViewMap.Clear();
		AnchorViewNameMap.Clear();
		CreatingAnchorSet.Clear();
	}

	private void OnPreloadRequest(ASceneUiAnchorActor? anchor, string viewName)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (anchor != null)
		{
			UniTaskExtensions.Forget<SceneUiView>(EnsureCreatedAsync(anchor, viewName, null));
		}
	}

	private void OnOpenRequest(ASceneUiAnchorActor? anchor, string viewName, string param)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (anchor != null)
		{
			UniTaskExtensions.Forget(OpenAsync(anchor, viewName, param));
		}
	}

	private void OnOpenWithMapRequest(ASceneUiAnchorActor? anchor, string viewName)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (anchor == null)
		{
			return;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		TMap<string, string> pendingOpenParams = anchor.PendingOpenParams;
		if (pendingOpenParams != null)
		{
			int maxIndex = pendingOpenParams.GetMaxIndex();
			for (int i = 0; i < maxIndex; i++)
			{
				if (pendingOpenParams.IsValidIndex(i))
				{
					string key = pendingOpenParams.GetKey(i);
					if (key != null)
					{
						dictionary[key] = pendingOpenParams.Get(key) ?? "";
					}
				}
			}
		}
		UniTaskExtensions.Forget(OpenAsync(anchor, viewName, dictionary));
	}

	private void OnHideRequest(ASceneUiAnchorActor? anchor)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (anchor != null)
		{
			SceneUiView? valueOrDefault = AnchorViewMap.GetValueOrDefault((AActor)(object)anchor);
			if (valueOrDefault != null)
			{
				UniTaskExtensions.Forget<bool>(valueOrDefault.HideAsync());
			}
		}
	}

	private void OnCloseRequest(ASceneUiAnchorActor? anchor)
	{
		if (anchor != null)
		{
			DestroyAnchorUi(anchor, playCloseSequence: true);
		}
	}

	private void OnAnchorEndPlay(ASceneUiAnchorActor? anchor)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		if (anchor == null)
		{
			return;
		}
		SceneUiView view = AnchorViewMap.GetValueOrDefault((AActor)(object)anchor);
		AnchorViewMap.Remove((AActor)(object)anchor);
		AnchorViewNameMap.Remove((AActor)(object)anchor);
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			SkipClosingViews((AActor)(object)anchor);
			SceneUiView sceneUiView = view;
			if (sceneUiView != null)
			{
				UniTaskExtensions.Forget<bool>(sceneUiView.DestroyAsync());
			}
		}), (Stat)null, (string)null);
	}

	[AsyncStateMachine(typeof(_003COpenAsync_003Ed__19))]
	private UniTask OpenAsync(ASceneUiAnchorActor anchor, string viewName, object? param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003COpenAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.anchor = anchor;
		obj.viewName = viewName;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEnsureCreatedAsync_003Ed__20))]
	private UniTask<SceneUiView?> EnsureCreatedAsync(ASceneUiAnchorActor anchor, string viewName, object? param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CEnsureCreatedAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<SceneUiView>.Create();
		obj._003C_003E4__this = this;
		obj.anchor = anchor;
		obj.viewName = viewName;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnsureCreatedAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void DestroyAnchorUi(ASceneUiAnchorActor anchor, bool playCloseSequence)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(DestroyAnchorUiAsync(anchor, playCloseSequence));
	}

	[AsyncStateMachine(typeof(_003CDestroyAnchorUiAsync_003Ed__22))]
	private UniTask DestroyAnchorUiAsync(ASceneUiAnchorActor anchor, bool playCloseSequence)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CDestroyAnchorUiAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.anchor = anchor;
		obj.playCloseSequence = playCloseSequence;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDestroyAnchorUiAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CloseAndRelease(ASceneUiAnchorActor anchor, Action onClosed)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CloseAndReleaseAsync(anchor, onClosed));
	}

	[AsyncStateMachine(typeof(_003CCloseAndReleaseAsync_003Ed__24))]
	private UniTask CloseAndReleaseAsync(ASceneUiAnchorActor anchor, Action onClosed)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseAndReleaseAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.anchor = anchor;
		obj.onClosed = onClosed;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseAndReleaseAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SkipClosingViews(AActor anchor)
	{
		if (ClosingViewMap.TryGetValue(anchor, out HashSet<SceneUiView> value))
		{
			SceneUiView[] array = new SceneUiView[value.Count];
			value.CopyTo(array, 0);
			SceneUiView[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].SkipPlayingSequence();
			}
		}
	}

	private void UpdateAllFacing()
	{
		if (AnchorViewMap.Count == 0)
		{
			return;
		}
		Rotator val = CameraController.Instance.MainModel?.CameraRotator;
		if (val == null)
		{
			return;
		}
		foreach (SceneUiView value in AnchorViewMap.Values)
		{
			if (value.FaceCamera)
			{
				value.UpdateFacing(val.Yaw, val.Pitch);
			}
		}
	}

	private void UpdateViewFacing(SceneUiView view)
	{
		Rotator val = CameraController.Instance.MainModel?.CameraRotator;
		if (val != null && view.FaceCamera)
		{
			view.UpdateFacing(val.Yaw, val.Pitch);
		}
	}

	public static SceneUiController GetOrCreateInstance()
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
		_Instance = new SceneUiController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SceneUiController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

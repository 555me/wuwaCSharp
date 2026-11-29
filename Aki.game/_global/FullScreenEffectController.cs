using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

[Controller(0)]
public class FullScreenEffectController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBeginEffect_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FullScreenEffectController _003C_003E4__this;

		public string path;

		public int priority;

		private FullScreenEffectView _003CtempView_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FullScreenEffectController fullScreenEffectController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009c;
				}
				if (!fullScreenEffectController.PathSet.Contains(path))
				{
					_003CtempView_003E5__2 = new FullScreenEffectView();
					UniTask val2 = _003CtempView_003E5__2.Init(path, priority);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBeginEffect_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_009c;
				}
				goto end_IL_000e;
				IL_009c:
				val.GetResult();
				fullScreenEffectController.PathSet.Add(path);
				if (fullScreenEffectController.CurView != null)
				{
					if (priority >= fullScreenEffectController.CurView.Priority)
					{
						fullScreenEffectController.CurView.SetEffectVisibility(visibility: false, eventControl: true);
						fullScreenEffectController.PreView.Push(fullScreenEffectController.CurView);
						fullScreenEffectController.CurView = _003CtempView_003E5__2;
						_003CtempView_003E5__2.SetEffectVisibility(visibility: true, eventControl: true);
					}
					else
					{
						_003CtempView_003E5__2.SetEffectVisibility(visibility: false, eventControl: false);
						fullScreenEffectController.PreView.Push(_003CtempView_003E5__2);
					}
				}
				else
				{
					fullScreenEffectController.CurView = _003CtempView_003E5__2;
					fullScreenEffectController.CurView.SetEffectVisibility(visibility: true, eventControl: true);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtempView_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtempView_003E5__2 = null;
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

	private FullScreenEffectView? CurView;

	private readonly HashSet<string> PathSet = new HashSet<string>();

	private readonly PriorityQueue<FullScreenEffectView> PreView = new PriorityQueue<FullScreenEffectView>((Comparison<FullScreenEffectView>)FullScreenEffectView.Compare);

	private static FullScreenEffectController? _Instance;

	public static FullScreenEffectController Instance => _Instance;

	[AsyncStateMachine(typeof(_003CBeginEffect_003Ed__3))]
	public UniTask BeginEffect(string path, int priority)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CBeginEffect_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.priority = priority;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBeginEffect_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void EndEffect(string path)
	{
		if (path == CurView.Path)
		{
			CurView.DeActive();
		}
		else if (PathSet.Contains(path))
		{
			PathSet.Remove(path);
		}
	}

	public void EndCurView()
	{
		if (CurView != null)
		{
			PathSet.Remove(CurView.Path);
			CurView.SetEffectVisibility(visibility: false, eventControl: true);
			CurView.Destroy();
			CurView = null;
			FullScreenEffectView preViewTop = GetPreViewTop();
			if (preViewTop != null)
			{
				CurView = preViewTop;
				CurView.SetEffectVisibility(visibility: true, eventControl: true);
			}
		}
	}

	protected override bool OnClear()
	{
		PathSet.Clear();
		if (CurView != null)
		{
			CurView.SetEffectVisibility(visibility: false, eventControl: true);
			CurView.Destroy();
		}
		while (!PreView.Empty)
		{
			PreView.Pop().Destroy();
		}
		return true;
	}

	private FullScreenEffectView? GetPreViewTop()
	{
		while (!PreView.Empty)
		{
			FullScreenEffectView fullScreenEffectView = PreView.Pop();
			if (PathSet.Contains(fullScreenEffectView.Path))
			{
				PathSet.Remove(fullScreenEffectView.Path);
				if (fullScreenEffectView.IsEffectPlay())
				{
					return fullScreenEffectView;
				}
			}
			fullScreenEffectView.Destroy();
		}
		return null;
	}

	public static FullScreenEffectController GetOrCreateInstance()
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
		_Instance = new FullScreenEffectController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FullScreenEffectController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

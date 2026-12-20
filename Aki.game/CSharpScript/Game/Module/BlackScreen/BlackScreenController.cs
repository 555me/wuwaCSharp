using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Game.Module.BlackScreen;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.BlackScreen;

[Controller(0)]
public class BlackScreenController : UiControllerBase
{
	private class BlackScreenStyleConfig
	{
		public string ResourceId = "";

		public Func<BlackScreenViewBase> CreateView;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddBlackScreenAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string tag;

		public string colorType;

		public string style;

		public BlackScreenController _003C_003E4__this;

		public string showAnimType;

		private Awaiter<BlackScreenViewBase> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BlackScreenController blackScreenController = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<BlackScreenViewBase> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01d1;
					}
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("标签", tag);
					buffer[1] = ("颜色", colorType);
					buffer[2] = ("样式", style);
					instance.Info((ELogModule)218, (ELogAuthor)10, "触发开始黑屏async", (ReadOnlySpan<(string, object)>)buffer);
					val2 = blackScreenController.GetOrCreateBlackScreenAsync(style).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BlackScreenViewBase>, _003CAddBlackScreenAsync_003Ed__15>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BlackScreenViewBase result = val2.GetResult();
				Dictionary<string, int> tagSet = blackScreenController.GetTagSet(style);
				if (tagSet.Count == 0)
				{
					result.ShowTemp(showAnimType, colorType);
				}
				else if (showAnimType == "None")
				{
					result.CompleteShowImmediately();
				}
				if (tagSet.TryGetValue(tag, out var value))
				{
					value = (tagSet[tag] = value + 1);
				}
				else
				{
					tagSet[tag] = 1;
				}
				UniTask promise = result.ShowPromise.Promise;
				val = promise.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddBlackScreenAsync_003Ed__15>(ref val, ref this);
					return;
				}
				goto IL_01d1;
				IL_01d1:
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
	private struct _003CGetOrCreateBlackScreenAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<BlackScreenViewBase> _003C_003Et__builder;

		public BlackScreenController _003C_003E4__this;

		public string style;

		private BlackScreenViewBase _003CblackScreen_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BlackScreenController blackScreenController = _003C_003E4__this;
			BlackScreenViewBase result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e6;
				}
				if (!blackScreenController.BlackScreens.TryGetValue(style, out _003CblackScreen_003E5__2))
				{
					BlackScreenStyleConfig blackScreenStyleConfig = blackScreenController.BlackScreenStyleConfigs[style];
					_003CblackScreen_003E5__2 = blackScreenStyleConfig.CreateView();
					blackScreenController.BlackScreens[style] = _003CblackScreen_003E5__2;
					UniTask val2 = _003CblackScreen_003E5__2.CreateByResourceIdAsync(blackScreenStyleConfig.ResourceId, UiLayer.Instance.GetLayerRootUiItem(ELayerType.CG), usePool: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetOrCreateBlackScreenAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_00e6;
				}
				result = _003CblackScreen_003E5__2;
				goto end_IL_000e;
				IL_00e6:
				val.GetResult();
				result = _003CblackScreen_003E5__2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CblackScreen_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CblackScreen_003E5__2 = null;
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

	private readonly Dictionary<string, BlackScreenStyleConfig> BlackScreenStyleConfigs = new Dictionary<string, BlackScreenStyleConfig>
	{
		{
			"Default",
			new BlackScreenStyleConfig
			{
				ResourceId = "UiView_BlackScreen_Prefab",
				CreateView = () => new BlackScreenTransitionView()
			}
		},
		{
			"Formation3D",
			new BlackScreenStyleConfig
			{
				ResourceId = "UiView_TeamSwitchLoading",
				CreateView = () => new BlackScreenFormationView()
			}
		},
		{
			"VehicleSwitch",
			new BlackScreenStyleConfig
			{
				ResourceId = "UiView_VehicleSwitchLoading",
				CreateView = () => new BlackScreenVehicleSwitchLoadingView()
			}
		}
	};

	private readonly Dictionary<string, BlackScreenViewBase> BlackScreens = new Dictionary<string, BlackScreenViewBase>();

	private readonly Dictionary<string, Dictionary<string, int>> TagSets = new Dictionary<string, Dictionary<string, int>>();

	private string? PendingDeferredTag;

	private string PendingDeferredAnimType = "None";

	private static BlackScreenController? _Instance;

	public static BlackScreenController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.UiManagerInit, (Action)PreloadBlackScreen);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.UiManagerInit, (Action)PreloadBlackScreen);
	}

	private void PreloadBlackScreen()
	{
		GetOrCreateBlackScreen("Default");
	}

	private BlackScreenViewBase GetOrCreateBlackScreen(string style)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (BlackScreens.TryGetValue(style, out BlackScreenViewBase value))
		{
			return value;
		}
		BlackScreenStyleConfig blackScreenStyleConfig = BlackScreenStyleConfigs[style];
		value = blackScreenStyleConfig.CreateView();
		BlackScreens[style] = value;
		value.CreateByResourceIdAsync(blackScreenStyleConfig.ResourceId, UiLayer.Instance.GetLayerRootUiItem(ELayerType.CG), usePool: true);
		return value;
	}

	[AsyncStateMachine(typeof(_003CGetOrCreateBlackScreenAsync_003Ed__10))]
	private UniTask<BlackScreenViewBase> GetOrCreateBlackScreenAsync(string style)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CGetOrCreateBlackScreenAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<BlackScreenViewBase>.Create();
		obj._003C_003E4__this = this;
		obj.style = style;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetOrCreateBlackScreenAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private Dictionary<string, int> GetTagSet(string style)
	{
		if (!TagSets.TryGetValue(style, out Dictionary<string, int> value))
		{
			value = new Dictionary<string, int>();
			TagSets[style] = value;
		}
		return value;
	}

	public void AddBlackScreen(string showAnimType, string tag, string colorType = "Black", string style = "Default")
	{
		if (PendingDeferredTag == tag)
		{
			PendingDeferredTag = null;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("标签", tag);
		buffer[1] = ("颜色", colorType);
		buffer[2] = ("样式", style);
		instance.Info((ELogModule)218, (ELogAuthor)10, "触发开始黑屏", (ReadOnlySpan<(string, object)>)buffer);
		Dictionary<string, int> tagSet = GetTagSet(style);
		if (tagSet.Count == 0)
		{
			GetOrCreateBlackScreen(style).ShowTemp(showAnimType, colorType);
		}
		else if (showAnimType == "None")
		{
			GetOrCreateBlackScreen(style).CompleteShowImmediately();
		}
		if (tagSet.TryGetValue(tag, out var value))
		{
			value = (tagSet[tag] = value + 1);
		}
		else
		{
			tagSet[tag] = 1;
		}
	}

	public void AddBlackScreenDeferred(string showAnimType, string tag)
	{
		if (GetTagSet("Default").Count > 0)
		{
			Log.Instance.Info((ELogModule)218, (ELogAuthor)75, "触发延迟黑屏,但系统黑幕已打开,直接引用计数", new ReadOnlySpan<(string, object)>(("标签", (object)tag)));
			AddBlackScreen(showAnimType, tag);
		}
		else
		{
			Log.Instance.Info((ELogModule)218, (ELogAuthor)75, "触发延迟黑屏,等待演出黑幕关闭时打开", new ReadOnlySpan<(string, object)>(("标签", (object)tag)));
			PendingDeferredTag = tag;
			PendingDeferredAnimType = showAnimType;
		}
	}

	public void ConsumePendingBlackScreen(string colorType)
	{
		if (PendingDeferredTag != null)
		{
			string pendingDeferredTag = PendingDeferredTag;
			PendingDeferredTag = null;
			Log.Instance.Info((ELogModule)218, (ELogAuthor)75, "演出黑幕关闭,消费延迟黑屏标记打开系统黑幕", new ReadOnlySpan<(string, object)>(("标签", (object)pendingDeferredTag)));
			AddBlackScreen(PendingDeferredAnimType, pendingDeferredTag, colorType);
		}
	}

	[AsyncStateMachine(typeof(_003CAddBlackScreenAsync_003Ed__15))]
	public UniTask AddBlackScreenAsync(string showAnimType, string tag, string colorType = "Black", string style = "Default")
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CAddBlackScreenAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.showAnimType = showAnimType;
		obj.tag = tag;
		obj.colorType = colorType;
		obj.style = style;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddBlackScreenAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RemoveBlackScreen(string hideAnimType, string tag, string style = "Default")
	{
		if (PendingDeferredTag == tag)
		{
			Log.Instance.Info((ELogModule)218, (ELogAuthor)75, "取消未消费的延迟黑屏标记", new ReadOnlySpan<(string, object)>(("标签", (object)tag)));
			PendingDeferredTag = null;
		}
		if (!BlackScreens.TryGetValue(style, out BlackScreenViewBase value))
		{
			return;
		}
		Dictionary<string, int> tagSet = GetTagSet(style);
		if (tagSet.TryGetValue(tag, out var value2) && value2 != 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("标签", tag);
			buffer[1] = ("样式", style);
			instance.Info((ELogModule)218, (ELogAuthor)10, "触发结束黑屏", (ReadOnlySpan<(string, object)>)buffer);
			if (value2 != 1)
			{
				value2 = (tagSet[tag] = value2 - 1);
			}
			else
			{
				tagSet.Remove(tag);
			}
			if (tagSet.Count == 0)
			{
				value.HideTemp(hideAnimType);
			}
		}
	}

	public bool IsBlackScreenActive()
	{
		foreach (BlackScreenViewBase value in BlackScreens.Values)
		{
			if (value.IsUiActiveInHierarchy())
			{
				return true;
			}
		}
		return false;
	}

	protected override bool OnClear()
	{
		PendingDeferredTag = null;
		foreach (BlackScreenViewBase value in BlackScreens.Values)
		{
			value.Destroy();
		}
		BlackScreens.Clear();
		TagSets.Clear();
		return true;
	}

	public static BlackScreenController GetOrCreateInstance()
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
		_Instance = new BlackScreenController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BlackScreenController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

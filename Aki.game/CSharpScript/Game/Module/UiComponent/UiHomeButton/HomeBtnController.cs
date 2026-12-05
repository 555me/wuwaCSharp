using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiComponent.UiHomeButton;

[Controller(0)]
public class HomeBtnController : ControllerBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass6_0
	{
		public HomeBtnController _003C_003E4__this;

		public Dictionary<EUiViewName, Func<UniTask>> extraCallback;

		internal void _003COnResetToBattleView_003Eb__0(bool _)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(_003C_003E4__this.OnAfterResetToBattleView(extraCallback));
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnAfterResetToBattleView_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Dictionary<EUiViewName, Func<UniTask>> extraCallback;

		private Dictionary<EUiViewName, Func<UniTask>>.Enumerator _003C_003E7__wrap1;

		private EUiViewName _003CviewName_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				if (num != 0)
				{
					if (extraCallback == null)
					{
						goto IL_0120;
					}
					_003C_003E7__wrap1 = extraCallback.GetEnumerator();
				}
				try
				{
					if (num != 0)
					{
						goto IL_00ec;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a6;
					IL_00a6:
					val.GetResult();
					Log.Instance.Info((ELogModule)287, (ELogAuthor)88, "执行页面直接返回主界面的额外逻辑", new ReadOnlySpan<(string, object)>(("viewName", (object)_003CviewName_003E5__3)));
					_003CviewName_003E5__3 = default;
					goto IL_00ec;
					IL_00ec:
					if (_003C_003E7__wrap1.MoveNext())
					{
						KeyValuePair<EUiViewName, Func<UniTask>> current = _003C_003E7__wrap1.Current;
						_003CviewName_003E5__3 = current.Key;
						UniTask val2 = current.Value();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnAfterResetToBattleView_003Ed__7>(ref val, ref this);
							return;
						}
						goto IL_00a6;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap1 = default;
				goto IL_0120;
				IL_0120:
				BlackScreenController.Instance.RemoveBlackScreen("Close", "HomeBtnController");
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
	private struct _003COnResetToBattleView_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HomeBtnController _003C_003E4__this;

		private _003C_003Ec__DisplayClass6_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HomeBtnController homeBtnController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass6_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.extraCallback = null;
					if (homeBtnController.ExtraCallback.Count > 0)
					{
						_003C_003E8__1.extraCallback = new Dictionary<EUiViewName, Func<UniTask>>(homeBtnController.ExtraCallback);
					}
					UniTask val = BlackScreenController.Instance.AddBlackScreenAsync("Start", "HomeBtnController");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnResetToBattleView_003Ed__6>(ref val2, ref this);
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
				UiManager.Instance.ResetToBattleView((bool _) =>
				{
					//IL_000c: Unknown result type (might be due to invalid IL or missing references)
					UniTaskExtensions.Forget(_003C_003E8__1._003C_003E4__this.OnAfterResetToBattleView(_003C_003E8__1.extraCallback));
				});
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	private readonly Dictionary<EUiViewName, Func<UniTask>> ExtraCallback = new Dictionary<EUiViewName, Func<UniTask>>();

	private static HomeBtnController? _Instance;

	public static HomeBtnController Instance => _Instance;

	public void AddExtraAsyncCallback(EUiViewName viewName, Func<UniTask> callback)
	{
		ExtraCallback[viewName] = callback;
	}

	public void AddExtraCallback(EUiViewName viewName, Action callback)
	{
		Func<UniTask> value = () =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			callback();
			return UniTask.CompletedTask;
		};
		ExtraCallback[viewName] = value;
	}

	public void RemoveExtraCallback(EUiViewName viewName)
	{
		ExtraCallback.Remove(viewName);
	}

	protected override bool OnClear()
	{
		ExtraCallback.Clear();
		return true;
	}

	public void ExecuteBtnClick()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (HomeBtnModel.Instance.EnableHomeBtnLogic)
		{
			UniTaskExtensions.Forget(OnResetToBattleView());
		}
		else
		{
			OnShowPrompt();
		}
	}

	[AsyncStateMachine(typeof(_003COnResetToBattleView_003Ed__6))]
	private UniTask OnResetToBattleView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnResetToBattleView_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnResetToBattleView_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnAfterResetToBattleView_003Ed__7))]
	private UniTask OnAfterResetToBattleView(Dictionary<EUiViewName, Func<UniTask>>? extraCallback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnAfterResetToBattleView_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.extraCallback = extraCallback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnAfterResetToBattleView_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnShowPrompt()
	{
		GenericPromptController.Instance.ShowPromptByCode("HomeBtnTips_Unavailable");
	}

	public void CreateHomeBtnFromUiItem(UUIItem parent, EUiViewName viewName, string? tag = null, bool snapSize = false)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (!HomeBtnModel.Instance.GetShowHomeBtn(viewName))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("viewName", viewName);
			buffer[1] = ("tag", tag);
			instance.Info((ELogModule)287, (ELogAuthor)88, "传入的viewName不支持配置Home键或Home键功能被关闭", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			AActor owner = ((UActorComponent)parent).GetOwner();
			if (!(((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiHomeHelper.StaticClass())) : null) is TsUiHomeHelper tsUiHomeHelper))
			{
				Log.Instance.Error((ELogModule)287, (ELogAuthor)88, "父节点没有TsUiHomeHelper", new ReadOnlySpan<(string, object)>(("displayName", (object)parent.GetDisplayName())));
				return;
			}
			int homeBtnStyle = GetHomeBtnStyle(viewName);
			tsUiHomeHelper.CreateHomeBtn(homeBtnStyle, snapSize);
		}
	}

	public void CreateHomeBtnFromView(UiViewBase view)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		EUiViewName name = view.ViewInfo.Name;
		if (HomeBtnModel.Instance.GetShowHomeBtn(name) && (view.ViewInfo.Type == ELayerType.Normal || view.ViewInfo.Type == ELayerType.Pop) && HomeBtnModel.Instance.GetNeedFindComponent(name))
		{
			if (!(ULGUIBPLibrary.GetComponentInChildren(view.GetRootActor(), TSubclassOf<UActorComponent>.op_Implicit(TsUiHomeHelper.StaticClass()), false) is TsUiHomeHelper tsUiHomeHelper))
			{
				HomeBtnModel.Instance.AddViewNameToNoFindComponent(name);
				return;
			}
			int homeBtnStyle = GetHomeBtnStyle(name);
			tsUiHomeHelper.CreateHomeBtn(homeBtnStyle);
		}
	}

	private int GetHomeBtnStyle(EUiViewName viewName)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable uiShowConfig = UiViewConfig.Instance.GetUiShowConfig(viewName);
		if (!uiShowConfig.HasValue)
		{
			return 1;
		}
		UiShow valueOrDefault = uiShowConfig.GetValueOrDefault();
		return valueOrDefault.HomeBtnStyle;
	}

	public static HomeBtnController GetOrCreateInstance()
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
		_Instance = new HomeBtnController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static HomeBtnController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

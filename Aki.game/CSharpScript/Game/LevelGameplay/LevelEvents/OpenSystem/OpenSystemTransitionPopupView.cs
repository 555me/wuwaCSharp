using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.PlotView;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents.OpenSystem;

public class OpenSystemTransitionPopupView : OpenSystemBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteOpenView_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public OpenSystemBoard inParams;

		public GeneralContext context;

		public OpenSystemTransitionPopupView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OpenSystemTransitionPopupView openSystemTransitionPopupView = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018f;
				}
				ITransitionPopupConfig transitionPopupConfig = inParams.TransitionPopupConfig;
				GeneralContext generalContext = context;
				bool flag = generalContext != null && generalContext.Type == EGeneralContextType.Plot;
				EUiViewName? eUiViewName;
				object param;
				if (transitionPopupConfig != null)
				{
					eUiViewName = openSystemTransitionPopupView.GetViewNameByPopupConfig(transitionPopupConfig);
					if (eUiViewName.HasValue)
					{
						param = openSystemTransitionPopupView.BuildViewParams(eUiViewName.Value, transitionPopupConfig, flag);
						goto IL_00e3;
					}
					result = false;
				}
				else
				{
					Nullable config = ConfigTransitionPopupById.GetConfig(inParams.BoardId, true);
					if (config.HasValue)
					{
						eUiViewName = openSystemTransitionPopupView.GetViewNameByConfig(config.Value);
						param = new TransitionPopupViewParams
						{
							BoardId = inParams.BoardId,
							InPlot = flag,
							Duration = null
						};
						goto IL_00e3;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_00e3:
				CustomPromise<bool> promise = new CustomPromise<bool>();
				if (flag)
				{
					UiManager.Instance.OpenViewByPlot(eUiViewName.Value, param, (bool success, int _) =>
					{
						promise.SetResult(success);
					});
				}
				else
				{
					UiManager.Instance.OpenView(eUiViewName.Value, param, (bool success, int _) =>
					{
						promise.SetResult(success);
					});
				}
				val = promise.Promise.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 0);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteOpenView_003Ed__1>(ref val, ref this);
					return;
				}
				goto IL_018f;
				IL_018f:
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

	public OpenSystemTransitionPopupView(LevelEventOpenSystem eventBase)
		: base(eventBase)
	{
	}

	[AsyncStateMachine(typeof(_003CExecuteOpenView_003Ed__1))]
	public override UniTask<bool> ExecuteOpenView(OpenSystemBoard inParams, GeneralContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteOpenView_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.inParams = inParams;
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteOpenView_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override EUiViewName? GetViewName(OpenSystemBoard? inParams = null, GeneralContext? context = null)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (inParams == null)
		{
			return null;
		}
		if (inParams.TransitionPopupConfig != null)
		{
			return GetViewNameByPopupConfig(inParams.TransitionPopupConfig);
		}
		Nullable config = ConfigTransitionPopupById.GetConfig(inParams.BoardId, true);
		if (!config.HasValue)
		{
			return null;
		}
		return GetViewNameByConfig(config.Value);
	}

	private EUiViewName? GetViewNameByPopupConfig(ITransitionPopupConfig popupConfig)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected I4, but got Unknown
		ETransitionPopupStyleType type = popupConfig.PopupStyle.Type;
		return (int)type switch
		{
			0 => (EUiViewName?)EUiViewName.PlotHintView, 
			1 => EUiViewName.TransitionPopupView, 
			2 => EUiViewName.PlotWordArtView, 
			_ => null, 
		};
	}

	private object BuildViewParams(EUiViewName viewName, ITransitionPopupConfig popupConfig, bool inPlot)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ITransitionPopupStyle popupStyle = popupConfig.PopupStyle;
		if ((int)popupStyle.Type == 2)
		{
			return new PlotWordArtViewParams
			{
				Config = ((ITransitionPopupArtText)popupStyle).ArtTextType,
				Duration = popupConfig.Duration
			};
		}
		return new TransitionPopupViewParams
		{
			Style = popupStyle,
			InPlot = inPlot,
			Duration = popupConfig.Duration
		};
	}

	private EUiViewName GetViewNameByConfig(TransitionPopup config)
	{
		if (config.Style == 2)
		{
			return EUiViewName.PlotHintView;
		}
		return EUiViewName.TransitionPopupView;
	}
}

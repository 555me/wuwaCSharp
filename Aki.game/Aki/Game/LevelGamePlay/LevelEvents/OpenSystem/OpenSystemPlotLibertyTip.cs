using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Game.Module.Plot.PlotView;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.LevelEvents;
using CSharpScript.Game.LevelGamePlay.LevelEvents.OpenSystem;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace Aki.Game.LevelGamePlay.LevelEvents.OpenSystem;

public class OpenSystemPlotLibertyTip : OpenSystemBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteOpenView_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public OpenSystemBoard inParams;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f5;
				}
				INewspaperConfig newspaperConfig = inParams.NewspaperConfig;
				if (newspaperConfig != null)
				{
					INewspaperFloatingTextConfig floatingTextConfig = newspaperConfig.FloatingTextConfig;
					PlotLibertyTipViewData param = new PlotLibertyTipViewData
					{
						TextureId = newspaperConfig.Texture,
						HasFloatingText = (floatingTextConfig != null),
						TextId = ((floatingTextConfig != null) ? floatingTextConfig.TextKey : null),
						TipPrefabId = ((floatingTextConfig != null) ? floatingTextConfig.UiPrefabId : null)
					};
					val = UiManager.Instance.OpenViewAsync(EUiViewName.PlotLibertyTipView, param).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CExecuteOpenView_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_00f5;
				}
				Log.Instance.Error((ELogModule)115, (ELogAuthor)119, "OpenSystemPlotLibertyTip: 气口ui配置(NewspaperConfig)为空！！", default(ReadOnlySpan<(string, object)>));
				result = false;
				goto end_IL_0007;
				IL_00f5:
				result = val.GetResult().HasValue;
				end_IL_0007:;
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

	public OpenSystemPlotLibertyTip(LevelEventOpenSystem eventBase)
		: base(eventBase)
	{
	}

	[AsyncStateMachine(typeof(_003CExecuteOpenView_003Ed__1))]
	public override UniTask<bool> ExecuteOpenView(OpenSystemBoard inParams, GeneralContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteOpenView_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.inParams = inParams;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteOpenView_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override EUiViewName? GetViewName(OpenSystemBoard? inParams = null, GeneralContext? context = null)
	{
		return EUiViewName.PlotLibertyTipView;
	}
}

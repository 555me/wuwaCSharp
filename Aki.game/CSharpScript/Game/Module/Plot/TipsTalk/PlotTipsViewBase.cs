using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.TipsTalk;

public class PlotTipsViewBase : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotTipsViewBase _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotTipsViewBase plotTipsViewBase = _003C_003E4__this;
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
						goto IL_00d2;
					}
					plotTipsViewBase.LastHide = true;
					val = plotTipsViewBase.HideAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseAsync_003Ed__20>(ref val, ref this);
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
				val = plotTipsViewBase.DestroyAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseAsync_003Ed__20>(ref val, ref this);
					return;
				}
				goto IL_00d2;
				IL_00d2:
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
	private struct _003COnCreateAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotTipsViewBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Expected Obj, but got Unknown
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotTipsViewBase plotTipsViewBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013e;
				}
				List<CustomPromise> list = new List<CustomPromise>();
				if (plotTipsViewBase.UiParam?.TipsTalkTexturePaths != null)
				{
					Dictionary<int, string>.Enumerator enumerator = plotTipsViewBase.UiParam.TipsTalkTexturePaths.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PlotTipsViewBase plotTipsViewBase2 = plotTipsViewBase;
							KeyValuePair<int, string> pair = enumerator.Current;
							CustomPromise loadPromise = new CustomPromise();
							list.Add(loadPromise);
							ResourceSystem.Instance.LoadAsync<UTexture>(pair.Value, (Action<UTexture, string>)((UTexture? asset, string _) =>
							{
								if (ObjectUtils.IsValid((UObject)(object)asset))
								{
									plotTipsViewBase2.TextureCache[pair.Key] = asset;
								}
								loadPromise.SetResult();
							}), 100, "js_undefined");
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list.ConvertAll((CustomPromise p) =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						return p.Promise;
					}));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_013e;
				}
				goto end_IL_000e;
				IL_013e:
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
	private struct _003COnHideAsyncImplementImplement_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotTipsViewBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotTipsViewBase plotTipsViewBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0085;
				}
				if (plotTipsViewBase.LastHide)
				{
					plotTipsViewBase.LastHide = false;
					UniTask val2 = plotTipsViewBase.PlaySequenceAsync("Close");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHideAsyncImplementImplement_003Ed__31>(ref val, ref this);
						return;
					}
					goto IL_0085;
				}
				goto end_IL_000e;
				IL_0085:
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
	private struct _003COnShowAsyncImplementImplement_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotTipsViewBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotTipsViewBase plotTipsViewBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0085;
				}
				if (plotTipsViewBase.FirstShow)
				{
					plotTipsViewBase.FirstShow = false;
					UniTask val2 = plotTipsViewBase.PlaySequenceAsync("Start");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnShowAsyncImplementImplement_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_0085;
				}
				goto end_IL_000e;
				IL_0085:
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
	private struct _003COpenAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PlotTipsViewBase _003C_003E4__this;

		public UiParam param;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotTipsViewBase plotTipsViewBase = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bb;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0181;
				}
				plotTipsViewBase.UiParam = param;
				UniTask val2;
				if (param != null && param.ViewName.HasValue)
				{
					plotTipsViewBase.FirstShow = true;
					val2 = plotTipsViewBase.CreateThenShowByResourceIdAsync(plotTipsViewBase.ResourceId, plotTipsViewBase.GetParentItem(), usePool: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_00bb;
				}
				result = false;
				goto end_IL_000e;
				IL_0181:
				val.GetResult();
				result = false;
				goto end_IL_000e;
				IL_00bb:
				val.GetResult();
				UiViewBase viewByName = UiManager.Instance.GetViewByName(param.ViewName.Value);
				if (viewByName == null)
				{
					Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "[PlotViewHud] 父界面已经不在，子界面直接关闭", new ReadOnlySpan<(string, object)>(("parent", (object)param.ViewName.Value)));
					val2 = plotTipsViewBase.CloseAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_0181;
				}
				viewByName.AddChild(plotTipsViewBase);
				if (viewByName.IsHideOrHiding)
				{
					Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[PlotViewHud] 父界面已经隐藏，attach时子界面主动隐藏", default(ReadOnlySpan<(string, object)>));
					plotTipsViewBase.Hide();
				}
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
	private struct _003CPlaySequenceAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotTipsViewBase _003C_003E4__this;

		public string sequenceName;

		public bool blockClick;

		public bool playReverse;

		public float? playRate;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotTipsViewBase plotTipsViewBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = plotTipsViewBase.LevelSequencePlayer.PlaySequenceAsync(sequenceName, stopPromise, blockClick, playReverse, playRate);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySequenceAsync_003Ed__32>(ref val2, ref this);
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

	private const int BREAK_TIME = 1000;

	private UiParam? UiParam;

	private ITalkItem? CurrentConfig;

	private TimerHandle? SubmitTimer;

	private bool IsHangInternal;

	private int PlotPlayEventResult;

	private int CallbackEnableId;

	private readonly Dictionary<int, UTexture> TextureCache = new Dictionary<int, UTexture>();

	private string CurLang = string.Empty;

	protected string ResourceId = string.Empty;

	protected UUITexture? IconItem;

	protected UUIText? SubtitleItem;

	protected UUIText? NameItem;

	protected string? OverrideAudioEventName;

	protected string? OverrideAudioSrcName;

	private LevelSequencePlayer? LevelSequencePlayer;

	public bool FirstShow;

	public bool LastHide;

	protected bool IsHang => IsHangInternal;

	[AsyncStateMachine(typeof(_003COpenAsync_003Ed__18))]
	public UniTask<bool> OpenAsync(UiParam param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected virtual UUIItem? GetParentItem()
	{
		return UiLayer.Instance.GetLayerRootUiItem(ELayerType.HUD);
	}

	[AsyncStateMachine(typeof(_003CCloseAsync_003Ed__20))]
	public UniTask CloseAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshSubtitle(ITalkItem talkItem)
	{
		UpdatePlotSubtitle(talkItem);
	}

	protected virtual void OnInit()
	{
	}

	private void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.UpdatePlotSubtitle, (Delegate)new Action<ITalkItem>(UpdatePlotSubtitle));
		EventSystem.Instance.Add(EEventName.HidePlotUi, (Delegate)new Action<bool>(HideAll));
		EventSystem.Instance.Add<bool>(EEventName.HangPlotViewHud, OnHangPlotViewHud);
		EventSystem.Instance.Add(EEventName.ClearPlotSubtitle, (Action)ClearPlotSubtitle);
	}

	private void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.UpdatePlotSubtitle, (Delegate)new Action<ITalkItem>(UpdatePlotSubtitle));
		EventSystem.Instance.Remove(EEventName.HidePlotUi, (Delegate)new Action<bool>(HideAll));
		EventSystem.Instance.Remove(EEventName.HangPlotViewHud, (Delegate)new Action<bool>(OnHangPlotViewHud));
		EventSystem.Instance.Remove(EEventName.ClearPlotSubtitle, (Action)ClearPlotSubtitle);
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__25))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		OnInit();
		if (PlotModel.Instance.CurTalkItem != null)
		{
			UpdatePlotSubtitle(PlotModel.Instance.CurTalkItem);
		}
		LevelSequencePlayer = new LevelSequencePlayer(GetOriginalItem());
		CurLang = LanguageSystem.Instance.PackageAudio;
	}

	protected override void OnAfterShow()
	{
		OnAddEventListener();
		OnHang(PlotModel.Instance.HangViewHud, bSetActive: false);
	}

	protected override void OnBeforeHide()
	{
		OnRemoveEventListener();
		if (!LastHide)
		{
			OnHang(isHang: true, bSetActive: false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		TextureCache.Clear();
		ClearPlotSubtitle();
		LevelSequencePlayer?.Clear();
		FlowController.Instance.CountDownSkip(enable: false);
	}

	[AsyncStateMachine(typeof(_003COnShowAsyncImplementImplement_003Ed__30))]
	protected override UniTask OnShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnShowAsyncImplementImplement_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnShowAsyncImplementImplement_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnHideAsyncImplementImplement_003Ed__31))]
	protected override UniTask OnHideAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHideAsyncImplementImplement_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHideAsyncImplementImplement_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlaySequenceAsync_003Ed__32))]
	protected UniTask PlaySequenceAsync(string sequenceName, bool blockClick = false, bool playReverse = false, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySequenceAsync_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sequenceName = sequenceName;
		obj.blockClick = blockClick;
		obj.playReverse = playReverse;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySequenceAsync_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void UpdatePlotSubtitle(ITalkItem inPlotSubtitleInfo)
	{
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		if (SubmitTimer != null)
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[PlotTips] 语音完成或没有语音，恢复提交字幕定时", default(ReadOnlySpan<(string, object)>));
			SubmitTimer.Resume();
			return;
		}
		if (CurrentConfig != inPlotSubtitleInfo)
		{
			CurrentConfig = inPlotSubtitleInfo;
			PlayAkEvent();
			string flowConfigLocalText = PublicUtil.Instance.GetFlowConfigLocalText(CurrentConfig.TidTalk ?? string.Empty);
			string text = PlotModel.Instance.PlotTextReplacer.Replace(flowConfigLocalText, needClear: true) ?? string.Empty;
			UUIText? subtitleItem = SubtitleItem;
			if (subtitleItem != null)
			{
				subtitleItem.SetText(text, true);
			}
			UTexture val = null;
			if (CurrentConfig.WhoId.HasValue && TextureCache.TryGetValue(CurrentConfig.WhoId.Value, out UTexture value))
			{
				val = value;
			}
			if (val != null)
			{
				UUITexture? iconItem = IconItem;
				if (iconItem != null)
				{
					((UUITextureBase)iconItem).SetTexture(val);
				}
			}
			else
			{
				FlowController.Instance.LogError("[PlotTips] 没有头像", default(ReadOnlySpan<(string, object)>));
			}
			string configTextByTable = PublicUtil.Instance.GetConfigTextByTable(ETableText.SpeakerName, inPlotSubtitleInfo.WhoId);
			if (!StringUtils.IsEmpty(configTextByTable))
			{
				UUIText? nameItem = NameItem;
				if (nameItem != null)
				{
					nameItem.SetText(configTextByTable, true);
				}
			}
			else
			{
				FlowController.Instance.LogError("[PlotTips] 没有对话人", default(ReadOnlySpan<(string, object)>));
			}
			Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[PlotTips] 字幕:", new ReadOnlySpan<(string, object)>(("Text", (object)text)));
		}
		if (CurLang != LanguageSystem.Instance.PackageAudio)
		{
			if (PlotPlayEventResult != 0)
			{
				CallbackEnableId++;
				AudioSystem.Instance.ExecuteAction(PlotPlayEventResult, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
				{
					TransitionDuration = 0
				});
				PlotPlayEventResult = 0;
			}
			CurLang = LanguageSystem.Instance.PackageAudio;
		}
		if (!PlayTalkAudio() && !PlayTone())
		{
			ICaptionParam captionParams = CurrentConfig.CaptionParams;
			SubmitSubtitle(((captionParams != null) ? captionParams.TotalTime : ((float?)null)) ?? PlotModel.Instance.PlotGlobalConfig.DefaultDurationPrompt);
		}
	}

	private void SubmitSubtitle(float delay, bool needPause = false)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("delay", delay);
		buffer[1] = ("isPause", needPause);
		instance.Info((ELogModule)115, (ELogAuthor)27, "[PlotTips] 开始延迟完成字幕", (ReadOnlySpan<(string, object)>)buffer);
		SubmitTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			ITalkItem currentConfig = CurrentConfig;
			ClearPlotSubtitle();
			FlowController.Instance.FlowShowTalk.SubmitSubtitle(currentConfig);
		}), (float)(long)(delay * 1000f), (Stat)null, (string)null, true, 1f);
		if (needPause)
		{
			SubmitTimer.Pause();
		}
	}

	private void PauseSubtitle()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[PlotTips] 暂停字幕", default(ReadOnlySpan<(string, object)>));
		TimerHandle? submitTimer = SubmitTimer;
		if (submitTimer != null)
		{
			submitTimer.Pause();
		}
		if (PlotPlayEventResult != 0)
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[PlotTips] 暂停音频播放", default(ReadOnlySpan<(string, object)>));
			AudioSystem.Instance.ExecuteAction(PlotPlayEventResult, (EAudioActionType)1, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 1000
			});
		}
	}

	private void HideAll(bool isHidden)
	{
		SetUiActive(!isHidden);
	}

	private void OnHangPlotViewHud(bool isHang)
	{
		OnHang(isHang);
	}

	private void OnHang(bool isHang = false, bool bSetActive = true)
	{
		if (IsHangInternal == isHang || (!isHang && IsHideOrHiding))
		{
			return;
		}
		IsHangInternal = isHang;
		if (isHang)
		{
			if (bSetActive)
			{
				SetUiActive(visibility: false);
			}
			PauseSubtitle();
			FlowController.Instance.CountDownSkip(enable: true);
			return;
		}
		if (bSetActive)
		{
			SetUiActive(visibility: true);
		}
		if (PlotModel.Instance.CurTalkItem != null)
		{
			UpdatePlotSubtitle(PlotModel.Instance.CurTalkItem);
		}
		FlowController.Instance.CountDownSkip(enable: false);
	}

	private void ClearPlotSubtitle()
	{
		TimerHandle? submitTimer = SubmitTimer;
		if (submitTimer != null)
		{
			submitTimer.Remove();
		}
		SubmitTimer = null;
		CurrentConfig = null;
		if (PlotPlayEventResult != 0)
		{
			AudioSystem.Instance.ExecuteAction(PlotPlayEventResult, (EAudioActionType)0, (Nullable)null);
		}
		PlotPlayEventResult = 0;
		CallbackEnableId++;
	}

	private bool PlayTalkAudio()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		ITalkItem? currentConfig = CurrentConfig;
		Nullable val = ((((currentConfig != null) ? currentConfig.PlayVoice : ((bool?)null)) == true) ? ConfigPlotAudioById.GetConfig(CurrentConfig.TidTalk, true) : ((Nullable)null));
		if (!val.HasValue)
		{
			return false;
		}
		PlotAudio value = val.Value;
		Nullable config = ConfigExternalSourceSettingById.GetConfig(value.ExternalSourceSetting, true);
		string mediaName = PlotAudioModel.Instance.GetExternalSourcesMediaName(val.Value);
		AudioSystem instance = AudioSystem.Instance;
		ExternalSourceSetting value2 = config.Value;
		string text = instance.parseAudioEventPath(value2.SubtitleEvent);
		if (PlotPlayEventResult == 0)
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[PlotTips] 语音播放", new ReadOnlySpan<(string, object)>(("mediaName", (object)mediaName)));
			CallbackEnableId++;
			int id = CallbackEnableId;
			AudioSystem instance2 = AudioSystem.Instance;
			string? obj = OverrideAudioEventName ?? text;
			AActor? obj2 = UiParam?.AudioAttachActor;
			PostEventArgs value3 = default;
			string text2 = OverrideAudioSrcName;
			if (text2 == null)
			{
				value2 = config.Value;
				text2 = value2.SubtitleSrc;
			}
			value3.ExternalSourceName = text2;
			value3.ExternalSourceMediaName = mediaName;
			value3.CallbackMask = (ECallbackMask)1;
			value3.CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
			{
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				//IL_005d: Unknown result type (might be due to invalid IL or missing references)
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("mediaName", mediaName);
				buffer[1] = ("callbackType", callbackType);
				instance3.Info((ELogModule)115, (ELogAuthor)27, "[PlotTips] 语音播放完成回调", (ReadOnlySpan<(string, object)>)buffer);
				if ((int)callbackType == 0 && id == CallbackEnableId)
				{
					PlotPlayEventResult = 0;
					PlotTipsViewBase plotTipsViewBase = this;
					ICaptionParam captionParams = CurrentConfig.CaptionParams;
					plotTipsViewBase.SubmitSubtitle(((captionParams != null) ? captionParams.IntervalTime : ((float?)null)) ?? PlotModel.Instance.PlotGlobalConfig.AudioEndWaitTimePrompt, IsHangInternal);
				}
			};
			PlotPlayEventResult = instance2.PostEvent(obj, obj2, (Nullable)value3);
		}
		else
		{
			AudioSystem.Instance.ExecuteAction(PlotPlayEventResult, (EAudioActionType)2, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 1000
			});
			Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[PlotTips] 恢复音频播放", new ReadOnlySpan<(string, object)>(("mediaName", (object)mediaName)));
		}
		return true;
	}

	private bool PlayTone()
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		ITalkItem? currentConfig = CurrentConfig;
		if (((currentConfig != null) ? currentConfig.UniversalTone : null) == null)
		{
			return false;
		}
		int? timberId = CurrentConfig.UniversalTone.TimberId;
		int? num;
		if (!timberId.HasValue)
		{
			Nullable config = ConfigSpeakerById.GetConfig(CurrentConfig.WhoId.Value, true);
			if (!config.HasValue)
			{
				num = null;
			}
			else
			{
				Speaker valueOrDefault = config.GetValueOrDefault();
				num = valueOrDefault.TimberId;
			}
		}
		else
		{
			num = timberId;
		}
		int? num2 = num;
		int universalToneId = CurrentConfig.UniversalTone.UniversalToneId;
		if (!num2.HasValue || universalToneId == 0)
		{
			FlowController.Instance.LogError("语气配置无效", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Nullable config2 = ConfigInterjectionByTimberIdAndUniversalToneId.GetConfig(num2.Value, universalToneId, true);
		if (!config2.HasValue)
		{
			FlowController instance = FlowController.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("timberId", num2.Value);
			buffer[1] = ("tone", universalToneId);
			instance.LogError("无法获取语气配置", buffer);
			return false;
		}
		AudioSystem instance2 = AudioSystem.Instance;
		Interjection value = config2.Value;
		string eventName = instance2.parseAudioEventPath(value.AkEvent);
		if (PlotPlayEventResult == 0)
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[PlotTips] 语气播放", new ReadOnlySpan<(string, object)>(("event", (object)eventName)));
			CallbackEnableId++;
			int id = CallbackEnableId;
			PlotPlayEventResult = AudioSystem.Instance.PostEvent(eventName, (AActor)null, (Nullable)new PostEventArgs
			{
				CallbackMask = (ECallbackMask)1,
				CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
				{
					//IL_002c: Unknown result type (might be due to invalid IL or missing references)
					Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[PlotTips] 语气播放完成回调", new ReadOnlySpan<(string, object)>(("event", (object)eventName)));
					if ((int)callbackType == 0 && id == CallbackEnableId)
					{
						PlotPlayEventResult = 0;
						PlotTipsViewBase plotTipsViewBase = this;
						ICaptionParam captionParams = CurrentConfig.CaptionParams;
						plotTipsViewBase.SubmitSubtitle(((captionParams != null) ? captionParams.IntervalTime : ((float?)null)) ?? PlotModel.Instance.PlotGlobalConfig.AudioEndWaitTimePrompt, IsHangInternal);
					}
				}
			});
		}
		else
		{
			AudioSystem.Instance.ExecuteAction(PlotPlayEventResult, (EAudioActionType)2, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 1000
			});
		}
		return true;
	}

	private void PlayAkEvent()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		IPostAkEventType talkAkEvent = CurrentConfig.TalkAkEvent;
		if (talkAkEvent == null)
		{
			return;
		}
		if ((int)talkAkEvent.Type == 0)
		{
			IPostAkEventGlobal val = (IPostAkEventGlobal)(object)((talkAkEvent is IPostAkEventGlobal) ? talkAkEvent : null);
			string text = AudioSystem.Instance.parseAudioEventPath(val.AkEvent);
			if (!string.IsNullOrEmpty(text))
			{
				AudioSystem.Instance.PostEvent(text);
			}
		}
		else
		{
			if ((int)talkAkEvent.Type != 1)
			{
				return;
			}
			IPostAkEventTargeted val2 = (IPostAkEventTargeted)(object)((talkAkEvent is IPostAkEventTargeted) ? talkAkEvent : null);
			string text2 = AudioSystem.Instance.parseAudioEventPath(val2.AkEvent);
			if (string.IsNullOrEmpty(text2))
			{
				return;
			}
			int entityId = val2.EntityId;
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(entityId);
			if (entityByPbDataId == null)
			{
				Log.Instance.Error((ELogModule)10, (ELogAuthor)27, "实体不存在", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
				return;
			}
			AActor val3 = ((Entity)entityByPbDataId.Entity).GetComponent<BaseActorComponent>()?.Owner;
			if (val3 == null || !((UnrealObject)val3).IsValid())
			{
				Log.Instance.Error((ELogModule)10, (ELogAuthor)27, "未能获取到该实体对应的有效Actor", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
			}
			else
			{
				AudioSystem.Instance.PostEvent(text2, val3, (Nullable)null);
			}
		}
	}

	protected EUiViewName? GetViewName()
	{
		return UiParam?.ViewName;
	}
}

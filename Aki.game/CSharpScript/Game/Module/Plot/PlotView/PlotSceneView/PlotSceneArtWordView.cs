using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView.PlotSceneView;

public class PlotSceneArtWordView : SceneUiView
{
	private enum EComponents
	{
		TxtName,
		PnlName,
		PnlLayout,
		PnlNameA,
		PnlNameB
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public Nullable config;

		public string[] lines;

		public float fontSize;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CClearLinePanelsAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotSceneArtWordView _003C_003E4__this;

		private Awaiter<bool[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotSceneArtWordView plotSceneArtWordView = _003C_003E4__this;
			try
			{
				Awaiter<bool[]> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b6;
				}
				if (plotSceneArtWordView.LinePanels.Count != 0)
				{
					List<PlotSceneArtWordTextPanel> list = new List<PlotSceneArtWordTextPanel>(plotSceneArtWordView.LinePanels);
					plotSceneArtWordView.LinePanels.Clear();
					val = UniTask.WhenAll<bool>(EnumerableAsyncExtensions.Select<PlotSceneArtWordTextPanel, bool>((IEnumerable<PlotSceneArtWordTextPanel>)list, (Func<PlotSceneArtWordTextPanel, UniTask<bool>>)((PlotSceneArtWordTextPanel panel) =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						return panel.DestroyAsync();
					}))).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003CClearLinePanelsAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_00b6;
				}
				goto end_IL_000e;
				IL_00b6:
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
	private struct _003CInitText_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotSceneArtWordView _003C_003E4__this;

		private _003C_003Ec__DisplayClass15_0 _003C_003E8__1;

		private UUIItem _003Clayout_003E5__2;

		private float _003ClayoutScale_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_045a: Unknown result type (might be due to invalid IL or missing references)
			//IL_045f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0467: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_0295: Unknown result type (might be due to invalid IL or missing references)
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_041c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0421: Unknown result type (might be due to invalid IL or missing references)
			//IL_0425: Unknown result type (might be due to invalid IL or missing references)
			//IL_042a: Unknown result type (might be due to invalid IL or missing references)
			//IL_043f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0441: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0402: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotSceneArtWordView plotSceneArtWordView = _003C_003E4__this;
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
						goto IL_0476;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass15_0();
					plotSceneArtWordView.SpaceMarkWatcher.Stop();
					val2 = plotSceneArtWordView.ClearLinePanelsAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitText_003Ed__15>(ref val, ref this);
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
				plotSceneArtWordView.Config = null;
				plotSceneArtWordView.MultiLine = false;
				string openParamString = plotSceneArtWordView.GetOpenParamString();
				if (string.IsNullOrEmpty(openParamString) || !int.TryParse(openParamString, out var result))
				{
					Log.Instance.Error((ELogModule)164, (ELogAuthor)75, "[PlotSceneArtWordView]打开参数不是合法的配置id", new ReadOnlySpan<(string, object)>(("param", (object)openParamString)));
				}
				else
				{
					_003C_003E8__1.config = ConfigFloatingSubtitle3DById.GetConfig(result, true);
					if (!_003C_003E8__1.config.HasValue)
					{
						Log.Instance.Error((ELogModule)164, (ELogAuthor)75, "[PlotSceneArtWordView]漂浮字幕配置不存在", new ReadOnlySpan<(string, object)>(("id", (object)result)));
					}
					else
					{
						plotSceneArtWordView.Config = _003C_003E8__1.config;
						UUIText text = plotSceneArtWordView.GetText(0);
						UUIItem? item = plotSceneArtWordView.GetItem(1);
						_003Clayout_003E5__2 = plotSceneArtWordView.GetItem(2);
						UUIItem item2 = plotSceneArtWordView.GetItem(3);
						UUIItem item3 = plotSceneArtWordView.GetItem(4);
						if (item2 != null)
						{
							item2.SetUIActive(false);
						}
						if (item3 != null)
						{
							item3.SetUIActive(false);
						}
						if (item != null)
						{
							item.SetUIActive(false);
						}
						UUIItem val3 = _003Clayout_003E5__2;
						if (val3 != null)
						{
							val3.SetUIActive(false);
						}
						_003C_003E8__1.fontSize = FloatingSubtitleLanguageUtil.Instance.GetFontSize(_003C_003E8__1.config.Value);
						_003C_003Ec__DisplayClass15_0 obj = _003C_003E8__1;
						FloatingSubtitle3D value = _003C_003E8__1.config.Value;
						obj.lines = (ConfigMultiTextLang.GetLocalTextNew(value.TextKey, (string)null) ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries);
						plotSceneArtWordView.MultiLine = _003C_003E8__1.lines.Length > 1;
						if (!plotSceneArtWordView.MultiLine)
						{
							LguiUtil instance = LguiUtil.Instance;
							value = _003C_003E8__1.config.Value;
							instance.SetLocalTextNew(text, value.TextKey);
							value = _003C_003E8__1.config.Value;
							if (!string.IsNullOrEmpty(value.Color) && text != null)
							{
								value = _003C_003E8__1.config.Value;
								((UUIItem)text).SetColor(FColor.FromHex(value.Color));
							}
							if (_003C_003E8__1.fontSize > 0f)
							{
								if (text != null)
								{
									text.SetFontSize(_003C_003E8__1.fontSize);
								}
								if (text != null)
								{
									((UUIItem)text).SetWidth(_003C_003E8__1.fontSize);
								}
								FloatingSubtitleLanguageUtil.Instance.EnableTextAdaptSize(text);
							}
							plotSceneArtWordView.SpaceMarkWatcher.Start(text);
						}
						else if (_003Clayout_003E5__2 != null)
						{
							_003ClayoutScale_003E5__3 = FloatingSubtitleLanguageUtil.Instance.GetLayoutScale(_003C_003E8__1.fontSize);
							plotSceneArtWordView.ScaleTemplateWidth(item2, ref plotSceneArtWordView.BaseTemplateWidthA, _003ClayoutScale_003E5__3);
							plotSceneArtWordView.ScaleTemplateWidth(item3, ref plotSceneArtWordView.BaseTemplateWidthB, _003ClayoutScale_003E5__3);
							List<UniTask> list = new List<UniTask>();
							for (int num2 = _003C_003E8__1.lines.Length - 1; num2 >= 0; num2--)
							{
								_003C_003Ec__DisplayClass15_0 obj2 = _003C_003E8__1;
								UUIItem val4 = ((num2 % 2 == 0) ? item3 : item2);
								AActor val5 = ((val4 != null) ? LguiUtil.Instance.DuplicateActor(((UActorComponent)val4).GetOwner(), (USceneComponent?)(object)_003Clayout_003E5__2) : null);
								if (val5 != null)
								{
									PlotSceneArtWordTextPanel panel = new PlotSceneArtWordTextPanel();
									plotSceneArtWordView.LinePanels.Add(panel);
									int lineIndex = num2;
									list.Add(UniTaskExtensions.ContinueWith(panel.CreateByActorAsync(val5), (Action)(() =>
									{
										//IL_0011: Unknown result type (might be due to invalid IL or missing references)
										panel.ApplyConfig(obj2.config.Value, obj2.lines[lineIndex], obj2.fontSize);
										panel.Show();
									})));
								}
							}
							val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitText_003Ed__15>(ref val, ref this);
								return;
							}
							goto IL_0476;
						}
					}
				}
				goto end_IL_000e;
				IL_0476:
				val.GetResult();
				plotSceneArtWordView.ApplyLayoutSpacing(_003Clayout_003E5__2, _003ClayoutScale_003E5__3);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Clayout_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Clayout_003E5__2 = null;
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
	private struct _003COnBeforeHideAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotSceneArtWordView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotSceneArtWordView plotSceneArtWordView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0096;
				}
				if (!plotSceneArtWordView.WaitToDestroy && plotSceneArtWordView.TextSequencePlayer != null)
				{
					UniTask val2 = plotSceneArtWordView.TextSequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_0096;
				}
				goto end_IL_000e;
				IL_0096:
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
	private struct _003COnBeforeShowAsyncImplementImplement_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotSceneArtWordView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotSceneArtWordView plotSceneArtWordView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = plotSceneArtWordView.InitText();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplementImplement_003Ed__10>(ref val2, ref this);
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

	private LevelSequencePlayer? TextSequencePlayer;

	private readonly List<PlotSceneArtWordTextPanel> LinePanels = new List<PlotSceneArtWordTextPanel>();

	private bool MultiLine;

	private Nullable Config;

	private float? BaseLayoutSpacing;

	private float? BaseTemplateWidthA;

	private float? BaseTemplateWidthB;

	private readonly FloatingSubtitleSpaceMarkWatcher SpaceMarkWatcher = new FloatingSubtitleSpaceMarkWatcher();

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplementImplement_003Ed__10))]
	protected override UniTask OnBeforeShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplementImplement_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplementImplement_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		AActor? rootActor = GetRootActor();
		UActorComponent obj = ((rootActor != null) ? rootActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILangToPrefabComp.StaticClass())) : null);
		UActorComponent obj2 = ((obj is UUILangToPrefabComp) ? obj : null);
		UUIItem val = ((obj2 != null) ? ((UUILangToPrefabComp)obj2).GetRootItem() : null);
		if (val == null)
		{
			return;
		}
		TextSequencePlayer = new LevelSequencePlayer(val);
		if (Config.HasValue)
		{
			FloatingSubtitle3D value = Config.Value;
			if (!string.IsNullOrEmpty(value.Audio))
			{
				AudioSystem instance = AudioSystem.Instance;
				value = Config.Value;
				instance.PostEvent(value.Audio);
			}
		}
	}

	protected override void OnAfterShow()
	{
		UUIItem? val = (MultiLine ? GetItem(2) : GetItem(1));
		if (val != null)
		{
			val.SetUIActive(true);
		}
		TextSequencePlayer?.PlayLevelSequenceByName("Start");
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__13))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		SpaceMarkWatcher.Stop();
		foreach (PlotSceneArtWordTextPanel linePanel in LinePanels)
		{
			linePanel.Destroy();
		}
		LinePanels.Clear();
		TextSequencePlayer?.Clear();
		TextSequencePlayer = null;
	}

	[AsyncStateMachine(typeof(_003CInitText_003Ed__15))]
	private UniTask InitText()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitText_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitText_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ScaleTemplateWidth(UUIItem? template, ref float? baseWidth, float scale)
	{
		if (template != null)
		{
			float valueOrDefault = baseWidth.GetValueOrDefault();
			if (!baseWidth.HasValue)
			{
				valueOrDefault = template.GetWidth();
				baseWidth = valueOrDefault;
			}
			template.SetWidth(baseWidth.Value * scale);
		}
	}

	private void ApplyLayoutSpacing(UUIItem layout, float scale)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)layout).GetOwner();
		UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIHorizontalLayout.StaticClass())) : null);
		UUIHorizontalLayout val = (UUIHorizontalLayout)(object)((obj is UUIHorizontalLayout) ? obj : null);
		if (val == null)
		{
			Log.Instance.Warn((ELogModule)164, (ELogAuthor)75, "[PlotSceneArtWordView]PnlLayout上找不到UIHorizontalLayout, 间距不缩放", default(ReadOnlySpan<(string, object)>));
			return;
		}
		float valueOrDefault = BaseLayoutSpacing.GetValueOrDefault();
		if (!BaseLayoutSpacing.HasValue)
		{
			valueOrDefault = val.GetSpacing();
			BaseLayoutSpacing = valueOrDefault;
		}
		val.SetSpacing(BaseLayoutSpacing.Value * scale);
	}

	[AsyncStateMachine(typeof(_003CClearLinePanelsAsync_003Ed__18))]
	private UniTask ClearLinePanelsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CClearLinePanelsAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClearLinePanelsAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}

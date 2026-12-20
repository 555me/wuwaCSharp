using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.StaticScene.Preprocessor;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class PlotArtWord2dView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponents
	{
		ItemContent,
		ItemText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateTextPanelAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotArtWord2dTextPanel panel;

		public AActor copyActor;

		public string tag;

		public float languageScale;

		public PlotArtWord2dView _003C_003E4__this;

		public FMovieSceneObjectBindingID bindingId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotArtWord2dView plotArtWord2dView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = panel.CreateThenShowByActorAsync(copyActor);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTextPanelAsync_003Ed__24>(ref val2, ref this);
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
				panel.SetTextKey(tag);
				panel.ApplyLanguageScale(languageScale);
				panel.ApplySpaceMark();
				panel.SetTextAlpha(0f);
				AActor textActor = panel.GetTextActor();
				if (textActor == null)
				{
					Log.Instance.Error((ELogModule)115, (ELogAuthor)75, "[PlotArtWord2dView]复制体内找不到UIText节点", new ReadOnlySpan<(string, object)>(("tag", (object)tag)));
				}
				else
				{
					plotArtWord2dView.PendingBindings.Add((bindingId, textActor));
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
	private struct _003CCreateTextPanelsAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotArtWord2dView _003C_003E4__this;

		public UMovieScene movieScene;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0401: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03be: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_035c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotArtWord2dView plotArtWord2dView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0410;
				}
				UUIItem item = plotArtWord2dView.GetItem(0);
				UUIItem item2 = plotArtWord2dView.GetItem(1);
				if (item != null && item2 != null)
				{
					item2.SetUIActive(false);
					HashSet<string> hashSet = new HashSet<string>();
					TArray<FMovieSceneBinding> objectBindings = movieScene.ObjectBindings;
					for (int i = 0; i < objectBindings.Num(); i++)
					{
						FGuid objectGuid = objectBindings.Get(i).ObjectGuid;
						hashSet.Add($"{objectGuid.A}_{objectGuid.B}_{objectGuid.C}_{objectGuid.D}");
					}
					TMap<FName, FMovieSceneObjectBindingIDs> bindingGroups = movieScene.BindingGroups;
					string layoutTag = FloatingSubtitleLanguageDiffPreprocessor.Instance.GetLayoutTag();
					HashSet<string> hashSet2 = plotArtWord2dView.CollectBindingGuidsByTag(bindingGroups, "VT");
					HashSet<string> hashSet3 = plotArtWord2dView.CollectBindingGuidsByTag(bindingGroups, "HR");
					HashSet<string>.Enumerator enumerator = hashSet2.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							string current = enumerator.Current;
							if (hashSet3.Contains(current))
							{
								Log.Instance.Warn((ELogModule)115, (ELogAuthor)75, "[PlotArtWord2dView]同一绑定同时配置VT和HR标签", new ReadOnlySpan<(string, object)>(("bindingGuid", (object)current)));
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					HashSet<string> hashSet4 = ((layoutTag == "VT") ? hashSet2 : hashSet3);
					HashSet<string> hashSet5 = new HashSet<string>(hashSet2);
					hashSet5.UnionWith(hashSet3);
					Dictionary<string, float> scaleMap = FloatingSubtitleLanguageUtil.Instance.GetScaleMap(plotArtWord2dView.SequenceName);
					List<UniTask> list = new List<UniTask>();
					int maxIndex = bindingGroups.GetMaxIndex();
					for (int j = 0; j < maxIndex; j++)
					{
						if (!bindingGroups.IsValidIndex(j))
						{
							continue;
						}
						FName key = bindingGroups.GetKey(j);
						if (key == FName.op_Implicit((string)null))
						{
							continue;
						}
						string text = ((object)key/*cast due to constrained. prefix*/).ToString();
						if (FloatingSubtitleLanguageDiffPreprocessor.Instance.IsLayoutTag(text))
						{
							continue;
						}
						FMovieSceneObjectBindingIDs val2 = bindingGroups.Get(key);
						if ((UnrealScriptStructProxy)(object)val2 == (UnrealScriptStructProxy)null)
						{
							continue;
						}
						for (int k = 0; k < val2.IDs.Num(); k++)
						{
							FMovieSceneObjectBindingID val3 = val2.IDs.Get(k);
							FGuid guid = val3.Guid;
							string item3 = $"{guid.A}_{guid.B}_{guid.C}_{guid.D}";
							if (!hashSet.Contains(item3))
							{
								Log.Instance.Warn((ELogModule)115, (ELogAuthor)75, "[PlotArtWord2dView]BindingTag指向失效绑定, 已跳过", new ReadOnlySpan<(string, object)>(("tag", (object)text)));
							}
							else if (!hashSet5.Contains(item3) || hashSet4.Contains(item3))
							{
								AActor owner = ((UActorComponent)LguiUtil.Instance.CopyItem(item2, (USceneComponent?)(object)item)).GetOwner();
								PlotArtWord2dTextPanel plotArtWord2dTextPanel = new PlotArtWord2dTextPanel();
								plotArtWord2dView.TextPanels.Add(plotArtWord2dTextPanel);
								list.Add(plotArtWord2dView.CreateTextPanelAsync(plotArtWord2dTextPanel, owner, text, val3, scaleMap.TryGetValue(text, out var value) ? value : 1f));
							}
						}
					}
					if (list.Count > 0)
					{
						UniTask val4 = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTextPanelsAsync_003Ed__22>(ref val, ref this);
							return;
						}
						goto IL_0410;
					}
					Log.Instance.Warn((ELogModule)115, (ELogAuthor)75, "[PlotArtWord2dView]Sequence上没有任何有效BindingTag", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_0410:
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
	private struct _003CLoadSequenceAssetAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ULevelSequence> _003C_003Et__builder;

		public PlotArtWord2dView _003C_003E4__this;

		public string sequenceName;

		private FSequenceLoadedEvent _003ConLoaded_003E5__2;

		private Awaiter<ULevelSequence?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected Obj, but got Unknown
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotArtWord2dView plotArtWord2dView = _003C_003E4__this;
			ULevelSequence result;
			try
			{
				Awaiter<ULevelSequence> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ca;
				}
				if (plotArtWord2dView.RootActor != null)
				{
					UniTaskCompletionSource<ULevelSequence?> tcs = new UniTaskCompletionSource<ULevelSequence>();
					_003ConLoaded_003E5__2 = new FSequenceLoadedEvent();
					_003ConLoaded_003E5__2.Bind((Action<ULevelSequence>)((ULevelSequence? sequence) =>
					{
						tcs.TrySetResult(sequence);
					}));
					plotArtWord2dView.RootActor.LoadSequenceAssetAsyncByKey(sequenceName, ref _003ConLoaded_003E5__2);
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ULevelSequence>, _003CLoadSequenceAssetAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_00ca;
				}
				result = null;
				goto end_IL_000e;
				IL_00ca:
				ULevelSequence result2 = val.GetResult();
				((FScriptDelegate)_003ConLoaded_003E5__2).Unbind();
				result = result2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003ConLoaded_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003ConLoaded_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotArtWord2dView _003C_003E4__this;

		private PlotArtWord2dViewParams _003Cparam_003E5__2;

		private Awaiter<ULevelSequence?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotArtWord2dView plotArtWord2dView = _003C_003E4__this;
			try
			{
				Awaiter<ULevelSequence> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ce;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018b;
				}
				_003Cparam_003E5__2 = plotArtWord2dView.OpenParam as PlotArtWord2dViewParams;
				if (_003Cparam_003E5__2 != null && !string.IsNullOrEmpty(_003Cparam_003E5__2.SequenceName))
				{
					val = plotArtWord2dView.LoadSequenceAssetAsync(_003Cparam_003E5__2.SequenceName).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ULevelSequence>, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_00ce;
				}
				Log.Instance.Error((ELogModule)115, (ELogAuthor)75, "[PlotArtWord2dView]打开参数未指定SequenceName", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_00ce:
				ULevelSequence result = val.GetResult();
				UMovieScene val3 = ((result != null) ? result.MovieScene : null);
				if (val3 != null)
				{
					plotArtWord2dView.SequenceName = _003Cparam_003E5__2.SequenceName;
					plotArtWord2dView.CollectLoopSegments(val3);
					UniTask val4 = plotArtWord2dView.CreateTextPanelsAsync(val3);
					val2 = val4.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_018b;
				}
				Log.Instance.Error((ELogModule)115, (ELogAuthor)75, "[PlotArtWord2dView]Sequence资产加载失败", new ReadOnlySpan<(string, object)>(("sequenceName", (object)_003Cparam_003E5__2.SequenceName)));
				goto end_IL_000e;
				IL_018b:
				val2.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cparam_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cparam_003E5__2 = null;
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

	private readonly List<PlotArtWord2dTextPanel> TextPanels = new List<PlotArtWord2dTextPanel>();

	private ALevelSequenceActor? SequenceActor;

	private string SequenceName = string.Empty;

	private readonly List<(FMovieSceneObjectBindingID BindingId, AActor TextActor)> PendingBindings = new List<(FMovieSceneObjectBindingID, AActor)>();

	private List<(string StartLabel, string EndLabel)> Segments = new List<(string, string)>();

	private int CurSegmentIndex = -1;

	private bool ContentVisible = true;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected Obj, but got Unknown
		if (string.IsNullOrEmpty(SequenceName))
		{
			return;
		}
		AUIBaseActor? rootActor = RootActor;
		USequencePlayContext val = ((rootActor != null) ? rootActor.GetSequencePlayContextOfKey(SequenceName) : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)115, (ELogAuthor)75, "[PlotArtWord2dView]界面上找不到指定Sequence", new ReadOnlySpan<(string, object)>(("sequenceName", (object)SequenceName)));
			return;
		}
		val.bIsAsync = false;
		val.ExecutePlay();
		AUIBaseActor? rootActor2 = RootActor;
		SequenceActor = ((rootActor2 != null) ? rootActor2.GetSequencePlayerByKey(SequenceName) : null);
		if (SequenceActor == null)
		{
			Log.Instance.Error((ELogModule)115, (ELogAuthor)75, "[PlotArtWord2dView]Sequence播放器分配失败", new ReadOnlySpan<(string, object)>(("sequenceName", (object)SequenceName)));
			return;
		}
		foreach (var pendingBinding in PendingBindings)
		{
			ALevelSequenceActor? sequenceActor = SequenceActor;
			FMovieSceneObjectBindingID item = pendingBinding.BindingId;
			TArray<AActor> val2 = new TArray<AActor>();
			val2.Add(pendingBinding.TextActor);
			TArray<AActor> val3 = val2;
			sequenceActor.SetBinding(item, ref val3, false);
		}
		if (PendingBindings.Count > 0)
		{
			ULevelSequencePlayer sequencePlayer = SequenceActor.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).SetPlaybackPosition(new FMovieSceneSequencePlaybackParams
				{
					PositionType = (EMovieScenePositionType)0,
					UpdateMethod = (EUpdatePositionMethod)0
				});
			}
		}
		if (Segments.Count > 0)
		{
			CurSegmentIndex = 0;
			PlaySegment(CurSegmentIndex);
		}
	}

	[AsyncStateMachine(typeof(_003CLoadSequenceAssetAsync_003Ed__12))]
	private UniTask<ULevelSequence?> LoadSequenceAssetAsync(string sequenceName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSequenceAssetAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ULevelSequence>.Create();
		obj._003C_003E4__this = this;
		obj.sequenceName = sequenceName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSequenceAssetAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(OnOpenView));
		EventSystem.Instance.Add(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
		RefreshContentVisible();
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(OnOpenView));
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
	}

	protected override void OnBeforeDestroy()
	{
		ALevelSequenceActor? sequenceActor = SequenceActor;
		if (sequenceActor != null)
		{
			ULevelSequencePlayer sequencePlayer = sequenceActor.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).Stop();
			}
		}
		TextPanels.Clear();
		PendingBindings.Clear();
	}

	private void OnOpenView(EUiViewName viewName, int viewId)
	{
		RefreshContentVisible();
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		RefreshContentVisible();
	}

	private bool IsUiClean()
	{
		UiViewBase topView = UiModel.Instance.GetTopView(ELayerType.Normal);
		if (topView != null && !UiModel.Instance.CanShowPlotViewWhiteList.Contains(topView.ViewInfo.Name))
		{
			return false;
		}
		return UiModel.Instance.PopList.Count == 0;
	}

	private void RefreshContentVisible()
	{
		bool flag = IsUiClean();
		if (flag != ContentVisible)
		{
			UUIItem item = GetItem(0);
			if (item != null)
			{
				ContentVisible = flag;
				item.SetUIActive(flag);
			}
		}
	}

	public void SwitchToNextMark()
	{
		if (CurSegmentIndex + 1 >= Segments.Count)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)75, "[PlotArtWord2dView]已在最后一个循环段, 忽略切换标记信号", new ReadOnlySpan<(string, object)>(("curIndex", (object)CurSegmentIndex)));
			return;
		}
		CurSegmentIndex++;
		PlaySegment(CurSegmentIndex);
	}

	private void CollectLoopSegments(UMovieScene movieScene)
	{
		TArray<FMovieSceneMarkedFrame> markedFrames = movieScene.MarkedFrames;
		List<(string, int)> list = new List<(string, int)>();
		for (int i = 0; i < markedFrames.Num(); i++)
		{
			FMovieSceneMarkedFrame val = markedFrames.Get(i);
			list.Add((val.Label, val.FrameNumber.Value));
		}
		list.Sort(((string Label, int Frame) left, (string Label, int Frame) right) => left.Frame.CompareTo(right.Frame));
		if (list.Count % 2 != 0)
		{
			Log.Instance.Error((ELogModule)115, (ELogAuthor)75, "[PlotArtWord2dView]Sequence标记数不是偶数, 末尾标记被忽略", new ReadOnlySpan<(string, object)>(("count", (object)list.Count)));
		}
		Segments = new List<(string, string)>();
		for (int num = 0; num + 1 < list.Count; num += 2)
		{
			Segments.Add((list[num].Item1, list[num + 1].Item1));
		}
	}

	[AsyncStateMachine(typeof(_003CCreateTextPanelsAsync_003Ed__22))]
	private UniTask CreateTextPanelsAsync(UMovieScene movieScene)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTextPanelsAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.movieScene = movieScene;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTextPanelsAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private HashSet<string> CollectBindingGuidsByTag(TMap<FName, FMovieSceneObjectBindingIDs> bindingGroups, string tag)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		HashSet<string> hashSet = new HashSet<string>();
		FMovieSceneObjectBindingIDs val = default;
		if (!bindingGroups.TryGetValue(new FName(tag), ref val) || (UnrealScriptStructProxy)(object)val == (UnrealScriptStructProxy)null)
		{
			return hashSet;
		}
		for (int i = 0; i < val.IDs.Num(); i++)
		{
			FGuid guid = val.IDs.Get(i).Guid;
			hashSet.Add($"{guid.A}_{guid.B}_{guid.C}_{guid.D}");
		}
		return hashSet;
	}

	[AsyncStateMachine(typeof(_003CCreateTextPanelAsync_003Ed__24))]
	private UniTask CreateTextPanelAsync(PlotArtWord2dTextPanel panel, AActor copyActor, string tag, FMovieSceneObjectBindingID bindingId, float languageScale)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTextPanelAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.panel = panel;
		obj.copyActor = copyActor;
		obj.tag = tag;
		obj.bindingId = bindingId;
		obj.languageScale = languageScale;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTextPanelAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PlaySegment(int index)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		if (index >= 0 && index < Segments.Count)
		{
			ALevelSequenceActor? sequenceActor = SequenceActor;
			ULevelSequencePlayer val = ((sequenceActor != null) ? sequenceActor.SequencePlayer : null);
			if (val != null)
			{
				(string, string) tuple = Segments[index];
				((UMovieSceneSequencePlayer)val).PlayTo_Loop(new FMovieSceneSequencePlaybackParams
				{
					MarkedFrame = tuple.Item2,
					PositionType = (EMovieScenePositionType)2,
					UpdateMethod = (EUpdatePositionMethod)0
				}, tuple.Item1);
			}
		}
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.PreWarm;

public class ActivityPreWarmMainView : UiViewBase
{
	private class EComponents
	{
		public const int CaptionItem = 0;

		public const int CurrentNum = 1;

		public const int TitleTxt = 2;

		public const int ContentBg = 3;

		public const int ShadowIcon = 4;

		public const int TxtDesc = 5;

		public const int LoadingRoot = 6;

		public const int DetailRoot = 7;

		public const int BtnLeft = 8;

		public const int BtnRight = 9;

		public const int BtnExpand = 10;

		public const int BtnShrink = 11;

		public const int BtnJump = 12;

		public const int TexGlitch = 13;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadMaterial_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityPreWarmMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected Obj, but got Unknown
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityPreWarmMainView activityPreWarmMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010c;
				}
				ActivityPreWarmMainView activityPreWarmMainView2 = _003C_003E4__this;
				UniTaskCompletionSource loadPromise = new UniTaskCompletionSource();
				string text = ActivityPreWarmModel.Instance.GetCollectItemDataById(activityPreWarmMainView.CurrentId)?.GetParsingMatPath();
				if (!string.IsNullOrEmpty(text))
				{
					ResourceSystem.Instance.LoadAsync<UMaterialInterface>(text, (Action<UMaterialInterface, string>)((UMaterialInterface? material, string _) =>
					{
						UUITexture? texture = activityPreWarmMainView2.GetTexture(13);
						if (texture != null)
						{
							((UUIBatchGeometryRenderable)texture).SetCustomUIMaterial(material);
						}
						loadPromise.TrySetResult();
					}), (EResourceLoadPriority)102, activityPreWarmMainView.MemoryTag);
					UniTask task = loadPromise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadMaterial_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_010c;
				}
				Log.Instance.Error((ELogModule)296, (ELogAuthor)88, "获取活动预热收集项解析材质路径失败", new ReadOnlySpan<(string, object)>(("Id", (object)activityPreWarmMainView.CurrentId)));
				goto end_IL_000e;
				IL_010c:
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
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityPreWarmMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityPreWarmMainView activityPreWarmMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a9;
				}
				IActivityPreWarmParam activityPreWarmParam = activityPreWarmMainView.OpenParam as IActivityPreWarmParam;
				activityPreWarmMainView.CurrentId = activityPreWarmParam.Id;
				activityPreWarmMainView.IsParsing = activityPreWarmParam.IsParsing;
				activityPreWarmMainView.ActivityId = activityPreWarmParam.ActivityId.GetValueOrDefault();
				if (activityPreWarmMainView.IsParsing)
				{
					UniTask val2 = activityPreWarmMainView.LoadMaterial();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_00a9;
				}
				goto end_IL_000e;
				IL_00a9:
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

	private PopupCaptionItem CaptionItem;

	private UUIEffectTextAnimation TextAnimDataComp;

	private ULGUIPlayTweenComponent TextPlayTweenComp;

	private FLGUIPlayTweenCompleteDynamicDelegate TextPlayTweenEndCb;

	private FLGUIDelegateHandleWrapper TextPlayTweenEndCbWrapper;

	private int CurrentId;

	private bool IsParsing;

	private float ParsingDuration;

	private int ActivityId;

	private double LastTime;

	public ActivityPreWarmMainView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 5;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnClickBtnLeft));
		num++;
		span2[num] = (9, new Action(OnClickBtnRight));
		num++;
		span2[num] = (10, new Action(OnClickBtnExpand));
		num++;
		span2[num] = (11, new Action(OnClickBtnShrink));
		num++;
		span2[num] = (12, new Action(OnClickBtnJump));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadMaterial_003Ed__13))]
	private UniTask LoadMaterial()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadMaterial_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadMaterial_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitText()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((UActorComponent)GetText(5)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIEffectTextAnimation.StaticClass()));
		TextAnimDataComp = (UUIEffectTextAnimation)(object)((componentByClass is UUIEffectTextAnimation) ? componentByClass : null);
		UActorComponent componentByClass2 = ((UActorComponent)GetText(5)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		TextPlayTweenComp = (ULGUIPlayTweenComponent)(object)((componentByClass2 is ULGUIPlayTweenComponent) ? componentByClass2 : null);
		UUIEffectTextAnimation textAnimDataComp = TextAnimDataComp;
		if (textAnimDataComp != null)
		{
			textAnimDataComp.SetSelectorOffset(1f);
		}
		TextPlayTweenEndCb = DelegateUtils.ToManualReleaseDelegate<FLGUIPlayTweenCompleteDynamicDelegate>((Delegate)new Action(OnTweenEnd));
		TextPlayTweenEndCbWrapper = TextPlayTweenComp.GetPlayTween().RegisterOnComplete(ref TextPlayTweenEndCb);
		((UUIItem)GetText(5)).SetUIActive(false);
	}

	private void ShowText()
	{
		if (TextAnimDataComp == null || TextPlayTweenComp == null)
		{
			Log.Instance.Error((ELogModule)296, (ELogAuthor)88, "打字机组件未初始化", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Log.Instance.Info((ELogModule)296, (ELogAuthor)88, "播放打字动画", new ReadOnlySpan<(string, object)>(("时长", (object)ParsingDuration)));
		TextAnimDataComp.SetSelectorOffset(1f);
		TextPlayTweenComp.GetPlayTween().duration = ParsingDuration;
		TextPlayTweenComp.Play();
	}

	private void OnTweenEnd()
	{
		TextPlayTweenComp.Stop();
		TextAnimDataComp.SetSelectorOffset(0f);
	}

	private void OnChangeInfo(int direction)
	{
		CurrentId += direction;
		RefreshInfo();
		if (UiViewSequence != null && UiViewSequence.HasSequenceNameInPlaying("Switch"))
		{
			UiViewSequence.ReplaySequence("Switch");
		}
		else
		{
			UiViewSequence?.PlaySequence("Switch");
		}
	}

	private void OnClickBtnJump()
	{
		Log.Instance.Info((ELogModule)296, (ELogAuthor)88, "点击跳过,设置5倍数", default(ReadOnlySpan<(string, object)>));
		ULGUIPlayTweenComponent textPlayTweenComp = TextPlayTweenComp;
		if (textPlayTweenComp != null)
		{
			ULGUIPlayTween playTween = textPlayTweenComp.GetPlayTween();
			if (playTween != null)
			{
				ULTweener tweener = playTween.GetTweener();
				if (tweener != null)
				{
					tweener.SetSpeed(5f);
				}
			}
		}
		AUIBaseActor? rootActor = RootActor;
		if (rootActor == null)
		{
			return;
		}
		ALevelSequenceActor sequencePlayerByKey = rootActor.GetSequencePlayerByKey("Start01");
		if (sequencePlayerByKey != null)
		{
			ULevelSequencePlayer sequencePlayer = sequencePlayerByKey.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).SetPlayRate(5f);
			}
		}
	}

	protected override void OnStart()
	{
		InitCaptionItem();
		InitText();
	}

	protected override void OnBeforeShow()
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (IsParsing)
		{
			PlaySequence("Start01", () =>
			{
				Log.Instance.Info((ELogModule)296, (ELogAuthor)88, "解析动画播放完成", default(ReadOnlySpan<(string, object)>));
				CaptionItem?.SetCloseBtnActive(state: true);
				UUIItem? item2 = GetItem(6);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
			});
			AUIBaseActor? rootActor = RootActor;
			object obj;
			if (rootActor == null)
			{
				obj = null;
			}
			else
			{
				ALevelSequenceActor sequencePlayerByKey = rootActor.GetSequencePlayerByKey("Start01");
				if (sequencePlayerByKey == null)
				{
					obj = null;
				}
				else
				{
					ULevelSequencePlayer sequencePlayer = sequencePlayerByKey.SequencePlayer;
					obj = ((sequencePlayer != null) ? ((UMovieSceneSequencePlayer)sequencePlayer).GetDuration() : null);
				}
			}
			FQualifiedFrameTime val = (FQualifiedFrameTime)obj;
			if ((UnrealScriptStructProxy)(object)val != (UnrealScriptStructProxy)null)
			{
				float num = (float)val.Time.FrameNumber.Value + val.Time.SubFrame;
				float num2 = (float)val.Rate.Denominator / (float)val.Rate.Numerator;
				float parsingDuration = num * num2;
				ParsingDuration = parsingDuration;
			}
		}
		else
		{
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			PlaySequence("Start02");
		}
		RefreshInfo();
	}

	private void InitCaptionItem()
	{
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnCloseBtnClick);
		CaptionItem.SetCloseBtnActive(!IsParsing);
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	private void RefreshInfo()
	{
		RefreshTitle();
		RefreshContentBg();
		RefreshLeftRightBtnState();
		RefreshDesc();
		RefreshShadowIcon();
		LastTime = Time.Instance.Now;
	}

	private void RefreshTitle()
	{
		ActivityPreWarmCollectItemData activityPreWarmCollectItemData = ActivityPreWarmModel.Instance?.GetCollectItemDataById(CurrentId);
		TrySetSpriteByPath(activityPreWarmCollectItemData?.GetTitleNumIconPath(), GetSprite(1), setSize: false);
		LguiUtil.Instance.TrySetLocalTextNew(GetText(2), activityPreWarmCollectItemData?.GetTitle());
	}

	private void RefreshDesc()
	{
		ActivityPreWarmCollectItemData? activityPreWarmCollectItemData = ActivityPreWarmModel.Instance?.GetCollectItemDataById(CurrentId);
		LguiUtil.Instance.TrySetLocalTextNew(GetText(5), activityPreWarmCollectItemData?.GetDesc());
		UUIText? text = GetText(5);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
		if (IsParsing)
		{
			ShowText();
		}
	}

	private void RefreshContentBg()
	{
		TrySetTextureByPath((ActivityPreWarmModel.Instance?.GetCollectItemDataById(CurrentId))?.GetBgPath(), GetTexture(3));
	}

	private void RefreshShadowIcon()
	{
		if (IsParsing)
		{
			TrySetTextureByPath((ActivityPreWarmModel.Instance?.GetCollectItemDataById(CurrentId))?.GetShadowIconPath(), GetTexture(4));
		}
	}

	private void OnClickBtnExpand()
	{
		OnDescInfoStateChange(isExpand: true);
	}

	private void OnClickBtnShrink()
	{
		OnDescInfoStateChange(isExpand: false);
	}

	private void OnDescInfoStateChange(bool isExpand)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(10);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!isExpand);
		}
		UUIButtonComponent? button2 = GetButton(11);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(isExpand);
		}
		UiViewSequence?.StopSequenceByKey(isExpand ? "InfoHide" : "InfoShow");
		UiViewSequence?.PlaySequence(isExpand ? "InfoShow" : "InfoHide");
	}

	private void OnClickBtnLeft()
	{
		LogReport();
		OnChangeInfo(-1);
	}

	private void OnClickBtnRight()
	{
		LogReport();
		OnChangeInfo(1);
	}

	public void RefreshLeftRightBtnState()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (IsParsing)
		{
			UUIButtonComponent? button = GetButton(8);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
			}
			UUIButtonComponent? button2 = GetButton(9);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(false);
			}
		}
		else
		{
			UUIButtonComponent? button3 = GetButton(8);
			if (button3 != null)
			{
				((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive(CurrentId > 1);
			}
			UUIButtonComponent? button4 = GetButton(9);
			if (button4 != null)
			{
				((ULGUIBehaviour)button4).RootUIComp.Get().SetUIActive(CurrentId < (ActivityPreWarmModel.Instance?.GetLastFinishedId() ?? 1));
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		if ((UnrealScriptStructProxy)(object)TextPlayTweenEndCbWrapper != (UnrealScriptStructProxy)null)
		{
			ULGUIPlayTweenComponent textPlayTweenComp = TextPlayTweenComp;
			if (textPlayTweenComp != null)
			{
				ULGUIPlayTween playTween = textPlayTweenComp.GetPlayTween();
				if (playTween != null)
				{
					playTween.UnregisterOnComplete(ref TextPlayTweenEndCbWrapper);
				}
			}
			TextPlayTweenEndCbWrapper = null;
		}
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action(OnTweenEnd));
		TextPlayTweenEndCb = null;
		LogReport();
	}

	private void LogReport()
	{
		if (LastTime != 0.0)
		{
			double num = Time.Instance.Now - LastTime;
			if (!(num <= 1000.0))
			{
				ActivityPreWarmStayLogEvent activityPreWarmStayLogEvent = new ActivityPreWarmStayLogEvent();
				activityPreWarmStayLogEvent.i_activity_id = ActivityId;
				activityPreWarmStayLogEvent.i_chapter_id = CurrentId;
				activityPreWarmStayLogEvent.i_cost_time = num * TimeUtil.Instance.Millisecond;
				LogReportController.Instance.LogReport(activityPreWarmStayLogEvent);
			}
		}
	}
}

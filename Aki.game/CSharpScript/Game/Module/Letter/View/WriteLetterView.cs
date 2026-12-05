using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.WriteLetter;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Letter.View;

public class WriteLetterView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EComponent
	{
		public const int ItemBgA = 0;

		public const int ItemFgA = 1;

		public const int ItemBgB = 2;

		public const int ItemFgB = 3;

		public const int ItemLetterPanel = 4;

		public const int ItemOptionPanel = 5;

		public const int OptionLayout = 6;

		public const int OptionToggle = 7;

		public const int BtnSkip = 8;

		public const int BtnHelp = 9;

		public const int BtnBlankClose = 10;

		public const int BtnNextFull = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseWithBlackScreen_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WriteLetterView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WriteLetterView writeLetterView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = writeLetterView.BlackScreenSuppressor.Restore();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseWithBlackScreen_003Ed__12>(ref val2, ref this);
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
				writeLetterView.CloseMe();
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
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WriteLetterView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WriteLetterView writeLetterView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					writeLetterView.BlackScreenSuppressor.Suppress();
					UUILayoutBase layoutBase = writeLetterView.GetLayoutBase(6);
					UUIItem item = writeLetterView.GetItem(7);
					if (layoutBase != null && item != null)
					{
						Func<LetterOptionItem> gridProxyCreateFunction = writeLetterView.CreateOptionItem;
						AActor owner = ((UActorComponent)item).GetOwner();
						writeLetterView.OptionList = new GenericLayout<LetterOptionItem, ITalkOption>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					}
					UUIItem? item2 = writeLetterView.GetItem(5);
					if (item2 != null)
					{
						item2.SetUIActive(false);
					}
					UUIButtonComponent? button = writeLetterView.GetButton(9);
					if (button != null)
					{
						UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
						if (val != null)
						{
							val.SetUIActive(false);
						}
					}
					writeLetterView.InnerLetterPanel = new LetterPanel();
					UniTask val2 = writeLetterView.InnerLetterPanel.CreateThenShowByActorAsync(((UActorComponent)writeLetterView.GetItem(4)).GetOwner());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				writeLetterView.InnerLetterPanel.SetOnCurrentTalkChanged(writeLetterView.OnCurrentTalkChanged);
				writeLetterView.InnerLetterPanel.SetOnLastShowTalkFinished(writeLetterView.OnLastShowTalkFinished);
				if (!(writeLetterView.OpenParam is IWriteLetterViewOpenParam writeLetterViewOpenParam))
				{
					writeLetterView.ApplyStyle(ELetterStyle.A);
					Log.Instance.Warn((ELogModule)112, (ELogAuthor)7, "[WriteLetterView] OpenParam缺失", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					writeLetterView.ApplyStyle(writeLetterViewOpenParam.LetterStyle);
					writeLetterView.InnerLetterPanel.Initialize(writeLetterViewOpenParam);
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
	private struct _003CPlaySwitchSequence_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WriteLetterView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WriteLetterView writeLetterView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)112, (ELogAuthor)7, "[WL-Finish] View.PlaySwitchSequence 开始", default(ReadOnlySpan<(string, object)>));
					UniTask val = writeLetterView.PlaySequenceAsync("Switch");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySwitchSequence_003Ed__15>(ref val2, ref this);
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
				Log.Instance.Info((ELogModule)112, (ELogAuthor)7, "[WL-Finish] View.PlaySwitchSequence 完成", default(ReadOnlySpan<(string, object)>));
				writeLetterView.SwitchSeqCompleted = true;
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

	private LetterPanel? InnerLetterPanel;

	private GenericLayout<LetterOptionItem, ITalkOption>? OptionList;

	private bool SentFinishRequest;

	private bool SwitchSeqStarted;

	private bool SwitchSeqCompleted;

	private bool LastShowTalkFinishReached;

	private readonly LetterBlackScreenSuppressor BlackScreenSuppressor = new LetterBlackScreenSuppressor();

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUILayoutBase));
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
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnClickSkip));
		num++;
		span2[num] = (9, new Action(OnClickHelp));
		num++;
		span2[num] = (10, new Action(OnClickBlankClose));
		num++;
		span2[num] = (11, new Action(OnClickNextFull));
		BtnBindInfo = list2;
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

	protected override void OnBeforeDestroy()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(BlackScreenSuppressor.Restore());
		if (!SentFinishRequest)
		{
			IWriteLetterViewOpenParam obj = OpenParam as IWriteLetterViewOpenParam;
			int? num = obj?.LetterId;
			if (num.HasValue)
			{
				WriteLetterController.Instance.RequestWriteLetterSaveContent(num.Value);
			}
			string text = obj?.GameplayId;
			if (!string.IsNullOrEmpty(text))
			{
				SentFinishRequest = true;
				WriteLetterController.Instance.RequestWriteLetterComplete(text);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCloseWithBlackScreen_003Ed__12))]
	private UniTask CloseWithBlackScreen()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseWithBlackScreen_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseWithBlackScreen_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ApplyStyle(ELetterStyle letterStyle)
	{
		bool flag = letterStyle == ELetterStyle.A;
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		UUIItem? item3 = GetItem(2);
		if (item3 != null)
		{
			item3.SetUIActive(!flag);
		}
		UUIItem? item4 = GetItem(3);
		if (item4 != null)
		{
			item4.SetUIActive(!flag);
		}
	}

	private void RefreshOptions(ITalkItem? talkItem)
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		List<ITalkOption> list = ((talkItem != null) ? talkItem.Options : null);
		bool flag = (list?.Count ?? 0) > 0 && OptionList != null;
		LetterPanel? innerLetterPanel = InnerLetterPanel;
		if (innerLetterPanel != null && innerLetterPanel.IsAllShowTalkExhausted() && LastShowTalkFinishReached)
		{
			InnerLetterPanel?.SetNextButtonVisible(visible: false);
			UUIButtonComponent? button = GetButton(11);
			if (button != null)
			{
				UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
				if (val != null)
				{
					val.SetUIActive(false);
				}
			}
			if (!SwitchSeqStarted)
			{
				SwitchSeqStarted = true;
				UniTaskExtensions.Forget(PlaySwitchSequence());
			}
		}
		else
		{
			InnerLetterPanel?.SetNextButtonVisible(!flag);
			UUIButtonComponent? button2 = GetButton(11);
			if (button2 != null)
			{
				UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
				if (val2 != null)
				{
					val2.SetUIActive(!flag);
				}
			}
		}
		if (list == null || list.Count == 0 || OptionList == null)
		{
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		OptionList.RefreshByData(list);
	}

	[AsyncStateMachine(typeof(_003CPlaySwitchSequence_003Ed__15))]
	private UniTask PlaySwitchSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySwitchSequence_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySwitchSequence_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private LetterOptionItem CreateOptionItem()
	{
		LetterOptionItem letterOptionItem = new LetterOptionItem();
		letterOptionItem.SetOnClick(OnClickOption);
		return letterOptionItem;
	}

	private void OnCurrentTalkChanged(ITalkItem? talkItem)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		RefreshOptions(talkItem);
		if (talkItem == null)
		{
			return;
		}
		ITalkItem? obj = ((talkItem is ITalkItemDialog) ? talkItem : null);
		if (obj != null)
		{
			ITalkItemStyle style = ((ITalkItemDialog)obj).Style;
			if (((style != null) ? new Nullable(style.Type) : ((Nullable)null)) == (Nullable)0)
			{
				return;
			}
		}
		int? num = (OpenParam as IWriteLetterViewOpenParam)?.LetterId;
		if (num.HasValue)
		{
			WriteLetterController.Instance.RecordWriteLetterContent(num.Value, talkItem);
		}
	}

	private void OnClickOption(ITalkOption option)
	{
		ActionInfo val = option.Actions?.Find((ActionInfo action) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Invalid comparison between Unknown and I4
			return (int)action.Name == 39;
		});
		if (val == null)
		{
			Log.Instance.Warn((ELogModule)112, (ELogAuthor)7, "[WriteLetterView] 选项未配置JumpTalk", new ReadOnlySpan<(string, object)>(("TidTalkOption", (object)option.TidTalkOption)));
			return;
		}
		ActionParams val2 = val.Params;
		JumpTalk val3 = (JumpTalk)(object)((val2 is JumpTalk) ? val2 : null);
		InnerLetterPanel?.RevealTalkById(val3.TalkId);
	}

	private void OnClickSkip()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		InnerLetterPanel?.SkipToFinish();
		UniTaskExtensions.Forget(CloseWithBlackScreen());
	}

	private void OnLastShowTalkFinished()
	{
		Log.Instance.Info((ELogModule)112, (ELogAuthor)7, "[WL-Finish] View.OnLastShowTalkFinished 被调用", new ReadOnlySpan<(string, object)>(("AlreadyReached", (object)LastShowTalkFinishReached)));
		if (!LastShowTalkFinishReached)
		{
			LastShowTalkFinishReached = true;
			RefreshOptions(InnerLetterPanel?.GetCurrentTalkItem());
		}
	}

	private void OnClickHelp()
	{
	}

	private void OnClickBlankClose()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (SwitchSeqCompleted)
		{
			UniTaskExtensions.Forget(CloseWithBlackScreen());
		}
	}

	private void OnClickNextFull()
	{
		InnerLetterPanel?.Advance();
	}
}

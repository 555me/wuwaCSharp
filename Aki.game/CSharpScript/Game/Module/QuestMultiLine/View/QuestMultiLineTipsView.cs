using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuestMultiLine.View;

public class QuestMultiLineTipsView : UiTickViewBase
{
	private class EComponentDefine
	{
		public const int TextName = 0;

		public const int SpriteIcon = 1;

		public const int ButtonTips = 2;

		public const int SpriteTimeBar = 3;

		public const int TextTitle = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineTipsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineTipsView questMultiLineTipsView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_QuestBranchIcon");
					UniTask val = questMultiLineTipsView.SetSpriteAsync(resourcePath, questMultiLineTipsView.GetSprite(1), setSize: false);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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

	private int TimePointId;

	private bool EnableAnimation;

	private float CountDownTime;

	private bool StartTick;

	public QuestMultiLineTipsView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		TimePointId = ((QuestMultiLineTipsParam)OpenParam).TimePointId;
		EnableAnimation = ((QuestMultiLineTipsParam)OpenParam).EnableAnimation;
		CountDownTime = 0f;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "QuestBranch_OpenTips_Content");
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "QuestBranch_OpenTips_Title");
		UiViewSequence.AddSequenceFinishEvent("StartTips", OnStartSeqFinish);
		UiViewSequence.AddSequenceFinishEvent("CloseTips", OnCloseSeqFinish);
	}

	protected override void OnAfterShow()
	{
		UiViewSequence.PlaySequence("StartTips");
	}

	protected override void OnTick(float delta)
	{
		if (TimePointId == 0 || !StartTick)
		{
			return;
		}
		if (CountDownTime >= 1000f)
		{
			UiViewSequence.PlaySequence("CloseTips", blockClick: true);
			StartTick = false;
			return;
		}
		UUISprite? sprite = GetSprite(3);
		CountDownTime += delta;
		float num = Math.Max(1000f - CountDownTime, 0f);
		if (sprite != null)
		{
			sprite.SetFillAmount(num / 1000f);
		}
	}

	private void OnClick()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		QuestMultiLineController.Instance.OpenQuestMultiLineView(TimePointId, EnableAnimation);
		UiViewSequence.PlaySequence("CloseTips", blockClick: true);
	}

	private void OnStartSeqFinish(string _)
	{
		UiViewSequence.PlaySequence("StartAtOnce");
		StartTick = true;
	}

	private void OnCloseSeqFinish(string _)
	{
		StartTick = false;
		CloseMe();
	}
}

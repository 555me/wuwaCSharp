using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityMotorGiftSubView : ActivitySubViewBase
{
	private static class EMotorGiftTextKey
	{
		public const string MotorGiftHintDes = "MotorGiftHintDes";

		public const string MotorGiftHintName = "MotorGiftHintName";

		public const string MotorGiftFinishDes = "MotorGiftFinishDes";
	}

	private class EComponents
	{
		public const int BtnLookA = 0;

		public const int ComActivityInfo = 1;

		public const int TxtSkinMainTitle = 2;

		public const int TxtSubTitle = 3;

		public const int PnlLayout = 4;

		public const int TxtTip2 = 5;

		public const int TxtTip1 = 6;

		public const int PnlFinish = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityMotorGiftSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityMotorGiftSubView activityMotorGiftSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activityMotorGiftSubView.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					activityMotorGiftSubView.CommonInfoPanel.SetData(activityMotorGiftSubView.ActivityBaseData);
					UniTask val = activityMotorGiftSubView.CommonInfoPanel.CreateThenShowByActorAsync(((UActorComponent)activityMotorGiftSubView.GetItem(1)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
				activityMotorGiftSubView.CommonInfoPanel.SetRewardComponentVisible(visible: false);
				activityMotorGiftSubView.CommonInfoPanel.HideRemainTime();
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

	private ActivityMotorGiftData? MotorGiftData;

	private ActivitySubViewGeneralInfo? CommonInfoPanel;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnPreviewButtonClick));
		BtnBindInfo = list2;
	}

	protected override void OnSetData()
	{
		MotorGiftData = ActivityBaseData as ActivityMotorGiftData;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		OnRefreshView();
	}

	protected override void OnRefreshView()
	{
		RefreshMotorInfo();
		RefreshFinishState();
	}

	private void RefreshMotorInfo()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = MotorGiftData?.GetMotorPreviewConfig();
		if (val.HasValue)
		{
			MotorGeneralPreview value = val.Value;
			LguiUtil.Instance.SetLocalTextNew(GetText(2), value.Title);
			LguiUtil.Instance.SetLocalTextNew(GetText(3), value.SubTitle);
		}
	}

	private void RefreshFinishState()
	{
		bool flag = MotorGiftData?.IsRewardObtained() ?? false;
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		if (flag)
		{
			RefreshFinishText();
			return;
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(6), "MotorGiftHintDes");
		LguiUtil.Instance.SetLocalTextNew(GetText(5), "MotorGiftHintName");
		UUIText? text = GetText(5);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
	}

	private void RefreshFinishText()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(7);
		if (item != null)
		{
			UActorComponent componentInChildren = ULGUIBPLibrary.GetComponentInChildren(((UActorComponent)item).GetOwner(), TSubclassOf<UActorComponent>.op_Implicit(UUIText.StaticClass()), false);
			UUIText uiText = (UUIText)(object)((componentInChildren is UUIText) ? componentInChildren : null);
			LguiUtil.Instance.SetLocalTextNew(uiText, "MotorGiftFinishDes");
		}
	}

	private void OnPreviewButtonClick()
	{
		MotorGiftData?.OpenMotorPreviewView();
	}
}

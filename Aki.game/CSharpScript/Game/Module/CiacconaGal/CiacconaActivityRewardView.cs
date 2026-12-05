using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaActivityRewardView : UiTickViewBase
{
	private class EComponentDefine
	{
		public const int ItemCaption = 0;

		public const int TextNum = 1;

		public const int SpriteProgress = 2;

		public const int ScrollView = 3;

		public const int ItemTask = 4;

		public const int TextTime = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CiacconaActivityRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CiacconaActivityRewardView CS_0024_003C_003E8__locals9 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals9.ActivityData = CS_0024_003C_003E8__locals9.OpenParam as CiacconaGalActivityData;
					CS_0024_003C_003E8__locals9.ItemCaption = new PopupCaptionItem();
					CS_0024_003C_003E8__locals9.ItemCaption.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals9.CloseMe();
					});
					UniTask val = CS_0024_003C_003E8__locals9.ItemCaption.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals9.GetItem(0)).GetOwner());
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
				string textId = CiacconaGalTextConfig.GetTextId(1011);
				CS_0024_003C_003E8__locals9.ItemCaption.SetTitleByTextIdAndArgNew(textId);
				CS_0024_003C_003E8__locals9.RefreshTimeStr();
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

	private PopupCaptionItem ItemCaption;

	private GenericScrollViewNew<CiacconaActivityRewardItem, CiacconaGalRewardData> ScrollView;

	private CiacconaGalActivityData ActivityData;

	public CiacconaActivityRewardView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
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
		ScrollView = new GenericScrollViewNew<CiacconaActivityRewardItem, CiacconaGalRewardData>(GetScrollViewWithScrollbar(3), CreateItem);
		Refresh();
		ScrollView?.PlayTurnAnimation();
		EventSystem.Instance.Add(EEventName.OnCiacconaRewardDataUpdate, (Action)OnDataUpdate);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnCiacconaRewardDataUpdate, (Action)OnDataUpdate);
	}

	protected override void OnTick(float _)
	{
		RefreshTimeStr();
	}

	private void Refresh()
	{
		CiacconaGalRewardData[] allRewardDataByActivityId = CiacconaGalModel.Instance.GetAllRewardDataByActivityId(ActivityData.Id);
		ScrollView?.RefreshByData(allRewardDataByActivityId);
		var (num, num2) = CiacconaGalModel.Instance.GetProgressRewardProgress();
		GetText(1).SetText($"{num}/{num2}", true);
		GetSprite(2).fillAmount = (float)num * 1f / (float)((num2 == 0) ? 1 : num2);
	}

	private void RefreshTimeStr()
	{
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("Xkjsx_Rewards_Timeless", (string)null);
		string rewardRemainTimeStr = ActivityData.RewardRemainTimeStr;
		string text = localTextNew + " " + rewardRemainTimeStr;
		UUIText? text2 = GetText(5);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	private CiacconaActivityRewardItem CreateItem()
	{
		return new CiacconaActivityRewardItem();
	}

	private void OnDataUpdate()
	{
		Refresh();
	}
}

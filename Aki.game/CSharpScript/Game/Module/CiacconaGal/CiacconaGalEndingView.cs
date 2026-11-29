using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalEndingView : UiViewBase
{
	private class EComponentDefine
	{
		public const int ItemCaption = 0;

		public const int ItemEnding1 = 1;

		public const int ItemEnding2 = 2;

		public const int ItemEnding3 = 3;

		public const int TextTitle = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CiacconaGalEndingView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CiacconaGalEndingView CS_0024_003C_003E8__locals18 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CiacconaGalEndingData[] allEndingDataList = CiacconaGalModel.Instance.GetAllEndingDataList();
					CS_0024_003C_003E8__locals18.EndingItem1 = new CiacconaGalEndingItem(allEndingDataList[0], "XKAVG_SystemTitle_12");
					CS_0024_003C_003E8__locals18.EndingItem2 = new CiacconaGalEndingItem(allEndingDataList[1], "XKAVG_SystemTitle_13");
					CS_0024_003C_003E8__locals18.EndingItem3 = new CiacconaGalEndingItem(allEndingDataList[2], "XKAVG_SystemTitle_14");
					CS_0024_003C_003E8__locals18.Caption = new PopupCaptionItem();
					CS_0024_003C_003E8__locals18.Caption.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals18.CloseMe();
					});
					CS_0024_003C_003E8__locals18.RewardPreviewPopup = new CommonRewardPopup(CS_0024_003C_003E8__locals18.GetRootItem());
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						CS_0024_003C_003E8__locals18.EndingItem1.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals18.GetItem(1)).GetOwner()),
						CS_0024_003C_003E8__locals18.EndingItem2.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals18.GetItem(2)).GetOwner()),
						CS_0024_003C_003E8__locals18.EndingItem3.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals18.GetItem(3)).GetOwner()),
						CS_0024_003C_003E8__locals18.Caption.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals18.GetItem(0)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				string textId = CiacconaGalTextConfig.GetTextId(1005);
				CS_0024_003C_003E8__locals18.Caption.SetTitleByTextIdAndArgNew(textId);
				string textId2 = CiacconaGalTextConfig.GetTextId(1006);
				LguiUtil.Instance.SetLocalTextNew(CS_0024_003C_003E8__locals18.GetText(4), textId2);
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

	private CiacconaGalEndingItem? EndingItem1;

	private CiacconaGalEndingItem? EndingItem2;

	private CiacconaGalEndingItem? EndingItem3;

	private PopupCaptionItem? Caption;

	private CommonRewardPopup? RewardPreviewPopup;

	public CiacconaGalEndingView(UiViewInfo info)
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
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<RewardPopupData>(EEventName.RefreshRewardPopUp, OnRefreshRewardPopUp);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshRewardPopUp, (Delegate)new Action<RewardPopupData>(OnRefreshRewardPopUp));
	}

	private void OnRefreshRewardPopUp(RewardPopupData data)
	{
		RewardPreviewPopup?.SetUiActive(visibility: true);
		RewardPreviewPopup?.Refresh(data);
	}
}

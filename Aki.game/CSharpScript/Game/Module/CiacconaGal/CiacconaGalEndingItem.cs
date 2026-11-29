using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalEndingItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int BtnSelf = 0;

		public const int TextureBg = 1;

		public const int TextTitle = 2;

		public const int TextDesc = 3;

		public const int SpriteRewarded = 4;

		public const int BtnReward = 5;

		public const int TextureHoverLock = 6;

		public const int TextureHoverFinish = 7;

		public const int Niagara = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CiacconaGalEndingItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CiacconaGalEndingItem ciacconaGalEndingItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					ciacconaGalEndingItem.BtnReward = new ButtonSpriteItem();
					ciacconaGalEndingItem.BtnReward.SetFunction(ciacconaGalEndingItem.OnBtnRewardClick);
					UniTask val = ciacconaGalEndingItem.BtnReward.CreateByActorAsync(((UActorComponent)ciacconaGalEndingItem.GetItem(5)).GetOwner());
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

	private ButtonSpriteItem? BtnReward;

	private readonly CiacconaGalEndingData EndingData;

	private readonly string LabelTextId;

	public CiacconaGalEndingItem(CiacconaGalEndingData endingData, string labelTextId)
	{
		EndingData = endingData;
		LabelTextId = labelTextId;
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUINiagara));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnSelfClick));
		BtnBindInfo = list2;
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
		RefreshPanel();
		EventSystem.Instance.Add(EEventName.OnCiacconaEndingDataUpdate, (Action)OnCiacconaEndingDataUpdate);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnCiacconaEndingDataUpdate, (Action)OnCiacconaEndingDataUpdate);
	}

	private void RefreshPanel()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), LabelTextId);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), EndingData.Title);
		BtnReward.SetActive(!EndingData.IsRewarded);
		BtnReward.SetRedDotVisible(EndingData.IsFinished && !EndingData.IsRewarded);
		((UUIItem)GetSprite(4)).SetUIActive(EndingData.IsRewarded);
		string resourceId = ((EndingData.Type == ECiacconaGalEndingType.Main) ? "T_PlotReasoningFinalLockGold" : "T_PlotReasoningFinalLock");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		string path = (EndingData.IsFinished ? EndingData.ImagePath : resourcePath);
		SetTextureByPath(path, GetTexture(1));
		((UUIItem)GetTexture(6)).SetUIActive(!EndingData.IsFinished);
		((UUIItem)GetTexture(7)).SetUIActive(EndingData.IsFinished);
		((UUIItem)GetUiNiagara(8)).SetUIActive(!EndingData.IsFinished && EndingData.Type == ECiacconaGalEndingType.Main);
	}

	private void OnBtnRewardClick()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		if (EndingData.IsFinished)
		{
			int id = CiacconaGalModel.Instance.ActivityData.Id;
			CiacconaGalController.Instance.RequestGetActivityEndingReward(id, EndingData.Id);
			return;
		}
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(EndingData.RewardId);
		List<DailyActivityDefine.RewardTuple> list = new List<DailyActivityDefine.RewardTuple>();
		foreach (TItem item in dropPackagePreviewItemList)
		{
			list.Add(new DailyActivityDefine.RewardTuple
			{
				Id = item.ItemData.ItemId,
				Num = item.Count,
				Received = false
			});
		}
		RewardPopupData p = new RewardPopupData
		{
			RewardLists = list,
			MountItem = GetItem(5),
			PosBias = new FVector(0f, 0f, 0f)
		};
		EventSystem.Instance.Emit(EEventName.RefreshRewardPopUp, p);
	}

	private void OnBtnSelfClick()
	{
		if (EndingData.IsFinished)
		{
			CiacconaGalController.Instance.OpenEndingDetailView(EndingData.Id, LabelTextId);
		}
		else
		{
			GenericPromptController.Instance.ShowPromptByCode("EndingUnfinished");
		}
	}

	private void OnCiacconaEndingDataUpdate()
	{
		RefreshPanel();
	}
}

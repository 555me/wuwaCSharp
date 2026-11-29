using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalChapterSubEndingItem : GridProxyAbstract<CiacconaGalSubEndingData>
{
	private class ESubEndingItemComponentDefine
	{
		public const int TextureBg = 0;

		public const int SpriteIcon = 1;

		public const int TextTitle = 2;

		public const int TextDesc = 3;

		public const int ItemBtnReward = 4;

		public const int SpriteFinished = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CiacconaGalChapterSubEndingItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CiacconaGalChapterSubEndingItem ciacconaGalChapterSubEndingItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					ciacconaGalChapterSubEndingItem.BtnReward = new ButtonSpriteItem();
					UniTask val = ciacconaGalChapterSubEndingItem.BtnReward.CreateThenShowByActorAsync(((UActorComponent)ciacconaGalChapterSubEndingItem.GetItem(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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
				ciacconaGalChapterSubEndingItem.BtnReward.SetFunction(ciacconaGalChapterSubEndingItem.OnBtnRewardClick);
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

	private CiacconaGalSubEndingData? Data;

	private ButtonSpriteItem? BtnReward;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(CiacconaGalSubEndingData data, bool isSelected, int gridIndex)
	{
		Data = data;
		((UUIItem)GetSprite(1)).SetUIActive(Data.IsFinished);
		((UUIItem)GetSprite(5)).SetUIActive(Data.IsRewarded);
		BtnReward.SetActive(Data.IsFinished && !Data.IsRewarded);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_PlotReasoningLockBg");
		string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("SP_PlotReasoningFinishMain");
		if (!Data.IsFinished)
		{
			resourcePath = UiResourceConfig.Instance.GetResourcePath("T_PlotReasoningLockBg");
		}
		else if (Data.Type == ECiacconaGalSubEndingType.Main)
		{
			resourcePath = UiResourceConfig.Instance.GetResourcePath("T_PlotReasoningFinishMainBg");
			resourcePath2 = UiResourceConfig.Instance.GetResourcePath("SP_PlotReasoningFinishMain");
		}
		else if (Data.Type == ECiacconaGalSubEndingType.Side)
		{
			resourcePath = UiResourceConfig.Instance.GetResourcePath("T_PlotReasoningFinishBranchBg");
			resourcePath2 = UiResourceConfig.Instance.GetResourcePath("SP_PlotReasoningFinishBranch");
		}
		SetTextureByPath(resourcePath, GetTexture(0));
		SetSpriteByPath(resourcePath2, GetSprite(1), setSize: false);
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(Data.IsFinished);
		}
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(Data.IsFinished);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), Data.Title);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), Data.Desc);
	}

	private void OnBtnRewardClick()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		CiacconaGalChapterData chapterDataBySubEndingId = CiacconaGalModel.Instance.GetChapterDataBySubEndingId(Data.Id);
		if (chapterDataBySubEndingId != null)
		{
			int id = CiacconaGalModel.Instance.ActivityData.Id;
			CiacconaGalController.Instance.RequestGetSubEndingReward(id, chapterDataBySubEndingId.Id, Data.Id);
		}
	}
}

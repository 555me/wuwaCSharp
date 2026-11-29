using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GachaAccumulateBonusViewContent : GachaAccumulateBonusContentBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayCloseSequence_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaAccumulateBonusViewContent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaAccumulateBonusViewContent gachaAccumulateBonusViewContent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = gachaAccumulateBonusViewContent.UiSequencePlayerInstance.PlaySequenceAsync("Close", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseSequence_003Ed__6>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayStartSequence_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaAccumulateBonusViewContent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaAccumulateBonusViewContent gachaAccumulateBonusViewContent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = gachaAccumulateBonusViewContent.UiSequencePlayerInstance.PlaySequenceAsync("Start", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayStartSequence_003Ed__5>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshLayoutAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int gachaAccumulateId;

		public GachaAccumulateBonusViewContent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaAccumulateBonusViewContent CS_0024_003C_003E8__locals4 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					GachaAccumulateData? accumulateData = GachaAccumulateModel.Instance.GetAccumulateData(gachaAccumulateId);
					List<GachaAccumulateRewardItemData> list = new List<GachaAccumulateRewardItemData>();
					List<GachaAccumulateRewardData> rewardInfos = accumulateData.GroupData.RewardInfos;
					for (int i = 0; i < rewardInfos.Count; i++)
					{
						GachaAccumulateRewardData lastData = ((i > 0) ? rewardInfos[i - 1] : null);
						GachaAccumulateRewardData gachaAccumulateRewardData = rewardInfos[i];
						list.Add(new GachaAccumulateRewardItemData
						{
							AccumulateId = gachaAccumulateId,
							Data = gachaAccumulateRewardData,
							LastData = lastData,
							IfSpecial = gachaAccumulateRewardData.GetIfResonantGift()
						});
					}
					UniTask val = CS_0024_003C_003E8__locals4.Layout.RefreshByDataAsync(list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshLayoutAsync_003Ed__11>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals4.Layout.BindLateUpdate((float _) =>
				{
					CS_0024_003C_003E8__locals4.RefreshSlider();
					CS_0024_003C_003E8__locals4.Layout.UnBindLateUpdate();
				});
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

	private UiSequencePlayer? UiSequencePlayerInstance;

	private GenericLayout<GachaAccumulateRewardItem, GachaAccumulateRewardItemData>? Layout;

	private Action OnClickBackButtonCallBack = () =>
	{
	};

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBackButtonClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UiSequencePlayerInstance = new UiSequencePlayer(RootItem);
		Layout = new GenericLayout<GachaAccumulateRewardItem, GachaAccumulateRewardItemData>((UUILayoutBase)(object)GetHorizontalLayout(2), OnCreateRewardItem);
	}

	[AsyncStateMachine(typeof(_003CPlayStartSequence_003Ed__5))]
	public override UniTask PlayStartSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayStartSequence_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayStartSequence_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayCloseSequence_003Ed__6))]
	public override UniTask PlayCloseSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCloseSequence_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCloseSequence_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private GachaAccumulateRewardItem OnCreateRewardItem()
	{
		return new GachaAccumulateRewardItem();
	}

	private void OnBackButtonClick()
	{
		OnClickBackButtonCallBack();
	}

	public override void SetOnClickBackButtonCallBack(Action callback)
	{
		OnClickBackButtonCallBack = callback;
	}

	public override void RefreshView(int gachaAccumulateId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		GachaAccumulateModel.Instance.GetAccumulateData(gachaAccumulateId);
		RefreshNumText(gachaAccumulateId);
		UniTaskExtensions.Forget(RefreshLayoutAsync(gachaAccumulateId));
	}

	[AsyncStateMachine(typeof(_003CRefreshLayoutAsync_003Ed__11))]
	private UniTask RefreshLayoutAsync(int gachaAccumulateId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshLayoutAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gachaAccumulateId = gachaAccumulateId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshLayoutAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshSlider()
	{
		int displayGridNum = Layout.GetDisplayGridNum();
		if (displayGridNum > 1)
		{
			float anchorOffsetX = Layout.GetGrid(1).GetAnchorOffsetX();
			float anchorOffsetX2 = Layout.GetGrid(0).GetAnchorOffsetX();
			float width = anchorOffsetX - anchorOffsetX2;
			for (int i = 1; i < displayGridNum; i++)
			{
				Layout.GetLayoutItemByIndex(i).RefreshSpriteWidth(width);
			}
		}
	}

	private void RefreshNumText(int gachaAccumulateId)
	{
		List<GachaAccumulateRewardData> rewardInfos = GachaAccumulateModel.Instance.GetAccumulateData(gachaAccumulateId).GroupData.RewardInfos;
		int gachaNum = rewardInfos[rewardInfos.Count - 1].GachaNum;
		int num = GachaAccumulateModel.Instance.GetAccumulateData(gachaAccumulateId)?.CurGachaNum ?? 0;
		if (num >= gachaNum)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "GachaAccumulateAllFinishProgressText");
			return;
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "GachaAccumulateProgressText", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			num.ToString(),
			gachaNum.ToString()
		}));
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public class RhythmShipRatingView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RhythmShipRatingView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RhythmShipRatingView CS_0024_003C_003E8__locals11 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUILoopScrollViewComponent? loopScrollViewComponent;
				AActor owner;
				switch (num)
				{
				default:
				{
					UUIItem item = CS_0024_003C_003E8__locals11.GetItem(0);
					CS_0024_003C_003E8__locals11.CaptionItem = new PopupCaptionItem();
					val2 = CS_0024_003C_003E8__locals11.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_009d;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009d;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012f;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d5;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_012f:
					val.GetResult();
					loopScrollViewComponent = CS_0024_003C_003E8__locals11.GetLoopScrollViewComponent(3);
					owner = ((UActorComponent)CS_0024_003C_003E8__locals11.GetItem(4)).GetOwner();
					CS_0024_003C_003E8__locals11.PlayerScroll = new LoopScrollView<RhythmShipRatingItem, IRhythmShipSubLevelRatingData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), () => new RhythmShipRatingItem());
					val2 = RhythmShipController.Instance.RhythmRankListRequest();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_01d5;
					IL_009d:
					val.GetResult();
					CS_0024_003C_003E8__locals11.CaptionItem.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals11.CloseMe();
					});
					CS_0024_003C_003E8__locals11.SelfItem = new RhythmShipRatingItem();
					val2 = CS_0024_003C_003E8__locals11.SelfItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals11.GetItem(5)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_012f;
					IL_01d5:
					val.GetResult();
					val2 = RhythmShipController.Instance.RhythmRankListSelfDataRequest();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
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

	private PopupCaptionItem? CaptionItem;

	private LoopScrollView<RhythmShipRatingItem, IRhythmShipSubLevelRatingData>? PlayerScroll;

	private RhythmShipRatingItem? SelfItem;

	private readonly List<int> SubLevelIdList = new List<int>();

	private int CurrentShowSubLevelId;

	private readonly Dictionary<int, List<IRhythmShipSubLevelRatingData>> LevelRatingInfoMap = new Dictionary<int, List<IRhythmShipSubLevelRatingData>>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUILoopScrollViewComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(8, new Action(OnClickLeftBtn)),
			(9, new Action(OnClickRightBtn))
		};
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

	protected override void OnStart()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		IRhythmShipRatingViewData rhythmShipRatingViewData = OpenParam as IRhythmShipRatingViewData;
		Nullable rhythmShipLevelById = RhythmShipConfig.Instance.GetRhythmShipLevelById(rhythmShipRatingViewData.LevelId);
		if (!rhythmShipLevelById.HasValue)
		{
			return;
		}
		foreach (RhythmSubLevel item in RhythmShipConfig.Instance.GetRhythmShipSubLevelByLevelId(rhythmShipRatingViewData.LevelId) ?? new List<RhythmSubLevel>())
		{
			RhythmSubLevel current = item;
			SubLevelIdList.Add(current.Id);
		}
		CurrentShowSubLevelId = SubLevelIdList.IndexOf(rhythmShipRatingViewData.SubLevelId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		RhythmShipLevel value = rhythmShipLevelById.Value;
		instance.SetLocalTextNew(text, value.Name);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(2);
		value = rhythmShipLevelById.Value;
		instance2.SetLocalTextNew(text2, value.DesName);
		RefreshView();
	}

	private void OnClickLeftBtn()
	{
		if (CurrentShowSubLevelId > 0)
		{
			CurrentShowSubLevelId--;
			RefreshView();
		}
	}

	private void OnClickRightBtn()
	{
		if (CurrentShowSubLevelId < SubLevelIdList.Count - 1)
		{
			CurrentShowSubLevelId++;
			RefreshView();
		}
	}

	private void RefreshView()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		int num = SubLevelIdList[CurrentShowSubLevelId];
		if (!LevelRatingInfoMap.TryGetValue(num, out List<IRhythmShipSubLevelRatingData> value))
		{
			value = RhythmShipModel.Instance.GetSubLevelRatingInfo(num);
			LevelRatingInfoMap[num] = value;
		}
		if (value.Count > 0)
		{
			PlayerScroll?.RefreshByData(value);
			((ULGUIBehaviour)GetLoopScrollViewComponent(3)).RootUIComp.Get().SetUIActive(true);
			GetItem(10).SetUIActive(false);
		}
		else
		{
			((ULGUIBehaviour)GetLoopScrollViewComponent(3)).RootUIComp.Get().SetUIActive(false);
			GetItem(10).SetUIActive(true);
		}
		IRhythmShipSubLevelRatingData subLevelSelfRatingInfo = RhythmShipModel.Instance.GetSubLevelSelfRatingInfo(num);
		if (subLevelSelfRatingInfo == null)
		{
			SelfItem?.RefreshItemNone();
		}
		else
		{
			int? id = PlayerInfoModel.Instance.GetId();
			if (value != null && value.Count > 0)
			{
				foreach (IRhythmShipSubLevelRatingData item in value)
				{
					if (item.PlayerId == id)
					{
						subLevelSelfRatingInfo.RankingNumber = item.RankingNumber;
						break;
					}
				}
			}
			SelfItem?.RefreshItemByData(subLevelSelfRatingInfo);
		}
		Nullable rhythmShipSubLevelById = RhythmShipConfig.Instance.GetRhythmShipSubLevelById(num);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(7);
		Dictionary<int, string> rhythmShipDifficultyText = RhythmShipDefine.rhythmShipDifficultyText;
		int key;
		if (!rhythmShipSubLevelById.HasValue)
		{
			key = 1;
		}
		else
		{
			RhythmSubLevel valueOrDefault = rhythmShipSubLevelById.GetValueOrDefault();
			key = valueOrDefault.Difficulty;
		}
		instance.SetLocalTextNew(text, rhythmShipDifficultyText[key]);
		RefreshBtnActivity();
	}

	private void RefreshBtnActivity()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(false);
	}
}

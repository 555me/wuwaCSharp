using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower.View.Season;

public class WheelTowerSeasonMedalEntryItem : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerSeasonMedalEntryItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerSeasonMedalEntryItem wheelTowerSeasonMedalEntryItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					wheelTowerSeasonMedalEntryItem.LeftPreview = new WheelTowerSeasonMedalPreviewItem();
					wheelTowerSeasonMedalEntryItem.RightPreview = new WheelTowerSeasonMedalPreviewItem();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						wheelTowerSeasonMedalEntryItem.LeftPreview.CreateThenShowByActorAsync(((UActorComponent)wheelTowerSeasonMedalEntryItem.GetItem(2)).GetOwner()),
						wheelTowerSeasonMedalEntryItem.RightPreview.CreateThenShowByActorAsync(((UActorComponent)wheelTowerSeasonMedalEntryItem.GetItem(1)).GetOwner())
					});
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

	private const float ACTIVE_SCALE = 1f;

	private const float DIM_SCALE = 0.85f;

	private const int MAX_DISPLAY_COUNT = 2;

	private WheelTowerSeasonMedalPreviewItem? LeftPreview;

	private WheelTowerSeasonMedalPreviewItem? RightPreview;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnEntryBtnClick));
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

	public void Refresh(int seasonId)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		List<IWheelTowerMedalGroupData> seasonMedalGroupList = WheelTowerModel.Instance.GetSeasonMedalGroupList(seasonId, EWheelTowerMedalType.Season);
		if (seasonMedalGroupList.Count == 0)
		{
			SetUiActive(visibility: false);
			return;
		}
		SetUiActive(visibility: true);
		IWheelTowerMedalGroupData wheelTowerMedalGroupData = seasonMedalGroupList[0];
		IWheelTowerMedalGroupData wheelTowerMedalGroupData2 = ((seasonMedalGroupList.Count >= 2) ? seasonMedalGroupList[1] : null);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(wheelTowerMedalGroupData2 != null);
		}
		bool isMaxLevel = wheelTowerMedalGroupData.IsMaxLevel;
		bool flag = wheelTowerMedalGroupData2?.IsMaxLevel ?? true;
		bool flag2 = false;
		bool flag3 = false;
		if (!isMaxLevel)
		{
			flag2 = true;
		}
		else if (wheelTowerMedalGroupData2 != null && !flag)
		{
			flag3 = true;
		}
		FColor highlightColor = FColor.FromHex("FFFFFF");
		FColor highlightColor2 = FColor.FromHex("FDFDBE");
		LeftPreview?.Refresh(wheelTowerMedalGroupData, flag2, highlightColor);
		if (wheelTowerMedalGroupData2 != null)
		{
			RightPreview?.Refresh(wheelTowerMedalGroupData2, flag3, highlightColor2);
		}
		ApplyScaleAndLayer(flag2, flag3, wheelTowerMedalGroupData2 != null);
		IWheelTowerMedalGroupData wheelTowerMedalGroupData3;
		if (flag2)
		{
			wheelTowerMedalGroupData3 = wheelTowerMedalGroupData;
		}
		else
		{
			wheelTowerMedalGroupData3 = (flag3 ? wheelTowerMedalGroupData2 : (wheelTowerMedalGroupData2 ?? wheelTowerMedalGroupData));
		}
		RefreshDescAndProgress(wheelTowerMedalGroupData3);
	}

	private void ApplyScaleAndLayer(bool leftActive, bool rightActive, bool hasRight)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(2);
		UUIItem item2 = GetItem(1);
		if (item == null || item2 == null)
		{
			return;
		}
		float num = (leftActive ? 1f : 0.85f);
		FVector val = new FVector(num, num, 1f);
		item.SetUIRelativeScale3D(ref val);
		if (hasRight)
		{
			float num2 = (rightActive ? 1f : 0.85f);
			val = new FVector(num2, num2, 1f);
			item2.SetUIRelativeScale3D(ref val);
			if (leftActive)
			{
				item.SetHierarchyIndex(1);
				item2.SetHierarchyIndex(0);
			}
			else if (rightActive)
			{
				item2.SetHierarchyIndex(1);
				item.SetHierarchyIndex(0);
			}
		}
	}

	private void RefreshDescAndProgress(IWheelTowerMedalGroupData group)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		Nullable lastMedalConfigByGroupId = WheelTowerUtil.GetLastMedalConfigByGroupId(group.GroupId);
		if (lastMedalConfigByGroupId.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(6);
			NewTowerMedal value = lastMedalConfigByGroupId.Value;
			instance.SetLocalTextNew(text, value.Name, new _003C_003Ez__ReadOnlySingleElementList<object>($"S{group.SeasonId}"));
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(3);
			value = lastMedalConfigByGroupId.Value;
			instance2.SetLocalTextNew(text2, value.Desc);
		}
		int num = Math.Max(group.CurrentTarget, 1);
		float fillAmount = (group.IsMaxLevel ? 1f : Math.Min((float)group.Progress / (float)num, 1f));
		UUIText? text3 = GetText(4);
		if (text3 != null)
		{
			text3.SetText($"{group.Progress}/{group.CurrentTarget}", true);
		}
		UUITexture? texture = GetTexture(5);
		if (texture != null)
		{
			texture.SetFillAmount(fillAmount);
		}
	}

	private void OnEntryBtnClick()
	{
		UiManager.Instance.CloseView(EUiViewName.WheelTowerSeasonRewardView);
		WheelTowerController.Instance.OpenSeasonMedalView();
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal sealed class DiceGamePresetSelectContent : UiPanelBase
{
	private class EComponents
	{
		public const int TxtTitle = 0;

		public const int ScrollView = 1;

		public const int BuildItem = 2;

		public const int BtnPreview = 3;

		public const int BtnConfirm = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGamePresetSelectContent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGamePresetSelectContent CS_0024_003C_003E8__locals10 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals10.PreviewButton = new ButtonItem();
					CS_0024_003C_003E8__locals10.ConfirmButton = new ButtonItem();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						CS_0024_003C_003E8__locals10.PreviewButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals10.GetItem(3)).GetOwner()),
						CS_0024_003C_003E8__locals10.ConfirmButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals10.GetItem(4)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals10.PreviewButton.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals10.OnComplete?.Invoke(obj: true);
				});
				CS_0024_003C_003E8__locals10.ConfirmButton.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals10.OnComplete?.Invoke(obj: false);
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

	internal Action<int>? OnPreview;

	internal Action<bool>? OnComplete;

	private ButtonItem? PreviewButton;

	private ButtonItem? ConfirmButton;

	private GenericScrollViewNew<DiceGamePresetChoiceItem, DiceGamePresetChoiceData>? Items;

	private int ActivityId;

	private readonly List<int> PresetIds = new List<int>();

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void SetInteractive(bool interactive)
	{
		PreviewButton?.SetEnableClick(interactive);
		ConfirmButton?.SetEnableClick(interactive);
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		Func<DiceGamePresetChoiceItem> gridProxyCreateFunction = () => new DiceGamePresetChoiceItem();
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		Items = new GenericScrollViewNew<DiceGamePresetChoiceItem, DiceGamePresetChoiceData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	internal int Refresh(DiceGameViewData snapshot, int selectedPresetId)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		List<DiceGamePresetChoiceData> list = new List<DiceGamePresetChoiceData>();
		List<DiceGamePreset> list2 = new List<DiceGamePreset>();
		foreach (DiceGamePreset preset in DiceGameConfig.Instance.GetPresets(snapshot.ActivityId))
		{
			if (DiceGameLoadoutRules.IsPlayerPreset(preset, snapshot.ActivityId))
			{
				list2.Add(preset);
			}
		}
		list2.Sort((DiceGamePreset left, DiceGamePreset right) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			int num2 = DiceGameLoadoutRules.IsPresetUnlocked(snapshot, right).CompareTo(DiceGameLoadoutRules.IsPresetUnlocked(snapshot, left));
			return (num2 == 0) ? left.Id.CompareTo(right.Id) : num2;
		});
		if (!list2.Exists((DiceGamePreset p) =>
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			return p.Id == selectedPresetId && DiceGameLoadoutRules.IsPresetUnlocked(snapshot, p);
		}))
		{
			selectedPresetId = 0;
			foreach (DiceGamePreset item in list2)
			{
				DiceGamePreset current2 = item;
				if (DiceGameLoadoutRules.IsPresetUnlocked(snapshot, current2))
				{
					selectedPresetId = current2.Id;
					break;
				}
			}
		}
		Nullable activity = DiceGameConfig.Instance.GetActivity(snapshot.ActivityId);
		int num;
		if (!activity.HasValue)
		{
			num = 0;
		}
		else
		{
			DiceGameActivity valueOrDefault = activity.GetValueOrDefault();
			num = valueOrDefault.BadgeEquipMaxCount;
		}
		int badgeSlots = num;
		ActivityId = snapshot.ActivityId;
		PresetIds.Clear();
		foreach (DiceGamePreset item2 in list2)
		{
			DiceGamePreset current3 = item2;
			PresetIds.Add(current3.Id);
			string name = ConfigMultiTextLang.GetLocalTextNew(current3.Name, (string)null) ?? string.Empty;
			DiceGameLoadoutSnapshot loadout = DiceGameLoadoutRules.PresetSnapshot(current3, name);
			bool flag = DiceGameLoadoutRules.TryBuildOwnedPreset(snapshot, current3, out DiceGameLoadout _);
			string lockedCoreName = (flag ? null : GetCoreBadgeName(current3.CoreBadgeId));
			list.Add(new DiceGamePresetChoiceData(current3.Id, loadout, current3.Id == selectedPresetId, !flag, DiceGameLoadoutRules.OwnedItemCount(snapshot, loadout), DiceGameLoadoutRules.TotalItemCount(loadout), (int id) =>
			{
				OnPreview?.Invoke(id);
			}, badgeSlots, lockedCoreName, snapshot.ActivityId));
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "PrefabTextItem_855930173_Text");
		Items?.RefreshByData(list);
		return selectedPresetId;
	}

	internal void ClearNewMarks()
	{
		if (ActivityId > 0 && PresetIds.Count != 0)
		{
			DiceGameModel.Instance.MarkPresetsRead(ActivityId, PresetIds);
		}
	}

	private static string GetCoreBadgeName(int coreBadgeId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable coreBadge = DiceGameConfig.Instance.GetCoreBadge(coreBadgeId);
		object obj;
		if (!coreBadge.HasValue)
		{
			obj = null;
		}
		else
		{
			DiceGameCoreBadge valueOrDefault = coreBadge.GetValueOrDefault();
			obj = valueOrDefault.Name;
		}
		string text = (string)obj;
		string text2;
		if (!string.IsNullOrEmpty(text))
		{
			text2 = ConfigMultiTextLang.GetLocalTextNew(text, (string)null);
			if (text2 == null)
			{
				return string.Empty;
			}
		}
		else
		{
			text2 = string.Empty;
		}
		return text2;
	}
}

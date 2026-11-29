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

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeAchieveTotalPanel : UiPanelBase
{
	private class ERoguelikeAchieveTotalPanelComponents
	{
		public const int TotalPanel = 0;

		public const int ElementLayout = 1;

		public const int ElementItem = 2;

		public const int BtnDetail = 3;

		public const int MainRoleItem = 4;

		public const int TeamRoleAItem = 5;

		public const int TeamRoleBItem = 6;

		public const int TexVisionAvatar = 7;

		public const int PhantomAffixStateLayout = 8;

		public const int PhantomAffixStateItem = 9;

		public const int PnlContent = 10;

		public const int PnlEmpty = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeAchieveTotalPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeAchieveTotalPanel roguelikeAchieveTotalPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roguelikeAchieveTotalPanel.MainRolePanel = new RoguelikeAchieveBtnMainRoleItem();
					roguelikeAchieveTotalPanel.TeamRolePanel1 = new RoguelikeAchieveTeamRoleItem();
					roguelikeAchieveTotalPanel.TeamRolePanel2 = new RoguelikeAchieveTeamRoleItem();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						roguelikeAchieveTotalPanel.MainRolePanel.CreateThenShowByActorAsync(((UActorComponent)roguelikeAchieveTotalPanel.GetItem(4)).GetOwner()),
						roguelikeAchieveTotalPanel.TeamRolePanel1.CreateThenShowByActorAsync(((UActorComponent)roguelikeAchieveTotalPanel.GetItem(5)).GetOwner()),
						roguelikeAchieveTotalPanel.TeamRolePanel2.CreateThenShowByActorAsync(((UActorComponent)roguelikeAchieveTotalPanel.GetItem(6)).GetOwner())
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

	private GenericLayout<ElementItem, ElementInfo>? ElementLayout;

	private RoguelikeAchieveBtnMainRoleItem? MainRolePanel;

	private RoguelikeAchieveTeamRoleItem? TeamRolePanel1;

	private RoguelikeAchieveTeamRoleItem? TeamRolePanel2;

	private GenericLayout<RoguelikePhantomAffixStateItem, IRoguelikePhantomAffixStateItemData>? PhantomAffixStateItemLayout;

	private RogueArchiveInfoData? CurrentArchiveInfoData;

	private RoguelikeAchieveViewModel? Vm;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnDetailClick));
		BtnBindInfo = list2;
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

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(1);
		Func<ElementItem> gridProxyCreateFunction = CreateElementItem;
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		ElementLayout = new GenericLayout<ElementItem, ElementInfo>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		UUIHorizontalLayout? horizontalLayout2 = GetHorizontalLayout(8);
		Func<RoguelikePhantomAffixStateItem> gridProxyCreateFunction2 = CreatePhantomAffixStateItem;
		AActor owner2 = ((UActorComponent)GetItem(9)).GetOwner();
		PhantomAffixStateItemLayout = new GenericLayout<RoguelikePhantomAffixStateItem, IRoguelikePhantomAffixStateItemData>((UUILayoutBase)(object)horizontalLayout2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
		SetUiActive(visibility: false);
		SetPhantomContentState(hasPhantom: false);
		((UUIItem)GetTexture(7)).SetUIActive(false);
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		CurrentArchiveInfoData = null;
		ElementLayout = null;
		MainRolePanel = null;
		TeamRolePanel1 = null;
		TeamRolePanel2 = null;
		PhantomAffixStateItemLayout = null;
		Vm = null;
	}

	public void SetViewModel(RoguelikeAchieveViewModel vm)
	{
		Vm = vm;
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(CurrentArchiveInfoData != null);
		}
	}

	public void Refresh(RogueArchiveInfoData? archiveInfoData)
	{
		CurrentArchiveInfoData = archiveInfoData;
		if (archiveInfoData == null || !archiveInfoData.HasData)
		{
			SetUiActive(visibility: false);
			return;
		}
		RoguelikeInfo roguelikeInfo = archiveInfoData.RoguelikeInfo;
		SetUiActive(visibility: true);
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(Vm != null);
		}
		MainRolePanel?.Refresh(archiveInfoData);
		TeamRolePanel1?.Refresh(archiveInfoData, 1);
		TeamRolePanel2?.Refresh(archiveInfoData, 2);
		RefreshElementLayout(roguelikeInfo);
		RefreshPhantomSection(roguelikeInfo);
	}

	private void OnBtnDetailClick()
	{
		if (CurrentArchiveInfoData?.RoguelikeInfo != null)
		{
			RoguelikeController.Instance.OpenRogueInfoView(CurrentArchiveInfoData.RoguelikeInfo, checkLimit: false, showCurrency: false);
		}
	}

	private ElementItem CreateElementItem()
	{
		return new ElementItem();
	}

	private RoguelikePhantomAffixStateItem CreatePhantomAffixStateItem()
	{
		return new RoguelikePhantomAffixStateItem();
	}

	private void RefreshElementLayout(RoguelikeInfo roguelikeInfo)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		List<ElementInfo> list = new List<ElementInfo>();
		RoguelikeModel instance = RoguelikeModel.Instance;
		object obj;
		if (instance == null)
		{
			obj = null;
		}
		else
		{
			Nullable paramConfigBySeasonId = instance.GetParamConfigBySeasonId();
			if (!paramConfigBySeasonId.HasValue)
			{
				obj = null;
			}
			else
			{
				RogueParam valueOrDefault = paramConfigBySeasonId.GetValueOrDefault();
				obj = valueOrDefault.ElementList();
			}
		}
		if (obj == null)
		{
			obj = Array.Empty<int>();
		}
		int[] array = (int[])obj;
		foreach (int num in array)
		{
			list.Add(new ElementInfo(num, roguelikeInfo.ElementDict.GetValueOrDefault(num, 0)));
		}
		ElementLayout?.RefreshByData(list);
	}

	private void RefreshPhantomAffixStateItemLayout(RoguelikeInfo roguelikeInfo, List<AffixEntry> affixEntryList)
	{
		List<IRoguelikePhantomAffixStateItemData> list = new List<IRoguelikePhantomAffixStateItemData>();
		foreach (AffixEntry affixEntry in affixEntryList)
		{
			list.Add(new RoguelikePhantomAffixStateItemData
			{
				AffixEntry = affixEntry,
				IsUnlock = roguelikeInfo.GetIsUnlock(affixEntry)
			});
		}
		PhantomAffixStateItemLayout?.RefreshByData(list);
	}

	private void RefreshPhantomSection(RoguelikeInfo roguelikeInfo)
	{
		RogueGainEntry phantomEntry = roguelikeInfo.PhantomEntry;
		if (phantomEntry == null || phantomEntry.ConfigId == 0)
		{
			SetPhantomContentState(hasPhantom: false);
			((UUIItem)GetTexture(7)).SetUIActive(false);
			PhantomAffixStateItemLayout?.RefreshByData(new List<IRoguelikePhantomAffixStateItemData>());
		}
		else
		{
			SetPhantomContentState(hasPhantom: true);
			RefreshPhantomAvatar(phantomEntry.ConfigId);
			RefreshPhantomAffixStateItemLayout(roguelikeInfo, phantomEntry.AffixEntryList ?? new List<AffixEntry>());
		}
	}

	private void RefreshPhantomAvatar(int phantomConfigId)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(7);
		Nullable val = RoguelikeConfig.Instance?.GetRoguePhantomConfig(phantomConfigId);
		object obj;
		if (!val.HasValue)
		{
			obj = null;
		}
		else
		{
			RoguePokemon valueOrDefault = val.GetValueOrDefault();
			obj = valueOrDefault.PokemonIcon;
		}
		string text = (string)obj;
		if (!val.HasValue || string.IsNullOrEmpty(text))
		{
			((UUIItem)texture).SetUIActive(false);
			return;
		}
		((UUIItem)texture).SetUIActive(true);
		SetTextureByPath(text, texture);
	}

	private void SetPhantomContentState(bool hasPhantom)
	{
		GetItem(10).SetUIActive(hasPhantom);
		GetItem(11).SetUIActive(!hasPhantom);
	}
}

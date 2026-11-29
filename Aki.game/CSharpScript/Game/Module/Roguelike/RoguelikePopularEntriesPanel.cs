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

public class RoguelikePopularEntriesPanel : UiPanelBase
{
	private class EComponents
	{
		public const int LayoutIcon = 0;

		public const int ItemIcon = 1;

		public const int LayoutEntriesGroup = 2;

		public const int ItemEntriesGroup = 3;

		public const int TexEntryTypeRing = 4;

		public const int TexEntry = 5;

		public const int SpriteEntry = 6;

		public const int TxtEntryName = 7;

		public const int TexEntryTypeIcon = 8;

		public const int TxtTypeName = 9;

		public const int ItemDeactivate = 10;

		public const int ItemActive = 11;

		public const int TxtActive = 12;

		public const int TxtEntryDesc = 13;

		public const int NiagaraTxtEntryDesc = 14;

		public const int PanelEntry = 15;

		public const int FrameIcon = 16;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikePopularEntriesPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikePopularEntriesPanel roguelikePopularEntriesPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roguelikePopularEntriesPanel.LayoutEntriesGroup = new GenericScrollViewNew<RoguelikePopularEntriesGroup, RoguelikeEntriesGroupData>(roguelikePopularEntriesPanel.GetScrollViewWithScrollbar(2), roguelikePopularEntriesPanel.CreateEntriesGroupItem, null, isRefreshAsync: true);
					roguelikePopularEntriesPanel.LayoutEntriesType = new GenericLayout<RoguelikePopularEntryTypeItem, ERoguelikeEntryType>((UUILayoutBase)(object)roguelikePopularEntriesPanel.GetVerticalLayout(0), roguelikePopularEntriesPanel.CreateEntriesTypeItem);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						roguelikePopularEntriesPanel.LayoutEntriesType.RefreshByDataAsync(new List<ERoguelikeEntryType>
						{
							ERoguelikeEntryType.Type1,
							ERoguelikeEntryType.Type2,
							ERoguelikeEntryType.Type3
						}),
						roguelikePopularEntriesPanel.LayoutEntriesGroup.RefreshByDataAsync(RoguelikeModel.Instance.GetEntranceViewModel().EntriesDataGroupList)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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
				((UUIItem)roguelikePopularEntriesPanel.GetUiNiagara(14)).SetUIActive(true);
				roguelikePopularEntriesPanel.LevelSequencePlayer = new LevelSequencePlayer(roguelikePopularEntriesPanel.GetItem(15));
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

	private GenericScrollViewNew<RoguelikePopularEntriesGroup, RoguelikeEntriesGroupData>? LayoutEntriesGroup;

	private GenericLayout<RoguelikePopularEntryTypeItem, ERoguelikeEntryType>? LayoutEntriesType;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUINiagara));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private RoguelikePopularEntriesGroup CreateEntriesGroupItem()
	{
		return new RoguelikePopularEntriesGroup
		{
			IsLastGroup = IsLastGroup
		};
	}

	private RoguelikePopularEntryTypeItem CreateEntriesTypeItem()
	{
		return new RoguelikePopularEntryTypeItem();
	}

	private bool IsLastGroup(int index)
	{
		return index == RoguelikeModel.Instance.GetEntranceViewModel().EntriesDataGroupList.Count - 1;
	}

	public void Refresh(RoguelikeEntranceViewModel vm)
	{
		if (vm.CurrentSelectEntryData != null)
		{
			RefreshSelectEntry(vm, vm.CurrentSelectEntryData);
		}
	}

	public void ScrollToGroup(int groupId)
	{
		UUIItem itemByKey = LayoutEntriesGroup.GetItemByKey(groupId);
		if (itemByKey != null)
		{
			LayoutEntriesGroup.LateScrollTo(itemByKey, null, bTweenAnim: true);
		}
	}

	public void RefreshSelectEntry(RoguelikeEntranceViewModel vm, RoguelikeEntryData entryData, bool isSwitch = false)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		Nullable rogueHotEntryTypeConfig = RoguelikeConfig.Instance.GetRogueHotEntryTypeConfig((int)entryData.Type);
		RogueHotEntryType value = rogueHotEntryTypeConfig.Value;
		FColor color = FColor.FromHex(value.DescRingColor);
		UUITexture? texture = GetTexture(4);
		if (texture != null)
		{
			((UUIItem)texture).SetColor(color);
		}
		value = rogueHotEntryTypeConfig.Value;
		SetTextureByPath(value.Icon, GetTexture(8));
		UUIText text = GetText(9);
		LguiUtil instance = LguiUtil.Instance;
		value = rogueHotEntryTypeConfig.Value;
		instance.SetLocalTextNew(text, value.Name);
		value = rogueHotEntryTypeConfig.Value;
		FColor color2 = FColor.FromHex(value.NameColor);
		((UUIItem)text).SetColor(color2);
		UUISprite sprite = GetSprite(16);
		value = rogueHotEntryTypeConfig.Value;
		SetSpriteByPath(value.FrameIcon, sprite, setSize: false);
		UUIText text2 = GetText(12);
		bool entryDataActiveState = vm.GetEntryDataActiveState(entryData);
		string textStringId;
		if (vm.EntriesDataGroupMap[entryData.GroupId].IsUnlock)
		{
			textStringId = (entryDataActiveState ? "RogueHotEntry_Activate" : "RogueHotEntry_Unactivate");
		}
		else
		{
			textStringId = "RogueHotEntry_Lock";
		}
		LguiUtil.Instance.SetLocalTextNew(text2, textStringId);
		bool flag = !entryDataActiveState;
		Nullable val = ((UUIItem)text2).changeColor;
		((UUIItem)text2).SetChangeColor(flag, ref val);
		GetItem(10).SetUIActive(!entryDataActiveState);
		GetItem(11).SetUIActive(entryDataActiveState);
		RogueHotEntry config = entryData.GetConfig();
		LguiUtil.Instance.SetLocalTextNew(GetText(7), config.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(13), config.Desc, config.DescParam());
		string icon = config.Icon;
		bool flag2 = icon.Contains("Atlas");
		UUITexture texture2 = GetTexture(5);
		((UUIItem)texture2).SetUIActive(!flag2);
		UUISprite sprite2 = GetSprite(6);
		((UUIItem)sprite2).SetUIActive(flag2);
		if (flag2)
		{
			SetSpriteByPath(icon, sprite2, setSize: false);
		}
		else
		{
			SetTextureByPath(icon, texture2);
		}
		if (isSwitch)
		{
			GetUiNiagara(14).ActivateSystem(true);
			LevelSequencePlayer.PlayOrReplaySequenceByName("Sle");
		}
	}
}

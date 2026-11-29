using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryItemTipsComponent : UiPanelBase, IItemTipsUiProxy
{
	private enum EDefine
	{
		TxtName,
		SpriteTitleBg,
		SpriteTypeIcon,
		TxtType,
		TexCost,
		TxtLevel,
		TogLock,
		PanelTipsTime,
		TxtTime,
		PanelTipsProperty,
		PanelList,
		PanelSkill,
		MainDescItem,
		TxtDesc,
		BtnConfirmA,
		BtnConfirmB,
		PanelBtnR,
		BtnRA,
		BtnRB,
		PanelBtnL,
		BtnLA,
		BtnLB,
		TexItemIcon,
		PanelBottom,
		PanelDoubleClicked,
		TxtDoubleClicked
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayCloseSequence_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryItemTipsComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryItemTipsComponent honamiStoryItemTipsComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = honamiStoryItemTipsComponent.LevelSequencePlayer.PlaySequenceAsync("Close", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseSequence_003Ed__8>(ref val2, ref this);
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

	private LevelSequencePlayer? LevelSequencePlayer;

	private GenericLayout<HonamiStoryTipsPropertyItem, IHonamiStoryTipsPropertyData>? PropertyLayout;

	private GenericLayout<HonamiStoryTipsTextItem, IHonamiStoryTipsBuffInfo>? SkillLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIText)),
			(4, typeof(UUITexture)),
			(5, typeof(UUIText)),
			(6, typeof(UUIExtendToggle)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIVerticalLayout)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIVerticalLayout)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIText)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIItem)),
			(22, typeof(UUITexture)),
			(23, typeof(UUIItem)),
			(24, typeof(UUIItem)),
			(25, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		GetItem(14).SetUIActive(false);
		GetItem(15).SetUIActive(false);
		GetItem(17).SetUIActive(false);
		GetItem(18).SetUIActive(false);
		GetItem(20).SetUIActive(false);
		GetItem(21).SetUIActive(false);
		((ULGUIBehaviour)GetExtendToggle(6)).RootUIComp.Get().SetUIActive(false);
		UUIItem? item = GetItem(24);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(23);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		PropertyLayout = new GenericLayout<HonamiStoryTipsPropertyItem, IHonamiStoryTipsPropertyData>((UUILayoutBase)(object)GetVerticalLayout(9), CreateProp);
		SkillLayout = new GenericLayout<HonamiStoryTipsTextItem, IHonamiStoryTipsBuffInfo>((UUILayoutBase)(object)GetVerticalLayout(11), CreateSkill);
		GetRootItem().SetPivot(new FVector2D(0.5f, 0.5f));
		GetRootItem().SetAnchorOffset(new FVector2D(0f, 0f));
	}

	protected override void OnBeforeShow()
	{
		PlayStartSequence();
	}

	private void PlayStartSequence()
	{
		LevelSequencePlayer?.PlaySequencePurely("Start");
	}

	[AsyncStateMachine(typeof(_003CPlayCloseSequence_003Ed__8))]
	public UniTask PlayCloseSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCloseSequence_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCloseSequence_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(ItemTipsData dataFrom)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		if (!(dataFrom is TipsHonamiStoryData tipsHonamiStoryData))
		{
			return;
		}
		Nullable honamiStoryItem = HonamiStoryConfig.Instance.GetHonamiStoryItem(tipsHonamiStoryData.ConfigId);
		if (!honamiStoryItem.HasValue)
		{
			return;
		}
		HonamiStoryItem value = honamiStoryItem.Value;
		string name = value.Name;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), name);
		value = honamiStoryItem.Value;
		string attributesDescription = value.AttributesDescription;
		LguiUtil.Instance.SetLocalTextNew(GetText(13), attributesDescription);
		GetItem(7).SetUIActive(false);
		value = honamiStoryItem.Value;
		string resourceId = ((value.ItemType == 1) ? "SP_TipsTypeIcon1" : "SP_TipsTypeIcon2");
		string text = UiResourceConfig.Instance?.GetResourcePath(resourceId);
		SetSpriteByPath(text ?? string.Empty, GetSprite(2), setSize: false);
		Dictionary<EHonamiStoryItemType, string> honamiItemTypeMap = HonamiStoryDefine.Instance.honamiItemTypeMap;
		value = honamiStoryItem.Value;
		string textStringId = (honamiItemTypeMap.TryGetValue((EHonamiStoryItemType)value.ItemType, out string value2) ? value2 : string.Empty);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), textStringId);
		HonamiStoryConfig instance = HonamiStoryConfig.Instance;
		value = honamiStoryItem.Value;
		Nullable honamiStoryQuality = instance.GetHonamiStoryQuality(value.QualityId);
		HonamiStoryItemQuality value3 = honamiStoryQuality.Value;
		SetSpriteByPath(value3.Bg, GetSprite(1), setSize: false);
		UUIText? text2 = GetText(5);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(0, 1);
		value = honamiStoryItem.Value;
		defaultInterpolatedStringHandler.AppendFormatted(value.SellPrice);
		text2.SetText(defaultInterpolatedStringHandler.ToStringAndClear(), true);
		UUITexture? texture = GetTexture(22);
		value = honamiStoryItem.Value;
		SetItemIcon(texture, value.Id);
		HonamiStoryItemDataBase itemData = HonamiStoryModel.Instance.GetItemData(tipsHonamiStoryData.IncId);
		if (itemData != null && itemData.GetItemType() != EHonamiStoryItemType.Normal && HonamiStoryModel.Instance.GetItemData(tipsHonamiStoryData.IncId) is HonamiStoryEquipItemData honamiStoryEquipItemData)
		{
			int[] mainPropList = honamiStoryEquipItemData.GetMainPropList();
			List<IHonamiStoryTipsPropertyData> list = new List<IHonamiStoryTipsPropertyData>();
			int[] array = mainPropList;
			foreach (int propId in array)
			{
				list.Add(new HonamiStoryTipsPropertyData
				{
					PropId = propId
				});
			}
			PropertyLayout.RefreshByData(list, null, playGridAnim: true);
			List<IHonamiStoryTipsBuffInfo> buffTempIdList = honamiStoryEquipItemData.GetBuffTempIdList();
			SkillLayout.RefreshByData(buffTempIdList, null, playGridAnim: true);
		}
	}

	private HonamiStoryTipsPropertyItem CreateProp()
	{
		return new HonamiStoryTipsPropertyItem();
	}

	private HonamiStoryTipsTextItem CreateSkill()
	{
		return new HonamiStoryTipsTextItem();
	}
}

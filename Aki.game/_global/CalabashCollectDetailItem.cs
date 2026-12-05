using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CalabashCollectDetailItem : UiPanelBase
{
	private enum EComponent
	{
		NameText,
		LevelText,
		StageBarTexture,
		StageItem1,
		StageItem2,
		StageItem3,
		StageItem4,
		HelpBtn,
		SuitLayout,
		DescText,
		PositionBtn,
		LookOverBtn,
		InfoItem,
		SuitItem,
		DescItem,
		MonsterSkinBtn
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CalabashCollectDetailItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CalabashCollectDetailItem CS_0024_003C_003E8__locals10 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals10.InfoLevelSequencePlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals10.GetItem(12));
					CS_0024_003C_003E8__locals10.InfoLevelSequencePlayer.BindSequenceCloseEvent((string eventName) =>
					{
						if (eventName == "Start")
						{
							UUIItem? item = CS_0024_003C_003E8__locals10.GetItem(14);
							if (item != null)
							{
								item.SetUIActive(false);
							}
							UUIItem? item2 = CS_0024_003C_003E8__locals10.GetItem(13);
							if (item2 != null)
							{
								item2.SetUIActive(false);
							}
						}
					});
					List<UniTask> list = new List<UniTask>();
					for (int num2 = 3; num2 <= 6; num2++)
					{
						CalabashCollectStageItem calabashCollectStageItem = new CalabashCollectStageItem();
						CS_0024_003C_003E8__locals10.StageItemList.Add(calabashCollectStageItem);
						list.Add(calabashCollectStageItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals10.GetItem(num2)).GetOwner()));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals10.SuitLayout = new GenericLayout<VisionFetterSuitItem, PhantomFetterGroup>((UUILayoutBase)(object)CS_0024_003C_003E8__locals10.GetHorizontalLayout(8), CS_0024_003C_003E8__locals10.CreateVisionFetterSuitItem);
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

	private int PhantomId;

	private CalabashDevelopRewardData? Data;

	private Nullable ItemConfig;

	private readonly List<CalabashCollectStageItem> StageItemList = new List<CalabashCollectStageItem>();

	private GenericLayout<VisionFetterSuitItem, PhantomFetterGroup>? SuitLayout;

	private LevelSequencePlayer? InfoLevelSequencePlayer;

	private int[]? SkinList;

	private int ShowSkinIndex;

	public Action? OnLookOverBtnClick;

	public Action<int, bool>? OnMonsterSkinBtnClickCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIHorizontalLayout)),
			(9, typeof(UUIText)),
			(10, typeof(UUIButtonComponent)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(10, new Action(OnPositionBtnClick)),
			(7, new Action(OnHelpBtnClick)),
			(11, OnLookOverBtnClick),
			(15, new Action(OnMonsterSkinBtnClick))
		};
	}

	private void OnPositionBtnClick()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		AdventureGuideController instance = AdventureGuideController.Instance;
		EUiTabViewName monsterDetectView = EUiTabViewName.MonsterDetectView;
		Nullable calabashDevelopRewardByMonsterId = CalabashConfig.Instance.GetCalabashDevelopRewardByMonsterId(PhantomId);
		int? param;
		if (!calabashDevelopRewardByMonsterId.HasValue)
		{
			param = null;
		}
		else
		{
			CalabashDevelopReward valueOrDefault = calabashDevelopRewardByMonsterId.GetValueOrDefault();
			param = valueOrDefault.MonsterProbeId;
		}
		instance.JumpToTargetView(monsterDetectView, param);
	}

	private void OnHelpBtnClick()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.CalabashCollectSuitTipId);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnMonsterSkinBtnClick()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		if (SkinList != null)
		{
			ShowSkinIndex++;
			if (ShowSkinIndex >= SkinList.Length)
			{
				ShowSkinIndex = 0;
			}
			if (OnMonsterSkinBtnClickCallBack != null)
			{
				PhantomItem value = PhantomBattleConfig.Instance.GetPhantomItemById(SkinList[ShowSkinIndex]).Value;
				int monsterId = value.MonsterId;
				bool flag = ((ShowSkinIndex == 0) ? (!Data.UnlockData) : (ShowSkinIndex > 0 && !PhantomBattleModel.Instance.GetSkinIsUnlock(SkinList[ShowSkinIndex])));
				OnMonsterSkinBtnClickCallBack(monsterId, flag);
				((ULGUIBehaviour)GetButton(11)).RootUIComp.Get().SetUIActive(!flag);
			}
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnSuitItemClick(int id)
	{
		EventSystem.Instance.Emit(EEventName.JumpToPhantomBattleFettersTabView, id);
	}

	private VisionFetterSuitItem CreateVisionFetterSuitItem()
	{
		return new VisionFetterSuitItem
		{
			OnItemClick = OnSuitItemClick
		};
	}

	public void Update(CalabashDevelopRewardData data)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		CalabashDevelopRewardData? data2 = Data;
		int phantomId;
		if (data2 == null)
		{
			phantomId = 0;
		}
		else
		{
			CalabashDevelopReward developRewardData = data2.DevelopRewardData;
			phantomId = developRewardData.MonsterId;
		}
		PhantomId = phantomId;
		int[] phantomItemIdArrayByMonsterId = PhantomBattleModel.Instance.GetPhantomItemIdArrayByMonsterId(PhantomId);
		ItemConfig = InventoryConfig.Instance.GetPhantomItemConfig(phantomItemIdArrayByMonsterId[0]);
		Refresh();
	}

	public void UpdateSkinInfo(int data)
	{
		PhantomId = data;
		int[] phantomItemIdArrayByMonsterId = PhantomBattleModel.Instance.GetPhantomItemIdArrayByMonsterId(PhantomId);
		ItemConfig = InventoryConfig.Instance.GetPhantomItemConfig(phantomItemIdArrayByMonsterId[0]);
		if (ShowSkinIndex != 0)
		{
			RefreshTitleBySkinId();
		}
		else
		{
			RefreshTitle();
		}
	}

	public void Refresh()
	{
		RefreshTitle();
		RefreshStage();
		RefreshSuit();
		RefreshDesc();
		RefreshInfoItem();
		RefreshSkinBtn();
	}

	public void RefreshTitle()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		CalabashDevelopRewardData data = Data;
		if (data.UnlockData)
		{
			CalabashDevelopReward value = CalabashConfig.Instance.GetCalabashDevelopRewardByMonsterId(PhantomId).Value;
			string monsterNumber = value.MonsterNumber;
			IReadOnlyList<PhantomItem> phantomItemByMonsterId = PhantomBattleConfig.Instance.GetPhantomItemByMonsterId(PhantomId);
			PhantomBattleConfig instance = PhantomBattleConfig.Instance;
			PhantomItem val = phantomItemByMonsterId[0];
			Nullable phantomRareConfig = instance.GetPhantomRareConfig(val.Rarity);
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(data.SkillName, (string)null);
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.SetText(monsterNumber + localTextNew, true);
			}
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(1);
			PhantomRarity value2 = phantomRareConfig.Value;
			instance2.SetLocalTextNew(text2, value2.Desc);
		}
	}

	public void RefreshTitleBySkinId()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (Data.UnlockData)
		{
			CalabashDevelopReward value = CalabashConfig.Instance.GetCalabashDevelopRewardByMonsterId(PhantomId).Value;
			string monsterNumber = value.MonsterNumber;
			PhantomItem value2 = ItemConfig.Value;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value2.MonsterName, (string)null);
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.SetText(monsterNumber + localTextNew, true);
			}
		}
	}

	public void RefreshStage()
	{
		ICalabashDevelopRewardInfoData[] calabashDevelopRewardInfoData = CalabashModel.Instance.GetCalabashDevelopRewardInfoData(PhantomId);
		if (calabashDevelopRewardInfoData == null || calabashDevelopRewardInfoData.Length != StageItemList.Count)
		{
			return;
		}
		int num = calabashDevelopRewardInfoData.Length;
		int num2 = -1;
		for (int i = 0; i < StageItemList.Count; i++)
		{
			ICalabashDevelopRewardInfoData calabashDevelopRewardInfoData2 = calabashDevelopRewardInfoData[i];
			StageItemList[i].Refresh(calabashDevelopRewardInfoData2, isSelected: false, i);
			if (calabashDevelopRewardInfoData2.IsUnlock)
			{
				num2 = i;
			}
		}
		UUITexture? texture = GetTexture(2);
		if (texture != null)
		{
			texture.SetFillAmount((float)num2 / (float)(num - 1));
		}
	}

	public void RefreshSuit()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		PhantomItem value = ItemConfig.Value;
		int[] array = value.FetterGroup();
		List<PhantomFetterGroup> list = new List<PhantomFetterGroup>();
		int[] array2 = array;
		foreach (int groupId in array2)
		{
			PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(groupId);
			list.Add(fetterGroupById);
		}
		SuitLayout?.RefreshByData(list);
	}

	public void RefreshDesc()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleConfig instance = PhantomBattleConfig.Instance;
		PhantomItem value = ItemConfig.Value;
		Nullable phantomSkillBySkillId = instance.GetPhantomSkillBySkillId(value.SkillId);
		if (phantomSkillBySkillId.HasValue)
		{
			PhantomSkill value2 = phantomSkillBySkillId.Value;
			if (!StringUtils.IsEmpty(value2.SimplyDescription))
			{
				LguiUtil instance2 = LguiUtil.Instance;
				UUIText? text = GetText(9);
				value2 = phantomSkillBySkillId.Value;
				instance2.SetLocalTextNew(text, value2.SimplyDescription);
				return;
			}
		}
		GetText(9).SetText("", true);
	}

	public void RefreshInfoItem()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		GetItem(12).SetUIActive(Data.UnlockData);
		((ULGUIBehaviour)GetButton(11)).RootUIComp.Get().SetUIActive(Data.UnlockData);
	}

	public void RefreshSkinBtn()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleModel instance = PhantomBattleModel.Instance;
		CalabashDevelopReward developRewardData = Data.DevelopRewardData;
		int[] monsterSkinListByMonsterId = instance.GetMonsterSkinListByMonsterId(developRewardData.MonsterId);
		if (monsterSkinListByMonsterId == null)
		{
			((ULGUIBehaviour)GetButton(15)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		((ULGUIBehaviour)GetButton(15)).RootUIComp.Get().SetUIActive(Data.UnlockData && monsterSkinListByMonsterId.Length > 1);
		SkinList = monsterSkinListByMonsterId;
		ShowSkinIndex = 0;
	}

	public void RefreshDetailState()
	{
		bool ifSimpleState = CalabashModel.Instance.GetIfSimpleState();
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(!ifSimpleState);
		}
		UUIItem? item2 = GetItem(13);
		if (item2 != null)
		{
			item2.SetUIActive(!ifSimpleState);
		}
	}

	public void PlayDetailShowSequence()
	{
		InfoLevelSequencePlayer?.PlayLevelSequenceByName("Start", blockClick: true);
	}

	public void PlayDetailHideSequence()
	{
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(13);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		InfoLevelSequencePlayer?.PlayLevelSequenceByName("Close", blockClick: true);
	}
}

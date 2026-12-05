using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Role;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Monster;

public class PinballMonsterDetailView : UiViewBase
{
	private enum EComponents
	{
		CaptionItem,
		MultiTemplateScrollView,
		TitleTemplateItem,
		MonsterGridTemplateItem,
		NameText,
		BdItem,
		SkillLayout,
		SkillItem,
		MonsterSpineRootItem,
		MonsterBgTexture,
		MonsterSpine,
		CGTexture,
		InfoScrollView,
		DescText,
		TypeIconSprite
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballMonsterDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballMonsterDetailView pinballMonsterDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					pinballMonsterDetailView.LevelId = (int)pinballMonsterDetailView.OpenParam;
					pinballMonsterDetailView.SelectedGridIndex = -1;
					pinballMonsterDetailView.SelectedGridData = null;
					pinballMonsterDetailView.SelectedMonsterTypeConfig = null;
					pinballMonsterDetailView.SelectedSkillIndex = -1;
					pinballMonsterDetailView.GridDataList = new List<IMultiTemplateGridData>();
					pinballMonsterDetailView.TitleDataMap = new Dictionary<EPinballMonsterRiskType, PinballMonsterRiskTypeTitleGridData>();
					pinballMonsterDetailView.MonsterDataMap = new Dictionary<EPinballMonsterRiskType, List<PinballMonsterMultiTemplateGridData>>();
					pinballMonsterDetailView.SkillTabItemDataList = new List<IPinballMonsterSkillTabItemData>();
					pinballMonsterDetailView.SkillConfigList = new List<PinballMonsterSkillDisplay>();
					pinballMonsterDetailView.SkillTabNameList = new string[3] { "Pinball_Monster_SkillName01", "Pinball_Monster_SkillName02", "Pinball_Monster_SkillName03" };
					pinballMonsterDetailView.CaptionItem = new PopupCaptionItem();
					pinballMonsterDetailView.MediaPlayer = new MediaPlayer(pinballMonsterDetailView.GetTexture(11));
					pinballMonsterDetailView.GridScrollView = new MultiTemplateScrollView(pinballMonsterDetailView.GetMultiTemplateScrollViewComponent(1));
					pinballMonsterDetailView.SkillLayout = new GenericLayout<PinballMonsterSkillTabItem, IPinballMonsterSkillTabItemData>(pinballMonsterDetailView.GetLayoutBase(6), pinballMonsterDetailView.CreateSkillItem);
					pinballMonsterDetailView.BdItem = new PinballRoleClassItem();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						pinballMonsterDetailView.BdItem.CreateThenShowByActorAsync(((UActorComponent)pinballMonsterDetailView.GetItem(5)).GetOwner()),
						pinballMonsterDetailView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)pinballMonsterDetailView.GetItem(0)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val2, ref this);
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
				pinballMonsterDetailView.CaptionItem.SetCloseCallBack(pinballMonsterDetailView.OnClickClose);
				pinballMonsterDetailView.UpdateGridDataList();
				pinballMonsterDetailView.SetSelectedGridData(1);
				pinballMonsterDetailView.RefreshGrids();
				pinballMonsterDetailView.RefreshMonsterInfo();
				pinballMonsterDetailView.RootActor.OnSequencePlayEvent.Bind((Action<string, string>)pinballMonsterDetailView.OnEventSequence);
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

	protected int LevelId;

	protected int SelectedGridIndex;

	protected PinballMonsterMultiTemplateGridData? SelectedGridData;

	protected Nullable SelectedMonsterTypeConfig;

	protected int SelectedSkillIndex;

	protected List<IMultiTemplateGridData> GridDataList;

	protected Dictionary<EPinballMonsterRiskType, PinballMonsterRiskTypeTitleGridData> TitleDataMap;

	protected Dictionary<EPinballMonsterRiskType, List<PinballMonsterMultiTemplateGridData>> MonsterDataMap;

	protected List<IPinballMonsterSkillTabItemData> SkillTabItemDataList;

	protected List<PinballMonsterSkillDisplay> SkillConfigList;

	private string[] SkillTabNameList;

	private MediaPlayer? MediaPlayer;

	protected MultiTemplateScrollView? GridScrollView;

	protected GenericLayout<PinballMonsterSkillTabItem, IPinballMonsterSkillTabItemData>? SkillLayout;

	protected PinballRoleClassItem? BdItem;

	protected PopupCaptionItem? CaptionItem;

	private bool SkillInfoDirty;

	public PinballMonsterDetailView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIMultiTemplateScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUILayoutBase));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		num2++;
		span[num2] = (12, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		UiViewSequence?.PlayOrReplaySequenceByName("Switch01");
	}

	public void UpdateGridDataList()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> hashSet = PinballModel.Instance.CollectMonsterTypesByLevel(LevelId);
		int num = SelectedGridData?.Data.ItemData.Id ?? 0;
		foreach (int item3 in hashSet)
		{
			PinballMonsterType value = PinballConfig.Instance.GetPinballMonsterTypeConfigById(item3).Value;
			EPinballMonsterRiskType riskType = (EPinballMonsterRiskType)value.RiskType;
			if (!TitleDataMap.ContainsKey(riskType))
			{
				PinballMonsterRiskTypeTitleGridData value2 = new PinballMonsterRiskTypeTitleGridData(PinballConfig.Instance.GetPinballMonsterRiskTypeConfigById((int)riskType).Value);
				TitleDataMap[riskType] = value2;
			}
			if (!MonsterDataMap.TryGetValue(riskType, out List<PinballMonsterMultiTemplateGridData> value3))
			{
				value3 = new List<PinballMonsterMultiTemplateGridData>();
				MonsterDataMap[riskType] = value3;
			}
			PinballItemDataMonster itemData = new PinballItemDataMonster
			{
				Type = EPinballItemType.Monster,
				Id = item3
			};
			PinballMonsterMultiTemplateGridData item = new PinballMonsterMultiTemplateGridData(new PinballItemSyncMonsterGridViewData
			{
				ItemData = itemData,
				IsSelected = (item3 == num),
				OnStateChangeDelegate = OnMonsterGridStateChange
			});
			value3.Add(item);
		}
		foreach (List<PinballMonsterMultiTemplateGridData> value4 in MonsterDataMap.Values)
		{
			value4.Sort((PinballMonsterMultiTemplateGridData a, PinballMonsterMultiTemplateGridData b) => a.Data.ItemData.Id - b.Data.ItemData.Id);
		}
		List<EPinballMonsterRiskType> list = new List<EPinballMonsterRiskType>(TitleDataMap.Keys);
		list.Sort((EPinballMonsterRiskType a, EPinballMonsterRiskType b) => b - a);
		foreach (EPinballMonsterRiskType item4 in list)
		{
			List<PinballMonsterMultiTemplateGridData> collection = MonsterDataMap[item4];
			PinballMonsterRiskTypeTitleGridData item2 = TitleDataMap[item4];
			GridDataList.Add(item2);
			GridDataList.AddRange(collection);
		}
	}

	public void SetSelectedGridData(int index)
	{
		if (index >= 0 && index < GridDataList.Count)
		{
			PinballMonsterMultiTemplateGridData selectedGridData = SelectedGridData;
			if (selectedGridData != null)
			{
				selectedGridData.Data.IsSelected = false;
			}
			SelectedGridIndex = index;
			PinballMonsterMultiTemplateGridData pinballMonsterMultiTemplateGridData = (SelectedGridData = (PinballMonsterMultiTemplateGridData)GridDataList[index]);
			pinballMonsterMultiTemplateGridData.Data.IsSelected = true;
			SelectedSkillIndex = -1;
			int id = pinballMonsterMultiTemplateGridData.Data.ItemData.Id;
			SelectedMonsterTypeConfig = PinballConfig.Instance.GetPinballMonsterTypeConfigById(id);
			UpdateSkillDataList();
			SetSelectedSkillIndex(0);
		}
	}

	public void UpdateSkillDataList()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedGridData == null || !SelectedMonsterTypeConfig.HasValue)
		{
			return;
		}
		SkillConfigList.Clear();
		SkillTabItemDataList.Clear();
		PinballMonsterType value = SelectedMonsterTypeConfig.Value;
		int[] array = value.DisplayedSkillList();
		if (array.Length >= 0)
		{
			for (int i = 0; i < array.Length; i++)
			{
				int id = array[i];
				Nullable pinballMonsterSkillDisplayConfigById = PinballConfig.Instance.GetPinballMonsterSkillDisplayConfigById(id);
				SkillConfigList.Add(pinballMonsterSkillDisplayConfigById.Value);
				PinballMonsterSkillTabItemData item = new PinballMonsterSkillTabItemData
				{
					IsSelected = (i == SelectedSkillIndex),
					Name = SkillTabNameList[i],
					OnSelected = OnSkillTabItemSelected
				};
				SkillTabItemDataList.Add(item);
			}
		}
	}

	public void SetSelectedSkillIndex(int index)
	{
		if (index >= 0 && index < SkillTabItemDataList.Count)
		{
			int selectedSkillIndex = SelectedSkillIndex;
			if (selectedSkillIndex != -1)
			{
				SkillTabItemDataList[selectedSkillIndex].IsSelected = false;
			}
			SelectedSkillIndex = index;
			SkillTabItemDataList[index].IsSelected = true;
		}
	}

	public void RefreshGrids()
	{
		MultiTemplateScrollViewRefreshContext context = new MultiTemplateScrollViewRefreshContext(GridDataList);
		GridScrollView?.RefreshByData(context);
	}

	public void SelectGrid(int index)
	{
		int selectedGridIndex = SelectedGridIndex;
		if (selectedGridIndex != index)
		{
			SetSelectedGridData(index);
			if (selectedGridIndex != -1)
			{
				(GridScrollView?.GetProxyByGridIndex(selectedGridIndex) as PinballItemSyncMonsterGridView).RefreshToggleState(bJumpToEnd: false);
			}
			(GridScrollView?.GetProxyByGridIndex(index) as PinballItemSyncMonsterGridView).RefreshToggleState(bJumpToEnd: false);
			RefreshMonsterInfo();
			UiViewSequence?.PlayOrReplaySequenceByName("Switch01");
		}
	}

	public void SelectSkill(int index)
	{
		if (index >= 0 && index < SkillConfigList.Count)
		{
			int selectedSkillIndex = SelectedSkillIndex;
			SetSelectedSkillIndex(index);
			if (selectedSkillIndex != -1)
			{
				SkillLayout?.GetLayoutItemByIndex(selectedSkillIndex)?.RefreshToggle(bJumpToEnd: false);
			}
			SkillLayout?.GetLayoutItemByIndex(index)?.RefreshToggle(bJumpToEnd: false);
			SkillInfoDirty = true;
			UiViewSequence?.PlayOrReplaySequenceByName("Switch02");
		}
	}

	public void RefreshMonsterInfo()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedGridData != null && SelectedMonsterTypeConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(4);
			PinballMonsterType value = SelectedMonsterTypeConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
			PinballConfig instance2 = PinballConfig.Instance;
			value = SelectedMonsterTypeConfig.Value;
			Nullable pinballMonsterRiskTypeConfigById = instance2.GetPinballMonsterRiskTypeConfigById(value.RiskType);
			PinballMonsterRiskType value2 = pinballMonsterRiskTypeConfigById.Value;
			SetSpriteByPath(value2.Icon1, GetSprite(14), setSize: false);
			value = SelectedMonsterTypeConfig.Value;
			int recommendBd = value.RecommendBd;
			if (recommendBd != 0)
			{
				BdItem.SetUiActive(visibility: true);
				Nullable pinballBdConfigById = PinballConfig.Instance.GetPinballBdConfigById(recommendBd);
				PinballRoleClassItemData pinballRoleClassItemData = new PinballRoleClassItemData();
				PinballBdConfig value3 = pinballBdConfigById.Value;
				pinballRoleClassItemData.Name = value3.BdName;
				value3 = pinballBdConfigById.Value;
				pinballRoleClassItemData.IconPath = value3.Icon;
				value3 = pinballBdConfigById.Value;
				pinballRoleClassItemData.BgColor = value3.BgColor;
				PinballRoleClassItemData data = pinballRoleClassItemData;
				BdItem.Refresh(data, isSelected: false, 0);
			}
			else
			{
				BdItem.SetUiActive(visibility: false);
			}
			bool flag = SkillConfigList.Count > 0;
			((ULGUIBehaviour)GetLayoutBase(6)).RootUIComp.Get().SetUIActive(flag);
			GetItem(8).SetUIActive(!flag);
			((UUIItem)GetTexture(11)).SetUIActive(flag);
			if (flag)
			{
				SkillLayout?.RefreshByData(SkillTabItemDataList);
				RefreshSkillInfo();
			}
			else
			{
				RefreshNormalMonsterInfo();
			}
		}
	}

	public void RefreshSkillInfo()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedGridData != null)
		{
			PinballMonsterSkillDisplay val = SkillConfigList[SelectedSkillIndex];
			LguiUtil.Instance.SetLocalTextNew(GetText(13), val.Desc);
			MediaPlayer.PlayVideo(val.VideoName, val.VideoPath, isLooping: true);
		}
	}

	public void RefreshNormalMonsterInfo()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedGridData != null && SelectedMonsterTypeConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(13);
			PinballMonsterType value = SelectedMonsterTypeConfig.Value;
			instance.SetLocalTextNew(text, value.Desc);
			USpineSkeletonAnimationComponent spine = GetSpine(10);
			value = SelectedMonsterTypeConfig.Value;
			string spineAtlasPath = value.SpineAtlasPath;
			value = SelectedMonsterTypeConfig.Value;
			UniTaskExtensions.Forget(SetSpineAssetByPath(spineAtlasPath, value.SpineSkeletonDataPath, spine));
			value = SelectedMonsterTypeConfig.Value;
			SetTextureByPath(value.SpineBg, GetTexture(9));
		}
	}

	private void OnMonsterGridStateChange(IPinballItemToggleCallback callbackParameter)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)callbackParameter.State == 1)
		{
			PinballItemSyncMonsterGridView pinballItemSyncMonsterGridView = callbackParameter.View as PinballItemSyncMonsterGridView;
			SelectGrid(pinballItemSyncMonsterGridView.GridIndex);
		}
	}

	private void OnSkillTabItemSelected(int gridIndex)
	{
		SelectSkill(gridIndex);
	}

	private PinballMonsterSkillTabItem CreateSkillItem()
	{
		return new PinballMonsterSkillTabItem();
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	private void OnEventSequence(string sequenceName, string eventName)
	{
		if (sequenceName == "Switch02" && eventName == "Switch02" && SkillInfoDirty)
		{
			RefreshSkillInfo();
			SkillInfoDirty = false;
		}
	}

	protected override void OnBeforeDestroy()
	{
		MediaPlayer?.Clear();
		MediaPlayer = null;
	}
}

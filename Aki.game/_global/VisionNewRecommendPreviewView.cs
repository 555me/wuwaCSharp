using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VisionNewRecommendPreviewView : UiViewBase
{
	private static class ETextId
	{
		public const string Apply = "PhantomRecommend_Button05";

		public const string ApplySameEquip = "PhantomRecommend_Tips05";
	}

	private enum EComp
	{
		Caption,
		RoleIcon,
		RoleName,
		CurEquipItem,
		RecommendEquipItem,
		LeftTop,
		RightTop,
		Scroll,
		ScrollContent,
		ScrollItem,
		ApplyBtn,
		BackBtn,
		EmptyItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionNewRecommendPreviewView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionNewRecommendPreviewView visionNewRecommendPreviewView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					visionNewRecommendPreviewView.CurEquipPanel = new VisionNewRecommendPreviewEquipItem();
					list.Add(visionNewRecommendPreviewView.CurEquipPanel.CreateThenShowByActorAsync(((UActorComponent)visionNewRecommendPreviewView.GetItem(3)).GetOwner()));
					visionNewRecommendPreviewView.RecommendEquipPanel = new VisionNewRecommendPreviewEquipItem();
					list.Add(visionNewRecommendPreviewView.RecommendEquipPanel.CreateThenShowByActorAsync(((UActorComponent)visionNewRecommendPreviewView.GetItem(4)).GetOwner()));
					visionNewRecommendPreviewView.CurEquipTopItem = new VisionNewRecommendPreviewTopItem();
					list.Add(visionNewRecommendPreviewView.CurEquipTopItem.CreateThenShowByActorAsync(((UActorComponent)visionNewRecommendPreviewView.GetItem(5)).GetOwner()));
					visionNewRecommendPreviewView.RecommendEquipTopItem = new VisionNewRecommendPreviewTopItem();
					list.Add(visionNewRecommendPreviewView.RecommendEquipTopItem.CreateThenShowByActorAsync(((UActorComponent)visionNewRecommendPreviewView.GetItem(6)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val2, ref this);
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

	private PopupCaptionItem? Caption;

	private VisionNewRecommendPreviewEquipItem? CurEquipPanel;

	private VisionNewRecommendPreviewEquipItem? RecommendEquipPanel;

	private VisionNewRecommendPreviewTopItem? CurEquipTopItem;

	private VisionNewRecommendPreviewTopItem? RecommendEquipTopItem;

	private GenericScrollViewNew<VisionNewRecommendPreviewAttrItem, VisionAssembleAttrData>? AttributeLayout;

	private ButtonItem? ApplyBtn;

	private RoleViewViewModel? ViewModel;

	private List<int>? CurUniqueIdList;

	private int[]? RecommendUniqueIdList;

	private bool IsSameEquip;

	private bool IsBothEmpty;

	private HashSet<int>? RecommendAttrIdSet;

	public new IVisionNewRecommendPreviewViewOpenParam OpenParam => (IVisionNewRecommendPreviewViewOpenParam)base.OpenParam;

	public VisionNewRecommendPreviewView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIScrollViewWithScrollbarComponent)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (11, new Action(CloseCallBack)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__19))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnHandlePostLoadScene(bool isSceneLoad)
	{
		if (SceneLoaded && !UiSceneManager.Instance.HasRoleSystemRoleActor())
		{
			int currentSelectRoleId = OpenParam.Proxy.CurrentSelectRoleId;
			ViewModel = new RoleViewViewModel(currentSelectRoleId, isNeedLoadRole: true);
			ViewModel.HandleLoadScene(null);
		}
	}

	protected override void OnHandleReleaseScene()
	{
		TryReleaseScene();
	}

	private void TryReleaseScene()
	{
		if (ViewModel != null)
		{
			ViewModel.HandleReleaseScene();
		}
		ViewModel = null;
	}

	protected override void OnBeforeDestroy()
	{
		TryReleaseScene();
	}

	protected override void OnStart()
	{
		InitData();
		InitCaptionItem();
		InitAttributeLayout();
		RefreshRoleInfo();
		RefreshCurEquip();
		RefreshRecommendEquip();
		RefreshCurEquipDetail();
		RefreshRecommendEquipDetail();
		RefreshAttributeScroller();
		RefreshApplyBtn();
	}

	private void InitData()
	{
		CurUniqueIdList = new List<int>(PhantomBattleModel.Instance.GetBattleDataById(OpenParam.Proxy.CurrentSelectRoleId).GetIncrIdList());
		RecommendUniqueIdList = VisionRecommendModel.Instance.GetRecommendEquipUniqueIdListNew(OpenParam.Proxy.CurrentSelectRoleId, OpenParam.Proxy.CurrentSelectFirstVisionMonsterId, OpenParam.Proxy.GetCurrentSelectRecommendInfo());
		List<int> curUniqueIdList = CurUniqueIdList;
		bool flag = true;
		for (int i = 0; i < curUniqueIdList.Count; i++)
		{
			if (curUniqueIdList[i] != 0)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			int[] recommendUniqueIdList = RecommendUniqueIdList;
			for (int j = 0; j < recommendUniqueIdList.Length; j++)
			{
				if (recommendUniqueIdList[j] != 0)
				{
					flag = false;
					break;
				}
			}
		}
		IsBothEmpty = flag;
		IsSameEquip = CheckUniqueIdListEqual(CurUniqueIdList, RecommendUniqueIdList);
		RecommendAttrIdSet = GetRecommendAttrIds(OpenParam.Proxy.CurrentSelectRoleId);
	}

	private bool CheckUniqueIdListEqual(IReadOnlyList<int> listA, IReadOnlyList<int> listB)
	{
		if (listA[0] != listB[0])
		{
			return false;
		}
		List<int> list = new List<int>();
		for (int i = 1; i < listA.Count; i++)
		{
			list.Add(listA[i]);
		}
		list.Sort();
		List<int> list2 = new List<int>();
		for (int j = 1; j < listB.Count; j++)
		{
			list2.Add(listB[j]);
		}
		list2.Sort();
		for (int k = 0; k < list.Count; k++)
		{
			if (list[k] != list2[k])
			{
				return false;
			}
		}
		return true;
	}

	private void RefreshApplyBtn()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		ApplyBtn = new ButtonItem(GetItem(10));
		if (IsBothEmpty)
		{
			ApplyBtn?.SetActive(visibility: false);
			((ULGUIBehaviour)GetButton(11)).RootUIComp.Get().SetUIActive(true);
		}
		else if (IsSameEquip)
		{
			ApplyBtn.SetEnableClick(state: false);
			ApplyBtn.TrySetLocalTextNew("PhantomRecommend_Tips05");
		}
		else
		{
			ApplyBtn.SetEnableClick(state: true);
			ApplyBtn.TrySetLocalTextNew("PhantomRecommend_Button05");
			ApplyBtn.SetFunction(OnClickApplyBtn);
		}
	}

	private void InitCaptionItem()
	{
		Caption = new PopupCaptionItem(GetItem(0));
		Caption.SetCloseCallBack(CloseCallBack);
		Caption.SetHelpBtnActive(state: false);
	}

	private void CloseCallBack()
	{
		CloseMe();
	}

	private void InitAttributeLayout()
	{
		AttributeLayout = new GenericScrollViewNew<VisionNewRecommendPreviewAttrItem, VisionAssembleAttrData>(GetScrollViewWithScrollbar(7), InitAttributeItem);
	}

	private VisionNewRecommendPreviewAttrItem InitAttributeItem()
	{
		return new VisionNewRecommendPreviewAttrItem();
	}

	private void RefreshRoleInfo()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleSkinConfig = GetRoleSkinConfig();
		if (roleSkinConfig.HasValue)
		{
			RefreshRoleIcon(roleSkinConfig.Value);
			RefreshRoleName(roleSkinConfig.Value);
		}
	}

	private Nullable GetRoleSkinConfig()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		int currentSelectRoleId = OpenParam.Proxy.CurrentSelectRoleId;
		RoleSkinData roleSkinData = RoleSkinModel.Instance?.GetRoleSkinDataByRoleId(currentSelectRoleId);
		if (roleSkinData != null)
		{
			return roleSkinData.GetRoleSkinConfig();
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(currentSelectRoleId);
		if (!roleConfig.HasValue)
		{
			return null;
		}
		SkinConfig instance = SkinConfig.Instance;
		RoleInfo value = roleConfig.Value;
		return instance.GetRoleSkinConfig(value.SkinId);
	}

	private void RefreshRoleIcon(RoleSkin roleSkinConfig)
	{
		string tag = "RoleIcon1";
		string roleSkinConfigParam = ComponentConfig.Instance.GetRoleSkinConfigParam(tag);
		string path = default;
		if (roleSkinConfigParam != null && roleSkinConfigParam != "" && roleSkinConfig.TryGetMember(roleSkinConfigParam, ref path))
		{
			SetTextureByPath(path, GetTexture(1));
		}
	}

	private void RefreshRoleName(RoleSkin roleSkinConfig)
	{
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(RoleConfig.Instance.GetRoleName(roleSkinConfig.Name), true);
		}
	}

	private void RefreshCurEquip()
	{
		List<VisionNewRecommendPhantomItemData> data = BuildCurEquipData();
		CurEquipPanel?.Update(data);
	}

	private List<VisionNewRecommendPhantomItemData?> BuildCurEquipData()
	{
		int num = 5;
		List<VisionNewRecommendPhantomItemData> list = new List<VisionNewRecommendPhantomItemData> { null, null, null, null, null };
		for (int i = 0; i < num; i++)
		{
			int roleIndexPhantomId = PhantomBattleModel.Instance.GetRoleIndexPhantomId(OpenParam.Proxy.CurrentSelectRoleId, i);
			if (roleIndexPhantomId != 0)
			{
				PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(roleIndexPhantomId);
				if (phantomBattleData != null)
				{
					list[i] = new VisionNewRecommendPhantomItemData
					{
						PhantomId = phantomBattleData.GetConfigId(useSkin: true),
						FetterGroupId = phantomBattleData.GetFetterGroupId(),
						Cost = phantomBattleData.GetCost(),
						UniqueId = roleIndexPhantomId,
						Level = phantomBattleData.GetPhantomLevel()
					};
				}
			}
		}
		return list;
	}

	private void RefreshRecommendEquip()
	{
		List<VisionNewRecommendPhantomItemData> data = BuildRecommendEquipData();
		RecommendEquipPanel?.Update(data);
	}

	private List<VisionNewRecommendPhantomItemData?> BuildRecommendEquipData()
	{
		if (OpenParam.Proxy.GetCurrentSelectRecommendInfo() == null)
		{
			return new List<VisionNewRecommendPhantomItemData>();
		}
		List<VisionNewRecommendPhantomItemData> list = new List<VisionNewRecommendPhantomItemData>();
		int[] recommendUniqueIdList = RecommendUniqueIdList;
		foreach (int uniqueId in recommendUniqueIdList)
		{
			PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(uniqueId);
			if (phantomBattleData != null)
			{
				list.Add(new VisionNewRecommendPhantomItemData
				{
					PhantomId = phantomBattleData.GetConfigId(useSkin: true),
					FetterGroupId = phantomBattleData.GetFetterGroupId(),
					Cost = phantomBattleData.GetCost(),
					UniqueId = uniqueId,
					Level = phantomBattleData.GetPhantomLevel()
				});
			}
		}
		return list;
	}

	private void RefreshCurEquipDetail()
	{
		CurEquipTopItem?.Refresh(BuildTopData(isRecommend: false));
	}

	private void RefreshRecommendEquipDetail()
	{
		RecommendEquipTopItem?.Refresh(BuildTopData(isRecommend: true));
	}

	private HashSet<int> GetRecommendAttrIds(int roleId)
	{
		HashSet<int> hashSet = new HashSet<int>();
		Dictionary<int, VisionAttrRecommendInfo> roleAllAttrRecommendInfo = VisionRecommendModel.Instance.GetRoleAllAttrRecommendInfo(roleId);
		if (roleAllAttrRecommendInfo == null)
		{
			return hashSet;
		}
		foreach (VisionAttrRecommendInfo value in roleAllAttrRecommendInfo.Values)
		{
			foreach (AttrRecommendInfo item in value.GetMainAttrRecommendInfo())
			{
				hashSet.Add(item.GetAttrId());
			}
			foreach (AttrRecommendInfo item2 in value.GetSubAttrRecommendInfo())
			{
				hashSet.Add(item2.GetAttrId());
			}
		}
		return hashSet;
	}

	private VisionNewRecommendPreviewTopData BuildTopData(bool isRecommend)
	{
		List<int> list = (isRecommend ? new List<int>(RecommendUniqueIdList) : CurUniqueIdList);
		List<VisionFetterData> list2 = FilterSameFetterData(VisionEquipGroupModel.Instance.GetVisionFetterDataByIncIdList(list));
		List<VisionAssembleSuitItemData> list3 = new List<VisionAssembleSuitItemData>();
		foreach (VisionFetterData item in list2)
		{
			VisionAssembleSuitItemData visionAssembleSuitItemData = new VisionAssembleSuitItemData();
			visionAssembleSuitItemData.Phrase(item);
			list3.Add(visionAssembleSuitItemData);
		}
		int num = 0;
		foreach (int item2 in list)
		{
			num += PhantomBattleModel.Instance.GetPhantomBattleData(item2)?.GetCost() ?? 0;
		}
		return new VisionNewRecommendPreviewTopData
		{
			Cost = num,
			SuitList = list3
		};
	}

	private List<VisionFetterData> FilterSameFetterData(List<VisionFetterData> dataList)
	{
		List<VisionFetterData> list = new List<VisionFetterData>();
		Dictionary<int, VisionFetterData> dictionary = new Dictionary<int, VisionFetterData>();
		foreach (VisionFetterData data in dataList)
		{
			dictionary[data.FetterGroupId] = data;
		}
		foreach (VisionFetterData value in dictionary.Values)
		{
			list.Add(value);
		}
		return list;
	}

	private void RefreshAttributeScroller()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		List<VisionAssembleAttrData> list = BuildAttrDetailData();
		bool flag = list.Count > 0;
		((ULGUIBehaviour)GetScrollViewWithScrollbar(7)).RootUIComp.Get().SetUIActive(flag);
		GetItem(12).SetUIActive(!flag);
		AttributeLayout?.RefreshByData(list);
	}

	private List<VisionAssembleAttrData> BuildAttrDetailData()
	{
		List<VisionAssembleAttrData> visionAttrDataListByIncIdList = GetVisionAttrDataListByIncIdList(CurUniqueIdList);
		List<VisionAssembleAttrData> visionAttrDataListByIncIdList2 = GetVisionAttrDataListByIncIdList(RecommendUniqueIdList);
		CombineAttrList(visionAttrDataListByIncIdList2, visionAttrDataListByIncIdList);
		visionAttrDataListByIncIdList2.Sort(SortAttrList);
		return visionAttrDataListByIncIdList2;
	}

	private List<VisionAssembleAttrData> GetVisionAttrDataListByIncIdList(IReadOnlyList<int> incIdList)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> recommendAttrIdSet = RecommendAttrIdSet;
		List<VisionAssembleAttrData> list = new List<VisionAssembleAttrData>();
		int count = incIdList.Count;
		for (int i = 0; i < count; i++)
		{
			PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(incIdList[i]);
			if (phantomBattleData == null)
			{
				continue;
			}
			foreach (PhantomPropInfo item in phantomBattleData.GetPhantomMainProp())
			{
				PhantomMainPropItem phantomMainPropertyItemId = PhantomBattleConfig.Instance.GetPhantomMainPropertyItemId(item.PhantomPropId);
				bool flag = phantomMainPropertyItemId.AddType == 2;
				bool flag2 = false;
				foreach (VisionAssembleAttrData item2 in list)
				{
					if (item2.AttrId == phantomMainPropertyItemId.PropId && item2.IfPercentage == flag)
					{
						item2.CurrentValue += item.Value;
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					VisionAssembleAttrData visionAssembleAttrData = new VisionAssembleAttrData();
					visionAssembleAttrData.AttrId = phantomMainPropertyItemId.PropId;
					visionAssembleAttrData.IfPercentage = flag;
					visionAssembleAttrData.CurrentValue += item.Value;
					visionAssembleAttrData.IsHighLight = recommendAttrIdSet.Contains(phantomMainPropertyItemId.PropId);
					list.Add(visionAssembleAttrData);
				}
			}
			foreach (PhantomPropInfo item3 in phantomBattleData.GetPhantomSubProp())
			{
				PhantomSubProperty phantomSubPropertyById = PhantomBattleConfig.Instance.GetPhantomSubPropertyById(item3.PhantomPropId);
				bool flag3 = phantomSubPropertyById.AddType == 2;
				bool flag4 = false;
				foreach (VisionAssembleAttrData item4 in list)
				{
					if (item4.AttrId == phantomSubPropertyById.PropId && item4.IfPercentage == flag3)
					{
						item4.CurrentValue += item3.Value;
						flag4 = true;
						break;
					}
				}
				if (!flag4)
				{
					VisionAssembleAttrData visionAssembleAttrData2 = new VisionAssembleAttrData();
					visionAssembleAttrData2.AttrId = phantomSubPropertyById.PropId;
					visionAssembleAttrData2.IfPercentage = flag3;
					visionAssembleAttrData2.CurrentValue += item3.Value;
					visionAssembleAttrData2.IsHighLight = recommendAttrIdSet.Contains(phantomSubPropertyById.PropId);
					list.Add(visionAssembleAttrData2);
				}
			}
		}
		return list;
	}

	private int SortAttrList(VisionAssembleAttrData dataB, VisionAssembleAttrData dataA)
	{
		int priority = dataA.GetPriority();
		int priority2 = dataB.GetPriority();
		bool flag = priority != 0;
		bool flag2 = priority2 != 0;
		if (flag & flag2)
		{
			if (priority == priority2)
			{
				bool flag3 = !dataA.IfPercentage;
				int num = ((!dataB.IfPercentage) ? 1 : 0);
				return (flag3 ? 1 : 0) - num;
			}
			return priority - priority2;
		}
		if (flag)
		{
			return -1;
		}
		if (flag2)
		{
			return 1;
		}
		return dataA.GetId() - dataB.GetId();
	}

	private void CombineAttrList(List<VisionAssembleAttrData> compareAttrDataList, List<VisionAssembleAttrData> currentAttrDataList)
	{
		int count = currentAttrDataList.Count;
		for (int i = 0; i < count; i++)
		{
			VisionAssembleAttrData visionAssembleAttrData = currentAttrDataList[i];
			bool flag = false;
			foreach (VisionAssembleAttrData compareAttrData in compareAttrDataList)
			{
				if (compareAttrData.AttrId == visionAssembleAttrData.AttrId && compareAttrData.IfPercentage == visionAssembleAttrData.IfPercentage)
				{
					compareAttrData.CompareValue = visionAssembleAttrData.CurrentValue;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				VisionAssembleAttrData visionAssembleAttrData2 = new VisionAssembleAttrData();
				visionAssembleAttrData2.AttrId = visionAssembleAttrData.AttrId;
				visionAssembleAttrData2.IfPercentage = visionAssembleAttrData.IfPercentage;
				visionAssembleAttrData2.CompareValue = visionAssembleAttrData.CurrentValue;
				visionAssembleAttrData2.CompareMode = true;
				compareAttrDataList.Add(visionAssembleAttrData2);
			}
		}
	}

	private void OnClickApplyBtn(int _)
	{
		if (OpenParam.Proxy.GetCurrentSelectRecommendInfo() != null)
		{
			PhantomBattleController.Instance.ApplyRecommendEquip(OpenParam.Proxy.CurrentSelectRoleId, new List<int>(RecommendUniqueIdList), () =>
			{
				CloseMe();
				OpenParam.OnApplySuccess?.Invoke();
			});
		}
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySubViewNewcomerSignIn : ActivitySubViewBase
{
	private class EComponents
	{
		public const int RewardContent = 0;

		public const int LeftBtn = 1;

		public const int RightBtn = 2;

		public const int BtnFreeReward = 3;

		public const int PnlNml = 4;

		public const int PnlGot = 5;

		public const int GrandRewardText = 6;

		public const int GrandRoleItem = 7;

		public const int GrandWeaponItem = 8;

		public const int Layout = 9;

		public const int GridItem = 10;

		public const int WeaponText = 11;

		public const int WeaponStarLayout = 12;

		public const int WeaponStarItem = 13;

		public const int LookWeaponBtn = 14;

		public const int TitleText = 15;

		public const int RewardCountText = 16;

		public const int TitleLogo = 17;

		public const int TitleLogo2 = 18;

		public const int TitleSubText = 19;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadGrandRewardItem_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewNewcomerSignIn _003C_003E4__this;

		public int index;

		public string switchAnim;

		private Nullable _003Cconfig_003E5__2;

		private Awaiter<AActor?> _003C_003Eu__1;

		private NewcomerGrandRewardSpineItem _003CspineItem_003E5__3;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewNewcomerSignIn activitySubViewNewcomerSignIn = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f3;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01e8;
				}
				ActivitySignGrandReward value;
				if (!activitySubViewNewcomerSignIn.GrandRewardItemMap.ContainsKey(index) && !activitySubViewNewcomerSignIn.GrandRewardLoadSet.Contains(index))
				{
					activitySubViewNewcomerSignIn.GrandRewardLoadSet.Add(index);
					_003Cconfig_003E5__2 = activitySubViewNewcomerSignIn.GrandRewardConfigs[index];
					UUIItem item = activitySubViewNewcomerSignIn.GetItem(0);
					LguiUtil instance = LguiUtil.Instance;
					value = _003Cconfig_003E5__2.Value;
					val = instance.LoadPrefabByAsync(value.GrandSourcePath, item, null, (EResourceLoadPriority)100).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadGrandRewardItem_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_00f3;
				}
				goto end_IL_000e;
				IL_0226:
				if (activitySubViewNewcomerSignIn.LevelSequencePlayer != null)
				{
					activitySubViewNewcomerSignIn.PlaySubViewSequence(switchAnim);
				}
				activitySubViewNewcomerSignIn.GrandRewardLoadSet.Remove(index);
				goto end_IL_000e;
				IL_01e8:
				val2.GetResult();
				activitySubViewNewcomerSignIn.GrandRewardSpineItemMap[index] = _003CspineItem_003E5__3;
				if (activitySubViewNewcomerSignIn.SelectGrandRewardIndex == index)
				{
					_003CspineItem_003E5__3.PlayIdle();
				}
				_003CspineItem_003E5__3 = null;
				goto IL_0226;
				IL_00f3:
				AActor result = val.GetResult();
				if (result != null)
				{
					if (!activitySubViewNewcomerSignIn.IsDestroyOrDestroying)
					{
						UActorComponent obj = ((result != null) ? result.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
						UUIItem val3 = (UUIItem)(object)((obj is UUIItem) ? obj : null);
						if (val3 != null)
						{
							val3.SetUIActive(activitySubViewNewcomerSignIn.SelectGrandRewardIndex == index);
							activitySubViewNewcomerSignIn.GrandRewardItemMap[index] = val3;
						}
						value = _003Cconfig_003E5__2.Value;
						if (value.PreviewType != 2)
						{
							_003CspineItem_003E5__3 = new NewcomerGrandRewardSpineItem();
							UniTask val4 = _003CspineItem_003E5__3.CreateThenShowByActorAsync(result);
							val2 = val4.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadGrandRewardItem_003Ed__29>(ref val2, ref this);
								return;
							}
							goto IL_01e8;
						}
						goto IL_0226;
					}
					ULGUIBPLibrary.DestroyActorWithHierarchy(result, true);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cconfig_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cconfig_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewNewcomerSignIn _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewNewcomerSignIn CS_0024_003C_003E8__locals13 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals13.ActivitySignConfig = ActivitySevenDaySignConfig.Instance.GetActivitySignById(CS_0024_003C_003E8__locals13.ActivitySignData.Id);
					UUILayoutBase? layoutBase = CS_0024_003C_003E8__locals13.GetLayoutBase(9);
					Func<NewcomerSignInItem> gridProxyCreateFunction = CS_0024_003C_003E8__locals13.InitItem;
					AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals13.GetItem(10)).GetOwner();
					CS_0024_003C_003E8__locals13.Layout = new GenericLayout<NewcomerSignInItem, OneItemConfig>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					CS_0024_003C_003E8__locals13.WeaponStarLayout = new SimpleGenericLayout((UUILayoutBase)(object)CS_0024_003C_003E8__locals13.GetHorizontalLayout(12));
					CS_0024_003C_003E8__locals13.DescComponent = new RoleDescribeComponent();
					UniTask val = CS_0024_003C_003E8__locals13.DescComponent.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals13.GetItem(7)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals13.DescComponent.OnClickLookCallback = () =>
				{
					CS_0024_003C_003E8__locals13.ClickCharacterDetailBtn();
				};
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

	private string NEWCOMER_LOGO_MALE_RESOURCE_ID = "T_NewcomerLogoMale";

	private string NEWCOMER_LOGO_FEMALE_RESOURCE_ID = "T_NewcomerLogoFemale";

	private GenericLayout<NewcomerSignInItem, OneItemConfig>? Layout;

	private ActivitySevenDaySignData? ActivitySignData;

	private Nullable ActivitySignConfig;

	private RoleDescribeComponent? DescComponent;

	private readonly List<Nullable> GrandRewardConfigs = new List<Nullable>();

	private readonly Dictionary<int, Nullable> GrandRewardConfigMap = new Dictionary<int, Nullable>();

	private readonly Dictionary<int, UUIItem> GrandRewardItemMap = new Dictionary<int, UUIItem>();

	private readonly Dictionary<int, NewcomerGrandRewardSpineItem> GrandRewardSpineItemMap = new Dictionary<int, NewcomerGrandRewardSpineItem>();

	private readonly HashSet<int> GrandRewardLoadSet = new HashSet<int>();

	private SimpleGenericLayout? WeaponStarLayout;

	private int SelectGrandRewardIndex = -1;

	protected override void OnRegisterComponent()
	{
		int num = 19;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUILayoutBase));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(UUITexture));
		num2++;
		span[num2] = (18, typeof(UUITexture));
		num2++;
		span[num2] = (19, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(ClickLeftBtn));
		num++;
		span2[num] = (2, new Action(ClickRightBtn));
		num++;
		span2[num] = (14, new Action(ClickWeaponBtn));
		num++;
		span2[num] = (3, new Action(ClickFreeRewardBtn));
		BtnBindInfo = list2;
	}

	private void ClickLeftBtn()
	{
		SetGrandRewardShowIndex(SelectGrandRewardIndex - 1);
	}

	private void ClickRightBtn()
	{
		SetGrandRewardShowIndex(SelectGrandRewardIndex + 1);
	}

	private void ClickWeaponBtn()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (SelectGrandRewardIndex < 0 || SelectGrandRewardIndex >= GrandRewardConfigs.Count)
		{
			return;
		}
		Nullable val = GrandRewardConfigs[SelectGrandRewardIndex];
		if (!val.HasValue)
		{
			return;
		}
		ActivitySignGrandReward value = val.Value;
		if (value.PreviewType == 2)
		{
			value = val.Value;
			WeaponTrialData[] array = new WeaponTrialData[value.PreviewListLength];
			for (int i = 0; i < array.Length; i++)
			{
				value = val.Value;
				int trialId = value.PreviewList(i);
				WeaponTrialData weaponTrialData = new WeaponTrialData();
				weaponTrialData.SetTrialId(trialId);
				array[i] = weaponTrialData;
			}
			WeaponPreviewViewParam weaponPreviewViewParam = new WeaponPreviewViewParam();
			WeaponDataBase[] weaponDataList = array;
			weaponPreviewViewParam.WeaponDataList = weaponDataList;
			weaponPreviewViewParam.SelectedIndex = 0;
			IWeaponPreviewViewParam param = weaponPreviewViewParam;
			UiManager.Instance.OpenView(EUiViewName.WeaponPreviewView, param);
		}
	}

	private void ClickFreeRewardBtn()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (ActivitySignData != null && !ActivitySignData.GetFreeRewardIsGet())
		{
			ActivitySevenDaySignController.Instance.GetActivityFreeDrop(ActivitySignData.Id);
		}
		else if (ActivitySignConfig.HasValue)
		{
			RewardConfig instance = RewardConfig.Instance;
			ActivitySign value = ActivitySignConfig.Value;
			List<TItem> dropPackagePreviewItemList = instance.GetDropPackagePreviewItemList(value.FreeDropId);
			ItemController.Instance.OpenItemTipsByItemId(dropPackagePreviewItemList[0].ItemData.ItemId);
		}
	}

	private void ClickCharacterDetailBtn()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (SelectGrandRewardIndex < 0 || SelectGrandRewardIndex >= GrandRewardConfigs.Count)
		{
			return;
		}
		Nullable val = GrandRewardConfigs[SelectGrandRewardIndex];
		if (val.HasValue)
		{
			ActivitySignGrandReward value = val.Value;
			if (value.PreviewType == 1)
			{
				RoleController instance = RoleController.Instance;
				value = val.Value;
				instance.OpenRoleMainView(ERoleAgentType.Preview, 0, new List<int>(value.GetPreviewListArray()));
			}
		}
	}

	protected override void OnSetData()
	{
		ActivitySignData = ActivityBaseData as ActivitySevenDaySignData;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__21))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable activitySignConfig = ref ActivitySignConfig;
		object obj;
		ActivitySign val;
		if (!activitySignConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			val = activitySignConfig.GetValueOrDefault();
			obj = val.GetGrandRewardIdArray();
		}
		int[] array = (int[])obj;
		foreach (int actId in array)
		{
			Nullable byId = ActivitySignGrandRewardConfig.Instance.GetById(actId);
			if (byId.HasValue)
			{
				GrandRewardConfigs.Add(byId);
				Dictionary<int, Nullable> grandRewardConfigMap = GrandRewardConfigMap;
				ActivitySignGrandReward value = byId.Value;
				grandRewardConfigMap.Add(value.GrandRewardIndex, byId);
			}
		}
		List<OneItemConfig> list = new List<OneItemConfig>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			ref Nullable activitySignConfig2 = ref ActivitySignConfig;
			int? num3;
			if (!activitySignConfig2.HasValue)
			{
				num3 = null;
			}
			else
			{
				val = activitySignConfig2.GetValueOrDefault();
				num3 = val.SignRewardsLength;
			}
			if (!(num2 < num3))
			{
				break;
			}
			ref Nullable activitySignConfig3 = ref ActivitySignConfig;
			Nullable val2;
			if (!activitySignConfig3.HasValue)
			{
				val2 = null;
			}
			else
			{
				val = activitySignConfig3.GetValueOrDefault();
				val2 = val.SignRewards(num);
			}
			Nullable val3 = val2;
			list.Add(val3.Value);
			num++;
		}
		Layout.RefreshByData(list);
		UpdateGrandRewardInfo();
		if (ActivitySignData != null && !ActivitySignData.GetFreeRewardIsGet())
		{
			ActivitySevenDaySignController.Instance.GetActivityFreeDrop(ActivitySignData.Id);
		}
		Nullable activityConfig = ActivityConfig.Instance.GetActivityConfig(ActivitySignData.Id);
		if (activityConfig.HasValue)
		{
			UUIText? text = GetText(15);
			Activity value2 = activityConfig.Value;
			text.ShowTextNew(value2.Name);
		}
		RewardConfig instance = RewardConfig.Instance;
		val = ActivitySignConfig.Value;
		List<TItem> dropPackagePreviewItemList = instance.GetDropPackagePreviewItemList(val.FreeDropId);
		if (dropPackagePreviewItemList.Count > 0)
		{
			GetText(16).SetText("X" + dropPackagePreviewItemList[0].Count, true);
		}
		UUITexture texture = GetTexture(17);
		UUITexture texture2 = GetTexture(18);
		if (texture != null)
		{
			string resourceId = ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male) ? NEWCOMER_LOGO_MALE_RESOURCE_ID : NEWCOMER_LOGO_FEMALE_RESOURCE_ID);
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
			if (resourcePath != null)
			{
				SetTextureByPath(resourcePath, texture);
				SetTextureByPath(resourcePath, texture2);
			}
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.CloseGachaSceneView, (Action)UpdateGrandRewardInfo);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.CloseGachaSceneView, (Action)UpdateGrandRewardInfo);
	}

	protected override void OnRefreshView()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		List<OneItemConfig> list = new List<OneItemConfig>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			ref Nullable activitySignConfig = ref ActivitySignConfig;
			int? num3;
			ActivitySign valueOrDefault;
			if (!activitySignConfig.HasValue)
			{
				num3 = null;
			}
			else
			{
				valueOrDefault = activitySignConfig.GetValueOrDefault();
				num3 = valueOrDefault.SignRewardsLength;
			}
			if (!(num2 < num3))
			{
				break;
			}
			ref Nullable activitySignConfig2 = ref ActivitySignConfig;
			Nullable val;
			if (!activitySignConfig2.HasValue)
			{
				val = null;
			}
			else
			{
				valueOrDefault = activitySignConfig2.GetValueOrDefault();
				val = valueOrDefault.SignRewards(num);
			}
			Nullable val2 = val;
			list.Add(val2.Value);
			num++;
		}
		Layout.RefreshByData(list);
		if (ActivitySignData != null)
		{
			GetItem(5).SetUIActive(ActivitySignData.GetFreeRewardIsGet());
		}
	}

	private void UpdateGrandRewardInfo()
	{
		int num = GrandRewardConfigs.FindIndex((Nullable cfg) =>
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Invalid comparison between Unknown and I4
			if (ActivitySignData != null)
			{
				ActivitySevenDaySignData? activitySignData = ActivitySignData;
				ActivitySignGrandReward value = cfg.Value;
				return (int)activitySignData.GetRewardStateByDay(value.GrandRewardIndex - 1).GetValueOrDefault() != 2;
			}
			return false;
		});
		int grandRewardShowIndex = ((num >= 0) ? num : 0);
		SetGrandRewardShowIndex(grandRewardShowIndex);
	}

	private void SetGrandRewardShowIndex(int index)
	{
		if (index >= 0 && index < GrandRewardConfigs.Count && SelectGrandRewardIndex != index)
		{
			SetButtonUiActive(1, index > 0);
			SetButtonUiActive(2, index < GrandRewardConfigs.Count - 1);
			SetGrandRewardShow(index);
		}
	}

	private void SetGrandRewardShow(int index)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = GrandRewardConfigs[index];
		if (!val.HasValue)
		{
			return;
		}
		UUIItem? item = GetItem(7);
		ActivitySignGrandReward value = val.Value;
		item.SetUIActive(value.PreviewType == 1);
		UUIItem? item2 = GetItem(8);
		value = val.Value;
		item2.SetUIActive(value.PreviewType == 2);
		value = val.Value;
		switch (value.PreviewType)
		{
		case 1:
		{
			TrialRoleConfig instance2 = TrialRoleConfig.Instance;
			value = val.Value;
			Nullable trialRoleConfig = instance2.GetTrialRoleConfig(value.PreviewList(0));
			if (DescComponent != null && trialRoleConfig.HasValue)
			{
				RoleDescribeComponent? descComponent = DescComponent;
				TrialRoleInfo value4 = trialRoleConfig.Value;
				descComponent.Update(value4.ParentId);
				DescComponent.SetLookBtnActive(active: true);
			}
			break;
		}
		case 2:
		{
			value = val.Value;
			int grandRewardIndex = value.GrandRewardIndex;
			if (ActivitySignConfig.HasValue && grandRewardIndex > 0)
			{
				ActivitySign value2 = ActivitySignConfig.Value;
				if (grandRewardIndex <= value2.SignRewardsLength)
				{
					value2 = ActivitySignConfig.Value;
					Nullable val2 = value2.SignRewards(grandRewardIndex - 1);
					if (val2.HasValue)
					{
						InventoryConfig instance = InventoryConfig.Instance;
						OneItemConfig value3 = val2.Value;
						CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = instance.GetItemConfigData(value3.ItemId);
						if (itemConfigData != null && WeaponStarLayout != null)
						{
							WeaponStarLayout.RebuildLayout(itemConfigData.QualityId);
						}
					}
				}
			}
			UUIText? text = GetText(11);
			value = val.Value;
			text.ShowTextNew(value.GrandTitle);
			break;
		}
		}
		UUIText? text2 = GetText(6);
		value = val.Value;
		text2.ShowTextNew(value.GrandDesc);
		string text3 = ((SelectGrandRewardIndex > index) ? "Switch" : "Switch2");
		if (GrandRewardItemMap.ContainsKey(SelectGrandRewardIndex))
		{
			GrandRewardItemMap[SelectGrandRewardIndex].SetUIActive(false);
		}
		if (!GrandRewardItemMap.ContainsKey(index))
		{
			LoadGrandRewardItem(index, text3);
		}
		else
		{
			GrandRewardItemMap[index].SetUIActive(true);
			if (GrandRewardSpineItemMap.TryGetValue(index, out NewcomerGrandRewardSpineItem value5))
			{
				value5.PlayIdle();
			}
			PlaySubViewSequence(text3);
		}
		SelectGrandRewardIndex = index;
	}

	[AsyncStateMachine(typeof(_003CLoadGrandRewardItem_003Ed__29))]
	private UniTask LoadGrandRewardItem(int index, string switchAnim)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadGrandRewardItem_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj.switchAnim = switchAnim;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadGrandRewardItem_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnSequenceStart(string sequenceName)
	{
		if (!(sequenceName == "Start"))
		{
			return;
		}
		GenericLayout<NewcomerSignInItem, OneItemConfig>? layout = Layout;
		if (layout != null)
		{
			UUIInturnAnimController? uiAnimController = layout.GetUiAnimController();
			if (uiAnimController != null)
			{
				uiAnimController.Play("", -1, false);
			}
		}
	}

	private NewcomerSignInItem InitItem()
	{
		NewcomerSignInItem newcomerSignInItem = new NewcomerSignInItem();
		newcomerSignInItem.SetActivityData(ActivitySignData);
		newcomerSignInItem.SetGrandRewardConfigMap(GrandRewardConfigMap);
		return newcomerSignInItem;
	}

	protected override void OnTimer(float gap)
	{
		if (ActivityBaseData != null)
		{
			(bool, string, long) timeVisibleAndRemainTime = ActivityModel.Instance.GetTimeVisibleAndRemainTime(ActivityBaseData);
			bool item = timeVisibleAndRemainTime.Item1;
			string item2 = timeVisibleAndRemainTime.Item2;
			UUIText text = GetText(19);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(item);
				text.SetText(item2, true);
			}
		}
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.UiComponent;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeSelectRoleView : UiViewBase
{
	private class ERoguelikeSelectRoleViewDefine
	{
		public const int TopItem = 0;

		public const int BtnBack = 1;

		public const int BtnConfirm = 2;

		public const int DynamicScrollView = 3;

		public const int DynamicScrollViewGridItem = 4;

		public const int FilterItem = 5;

		public const int TxtTitle = 6;

		public const int TxtDescription = 7;

		public const int BtnEntrySelect = 8;

		public const int PanelTips = 9;

		public const int BtnDetail = 10;

		public const int TxtEntryNumber = 11;

		public const int BtnHelp = 12;

		public const int RoleAddItem = 13;

		public const int TxtRoleAddLevel = 14;

		public const int TxtWeaponAddLevel = 15;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeSelectRoleView _003C_003E4__this;

		private UniTask<RoguelikePopularEntriesInfoResponse> _003CinfoTask_003E5__2;

		private UniTask<RoguelikeTrialRoleInfoResponse> _003CroleTask_003E5__3;

		private Awaiter<(RoguelikePopularEntriesInfoResponse, RoguelikeTrialRoleInfoResponse)> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeSelectRoleView roguelikeSelectRoleView = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<(RoguelikePopularEntriesInfoResponse, RoguelikeTrialRoleInfoResponse)> val4;
				RoguelikePopularEntriesInfoResponse val2;
				RoguelikeTrialRoleInfoResponse val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_022b;
					}
					roguelikeSelectRoleView.InstanceId = (int)roguelikeSelectRoleView.OpenParam;
					val2 = null;
					val3 = null;
					_003CinfoTask_003E5__2 = RoguelikeController.Instance.RoguelikePopularEntriesInfoRequest(roguelikeSelectRoleView.InstanceId);
					_003CroleTask_003E5__3 = RoguelikeController.Instance.RoguelikeTrialRoleInfoRequest(new List<int>(1) { roguelikeSelectRoleView.InstanceId });
					val4 = UniTask.WhenAll<RoguelikePopularEntriesInfoResponse, RoguelikeTrialRoleInfoResponse>(_003CinfoTask_003E5__2, _003CroleTask_003E5__3).GetAwaiter();
					if (!val4.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val4;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(RoguelikePopularEntriesInfoResponse, RoguelikeTrialRoleInfoResponse)>, _003COnBeforeStartAsync_003Ed__21>(ref val4, ref this);
						return;
					}
				}
				else
				{
					val4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val4.GetResult();
				val2 = _003CinfoTask_003E5__2.GetAwaiter().GetResult();
				val3 = _003CroleTask_003E5__3.GetAwaiter().GetResult();
				roguelikeSelectRoleView.AddRoleLevel = val3.RoleLevel;
				roguelikeSelectRoleView.AddWeaponLevel = val3.WeaponLevel;
				roguelikeSelectRoleView.MaxLevel = val3.MaxLevel;
				roguelikeSelectRoleView.TrialRoleIdList = new List<int>((IEnumerable<int>)val3.RogueInstRoleDatas[0].ValidTrialRoleIds);
				roguelikeSelectRoleView.UnlockRoleList = new List<int>((IEnumerable<int>)val3.RogueInstRoleDatas[0].RoleIds);
				roguelikeSelectRoleView.LockRoleList = new List<int>((IEnumerable<int>)val3.RogueInstRoleDatas[0].LockRoleIds);
				roguelikeSelectRoleView.Entries = val2.PopularEntrie;
				roguelikeSelectRoleView.OnRoguelikePopularEntriesChange((IReadOnlyList<int>)val2.PopularEntrie.Entries);
				roguelikeSelectRoleView.RoguelikeBaseItem = new RoguelikeSelectRoleBaseGrid();
				roguelikeSelectRoleView.DynamicScrollViewComponent = new DynamicScrollView<RoguelikeSelectRoleGrid, RoguelikeSelectRoleBaseGrid, RoguelikeSelectRoleData>(roguelikeSelectRoleView.GetUIDynScrollViewComponent(3), roguelikeSelectRoleView.GetItem(4), roguelikeSelectRoleView.RoguelikeBaseItem, roguelikeSelectRoleView.CreateItem);
				UniTask val5 = roguelikeSelectRoleView.DynamicScrollViewComponent.Init();
				val = val5.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val, ref this);
					return;
				}
				goto IL_022b;
				IL_022b:
				val.GetResult();
				bool flag = roguelikeSelectRoleView.CheckHasCanSelectEntry();
				UUIButtonComponent? button = roguelikeSelectRoleView.GetButton(8);
				if (button != null)
				{
					UUIItem rootComponent = ((ULGUIBehaviour)button).GetRootComponent();
					if (rootComponent != null)
					{
						rootComponent.SetUIActive(flag);
					}
				}
				if (flag)
				{
					EventSystem.Instance.Emit(EEventName.RoguelikeHasSelectEntryAndShow);
				}
				roguelikeSelectRoleView.FilterComponent = new FilterSortEntrance<RoleDataBase>(roguelikeSelectRoleView.GetItem(5), roguelikeSelectRoleView.OnFilterSort);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CinfoTask_003E5__2 = default;
				_003CroleTask_003E5__3 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CinfoTask_003E5__2 = default;
			_003CroleTask_003E5__3 = default;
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

	protected DynamicScrollView<RoguelikeSelectRoleGrid, RoguelikeSelectRoleBaseGrid, RoguelikeSelectRoleData> DynamicScrollViewComponent;

	private RoguelikeSelectRoleBaseGrid RoguelikeBaseItem;

	private readonly List<RoguelikeSelectRoleData> RoguelikeSelectRoleDataList = new List<RoguelikeSelectRoleData>();

	public List<RoleDataBase> ShowRoleList = new List<RoleDataBase>();

	private List<int> TrialRoleIdList = new List<int>();

	private int InstanceId;

	private RoleDataBase SelectRoleData;

	private ERoguelikeSelectRoleType SelectRoleType = ERoguelikeSelectRoleType.Open;

	private TsUiSceneRoleActor UiSceneRoleActor;

	private FilterSortEntrance<RoleDataBase> FilterComponent;

	private PopularEntrie Entries;

	private int AddRoleLevel;

	private int AddWeaponLevel;

	private int MaxLevel;

	private bool IsFirstIn = true;

	private List<int> UnlockRoleList = new List<int>();

	private List<int> LockRoleList = new List<int>();

	protected override void OnBeforeCreate()
	{
		UiSceneRoleActor = UiSceneManager.Instance.InitRoleSystemRoleActor(EUiModelUseWay.RoleInRogueView);
	}

	public RoguelikeSelectRoleView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 16;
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
		span[num2] = (3, typeof(UUIDynScrollViewComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 5;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnBtnBack));
		num++;
		span2[num] = (2, new Action(OnBtnConfirm));
		num++;
		span2[num] = (8, new Action(OnBtnEntrySelect));
		num++;
		span2[num] = (10, new Action(OnBtnDetail));
		num++;
		span2[num] = (12, new Action(OnBtnHelp));
		BtnBindInfo = list2;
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
		RoguelikeSelectRoleGrid.CurSelectRoleItem = null;
		RoguelikeSelectRoleGrid.CurSelectRoleId = 0;
		InitRoleList();
		IsFirstIn = false;
	}

	protected override void OnBeforeShow()
	{
		UiSceneUtils.SetSceneFloorReflection(isShow: true, isForce: false);
	}

	protected void InitRoleList()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		int id = (int)OpenParam;
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(id);
		FormationConfig instance = FormationConfig.Instance;
		InstanceDungeon value = config.Value;
		Nullable formationConfig = instance.GetFightFormationConfig(value.FightFormationId);
		List<RoleDataBase> trailRoleInstanceList = GetTrailRoleInstanceList(TrialRoleIdList);
		FightFormation value2;
		if (trailRoleInstanceList.Count > 0)
		{
			List<RoguelikeSelectRoleData> roguelikeSelectRoleDataList = RoguelikeSelectRoleDataList;
			int addRoleLevel = AddRoleLevel;
			int addWeaponLevel = AddWeaponLevel;
			int maxLevel = MaxLevel;
			value2 = formationConfig.Value;
			roguelikeSelectRoleDataList.Add(new RoguelikeSelectRoleData(ERoguelikeSelectRoleType.Trail, trailRoleInstanceList, addRoleLevel, addWeaponLevel, maxLevel, new List<int>(value2.LimitRole())));
		}
		value2 = formationConfig.Value;
		int[] showRoleList = value2.LimitRole();
		RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
		RoguelikeModel.Instance.SelectRoleViewShowRoleList = UnlockRoleList;
		RoguelikeModel instance2 = RoguelikeModel.Instance;
		value2 = formationConfig.Value;
		instance2.SelectRoleViewRecommendRoleList = new List<int>(value2.RecommendFormation());
		List<RoleDataBase> list = new List<RoleDataBase>();
		foreach (int unlockRole in UnlockRoleList)
		{
			if (RoleModel.Instance.IsMainRole(unlockRole) && RoleModel.Instance.GetRoleInstanceById(unlockRole) == null)
			{
				continue;
			}
			RoleInstance roleInstance = null;
			RoleInstance[] array = roleList;
			foreach (RoleInstance roleInstance2 in array)
			{
				if (roleInstance2.GetRoleId() == unlockRole)
				{
					roleInstance = roleInstance2;
					break;
				}
			}
			if (roleInstance != null)
			{
				list.Add(roleInstance);
			}
			else
			{
				list.Add(new RoleInstance(unlockRole));
			}
		}
		List<RoleDataBase> list2 = new List<RoleDataBase>();
		foreach (int lockRole in LockRoleList)
		{
			RoleInstance roleInstance3 = null;
			RoleInstance[] array = roleList;
			foreach (RoleInstance roleInstance4 in array)
			{
				if (roleInstance4.GetRoleId() == lockRole)
				{
					roleInstance3 = roleInstance4;
					break;
				}
			}
			if (roleInstance3 != null)
			{
				list2.Add(roleInstance3);
			}
			else
			{
				list2.Add(new RoleInstance(lockRole));
			}
		}
		list.Sort((RoleDataBase a, RoleDataBase b) =>
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			bool flag = Array.IndexOf(showRoleList, a.GetRoleId()) >= 0 && a.GetLevelData().GetLevel() != 0;
			bool flag2 = Array.IndexOf(showRoleList, b.GetRoleId()) >= 0 && b.GetLevelData().GetLevel() != 0;
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			FightFormation value3 = formationConfig.Value;
			bool flag3 = Array.IndexOf(value3.RecommendFormation(), a.GetRoleId()) >= 0;
			value3 = formationConfig.Value;
			bool flag4 = Array.IndexOf(value3.RecommendFormation(), b.GetRoleId()) >= 0;
			if (flag3 != flag4)
			{
				if (!flag3)
				{
					return 1;
				}
				return -1;
			}
			int level = a.GetLevelData().GetLevel();
			int level2 = b.GetLevelData().GetLevel();
			if (level != level2)
			{
				if (level <= level2)
				{
					return 1;
				}
				return -1;
			}
			RoleInfo roleConfig = a.GetRoleConfig();
			int qualityId = roleConfig.QualityId;
			roleConfig = b.GetRoleConfig();
			int qualityId2 = roleConfig.QualityId;
			if (qualityId != qualityId2)
			{
				if (qualityId <= qualityId2)
				{
					return 1;
				}
				return -1;
			}
			int roleId = a.GetRoleId();
			int roleId2 = b.GetRoleId();
			return (roleId <= roleId2) ? ((roleId < roleId2) ? 1 : 0) : (-1);
		});
		list2.Sort((RoleDataBase a, RoleDataBase b) =>
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			bool flag = Array.IndexOf(showRoleList, a.GetRoleId()) >= 0 && a.GetLevelData().GetLevel() != 0;
			bool flag2 = Array.IndexOf(showRoleList, b.GetRoleId()) >= 0 && b.GetLevelData().GetLevel() != 0;
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			FightFormation value3 = formationConfig.Value;
			bool flag3 = Array.IndexOf(value3.RecommendFormation(), a.GetRoleId()) >= 0;
			value3 = formationConfig.Value;
			bool flag4 = Array.IndexOf(value3.RecommendFormation(), b.GetRoleId()) >= 0;
			if (flag3 != flag4)
			{
				if (!flag3)
				{
					return 1;
				}
				return -1;
			}
			int level = a.GetLevelData().GetLevel();
			int level2 = b.GetLevelData().GetLevel();
			if (level != level2)
			{
				if (level <= level2)
				{
					return 1;
				}
				return -1;
			}
			RoleInfo roleConfig = a.GetRoleConfig();
			int qualityId = roleConfig.QualityId;
			roleConfig = b.GetRoleConfig();
			int qualityId2 = roleConfig.QualityId;
			if (qualityId != qualityId2)
			{
				if (qualityId <= qualityId2)
				{
					return 1;
				}
				return -1;
			}
			int roleId = a.GetRoleId();
			int roleId2 = b.GetRoleId();
			return (roleId <= roleId2) ? ((roleId < roleId2) ? 1 : 0) : (-1);
		});
		List<RoguelikeSelectRoleData> roguelikeSelectRoleDataList2 = RoguelikeSelectRoleDataList;
		List<RoleDataBase> roleIdList = new List<RoleDataBase>(list);
		int addRoleLevel2 = AddRoleLevel;
		int addWeaponLevel2 = AddWeaponLevel;
		int maxLevel2 = MaxLevel;
		List<int> limitRoleList = new List<int>(showRoleList);
		value2 = formationConfig.Value;
		roguelikeSelectRoleDataList2.Add(new RoguelikeSelectRoleData(ERoguelikeSelectRoleType.Open, roleIdList, addRoleLevel2, addWeaponLevel2, maxLevel2, limitRoleList, new List<int>(value2.RecommendFormation())));
		List<RoguelikeSelectRoleData> roguelikeSelectRoleDataList3 = RoguelikeSelectRoleDataList;
		List<RoleDataBase> roleIdList2 = new List<RoleDataBase>(list2);
		int addRoleLevel3 = AddRoleLevel;
		int addWeaponLevel3 = AddWeaponLevel;
		int maxLevel3 = MaxLevel;
		List<int> limitRoleList2 = new List<int>(showRoleList);
		value2 = formationConfig.Value;
		roguelikeSelectRoleDataList3.Add(new RoguelikeSelectRoleData(ERoguelikeSelectRoleType.UnOpen, roleIdList2, addRoleLevel3, addWeaponLevel3, maxLevel3, limitRoleList2, new List<int>(value2.RecommendFormation())));
		if (list.Count > 0)
		{
			SelectRoleData = list[0];
			SelectRoleType = ERoguelikeSelectRoleType.Open;
		}
		else if (list2.Count > 0)
		{
			SelectRoleData = list2[0];
			SelectRoleType = ERoguelikeSelectRoleType.UnOpen;
		}
		else
		{
			Log.Instance.Error((ELogModule)220, (ELogAuthor)59, "RoguelikeSelectRoleView没有角色数据", default(ReadOnlySpan<(string, object)>));
		}
		DynamicScrollViewComponent.RefreshByData(RoguelikeSelectRoleDataList.ToArray());
		FilterComponent?.UpdateData(EFilterSortGroupId.RogueRole, new List<RoleDataBase>(list));
	}

	protected override void OnBeforeDestroy()
	{
		UiSceneManager.Instance.DestroyRoleSystemRoleActor(UiSceneRoleActor);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.RoguelikePopularEntriesChange, OnRoguelikePopularEntriesChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoguelikePopularEntriesChange, (Delegate)new Action<IReadOnlyList<int>>(OnRoguelikePopularEntriesChange));
	}

	protected override void OnHandleLoadScene()
	{
		(UiSceneManager.Instance.GetRoleSystemRoleActor().Model?.CheckGetComponent<UiModelActorComponent>())?.SetTransformByTag("RoleCase");
		RoleController.Instance.OnSelectedRoleChangeByConfig(SelectRoleData.GetRoleId(), -1);
		OnSelectRoleCallBack(SelectRoleData, (int)SelectRoleType);
	}

	protected List<RoleDataBase> GetTrailRoleInstanceList(List<int> roleIdList)
	{
		List<RoleDataBase> list = new List<RoleDataBase>();
		foreach (int roleId in roleIdList)
		{
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(RoleConfig.Instance.GetTrialRoleIdConfigByGroupId(roleId));
			if (roleDataById != null)
			{
				list.Add(roleDataById);
			}
		}
		return list;
	}

	private void OnFilterSort(List<RoleDataBase> dataList, bool isOutSideChange, EFilterSortType operationType)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (IsFirstIn)
		{
			return;
		}
		RoguelikeSelectRoleGrid[] scrollItemItems = DynamicScrollViewComponent.GetScrollItemItems();
		foreach (RoguelikeSelectRoleGrid roguelikeSelectRoleGrid in scrollItemItems)
		{
			RoguelikeSelectRoleData data = roguelikeSelectRoleGrid.Data;
			if (data != null && data.Type == ERoguelikeSelectRoleType.Open)
			{
				roguelikeSelectRoleGrid.Data.RoleIdList = dataList;
				UniTaskExtensions.AsTask(roguelikeSelectRoleGrid.RefreshData());
			}
		}
	}

	private RoguelikeSelectRoleGrid CreateItem(RoguelikeSelectRoleData data, UUIItem uiItem, int index)
	{
		RoguelikeSelectRoleGrid roguelikeSelectRoleGrid = new RoguelikeSelectRoleGrid(data);
		roguelikeSelectRoleGrid.BindSelectRoleCallBack(OnSelectRoleCallBack);
		return roguelikeSelectRoleGrid;
	}

	private void OnSelectRoleCallBack(RoleDataBase roleData, int roleType)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		SelectRoleData = roleData;
		int recommendLevel = InstanceDungeonConfig.Instance.GetRecommendLevel(InstanceId, WorldLevelModel.Instance.CurWorldLevel);
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(InstanceId);
		FormationConfig instance = FormationConfig.Instance;
		InstanceDungeon value = config.Value;
		Nullable fightFormationConfig = instance.GetFightFormationConfig(value.FightFormationId);
		int num;
		if (AddRoleLevel <= 0)
		{
			num = roleData.GetLevelData().GetLevel();
		}
		else
		{
			num = ((AddRoleLevel > roleData.GetLevelData().GetLevel()) ? AddRoleLevel : roleData.GetLevelData().GetLevel());
		}
		int dataId = roleData.GetDataId();
		bool flag = RoleModel.Instance.GetRoleInstanceById(dataId) != null;
		FightFormation value2 = fightFormationConfig.Value;
		bool flag2 = Array.IndexOf(value2.LimitRole(), dataId) >= 0;
		bool uIActive = (recommendLevel > num) & flag2 & flag;
		bool uIActive2 = dataId > 100000 || (flag2 & flag);
		bool flag3 = ((flag ? WeaponModel.Instance.GetWeaponDataByRoleDataId(roleData.GetDataId()).GetLevel() : 0) < AddWeaponLevel && !roleData.IsTrialRole()) & flag & flag2;
		bool flag4 = (roleData.GetLevelData().GetLevel() < AddRoleLevel && !roleData.IsTrialRole()) & flag & flag2;
		GetItem(9).SetUIActive(uIActive);
		((ULGUIBehaviour)GetButton(10)).RootUIComp.Get().SetUIActive(uIActive2);
		LguiUtil.Instance.SetLocalTextNew(GetText(14), "Text_RoleAddLevel_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(AddRoleLevel));
		LguiUtil.Instance.SetLocalTextNew(GetText(15), "Text_WeaponAddLevel_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(AddWeaponLevel));
		((UUIItem)GetText(15)).SetUIActive(flag3);
		((UUIItem)GetText(14)).SetUIActive(flag4);
		GetItem(13).SetUIActive(flag4 | flag3);
	}

	private void OnBtnBack()
	{
		InstanceDungeonEntranceController.Instance.RevertEntranceFlowStep();
		CloseMe();
	}

	private void OnBtnConfirm()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		int id = (int)OpenParam;
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(id);
		FormationConfig instance = FormationConfig.Instance;
		InstanceDungeon value = config.Value;
		FightFormation value2 = instance.GetFightFormationConfig(value.FightFormationId).Value;
		if (Array.IndexOf(value2.LimitRole(), SelectRoleData.GetRoleId()) < 0)
		{
			ScrollingTipsController.Instance.ShowTipsById("Roguelike_SelectRole_CannotUse");
		}
		else if (RoleModel.Instance.GetRoleDataById(SelectRoleData.GetDataId()) == null)
		{
			ScrollingTipsController.Instance.ShowTipsById("Rogue_Dont_Have_Role");
		}
		else
		{
			InstanceDungeonEntranceController.Instance.ContinueEntranceFlow();
		}
	}

	private void OnRoguelikePopularEntriesChange(IReadOnlyList<int> entries)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		int num = 10000;
		Entries.Entries.Clear();
		Entries.Entries.AddRange((IEnumerable<int>)entries);
		foreach (int entry in entries)
		{
			Nullable roguelikePopularEntriesById = RoguelikeConfig.Instance.GetRoguelikePopularEntriesById(entry);
			if (roguelikePopularEntriesById.HasValue)
			{
				int num2 = num;
				RougePopularEntrie value = roguelikePopularEntriesById.Value;
				num = num2 + value.Rate;
			}
		}
		FColor color = FColor.FromHex("adadad");
		if (num > 10000)
		{
			color = FColor.FromHex("c25757");
		}
		else if (num < 10000)
		{
			color = FColor.FromHex("36cd33");
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(11), "Rogue_Entry_Multiple", new _003C_003Ez__ReadOnlySingleElementList<object>(num / 100));
		UUIText? text = GetText(11);
		if (text != null)
		{
			((UUIItem)text).SetColor(color);
		}
	}

	private bool CheckHasCanSelectEntry()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		foreach (RougePopularEntrie roguelikePopularEntry in RoguelikeConfig.Instance.GetRoguelikePopularEntries())
		{
			RougePopularEntrie current = roguelikePopularEntry;
			if (Array.IndexOf(current.Insts(), Entries.InstId) >= 0)
			{
				return true;
			}
		}
		return false;
	}

	private void OnBtnEntrySelect()
	{
		UiManager.Instance.OpenView(EUiViewName.RoguelikeInstanceEntrySelectView, Entries);
	}

	private void OnBtnDetail()
	{
		if (SelectRoleType == ERoguelikeSelectRoleType.UnOpen)
		{
			RoleController instance = RoleController.Instance;
			int num = 1;
			List<int> list = new List<int>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<int> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = SelectRoleData.GetDataId();
			instance.OpenRoleMainView(ERoleAgentType.Preview, 0, list);
		}
		else
		{
			RoleController instance2 = RoleController.Instance;
			int index = 1;
			List<int> list2 = new List<int>(index);
			CollectionsMarshal.SetCount(list2, index);
			Span<int> span = CollectionsMarshal.AsSpan(list2);
			int num = 0;
			span[num] = SelectRoleData.GetDataId();
			instance2.OpenRoleMainView(ERoleAgentType.Normal, 0, list2);
		}
	}

	private void OnBtnHelp()
	{
		HelpController.Instance.OpenHelpById(76);
	}
}

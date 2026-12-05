using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleSkillBranchPopView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	public class RoleData
	{
		public int RoleId { get; set; }

		public int SkillBranchIndex { get; set; } = -1;
	}

	private enum EChild
	{
		TextTitle,
		PanelRoleList,
		ItemRole,
		ItemTextSingleTeam,
		PanelTeamTab,
		ItemTeamTab,
		ItemTextMultiTeam
	}

	public class RoleSkillBranchPopViewRoleItem : GridProxyAbstract<RoleData>
	{
		private enum EChild
		{
			ItemBtn,
			RoleItem,
			RoleSpine,
			TextBranchName,
			PanelSkillBranch,
			PanelLock,
			TextLock,
			PanelSkillBranchItem
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public RoleSkillBranchPopViewRoleItem _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_007f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0084: Unknown result type (might be due to invalid IL or missing references)
				//IL_008b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0047: Unknown result type (might be due to invalid IL or missing references)
				//IL_004c: Unknown result type (might be due to invalid IL or missing references)
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0054: Unknown result type (might be due to invalid IL or missing references)
				//IL_0068: Unknown result type (might be due to invalid IL or missing references)
				//IL_0069: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				RoleSkillBranchPopViewRoleItem roleSkillBranchPopViewRoleItem = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						roleSkillBranchPopViewRoleItem.SkillBranchItem = new SkillBranchItem();
						roleSkillBranchPopViewRoleItem.SkillBranchItem.SwitchBranchHandler = roleSkillBranchPopViewRoleItem.SwitchSkillBranchHandler;
						UniTask val = roleSkillBranchPopViewRoleItem.SkillBranchItem.CreateByActorAsync(((UActorComponent)roleSkillBranchPopViewRoleItem.GetItem(7)).GetOwner());
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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
					roleSkillBranchPopViewRoleItem.SkillBranchItem.SetUiActive(visibility: true);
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

		private int RoleId;

		private SkillBranchItem? SkillBranchItem;

		protected override void OnRegisterComponent()
		{
			int num = 8;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIButtonComponent));
			num2++;
			span[num2] = (1, typeof(UUIItem));
			num2++;
			span[num2] = (2, typeof(USpineSkeletonAnimationComponent));
			num2++;
			span[num2] = (3, typeof(UUIText));
			num2++;
			span[num2] = (4, typeof(UUIItem));
			num2++;
			span[num2] = (5, typeof(UUIItem));
			num2++;
			span[num2] = (6, typeof(UUIText));
			num2++;
			span[num2] = (7, typeof(UUIItem));
			ComponentRegisterInfos = list;
		}

		[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
		protected override UniTask OnBeforeStartAsync()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003COnBeforeStartAsync_003Ed__4 obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		public override void Refresh(RoleData data, bool isSelected, int gridIndex)
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			RoleId = data.RoleId;
			UUIItem roleItem = GetItem(1);
			roleItem.SetAlpha(0f);
			USpineSkeletonAnimationComponent roleSpine = GetSpine(2);
			((UActorComponent)roleSpine).SetActive(RoleId > 0, false);
			if (RoleId <= 0)
			{
				roleItem.SetAlpha(0f);
				return;
			}
			int itemId = RoleSkinModel.Instance.GetRoleSkinDataByRoleId(RoleId).ItemId;
			RoleSkin value = SkinConfig.Instance.GetRoleSkinConfig(itemId).Value;
			string formationSpineAtlas = value.FormationSpineAtlas;
			string formationSpineSkeletonData = value.FormationSpineSkeletonData;
			Func<int, float> param = ((RoleSkin)(object)value).SpineParam;
			UniTaskExtensions.ContinueWith(SetSpineAssetByPath(formationSpineAtlas, formationSpineSkeletonData, roleSpine), (Action)(() =>
			{
				//IL_0086: Unknown result type (might be due to invalid IL or missing references)
				roleSpine.SetAnimation(0, ESpineAnimation.Idle.ToString(), true);
				roleItem.SetAlpha(1f);
				roleItem.SetAnchorOffsetX(param(0));
				roleItem.SetAnchorOffsetY(param(1));
				roleItem.SetUIItemScale(new FVector(param(2), param(2), param(2)));
			}));
			int roleSkillBranchIndexInCurrentGamePlay = RoleModel.Instance.GetRoleSkillBranchIndexInCurrentGamePlay(RoleId);
			bool flag = roleSkillBranchIndexInCurrentGamePlay > -1;
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(!flag);
			}
			UUIItem? item2 = GetItem(4);
			if (item2 != null)
			{
				item2.SetUIActive(flag);
			}
			if (flag)
			{
				SkillBranchItem?.SetActiveBranchIndex(roleSkillBranchIndexInCurrentGamePlay);
				SkillBranchItem?.RefreshIcon(RefreshSkillBranchIconHandler);
				int roleBranchIdByIndex = RoleModel.Instance.GetRoleBranchIdByIndex(RoleId, roleSkillBranchIndexInCurrentGamePlay);
				Nullable skillBranchConfigById = RoleConfig.Instance.GetSkillBranchConfigById(roleBranchIdByIndex);
				if (skillBranchConfigById.HasValue)
				{
					UUIText text = GetText(3);
					LguiUtil instance = LguiUtil.Instance;
					SkillBranch value2 = skillBranchConfigById.Value;
					instance.SetLocalTextNew(text, value2.Name);
				}
			}
		}

		private string RefreshSkillBranchIconHandler(int index)
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int roleBranchIdByIndex = RoleModel.Instance.GetRoleBranchIdByIndex(RoleId, index);
			Nullable skillBranchConfigById = RoleConfig.Instance.GetSkillBranchConfigById(roleBranchIdByIndex);
			if (!skillBranchConfigById.HasValue)
			{
				return string.Empty;
			}
			SkillBranch value = skillBranchConfigById.Value;
			return value.Icon;
		}

		private void SwitchSkillBranchHandler(int branchIndex)
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int roleBranchIdByIndex = RoleModel.Instance.GetRoleBranchIdByIndex(RoleId, branchIndex);
			Nullable skillBranchConfigById = RoleConfig.Instance.GetSkillBranchConfigById(roleBranchIdByIndex);
			if (skillBranchConfigById.HasValue)
			{
				RoleController.Instance.ModifyRoleSkillBranchInCurrentGamePlay(RoleId, roleBranchIdByIndex);
				UUIText text = GetText(3);
				LguiUtil instance = LguiUtil.Instance;
				SkillBranch value = skillBranchConfigById.Value;
				instance.SetLocalTextNew(text, value.Name);
			}
		}
	}

	public class TeamTabItem : GridProxyAbstract<int>
	{
		private enum EChild
		{
			Toggle,
			TextName
		}

		public Action<int>? SelectHandler;

		protected override void OnRegisterComponent()
		{
			int num = 2;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIExtendToggle));
			num2++;
			span[num2] = (1, typeof(UUIText));
			ComponentRegisterInfos = list;
			num2 = 1;
			List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
			num = 0;
			span2[num] = (0, new Action<EToggleState>(OnToggleStateChange));
			BtnBindInfo = list2;
		}

		private void OnToggleStateChange(EToggleState state)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			if ((int)state == 1)
			{
				SelectHandler?.Invoke(GridIndex);
			}
		}

		public void SetIsSelected(bool isSelected)
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			GetExtendToggle(0).SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}

		public override void Refresh(int index, bool isSelected, int gridIndex)
		{
			UUIText text = GetText(1);
			string text2 = ((index >= 0 && index < teamTabTextKey.Count) ? teamTabTextKey[index] : null);
			if (!string.IsNullOrEmpty(text2))
			{
				LguiUtil.Instance.SetLocalTextNew(text, text2);
			}
		}
	}

	public class SkillBranchItem : CommonRoleSkillBranchSwitchItem
	{
		private enum EChild
		{
			Toggle,
			ItemSpriteMiddle,
			SpriteTagIconL,
			ItemTagL,
			SpriteTagIconR,
			ItemTagR
		}

		protected override void OnRegisterComponent()
		{
			int num = 6;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIExtendToggle));
			num2++;
			span[num2] = (1, typeof(UUIItem));
			num2++;
			span[num2] = (2, typeof(UUISprite));
			num2++;
			span[num2] = (3, typeof(UUIItem));
			num2++;
			span[num2] = (4, typeof(UUISprite));
			num2++;
			span[num2] = (5, typeof(UUIItem));
			ComponentRegisterInfos = list;
			num2 = 1;
			List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
			num = 0;
			span2[num] = (0, new Action<EToggleState>(OnToggleStateChange));
			BtnBindInfo = list2;
		}

		protected override SkillBranchSwitchItemGroup[] CollectBranchItems()
		{
			return new SkillBranchSwitchItemGroup[2]
			{
				new SkillBranchSwitchItemGroup
				{
					SpriteTagIcon = GetSprite(2),
					ActiveIndexHandler = (bool active) =>
					{
						GetItem(3).SetUIActive(active);
						SetMiddleIconToLeft(active);
					}
				},
				new SkillBranchSwitchItemGroup
				{
					SpriteTagIcon = GetSprite(4),
					ActiveIndexHandler = (bool active) =>
					{
						GetItem(5).SetUIActive(active);
					}
				}
			};
		}

		protected override UUIExtendToggle GetBranchToggle()
		{
			return GetExtendToggle(0);
		}

		private void SetMiddleIconToLeft(bool isLeft)
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			UUIItem? item = GetItem(1);
			FVector val = new FVector(0f, (float)((!isLeft) ? 180 : 0), 0f);
			FRotator val2 = FRotator.MakeFromEuler(ref val);
			item.SetUIRelativeRotation(ref val2);
		}
	}

	protected static readonly IReadOnlyList<string> teamTabTextKey = new List<string> { "GhostShipTeamName_Text1", "GhostShipTeamName_Text2" };

	private GenericLayout<RoleSkillBranchPopViewRoleItem, RoleData>? RoleLayout;

	private GenericLayout<TeamTabItem, int>? TabLayout;

	private List<List<RoleData>> TabData = new List<List<RoleData>>();

	private List<int> TabIndex = new List<int>();

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(1);
		Func<RoleSkillBranchPopViewRoleItem> gridProxyCreateFunction = CreateRoleItem;
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		RoleLayout = new GenericLayout<RoleSkillBranchPopViewRoleItem, RoleData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		UUIHorizontalLayout? horizontalLayout2 = GetHorizontalLayout(4);
		Func<TeamTabItem> gridProxyCreateFunction2 = CreateTeamTabItem;
		AActor owner2 = ((UActorComponent)GetItem(5)).GetOwner();
		TabLayout = new GenericLayout<TeamTabItem, int>((UUILayoutBase)(object)horizontalLayout2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
		if (!(OpenParam is RoleSkillBranchPopViewParams roleSkillBranchPopViewParams))
		{
			return;
		}
		TabData.Clear();
		TabIndex.Clear();
		for (int i = 0; i < roleSkillBranchPopViewParams.RoleSkillBranchTeamTabDataList.Count; i++)
		{
			RoleSkillBranchTeamTabData roleSkillBranchTeamTabData = roleSkillBranchPopViewParams.RoleSkillBranchTeamTabDataList[i];
			if (roleSkillBranchTeamTabData.RoleSkillBranchTeamDataList.Count > 0)
			{
				TabIndex.Add(roleSkillBranchTeamTabData.TeamIndex);
				List<RoleData> list = new List<RoleData>(roleSkillBranchTeamTabData.RoleSkillBranchTeamDataList.Count);
				for (int j = 0; j < roleSkillBranchTeamTabData.RoleSkillBranchTeamDataList.Count; j++)
				{
					(int, int) tuple = roleSkillBranchTeamTabData.RoleSkillBranchTeamDataList[j];
					RoleData roleData = new RoleData();
					(roleData.RoleId, roleData.SkillBranchIndex) = tuple;
					list.Add(roleData);
				}
				TabData.Add(list);
			}
		}
		int selectTabPos = 0;
		if (TabIndex.Count > 1)
		{
			selectTabPos = roleSkillBranchPopViewParams.PreferredTabIndex.GetValueOrDefault();
		}
		List<int> data = new List<int>(TabIndex);
		TabLayout?.RefreshByData(data, () =>
		{
			SelectTab(selectTabPos);
		});
		GetItem(3).SetUIActive(TabIndex.Count == 1);
		GetItem(6).SetUIActive(TabIndex.Count > 1);
		((ULGUIBehaviour)GetHorizontalLayout(4)).RootUIComp.Get().SetUIActive(TabIndex.Count > 1);
	}

	private RoleSkillBranchPopViewRoleItem CreateRoleItem()
	{
		return new RoleSkillBranchPopViewRoleItem();
	}

	private TeamTabItem CreateTeamTabItem()
	{
		return new TeamTabItem
		{
			SelectHandler = ClickTabHandler
		};
	}

	private void ClickTabHandler(int index)
	{
		SelectTab(index);
	}

	private void SelectTab(int index, bool needRefresh = true)
	{
		for (int i = 0; i < TabIndex.Count; i++)
		{
			(TabLayout?.GetLayoutItemByIndex(i))?.SetIsSelected(i == index);
		}
		if (needRefresh)
		{
			RoleLayout?.RefreshByData(TabData[index]);
		}
	}
}

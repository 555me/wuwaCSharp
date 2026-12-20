using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WeeklyRogueTeamInfoPanel : UiPanelBase
{
	private enum EWeeklyRogueTeamInfoPanelDefine
	{
		RoleListLayout,
		AttrPanelItem,
		AttrItem,
		BtnDetail,
		TxtBuffDesc
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitAttributeItemList_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeeklyRogueTeamInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeeklyRogueTeamInfoPanel weeklyRogueTeamInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("RoleAttributeDisplay6");
					UUIItem item = weeklyRogueTeamInfoPanel.GetItem(1);
					UUIItem item2 = weeklyRogueTeamInfoPanel.GetItem(2);
					List<UniTask> list = new List<UniTask>();
					int length = intArrayConfig.Count;
					for (int i = 0; i < length; i++)
					{
						UUIItem val = ((i != 0) ? LguiUtil.Instance.CopyItem(item2, (USceneComponent?)(object)item) : item2);
						int currentIndex = i;
						int attributeId = intArrayConfig[i];
						AttributeItem attributeItem = new AttributeItem();
						UniTask item3 = UniTaskExtensions.ContinueWith(attributeItem.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner()), (Action)(() =>
						{
							CSharpScript.Game.Module.Common.AttributeData data = new CSharpScript.Game.Module.Common.AttributeData
							{
								Id = attributeId,
								IsRatio = false,
								CurValue = 0f,
								BgActive = (length > 2 && currentIndex % 2 == 0)
							};
							attributeItem.Refresh(data, isSelected: false, currentIndex);
						}));
						weeklyRogueTeamInfoPanel.AttributeItemList.Add(attributeItem);
						list.Add(item3);
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAttributeItemList_003Ed__8>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeeklyRogueTeamInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeeklyRogueTeamInfoPanel weeklyRogueTeamInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0157;
					}
					weeklyRogueTeamInfoPanel.RoleListLayout = new GenericLayout<WeeklyRogueInfoViewRoleItem, int>((UUILayoutBase)(object)weeklyRogueTeamInfoPanel.GetVerticalLayout(0), weeklyRogueTeamInfoPanel.CreateRoleItem);
					List<SceneTeamItem> teamNormalRoleItems = SceneTeamModel.Instance.GetTeamNormalRoleItems();
					List<int> list = new List<int>();
					List<SceneTeamItem>.Enumerator enumerator = teamNormalRoleItems.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							SceneTeamItem current = enumerator.Current;
							list.Add(current.GetConfigId);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val2 = weeklyRogueTeamInfoPanel.RoleListLayout.RefreshByDataAsync(list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				val2 = weeklyRogueTeamInfoPanel.InitAttributeItemList();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val, ref this);
					return;
				}
				goto IL_0157;
				IL_0157:
				val.GetResult();
				weeklyRogueTeamInfoPanel.RoleListLayout.SelectGridProxy(0, fireEvent: true);
				Nullable cycleConfig = WeeklyRogueModel.Instance.ActivityData.GetCycleConfig();
				if (cycleConfig.HasValue)
				{
					RogueWeeklyCycle value = cycleConfig.Value;
					if (value.BuffPR != 0)
					{
						LguiUtil instance = LguiUtil.Instance;
						UUIText? text = weeklyRogueTeamInfoPanel.GetText(4);
						value = cycleConfig.Value;
						string buffDesc = value.BuffDesc;
						value = cycleConfig.Value;
						instance.SetLocalTextNew(text, buffDesc, value.BuffDescParam());
					}
				}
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

	public GenericLayout<WeeklyRogueInfoViewRoleItem, int>? RoleListLayout;

	public List<AttributeItem> AttributeItemList = new List<AttributeItem>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIVerticalLayout)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnBtnDetail)) };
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

	private WeeklyRogueInfoViewRoleItem CreateRoleItem()
	{
		return new WeeklyRogueInfoViewRoleItem
		{
			OnSelectedCallback = OnSelectRole
		};
	}

	private void OnSelectRole(int index)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		List<SceneTeamItem> teamNormalRoleItems = SceneTeamModel.Instance.GetTeamNormalRoleItems();
		if (teamNormalRoleItems.Count <= 0)
		{
			Log.Instance.Error((ELogModule)265, (ELogAuthor)35, "肉鸽属性展示面板, 找不到主控角色实体!", default(ReadOnlySpan<(string, object)>));
			return;
		}
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(teamNormalRoleItems[index].GetConfigId);
		RoleController instance = RoleController.Instance;
		RoleInfo roleConfig = roleDataById.GetRoleConfig();
		instance.OnSelectedRoleChange(roleConfig.Id, roleDataById.GetRoleSkinId());
		RoleListLayout?.SelectGridProxy(index);
		UpdateAttribute();
	}

	private void OnBtnDetail()
	{
		List<SceneTeamItem> teamNormalRoleItems = SceneTeamModel.Instance.GetTeamNormalRoleItems();
		if (teamNormalRoleItems.Count <= 0)
		{
			Log.Instance.Error((ELogModule)265, (ELogAuthor)35, "肉鸽属性展示面板, 找不到主控角色实体!", default(ReadOnlySpan<(string, object)>));
			return;
		}
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(teamNormalRoleItems[RoleListLayout.GetSelectedGridIndex()].GetConfigId);
		UiManager.Instance.OpenView(EUiViewName.WeeklyRogueAttributeDetailView, roleDataById.GetShowAttrList());
	}

	[AsyncStateMachine(typeof(_003CInitAttributeItemList_003Ed__8))]
	private UniTask InitAttributeItemList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAttributeItemList_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAttributeItemList_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void UpdateAttribute()
	{
		List<SceneTeamItem> teamNormalRoleItems = SceneTeamModel.Instance.GetTeamNormalRoleItems();
		if (teamNormalRoleItems.Count <= 0)
		{
			Log.Instance.Error((ELogModule)265, (ELogAuthor)35, "肉鸽属性展示面板, 找不到主控角色实体!", default(ReadOnlySpan<(string, object)>));
			return;
		}
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(teamNormalRoleItems[RoleListLayout.GetSelectedGridIndex()].GetConfigId);
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("RoleAttributeDisplay6");
		for (int i = 0; i < AttributeItemList.Count; i++)
		{
			AttributeItem attributeItem = AttributeItemList[i];
			int id = intArrayConfig[i];
			float showAttributeValueById = roleDataById.GetShowAttributeValueById(id);
			attributeItem.SetCurrentValue(showAttributeValueById);
			attributeItem.SetActive(visibility: true);
		}
	}
}

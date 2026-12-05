using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Dango;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DangoItem_Tmp_E : UiPanelBase
{
	private enum EDangoComponent
	{
		QualityItem,
		AvatarItem,
		AddButton,
		AvatarTexture,
		LevelText,
		AddItem,
		RedDot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoItem_Tmp_E _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoItem_Tmp_E dangoItem_Tmp_E = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoItem_Tmp_E.DangoCircleQualityItem = new AbyssDangoCircleQualityItem();
					UniTask val = dangoItem_Tmp_E.DangoCircleQualityItem.CreateByActorAsync(((UActorComponent)dangoItem_Tmp_E.GetItem(0)).GetOwner());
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

	private DangoItemData_Tmp? CurrentData;

	private AbyssDangoCircleQualityItem? DangoCircleQualityItem;

	private bool RedDotBindState;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnAddButtonClick));
		BtnBindInfo = list2;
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

	private void OnAddButtonClick()
	{
		if (CurrentData == null || !CurrentData.IfSelf)
		{
			return;
		}
		int? id = PlayerInfoModel.Instance.GetId();
		DangoSelectViewData dangoSelectViewData = new DangoSelectViewData();
		dangoSelectViewData.Index = CurrentData.Index;
		dangoSelectViewData.RoleConfigId = CurrentData.RoleConfigId;
		dangoSelectViewData.GroupIndex = FormationModel.Instance.CurrentFormationId.GetValueOrDefault();
		AbyssDangoRoleData[] allDangoList = DangoAbyssModel.Instance.GetAllDangoList();
		dangoSelectViewData.CurrentSelectDangoId = allDangoList[0].GetId();
		if (CurrentData.DangoId != 0)
		{
			dangoSelectViewData.CurrentSelectDangoId = CurrentData.DangoId;
		}
		else
		{
			List<BattleRoleSlotData> allSlots = BattleTeamModel.Instance.GetAllSlots();
			int num = allDangoList.Length;
			int count = allSlots.Count;
			for (int i = 0; i < num; i++)
			{
				bool flag = false;
				for (int j = 0; j < count; j++)
				{
					int? roleConfigId = allSlots[j].RoleConfigId;
					if (roleConfigId.HasValue && roleConfigId != 0 && DangoAbyssModel.Instance.GetRoleOwnerData(id.Value, roleConfigId.Value)?.DangoId == allDangoList[i].GetId())
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					dangoSelectViewData.CurrentSelectDangoId = allDangoList[i].GetId();
					break;
				}
			}
		}
		UiManager.Instance.OpenView(EUiViewName.DangoAbyssSelectDangoView, dangoSelectViewData, (bool success, int viewId) =>
		{
			UiModel.Instance.NormalStack.Peek()?.AddChildViewById(viewId);
		});
	}

	protected override void OnStart()
	{
	}

	protected override void OnBeforeDestroy()
	{
		ClearRedDot();
	}

	private void ClearRedDot()
	{
		if (RedDotBindState)
		{
			RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotDangoFormation, GetItem(6));
			RedDotBindState = false;
		}
	}

	public void OnDangoInfoUpdate()
	{
		if (CurrentData != null)
		{
			AbyssDangoRoleData dangoAbyssRoleData = DangoAbyssModel.Instance.GetDangoAbyssRoleData(CurrentData.DangoId);
			if (dangoAbyssRoleData != null)
			{
				int[] equipItemConfigIdList = dangoAbyssRoleData.GetEquipItemConfigIdList();
				CurrentData.DangoEquipIds = equipItemConfigIdList;
				RefreshQuality(CurrentData);
			}
		}
	}

	public void OnLevelUp(int dangoId, int level)
	{
		if (CurrentData != null && dangoId == CurrentData.DangoId)
		{
			CurrentData.Level = level;
			RefreshLevel(CurrentData);
		}
	}

	public void Refresh(DangoItemData_Tmp? data)
	{
		CurrentData = data;
		if (data != null)
		{
			RefreshAddButtonState(data);
			RefreshAvatar(data);
			RefreshQuality(data);
			RefreshAvatarItem(data);
			RefreshLevel(data);
			ClearRedDot();
			if (data.IfSelf)
			{
				RedDotController.Instance.BindRedDot(ERedDotName.RedDotDangoFormation, GetItem(6));
				RedDotBindState = true;
			}
			else
			{
				GetItem(6).SetUIActive(false);
			}
		}
	}

	private void RefreshAvatarItem(DangoItemData_Tmp data)
	{
		if (data.DangoId == 0)
		{
			GetItem(1).SetUIActive(false);
		}
		else
		{
			GetItem(1).SetUIActive(true);
		}
	}

	private void RefreshAvatar(DangoItemData_Tmp data)
	{
		if (data.DangoId == 0)
		{
			GetTexture(3);
			return;
		}
		string formationIcon = DangoAbyssModel.Instance.GetDangoAbyssRoleData(data.DangoId).GetFormationIcon();
		SetTextureByPath(formationIcon, GetTexture(3));
	}

	private void RefreshQuality(DangoItemData_Tmp data)
	{
		DangoCircleQualityData dangoCircleQualityData = new DangoCircleQualityData();
		int[] dangoEquipIds = data.DangoEquipIds;
		int num = dangoEquipIds.Length;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = 0; i < num; i++)
		{
			dictionary[i] = dangoEquipIds[i];
		}
		dangoCircleQualityData.PluginIdMap = dictionary;
		DangoCircleQualityItem.RefreshData(dangoCircleQualityData);
		DangoCircleQualityItem.SetActive(visibility: true);
	}

	private void RefreshLevel(DangoItemData_Tmp data)
	{
		if (data.DangoId != 0)
		{
			int level = data.Level;
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "AbyssDango_LV", new _003C_003Ez__ReadOnlySingleElementList<object>(level.ToString()));
		}
	}

	private void RefreshAddButtonState(DangoItemData_Tmp data)
	{
		bool uIActive = data.DangoId == 0;
		GetItem(5).SetUIActive(uIActive);
	}
}

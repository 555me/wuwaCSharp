using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Coop;

public class CoopUpGrateView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CoopUpGrateView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CoopUpGrateView coopUpGrateView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					coopUpGrateView.LevelTogItem1 = new CoopUpLevelTogItem();
					coopUpGrateView.LevelTogItem2 = new CoopUpLevelTogItem();
					coopUpGrateView.LevelTogItem3 = new CoopUpLevelTogItem();
					coopUpGrateView.LevelTogItem4 = new CoopUpLevelTogItem();
					coopUpGrateView.LevelTogItem5 = new CoopUpLevelTogItem();
					coopUpGrateView.LevelTogItemList = new List<CoopUpLevelTogItem> { coopUpGrateView.LevelTogItem1, coopUpGrateView.LevelTogItem2, coopUpGrateView.LevelTogItem3, coopUpGrateView.LevelTogItem4, coopUpGrateView.LevelTogItem5 };
					list.Add(coopUpGrateView.LevelTogItem1.CreateThenShowByActorAsync(((UActorComponent)coopUpGrateView.GetItem(2)).GetOwner()));
					list.Add(coopUpGrateView.LevelTogItem2.CreateThenShowByActorAsync(((UActorComponent)coopUpGrateView.GetItem(3)).GetOwner()));
					list.Add(coopUpGrateView.LevelTogItem3.CreateThenShowByActorAsync(((UActorComponent)coopUpGrateView.GetItem(4)).GetOwner()));
					list.Add(coopUpGrateView.LevelTogItem4.CreateThenShowByActorAsync(((UActorComponent)coopUpGrateView.GetItem(5)).GetOwner()));
					list.Add(coopUpGrateView.LevelTogItem5.CreateThenShowByActorAsync(((UActorComponent)coopUpGrateView.GetItem(6)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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

	private CoopActivityData? ActivityData;

	private int? RoleId;

	private CoopUpLevelTogItem? LevelTogItem1;

	private CoopUpLevelTogItem? LevelTogItem2;

	private CoopUpLevelTogItem? LevelTogItem3;

	private CoopUpLevelTogItem? LevelTogItem4;

	private CoopUpLevelTogItem? LevelTogItem5;

	private List<CoopUpLevelTogItem> LevelTogItemList = new List<CoopUpLevelTogItem>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickGoBtn)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		CoopUpGrateViewParams coopUpGrateViewParams = OpenParam as CoopUpGrateViewParams;
		ActivityData = coopUpGrateViewParams.ActivityData;
		RoleId = coopUpGrateViewParams.RoleId;
		if (RoleId.HasValue && RoleId.Value != 0)
		{
			Nullable coopRoleConfigByRoleId = CoopConfig.Instance.GetCoopRoleConfigByRoleId(RoleId.Value);
			object value;
			CoopRole val;
			if (!coopRoleConfigByRoleId.HasValue)
			{
				value = null;
			}
			else
			{
				val = coopRoleConfigByRoleId.GetValueOrDefault();
				value = val.LevelUpRolePortrait;
			}
			if (!string.IsNullOrEmpty((string?)value))
			{
				val = coopRoleConfigByRoleId.Value;
				SetTextureByPath(val.LevelUpRolePortrait, GetTexture(0));
			}
			int? num = ActivityData?.GetRoleCurCoopLevelId(RoleId.Value);
			if (!num.HasValue || num == 0)
			{
				return;
			}
			Nullable coopConfigById = CoopConfig.Instance.GetCoopConfigById(num.Value);
			object value2;
			CoopRoleLevel val2;
			if (!coopConfigById.HasValue)
			{
				value2 = null;
			}
			else
			{
				val2 = coopConfigById.GetValueOrDefault();
				value2 = val2.LevelUpText;
			}
			if (!string.IsNullOrEmpty((string?)value2))
			{
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(8);
				val2 = coopConfigById.Value;
				instance.SetLocalTextNew(text, val2.LevelUpText);
			}
			object value3;
			if (!coopConfigById.HasValue)
			{
				value3 = null;
			}
			else
			{
				val2 = coopConfigById.GetValueOrDefault();
				value3 = val2.LevelUpTitleText;
			}
			if (!string.IsNullOrEmpty((string?)value3))
			{
				LguiUtil instance2 = LguiUtil.Instance;
				UUIText? text2 = GetText(7);
				val2 = coopConfigById.Value;
				instance2.SetLocalTextNew(text2, val2.LevelUpTitleText);
			}
		}
		RefreshLevelTogItemList();
	}

	private void RefreshLevelTogItemList()
	{
		if (!RoleId.HasValue || RoleId.Value == 0)
		{
			return;
		}
		CoopRoleData coopRoleData = ActivityData?.GetRoleData(RoleId.Value);
		if (coopRoleData != null)
		{
			ECoopLvUpShowType levelUpViewShowType = coopRoleData.LevelUpViewShowType;
			List<CoopLevelData> coopLevelDataList = coopRoleData.GetCoopLevelDataList();
			switch (levelUpViewShowType)
			{
			case ECoopLvUpShowType.OneLevel:
				RefreshOneLevelTogItem(coopLevelDataList);
				break;
			case ECoopLvUpShowType.FiveLevel:
				RefreshFiveLevelTogItem(coopLevelDataList);
				break;
			}
		}
	}

	private void RefreshOneLevelTogItem(List<CoopLevelData> levelDataList)
	{
		GetItem(2).SetUIActive(false);
		GetItem(3).SetUIActive(false);
		GetItem(4).SetUIActive(true);
		GetItem(5).SetUIActive(false);
		GetItem(6).SetUIActive(false);
		if (levelDataList.Count > 0)
		{
			LevelTogItem3.RefreshView(levelDataList[0]);
		}
	}

	private void RefreshFiveLevelTogItem(List<CoopLevelData> levelDataList)
	{
		GetItem(2).SetUIActive(true);
		GetItem(3).SetUIActive(true);
		GetItem(4).SetUIActive(true);
		GetItem(5).SetUIActive(true);
		GetItem(6).SetUIActive(true);
		for (int i = 0; i < levelDataList.Count; i++)
		{
			CoopLevelData levelData = levelDataList[i];
			LevelTogItemList[i].RefreshView(levelData);
		}
	}

	protected void OnClickGoBtn()
	{
		int? num = ActivityData?.GetRoleCurCoopLevel(RoleId.Value);
		int? num2 = ActivityData?.GetRoleCurCoopLevelId(RoleId.Value);
		CoopRoleSelectViewParams param = new CoopRoleSelectViewParams
		{
			ActivityData = ActivityData,
			Index = ActivityData.GetRoleIndexByRoleId(RoleId.Value),
			Level = num.Value,
			LevelId = num2.Value,
			IsOpenByUpGradeView = true
		};
		CloseMe();
		UiManager.Instance.OpenView(EUiViewName.CoopRoleSelectView, param);
	}
}

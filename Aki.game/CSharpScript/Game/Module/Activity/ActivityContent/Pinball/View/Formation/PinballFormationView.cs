using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.KuroSimpleCombat.PB;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Formation;

public class PinballFormationView(UiViewInfo info) : UiViewBase(info)
{
	private enum EComponent
	{
		FormationItem1,
		FormationItem2,
		FormationItem3,
		StartBtn,
		LowLevelTipsItem,
		LowLevelTipsText,
		LeaderSkillBtn,
		LeaderHeadTexture,
		LeaderHeadTipsItem,
		LeaderHeadTipsMaskBtn,
		LeaderHeadTipsNameText,
		LeaderHeadTipsDesText,
		LevelNameText,
		LevelIconSprite,
		CaptionItem,
		MonsterBtn,
		WarnClassTipsItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseMeAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PinballFormationView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballFormationView pinballFormationView = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00f8;
					}
					if ((pinballFormationView.OpenParam as IPinballFormationViewData).IfReturnToPinballMainView != true)
					{
						goto IL_00a0;
					}
					val = PinballController.Instance.OpenLevelViewByType(pinballFormationView.LevelId, isFromInstanceDungeon: true).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseMeAsync_003Ed__25>(ref val, ref this);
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
				goto IL_00a0;
				IL_00f8:
				result = val.GetResult();
				goto end_IL_000e;
				IL_00a0:
				val = ((UiViewBase)pinballFormationView).CloseMeAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseMeAsync_003Ed__25>(ref val, ref this);
					return;
				}
				goto IL_00f8;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballFormationView _003C_003E4__this;

		private PinballFormationItem _003CroleItem1_003E5__2;

		private PinballFormationItem _003CroleItem2_003E5__3;

		private PinballFormationItem _003CroleItem3_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballFormationView CS_0024_003C_003E8__locals14 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					UUIItem item = CS_0024_003C_003E8__locals14.GetItem(14);
					CS_0024_003C_003E8__locals14.CaptionItem = new PopupCaptionItem();
					list.Add(CS_0024_003C_003E8__locals14.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					CS_0024_003C_003E8__locals14.CaptionItem.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals14.CloseMe();
					});
					_003CroleItem1_003E5__2 = new PinballFormationItem();
					list.Add(_003CroleItem1_003E5__2.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals14.GetItem(0)).GetOwner()));
					_003CroleItem2_003E5__3 = new PinballFormationItem();
					list.Add(_003CroleItem2_003E5__3.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals14.GetItem(1)).GetOwner()));
					_003CroleItem3_003E5__4 = new PinballFormationItem();
					list.Add(_003CroleItem3_003E5__4.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals14.GetItem(2)).GetOwner()));
					UniTask val = UniTask.WhenAll(list.ToArray());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
				_003CroleItem1_003E5__2.OnClickRoleBtnCallBack = CS_0024_003C_003E8__locals14.OnClickFormationItemCallBack;
				_003CroleItem2_003E5__3.OnClickRoleBtnCallBack = CS_0024_003C_003E8__locals14.OnClickFormationItemCallBack;
				_003CroleItem3_003E5__4.OnClickRoleBtnCallBack = CS_0024_003C_003E8__locals14.OnClickFormationItemCallBack;
				CS_0024_003C_003E8__locals14.FormationItemList.Add(_003CroleItem1_003E5__2);
				CS_0024_003C_003E8__locals14.FormationItemList.Add(_003CroleItem2_003E5__3);
				CS_0024_003C_003E8__locals14.FormationItemList.Add(_003CroleItem3_003E5__4);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CroleItem1_003E5__2 = null;
				_003CroleItem2_003E5__3 = null;
				_003CroleItem3_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CroleItem1_003E5__2 = null;
			_003CroleItem2_003E5__3 = null;
			_003CroleItem3_003E5__4 = null;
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

	private PopupCaptionItem? CaptionItem;

	private readonly List<PinballFormationItem> FormationItemList = new List<PinballFormationItem>();

	private int LevelId;

	private List<int> InFormationRoleList;

	private bool IsTrailLevel;

	private int CurrentLeadRole;

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUISprite));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickStartBtn));
		num++;
		span2[num] = (6, new Action(OnClickLeaderSkillBtn));
		num++;
		span2[num] = (9, new Action(OnClickLeaderHeadTipsMaskBtn));
		num++;
		span2[num] = (15, new Action(OnClickMonsterBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		IPinballFormationViewData pinballFormationViewData = OpenParam as IPinballFormationViewData;
		LevelId = pinballFormationViewData.LevelId;
		InitRoleInFormation();
		InitLevelInfo();
		GetItem(8).SetUIActive(false);
		((UUIItem)GetSprite(13)).SetUIActive(false);
	}

	protected override void OnBeforeShow()
	{
		RefreshFormationList(InFormationRoleList);
	}

	private void InitRoleInFormation()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(LevelId);
		PinballLevelConfig val;
		if (pinballLevelConfigById.HasValue)
		{
			val = pinballLevelConfigById.Value;
			if (val.TrailRoleLength > 0)
			{
				IsTrailLevel = true;
				val = pinballLevelConfigById.Value;
				int trailRoleLength = val.TrailRoleLength;
				InFormationRoleList = new List<int>();
				for (int i = 0; i < trailRoleLength; i++)
				{
					List<int> inFormationRoleList = InFormationRoleList;
					val = pinballLevelConfigById.Value;
					inFormationRoleList.Add(val.TrailRole(i));
				}
				return;
			}
		}
		PinballModel instance = PinballModel.Instance;
		int formationGroup;
		if (!pinballLevelConfigById.HasValue)
		{
			formationGroup = 0;
		}
		else
		{
			val = pinballLevelConfigById.GetValueOrDefault();
			formationGroup = val.FormationGroup;
		}
		InFormationRoleList = instance.GetPinballLevelLastSelectedRoleList(formationGroup);
	}

	private void InitLevelInfo()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(LevelId);
		if (pinballLevelConfigById.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(12);
			PinballLevelConfig value = pinballLevelConfigById.Value;
			instance.SetLocalTextNew(text, "Pinball_Character_Team_reclevel", new _003C_003Ez__ReadOnlySingleElementList<object>(value.RecommendLevel));
			PopupCaptionItem? captionItem = CaptionItem;
			if (captionItem != null)
			{
				value = pinballLevelConfigById.Value;
				captionItem.SetTitleLocalText(value.Name);
			}
		}
	}

	private void OnClickStartBtn()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if ((OpenParam as IPinballFormationViewData).IsRestart == true)
		{
			UniTaskExtensions.Forget((KuroSimpleCombatController.Instance.CurSubController as PinballBattleSubController).Restart(InFormationRoleList));
		}
		else
		{
			PinballBattleSubController.RequestEnterInst(LevelId, IsTrailLevel ? new List<int>() : InFormationRoleList);
		}
	}

	private void OnClickLeaderSkillBtn()
	{
		GetItem(8).SetUIActive(true);
	}

	private void OnClickLeaderHeadTipsMaskBtn()
	{
		GetItem(8).SetUIActive(false);
	}

	private void OnClickMonsterBtn()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		int levelId = LevelId;
		PinballLevelConfig value = PinballConfig.Instance.GetPinballLevelConfigById(LevelId).Value;
		if (value.Type == 4)
		{
			levelId = PinballModel.Instance.ActivityData.GetDailyRandomLevelId();
		}
		UniTaskExtensions.Forget<bool>(PinballController.Instance.OpenMonsterDetailView(levelId));
	}

	private void OnClickFormationItemCallBack(int roleId)
	{
		if (IsTrailLevel)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PinballFilterTrailClickTips");
			return;
		}
		PinballModel.Instance.SelectRoleHandleList.AddRange(InFormationRoleList);
		IPinballFormationSelectRoleViewData openFormationSelectRoleViewData = GetOpenFormationSelectRoleViewData(roleId);
		UiManager.Instance.OpenView(EUiViewName.PinballFormationSelectRoleView, openFormationSelectRoleViewData);
	}

	private IPinballFormationSelectRoleViewData GetOpenFormationSelectRoleViewData(int roleId)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(LevelId);
		List<int> list;
		if (pinballLevelConfigById.HasValue)
		{
			PinballLevelConfig value = pinballLevelConfigById.Value;
			int recommendRoleLength = value.RecommendRoleLength;
			list = new List<int>();
			for (int i = 0; i < recommendRoleLength; i++)
			{
				List<int> list2 = list;
				value = pinballLevelConfigById.Value;
				list2.Add(value.RecommendRole(i));
			}
		}
		else
		{
			list = new List<int>();
		}
		return new PinballFormationSelectRoleViewData
		{
			RoleList = PinballModel.Instance.GetPinballCanSelectRoleList(),
			RecommendRoleList = list,
			OnConfirm = OnPinballFormationSelectRoleViewConfirm,
			OpenRole = roleId
		};
	}

	private void OnPinballFormationSelectRoleViewConfirm(List<int> roleIdList)
	{
		RefreshFormationList(roleIdList);
	}

	private void RefreshFormationList(List<int> roleIdList)
	{
		InFormationRoleList = roleIdList;
		CurrentLeadRole = ((roleIdList.Count > 0) ? roleIdList[0] : 0);
		for (int i = 0; i < FormationItemList.Count; i++)
		{
			PinballFormationItem pinballFormationItem = FormationItemList[i];
			if (i >= roleIdList.Count)
			{
				pinballFormationItem.RefreshItem(0);
			}
			else
			{
				pinballFormationItem.RefreshItem(roleIdList[i]);
			}
		}
		((UUISelectableComponent)GetButton(3)).SetSelfInteractive(InFormationRoleList.Count > 0);
		RefreshLowLevelTips();
		RefreshWarnClassTips();
		RefreshLeaderSkill();
	}

	private void RefreshLowLevelTips()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		int pinballSelectRoleLevelAverage = PinballModel.Instance.GetPinballSelectRoleLevelAverage(InFormationRoleList);
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(LevelId);
		if (!pinballLevelConfigById.HasValue || pinballSelectRoleLevelAverage == 0)
		{
			GetItem(4).SetUIActive(false);
			return;
		}
		int num = ((InFormationRoleList.Count > 0) ? PinballModel.Instance.GetRoleLevel(InFormationRoleList[0]) : 0);
		UUIItem? item = GetItem(4);
		PinballLevelConfig value = pinballLevelConfigById.Value;
		item.SetUIActive(pinballSelectRoleLevelAverage < value.RecommendLevel);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(5);
		string textStringId;
		if (num > 0)
		{
			value = pinballLevelConfigById.Value;
			if (num >= value.RecommendLevel)
			{
				textStringId = "Pinball_Character_Team_AvgLevelLow";
				goto IL_00b0;
			}
		}
		textStringId = "Pinball_Character_Team_LeaderLevelLow";
		goto IL_00b0;
		IL_00b0:
		instance.SetLocalTextNew(text, textStringId);
	}

	private void RefreshWarnClassTips()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		foreach (int inFormationRole in InFormationRoleList)
		{
			Nullable pinballRoleConfigById = PinballConfig.Instance.GetPinballRoleConfigById(inFormationRole);
			PinballRoleConfig value = pinballRoleConfigById.Value;
			int pinballClassLength = value.PinballClassLength;
			for (int i = 0; i < pinballClassLength; i++)
			{
				value = pinballRoleConfigById.Value;
				if (value.PinballClass(i) == 3)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
		GetItem(16).SetUIActive(!flag);
	}

	private void RefreshLeaderSkill()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentLeadRole == 0)
		{
			((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		Nullable pinballRoleConfigById = PinballConfig.Instance.GetPinballRoleConfigById(CurrentLeadRole);
		if (pinballRoleConfigById.HasValue)
		{
			PinballConfig instance = PinballConfig.Instance;
			PinballRoleConfig value = pinballRoleConfigById.Value;
			Nullable pinballSkillDisplayConfigById = instance.GetPinballSkillDisplayConfigById(value.SkillDisplayList(0));
			if (pinballSkillDisplayConfigById.HasValue)
			{
				((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(true);
				LguiUtil instance2 = LguiUtil.Instance;
				UUIText? text = GetText(10);
				PinballSkillDisplayConfig value2 = pinballSkillDisplayConfigById.Value;
				instance2.SetLocalTextNew(text, value2.Name);
				LguiUtil instance3 = LguiUtil.Instance;
				UUIText? text2 = GetText(11);
				value2 = pinballSkillDisplayConfigById.Value;
				string desc = value2.Desc;
				value2 = pinballSkillDisplayConfigById.Value;
				instance3.SetLocalTextNew(text2, desc, value2.ValueList());
				value = pinballRoleConfigById.Value;
				SetTextureByPath(value.BigIcon, GetTexture(7));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCloseMeAsync_003Ed__25))]
	public override UniTask<bool> CloseMeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseMeAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseMeAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}

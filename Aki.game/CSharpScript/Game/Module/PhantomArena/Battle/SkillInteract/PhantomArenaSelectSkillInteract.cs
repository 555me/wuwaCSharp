using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.View;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.PhantomArena.Battle.SkillInteract;

public class PhantomArenaSelectSkillInteract : PhantomArenaSkillInteractBase, ISkillInteractMainUiInteract
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnExecute_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EPhantomArenaSkillInteractExecuteResult> _003C_003Et__builder;

		public PhantomArenaSelectSkillInteract _003C_003E4__this;

		public PhantomArenaBattleProxy proxy;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaSelectSkillInteract phantomArenaSelectSkillInteract = _003C_003E4__this;
			EPhantomArenaSkillInteractExecuteResult result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					Awaiter val3;
					if (num != 1)
					{
						int selectNum = phantomArenaSelectSkillInteract.Data.SelectNum;
						if (selectNum < 0)
						{
							val = phantomArenaSelectSkillInteract.RequestSelectResultInfo(new List<int>()).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnExecute_003Ed__10>(ref val, ref this);
								return;
							}
							goto IL_0088;
						}
						proxy.RegisterCantDragReason(EPhantomArenaCantDragReason.SelectSkillInteract);
						phantomArenaSelectSkillInteract.ConditionSize = Math.Max(selectNum, 1);
						if (new Func<UniTask>(phantomArenaSelectSkillInteract.Info.StartSkillInteract) == null)
						{
							goto IL_012c;
						}
						UniTask val2 = phantomArenaSelectSkillInteract.Info.StartSkillInteract();
						val3 = val2.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecute_003Ed__10>(ref val3, ref this);
							return;
						}
					}
					else
					{
						val3 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
					}
					val3.GetResult();
					goto IL_012c;
				}
				val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0088;
				IL_0088:
				result = ((!val.GetResult()) ? EPhantomArenaSkillInteractExecuteResult.Fail : EPhantomArenaSkillInteractExecuteResult.Success);
				goto end_IL_000e;
				IL_012c:
				proxy.ShowLine();
				phantomArenaSelectSkillInteract.ShowSkillTriggerMask();
				phantomArenaSelectSkillInteract.SortOrderAreaCanvas();
				result = EPhantomArenaSkillInteractExecuteResult.NoResult;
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
	private struct _003COnHandleFinish_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PhantomArenaSelectSkillInteract _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaSelectSkillInteract phantomArenaSelectSkillInteract = _003C_003E4__this;
			bool result2;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					List<int> fightIdList = PhantomArenaBattleModel.Instance.GetFightIdList(new List<int>(phantomArenaSelectSkillInteract.SelectedIdMap.Keys));
					val = phantomArenaSelectSkillInteract.RequestSelectResultInfo(fightIdList).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnHandleFinish_003Ed__15>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool result = val.GetResult();
				if (result)
				{
					phantomArenaSelectSkillInteract.Reset();
					phantomArenaSelectSkillInteract.Info.FinishSkillInteract();
				}
				else if (phantomArenaSelectSkillInteract.LastSelectedId != -1)
				{
					int index = phantomArenaSelectSkillInteract.SelectedIdMap[phantomArenaSelectSkillInteract.LastSelectedId];
					Log.Instance.Info((ELogModule)269, (ELogAuthor)10, "执行Buff交互操作失败,回滚上一次选择的道具", new ReadOnlySpan<(string, object)>(("CardId", (object)phantomArenaSelectSkillInteract.LastSelectedId)));
					phantomArenaSelectSkillInteract.BattleProxy.OwnArea.FunctionalArea.ResetCardSelectState(index);
				}
				result2 = result;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CTryHandleFinish_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PhantomArenaSelectSkillInteract _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaSelectSkillInteract phantomArenaSelectSkillInteract = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0075;
				}
				if (phantomArenaSelectSkillInteract.OnCheckCondition())
				{
					val = phantomArenaSelectSkillInteract.OnHandleFinish().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryHandleFinish_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0075;
				}
				result = false;
				goto end_IL_000e;
				IL_0075:
				bool result2 = val.GetResult();
				if (result2)
				{
					Log.Instance.Info((ELogModule)269, (ELogAuthor)10, "结束执行Buff交互操作", default(ReadOnlySpan<(string, object)>));
				}
				result = result2;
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

	private readonly Dictionary<int, int> SelectedIdMap = new Dictionary<int, int>();

	private int LastSelectedId = -1;

	private int ConditionSize;

	private void TriggerCardActiveSkill()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		PhantomCardData phantomCardData = null;
		phantomCardData = ((!Data.IsFight) ? PhantomArenaBattleModel.Instance.OwnData.GetHandCardDataByCardId(Data.DataId.Value) : PhantomArenaBattleModel.Instance.OwnData.GetBattleCardByCardId(Data.DataId.Value));
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(phantomCardData.ConfigId);
		BattleProxy.SkillTriggerMask.ShowTriggerMask(phantomBattleCardConfig.ActiveSkillId);
		BattleProxy.SkillTriggerMask.RefreshSkill(phantomBattleCardConfig.Name, phantomBattleCardConfig.CardEffectDescription, phantomBattleCardConfig.CardEffectDescriptionParams());
	}

	private void TriggerCardClickSkill()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		PhantomCardData battleCardByCardId = PhantomArenaBattleModel.Instance.OwnData.GetBattleCardByCardId(Data.DataId.Value);
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(battleCardByCardId.ConfigId);
		BattleProxy.SkillTriggerMask.ShowTriggerMask(battleCardByCardId.ClickActiveSkillId);
		BattleProxy.SkillTriggerMask.RefreshSkill(phantomBattleCardConfig.Name, phantomBattleCardConfig.DurableSkillDescription, phantomBattleCardConfig.DurableSkillDescriptionParams());
	}

	private void TriggerPassiveSkill()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		BattleProxy.SkillTriggerMask.ShowTriggerMask(Data.DataId);
		if (Data.DataId.HasValue)
		{
			PhantomCardData battleCardByCardId = PhantomArenaBattleModel.Instance.OwnData.GetBattleCardByCardId(Data.DataId.Value);
			PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(battleCardByCardId.ConfigId);
			if (battleCardByCardId.IsField)
			{
				Span<int> passiveSkillIdBytes = phantomBattleCardConfig.GetPassiveSkillIdBytes();
				string skillDesc = ((passiveSkillIdBytes.Length > 0) ? phantomBattleCardConfig.CardEffectDescription : phantomBattleCardConfig.CountSkillDescription);
				string[] paramsList = ((passiveSkillIdBytes.Length > 0) ? phantomBattleCardConfig.CardEffectDescriptionParams() : phantomBattleCardConfig.CountSkillDescriptionParams());
				BattleProxy.SkillTriggerMask.RefreshSkill(phantomBattleCardConfig.Name, skillDesc, paramsList);
			}
			else
			{
				BattleProxy.SkillTriggerMask.RefreshSkill(phantomBattleCardConfig.Name, phantomBattleCardConfig.CardEffectDescription, phantomBattleCardConfig.CardEffectDescriptionParams());
			}
		}
	}

	private void TriggerRoleSkill()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		BattleProxy.SkillTriggerMask.ShowTriggerMask(Data.DataId);
		if (Data.DataId.HasValue)
		{
			int roleId = PhantomArenaBattleModel.Instance.OwnData.RoleId;
			PhantomBattleCardRole phantomBattleCardRole = PhantomArenaConfig.Instance.GetPhantomBattleCardRole(roleId);
			int num = phantomBattleCardRole.GetActiveSkillIdBytes().IndexOf(Data.DataId.Value);
			string skillName = phantomBattleCardRole.SkillNameList()[num];
			string skillDesc = phantomBattleCardRole.SkillDescList()[num];
			string[] paramsList = ((phantomBattleCardRole.SkillDescParamsList() != null && num < phantomBattleCardRole.SkillDescParamsList().Length) ? phantomBattleCardRole.SkillDescParamsList()[num].ArrayString() : new string[0]);
			BattleProxy.SkillTriggerMask.RefreshSkill(skillName, skillDesc, paramsList);
		}
	}

	private void TriggerSkill()
	{
		if (Data.IsRole)
		{
			TriggerRoleSkill();
		}
		else if (Data.IsPassive)
		{
			TriggerPassiveSkill();
		}
		else if (Data.DataId.HasValue)
		{
			if (Data.IsClickInteract)
			{
				TriggerCardClickSkill();
			}
			else
			{
				TriggerCardActiveSkill();
			}
		}
	}

	private void ShowSkillTriggerMask()
	{
		TriggerSkill();
		BattleProxy.SkillTriggerMask.RefreshTips(SelectedIdMap.Count, ConditionSize);
		BattleProxy.SkillTriggerMask.RefreshCancelBtnActive(Data.IsPassive);
	}

	private void SortOrderAreaCanvas()
	{
		List<EPhantomArenaInteractTag> list = new List<EPhantomArenaInteractTag>
		{
			EPhantomArenaInteractTag.OwnMonster,
			EPhantomArenaInteractTag.OpponentAreaMonster
		};
		if (Data.IsRole)
		{
			list.Add(EPhantomArenaInteractTag.OwnSkill);
		}
		BattleProxy.CanvasManager.SortOrderAreaCanvas(list, Data, this);
	}

	[AsyncStateMachine(typeof(_003COnExecute_003Ed__10))]
	protected override UniTask<EPhantomArenaSkillInteractExecuteResult> OnExecute(PhantomArenaBattleProxy proxy)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnExecute_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<EPhantomArenaSkillInteractExecuteResult>.Create();
		obj._003C_003E4__this = this;
		obj.proxy = proxy;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnExecute_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTryHandleFinish_003Ed__11))]
	protected UniTask<bool> TryHandleFinish()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTryHandleFinish_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryHandleFinish_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void Reset()
	{
		BattleProxy.HideLine();
		BattleProxy.SkillTriggerMask.HideTriggerMask();
		BattleProxy.CanvasManager.ResetAreaCanvas();
		foreach (int value in SelectedIdMap.Values)
		{
			BattleProxy.OwnArea.FunctionalArea.ResetCardSelectState(value);
		}
		BattleProxy.UnRegisterCantDragReason(EPhantomArenaCantDragReason.SelectSkillInteract);
	}

	protected bool OnReceiveClickData(int cardId, int index, bool isSelected)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("卡牌Id", cardId);
		buffer[1] = ("是否选中", isSelected);
		instance.Info((ELogModule)269, (ELogAuthor)10, "Buff期间,接收到卡牌点击", (ReadOnlySpan<(string, object)>)buffer);
		if (isSelected && SelectedIdMap.Count >= ConditionSize)
		{
			Log.Instance.Info((ELogModule)269, (ELogAuthor)10, "Buff期间,已经选择的卡牌数量达到上限,无法再选择", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (isSelected)
		{
			SelectedIdMap[cardId] = index;
			LastSelectedId = cardId;
		}
		else
		{
			SelectedIdMap.Remove(cardId);
		}
		BattleProxy.SkillTriggerMask.RefreshTips(SelectedIdMap.Count, ConditionSize);
		return true;
	}

	protected bool OnCheckCondition()
	{
		if (SelectedIdMap.Count >= ConditionSize)
		{
			return true;
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003COnHandleFinish_003Ed__15))]
	protected UniTask<bool> OnHandleFinish()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHandleFinish_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHandleFinish_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool ReceiveClickData(ESkillInteractMainUiInteractType type, params object[] data)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		switch (type)
		{
		case ESkillInteractMainUiInteractType.CancelBtn:
			Log.Instance.Info((ELogModule)269, (ELogAuthor)10, "取消执行Buff交互操作", default(ReadOnlySpan<(string, object)>));
			Reset();
			Info.CancelSkillInteract();
			return true;
		case ESkillInteractMainUiInteractType.ConfirmBtn:
			UniTaskExtensions.Forget<bool>(TryHandleFinish());
			return true;
		default:
			return OnReceiveClickData((int)data[0], (int)data[1], (bool)data[2]);
		}
	}
}

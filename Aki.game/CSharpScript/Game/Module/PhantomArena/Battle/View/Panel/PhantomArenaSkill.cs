using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.PhantomArena.Battle.Canvas;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.SkillInteract;
using CSharpScript.Game.Module.PhantomArena.Battle.View.RoleCutIn;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Panel;

public class PhantomArenaSkill : UiPanelBase, IAreaCanvas, ISkillInteractMainInterface
{
	private class ESkillDefine
	{
		public const int SkillIcon = 0;

		public const int CostNum = 1;

		public const int Button = 2;

		public const int CostItem = 3;

		public const int AttachItem = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteBuffEffect_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaSkill _003C_003E4__this;

		private Awaiter<EPhantomArenaSkillInteractExecuteResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaSkill phantomArenaSkill = _003C_003E4__this;
			try
			{
				Awaiter<EPhantomArenaSkillInteractExecuteResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ed;
				}
				ISkillTriggerInfo roleSkillTriggerInfo = PhantomArenaBattleModel.Instance.BuffEffectData.RoleSkillTriggerInfo;
				if (roleSkillTriggerInfo != null)
				{
					Log.Instance.Info((ELogModule)269, (ELogAuthor)10, "执行角色技能", new ReadOnlySpan<(string, object)>(("技能", (object)phantomArenaSkill.SkillData.SkillId)));
					val = PhantomArenaSkillInteractFactory.GetSkillInteract((int)roleSkillTriggerInfo.InteractType).Execute(phantomArenaSkill.ViewProxy, phantomArenaSkill).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EPhantomArenaSkillInteractExecuteResult>, _003CExecuteBuffEffect_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_00ed;
				}
				Log.Instance.Error((ELogModule)269, (ELogAuthor)10, "角色技能触发信息不存在", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_00ed:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003COnHandleRoleSkillClick_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaSkill _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaSkill CS_0024_003C_003E8__locals8 = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					CS_0024_003C_003E8__locals8.ViewProxy.RegisterCantDragReason(EPhantomArenaCantDragReason.ExecuteRoleSkill);
				}
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = PhantomArenaBattleController.RequestPhantomBattleCardRoleTargetInfo(CS_0024_003C_003E8__locals8.SkillData.SkillId).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnHandleRoleSkillClick_003Ed__10>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					if (!val.GetResult())
					{
						CS_0024_003C_003E8__locals8.ViewProxy.UnRegisterCantDragReason(EPhantomArenaCantDragReason.ExecuteRoleSkill);
					}
					else
					{
						PhantomArenaRoleCutInData param = new PhantomArenaRoleCutInData
						{
							SkillId = CS_0024_003C_003E8__locals8.SkillData.SkillId,
							CloseCallback = () =>
							{
								//IL_0001: Unknown result type (might be due to invalid IL or missing references)
								//IL_0012: Unknown result type (might be due to invalid IL or missing references)
								UniTaskExtensions.ContinueWith(CS_0024_003C_003E8__locals8.ExecuteBuffEffect(), (Action)(() =>
								{
									CS_0024_003C_003E8__locals8.ViewProxy.UnRegisterCantDragReason(EPhantomArenaCantDragReason.ExecuteRoleSkill);
								}));
							}
						};
						UiManager.Instance.OpenView(EUiViewName.PhantomArenaRoleCutInView, param);
					}
				}
				catch
				{
					CS_0024_003C_003E8__locals8.ViewProxy.UnRegisterCantDragReason(EPhantomArenaCantDragReason.ExecuteRoleSkill);
					Log.Instance.Error((ELogModule)269, (ELogAuthor)10, "使用角色技能", new ReadOnlySpan<(string, object)>(("技能", (object)CS_0024_003C_003E8__locals8.SkillData.SkillId)));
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

	private IPhantomArenaSkillData SkillData;

	private bool IsCanUse;

	public PhantomArenaBattleProxy ViewProxy;

	protected UiSequencePlayer Sequence;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnClick)) };
	}

	protected override void OnStart()
	{
		Sequence = new UiSequencePlayer(RootItem);
		UUIButtonComponent? button = GetButton(2);
		button.OnPointEnterCallBack.Bind((Action)OnPointEnter);
		button.OnPointExitCallBack.Bind((Action)OnPointExit);
		ViewProxy.BanButtonClickModule.RegisterButton(GetButton(2));
	}

	private void OnPointEnter()
	{
		ViewProxy.ShowSkillTips(SkillData, GetItem(4));
	}

	private void OnPointExit()
	{
		ViewProxy.HideSkillTips();
	}

	private void OnClick()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		if (!ViewProxy.InCantDragState() && !SkillData.IsPassive && !ViewProxy.GuideManager.CheckInGuideAndShowTips())
		{
			int num = 0;
			num = ((!SkillData.IsOwn) ? PhantomArenaBattleModel.Instance.OpponentData.GetBattleStatusValue((PhantomBattleRoleStatus)2) : PhantomArenaBattleModel.Instance.OwnData.GetBattleStatusValue((PhantomBattleRoleStatus)2));
			PhantomBattleSkill phantomBattleSkillConfig = PhantomArenaConfig.Instance.GetPhantomBattleSkillConfig(SkillData.SkillId);
			if (phantomBattleSkillConfig.CostConsume > num)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("PhantomBattle_1063");
				return;
			}
			Log.Instance.Info((ELogModule)269, (ELogAuthor)10, "使用角色技能", new ReadOnlySpan<(string, object)>(("技能", (object)SkillData.SkillId)));
			UniTaskExtensions.Forget(OnHandleRoleSkillClick());
		}
	}

	[AsyncStateMachine(typeof(_003COnHandleRoleSkillClick_003Ed__10))]
	protected UniTask OnHandleRoleSkillClick()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHandleRoleSkillClick_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHandleRoleSkillClick_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecuteBuffEffect_003Ed__11))]
	protected UniTask ExecuteBuffEffect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteBuffEffect_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteBuffEffect_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshPassiveSkill()
	{
		((UUIItem)GetText(1)).SetUIActive(false);
		GetItem(3).SetUIActive(false);
		SetTextureByPath(SkillData.Icon, GetTexture(0));
	}

	private void RefreshActiveSkill()
	{
		((UUIItem)GetText(1)).SetUIActive(true);
		GetItem(3).SetUIActive(true);
		SetTextureByPath(SkillData.Icon, GetTexture(0));
		GetText(1).SetText(SkillData.CostConsume.ToString(), true);
	}

	public void Refresh(IPhantomArenaSkillData skillData)
	{
		SkillData = skillData;
		if (skillData.IsPassive)
		{
			RefreshPassiveSkill();
		}
		else
		{
			RefreshActiveSkill();
		}
		RefreshSkillEffect();
	}

	public void RefreshSkillEffect()
	{
		if (SkillData == null || SkillData.IsPassive)
		{
			return;
		}
		bool flag = PhantomArenaBattleModel.Instance.CheckSkillEnoughCost(SkillData.SkillId);
		if (flag != IsCanUse)
		{
			if (flag)
			{
				Sequence.StopSequenceByKey("Use", needEvent: false, toLastFrame: true);
				Sequence.PlaySequencePurely("Activate");
			}
			else
			{
				Sequence.StopSequenceByKey("Activate", needEvent: false, toLastFrame: true);
				Sequence.PlaySequencePurely("Use");
			}
			IsCanUse = flag;
		}
	}

	public bool CheckCanvasSortOrder(List<EPhantomArenaInteractTag> tagList, ISkillTriggerInfo skillTriggerInfo)
	{
		if (!tagList.Contains(EPhantomArenaInteractTag.OwnSkill))
		{
			return false;
		}
		if (skillTriggerInfo.DataId != SkillData.SkillId)
		{
			return false;
		}
		return true;
	}

	public void HandleSortOrder()
	{
		RootItem.GetRenderCanvas().SetSortOrderNew(2, true);
	}

	public void CancelSortOrder()
	{
		RootItem.GetRenderCanvas().SetSortOrderNew(0, true);
	}

	public UniTask StartSkillInteract()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public ISkillTriggerInfo GetData()
	{
		return PhantomArenaBattleModel.Instance.BuffEffectData.RoleSkillTriggerInfo;
	}

	public void FinishSkillInteract()
	{
	}

	public void CancelSkillInteract()
	{
	}

	public void ReceiveUiInteract(ISkillInteractMainUiInteract? uiInteract)
	{
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.GameMainView.TrapDefense;
using CSharpScript.Game.Module.TrapDefense;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TrapDefenseCampsiteHpPanel : BattleChildViewPanel
{
	private static class EComponentDefine
	{
		public const int NormalBgSprite = 0;

		public const int AddBgSprite = 1;

		public const int ReduceBgSprite = 2;

		public const int NormalLightItem = 3;

		public const int AddLightItem = 4;

		public const int ReduceLightItem = 5;

		public const int HpNum = 6;

		public const int ChangeHpNum = 7;

		public const int WarningItem = 8;

		public const int TextureLight = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseCampsiteHpPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseCampsiteHpPanel trapDefenseCampsiteHpPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = trapDefenseCampsiteHpPanel.Sequence.PlaySequenceAsync("Close", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__8>(ref val2, ref this);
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

	private bool IsInWarning;

	protected UiSequencePlayer Sequence;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIArtText)),
			(7, typeof(UUIArtText)),
			(8, typeof(UUIItem)),
			(9, typeof(UUITexture))
		};
	}

	public override void InitializeTemp()
	{
		Sequence = new UiSequencePlayer(GetRootItem());
		Sequence.BindOnEndSequenceEvent(OnEndSequenceEvent);
		RefreshStateByType(ECampsiteHpState.Normal);
		SetWarningItemActiveInner(IsInWarning);
	}

	private void OnEndSequenceEvent(string sequenceName)
	{
		switch (sequenceName)
		{
		case "WarnOut":
		{
			UUIItem? item = GetItem(8);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			break;
		}
		case "Hit":
			RefreshStateByType(ECampsiteHpState.Normal);
			break;
		case "Treatment":
			RefreshStateByType(ECampsiteHpState.Normal);
			break;
		}
	}

	protected override void OnShowBattleChildViewPanel(bool isFirst)
	{
		long health = TrapDefenseModel.Instance.BattleData.GetHealth();
		GetArtText(6).SetText(health.ToString());
		((UUIItem)GetArtText(7)).SetUIActive(false);
		TrapDefenseModel.Instance.BattleData.AddTreeVarUpdateDelegate((ETrapDefenseSystemVarType)0, OnCampsiteHpUpdate);
	}

	protected override void OnBeforeShow()
	{
		Sequence.PlaySequencePurely("Start");
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__8))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnHideBattleChildViewPanel()
	{
		TrapDefenseModel.Instance.BattleData.RemoveTreeVarUpdateDelegate((ETrapDefenseSystemVarType)0, OnCampsiteHpUpdate);
	}

	protected override void OnBeforeDestroy()
	{
		Sequence.Clear();
	}

	private void RefreshStateByType(ECampsiteHpState type)
	{
		switch (type)
		{
		case ECampsiteHpState.Reduce:
			Sequence.StopSequenceByKey("Treatment", needEvent: false, toLastFrame: true);
			Sequence.PlaySequencePurely("Hit");
			return;
		case ECampsiteHpState.Add:
			Sequence.StopSequenceByKey("Hit", needEvent: false, toLastFrame: true);
			Sequence.PlaySequencePurely("Treatment");
			return;
		}
		UUIArtText? artText = GetArtText(7);
		if (artText != null)
		{
			((UUIItem)artText).SetUIActive(false);
		}
	}

	private void OnCampsiteHpUpdate(VarDefinePb? lastVarDefine, VarDefinePb newVarDefine)
	{
		UUIArtText artText = GetArtText(6);
		if (lastVarDefine == null && newVarDefine != null)
		{
			artText.SetText(MathUtils.Instance.LongToNumber(newVarDefine.Int).ToString());
			RefreshStateByType(ECampsiteHpState.Normal);
		}
		else if (lastVarDefine != null && newVarDefine != null)
		{
			long num = MathUtils.Instance.LongToNumber(lastVarDefine.Int);
			long num2 = MathUtils.Instance.LongToNumber(newVarDefine.Int);
			UUIArtText artText2 = GetArtText(7);
			((UUIItem)artText2).SetUIActive(true);
			artText.SetText(MathUtils.Instance.LongToNumber(num2).ToString());
			if (num < num2)
			{
				artText2.SetText("+" + (num2 - num));
				RefreshStateByType(ECampsiteHpState.Add);
			}
			else if (num > num2)
			{
				artText2.SetText((num2 - num).ToString());
				RefreshStateByType(ECampsiteHpState.Reduce);
			}
		}
	}

	public void SetWarningItemActive(bool isInWarning)
	{
		if (IsInWarning != isInWarning)
		{
			IsInWarning = isInWarning;
			SetWarningItemActiveInner(isInWarning);
		}
	}

	private void SetWarningItemActiveInner(bool isInWarning)
	{
		if (isInWarning)
		{
			UUIItem? item = GetItem(8);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			Sequence.StopSequenceByKey("WarnOut", needEvent: false, toLastFrame: true);
			Sequence.PlaySequencePurely("Warn");
		}
		else
		{
			Sequence.StopSequenceByKey("Warn", needEvent: false, toLastFrame: true);
			Sequence.PlaySequencePurely("WarnOut");
		}
	}

	public void SetLightItemActive(bool isActive)
	{
		((UUIItem)GetTexture(9)).SetUIActive(isActive);
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ShipTowerLevelInfoView : UiViewBase
{
	private static class EChildType
	{
		public const int CaptionItem = 0;

		public const int LevelFeatureItem = 1;

		public const int LevelFeatureTitleText = 2;

		public const int LevelFeatureText = 3;

		public const int BuffItem = 4;

		public const int BuffNameText = 5;

		public const int BuffLevelText = 6;

		public const int BuffDescTitleText = 7;

		public const int BuffDescText = 8;

		public const int BurningTideInfoPanel = 9;

		public const int BurningTideItem = 10;

		public const int HotEffectDesc = 11;

		public const int BurningTideDesc = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerLevelInfoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerLevelInfoView shipTowerLevelInfoView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					new PopupCaptionItem(shipTowerLevelInfoView.GetItem(0)).SetCloseCallBack(shipTowerLevelInfoView.CloseSelf);
					shipTowerLevelInfoView.ShipTowerBurningTideItem = new ShipTowerBurningTideItem();
					UniTask val = shipTowerLevelInfoView.ShipTowerBurningTideItem.CreateThenShowByActorAsync(((UActorComponent)shipTowerLevelInfoView.GetItem(10)).GetOwner());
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

	private ShipTowerBurningTideItem? ShipTowerBurningTideItem;

	public ShipTowerLevelInfoView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIText)),
			(12, typeof(UUIText))
		};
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

	protected override void OnBeforeShow()
	{
		if (OpenParam is IShipTowerScoreItemViewParams shipTowerScoreItemViewParams)
		{
			RefreshFeatureInfo();
			RefreshBuffInfo();
			RefreshBurningTideInfo();
			RefreshScoreInfo(shipTowerScoreItemViewParams.CurScore, shipTowerScoreItemViewParams.MaxScore);
		}
	}

	private void RefreshFeatureInfo()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		ShipTowerTeamData shipTowerTeamData = ShipTowerModel.Instance.GetCurrentStage()?.GetCurrentTeamData();
		if (shipTowerTeamData == null)
		{
			return;
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.ShowTextNew("GhostShipMonster_Text1");
		}
		Nullable instanceDungeonCfg = shipTowerTeamData.GetInstanceDungeonCfg();
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			object obj;
			if (!instanceDungeonCfg.HasValue)
			{
				obj = null;
			}
			else
			{
				InstanceDungeon valueOrDefault = instanceDungeonCfg.GetValueOrDefault();
				obj = valueOrDefault.DungeonDesc;
			}
			if (obj == null)
			{
				obj = "";
			}
			text2.ShowTextNew((string)obj);
		}
	}

	private void RefreshBuffInfo()
	{
		IBattleUiHoverTipsD inTheBattleBuffInfo = ShipTowerModel.Instance.GetInTheBattleBuffInfo();
		UUIText text = GetText(5);
		LguiUtil.Instance.SetLocalTextNew(text, inTheBattleBuffInfo.TitleKey);
		UUIText text2 = GetText(6);
		if (!string.IsNullOrEmpty(inTheBattleBuffInfo.SubTitleKey))
		{
			LguiUtil.Instance.SetLocalTextNew(text2, inTheBattleBuffInfo.SubTitleKey);
		}
		else if (text2 != null)
		{
			text2.SetText("", true);
		}
		if (!string.IsNullOrEmpty(inTheBattleBuffInfo.DescTitleKey))
		{
			UUIText? text3 = GetText(7);
			if (text3 != null)
			{
				text3.ShowTextNew(inTheBattleBuffInfo.DescTitleKey);
			}
		}
		if (inTheBattleBuffInfo.DescInfoList != null && inTheBattleBuffInfo.DescInfoList.Count > 0)
		{
			UUIText? text4 = GetText(8);
			if (text4 != null)
			{
				text4.ShowTextNew(inTheBattleBuffInfo.DescInfoList[0].DescKey);
			}
		}
	}

	private void RefreshBurningTideInfo()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		Nullable curSeasonCfg = ShipTowerModel.Instance.CurSeasonCfg;
		if (curSeasonCfg.HasValue)
		{
			UUIText? text = GetText(11);
			SlashAndTowerSeason value;
			if (text != null)
			{
				value = curSeasonCfg.Value;
				text.ShowTextNew(value.HotDesc ?? "");
			}
			UUIText? text2 = GetText(12);
			if (text2 != null)
			{
				value = curSeasonCfg.Value;
				text2.ShowTextNew(value.BuringTideDesc ?? "");
			}
		}
	}

	private void RefreshScoreInfo(int curScore, int maxScore)
	{
		ShipTowerBurningTideItem?.UpdateValue(curScore, maxScore);
	}
}

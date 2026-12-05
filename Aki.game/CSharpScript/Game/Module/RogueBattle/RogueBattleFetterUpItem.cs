using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleFetterUpItem : GridProxyAbstract<IRogueBattleRoleBondUpdateInfo>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattleFetterUpItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattleFetterUpItem rogueBattleFetterUpItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					rogueBattleFetterUpItem.LevelSequencePlayer = new LevelSequencePlayer(rogueBattleFetterUpItem.RootItem);
					UniTask val = ((UiPanelBase)rogueBattleFetterUpItem).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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

	private TimerHandle? TimerHandle;

	protected LevelSequencePlayer? LevelSequencePlayer;

	private IRogueBattleRoleBondUpdateInfo? Data;

	private GenericLayout<MapRogueFetterStarLvItem, IFetterStarLvData>? StarLvLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIHorizontalLayout)),
			(8, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (6, new Action(OnBtnDetail)) };
	}

	protected override void OnStart()
	{
		StarLvLayout = new GenericLayout<MapRogueFetterStarLvItem, IFetterStarLvData>((UUILayoutBase)(object)GetHorizontalLayout(7), OnCreateItem);
	}

	private MapRogueFetterStarLvItem OnCreateItem()
	{
		return new MapRogueFetterStarLvItem();
	}

	public override void Refresh(IRogueBattleRoleBondUpdateInfo data, bool isSelected, int gridIndex)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		RoleBondInfo newRoleBondInfo = data.NewRoleBondInfo;
		Nullable rogueResBond = RogueBattleConfig.Instance.GetRogueResBond(newRoleBondInfo.ConfigId);
		Nullable bondLvConfigByLv = RogueBattleConfig.Instance.GetBondLvConfigByLv(newRoleBondInfo.Level);
		if (!rogueResBond.HasValue || !bondLvConfigByLv.HasValue)
		{
			return;
		}
		UUITexture texture = GetTexture(1);
		RogueResBond value = rogueResBond.Value;
		SetTextureShowUntilLoaded(value.Icon, texture);
		bool flag = newRoleBondInfo.Level == 0;
		Nullable val = ((UUIItem)texture).changeColor;
		((UUIItem)texture).SetChangeColor(flag, ref val);
		UUISprite? sprite = GetSprite(0);
		RogueResBondLv value2 = bondLvConfigByLv.Value;
		FColor color = FColor.FromHex(value2.LvColor);
		((UUIItem)sprite).SetColor(color);
		((UUIItem)sprite).SetUIActive(newRoleBondInfo.Level > 0);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		value = rogueResBond.Value;
		instance.SetLocalTextNew(text, value.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "RogueRes_FightFormation_RoleLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(newRoleBondInfo.Level));
		GetText(5).SetText(newRoleBondInfo.CurStar.ToString(), true);
		List<IFetterStarLvData> list = new List<IFetterStarLvData>();
		value = rogueResBond.Value;
		List<DicIntInt> list2 = new List<DicIntInt>(value.StarMapIter());
		list2.Sort((DicIntInt a, DicIntInt b) => a.Key - b.Key);
		if (list2.Count > 0)
		{
			DicIntInt val2 = list2[list2.Count - 1];
			int key = val2.Key;
			foreach (DicIntInt item2 in list2)
			{
				DicIntInt current = item2;
				int key2 = current.Key;
				int value3 = current.Value;
				FetterStarLvData item = new FetterStarLvData
				{
					StageLv = key2,
					StageStarLv = value3,
					CurrentLv = newRoleBondInfo.Level,
					MaxLv = key
				};
				list.Add(item);
			}
			StarLvLayout.RefreshByData(list, null, playGridAnim: true);
		}
		else
		{
			StarLvLayout.SetActive(bActive: false);
		}
		GetItem(4).SetUIActive(false);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeHide()
	{
		RemoveTimer();
	}

	public void PlayExpAnimation()
	{
		IRogueBattleRoleBondUpdateInfo? data = Data;
		if (data == null || data.OldRoleBondInfo.TargetStar != 0)
		{
			RemoveTimer();
		}
	}

	protected void RemoveTimer()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	private void OnBtnDetail()
	{
		IRogueBattleRoleBondUpdateInfo? data = Data;
		int? fetterId = ((data != null) ? new int?(data.OldRoleBondInfo.ConfigId) : ((int?)null));
		MapRogueController.Instance.OpenRogueFetterView(fetterId);
	}
}

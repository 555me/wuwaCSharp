using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

internal class TowerDefenseInBattlePanel : BattleChildView
{
	private class EPanelComponent
	{
		public const int IconTex = 0;

		public const int QualitySprite = 1;

		public const int NameTxt = 2;

		public const int DescTxt = 3;

		public const int InfoLayout = 4;

		public const int InfoItem = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetOrCreateAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefenseInBattlePanel _003C_003E4__this;

		public UUIItem parent;

		public string resourceId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseInBattlePanel towerDefenseInBattlePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0087;
				}
				if (!towerDefenseInBattlePanel.Created)
				{
					UniTask val2 = towerDefenseInBattlePanel.NewByResourceId(parent, resourceId);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetOrCreateAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0087;
				}
				towerDefenseInBattlePanel.SetActive(visibility: false);
				goto end_IL_000e;
				IL_0087:
				val.GetResult();
				towerDefenseInBattlePanel.Created = true;
				towerDefenseInBattlePanel.SetActive(visibility: false);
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
	private struct _003COnBeforeHideAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefenseInBattlePanel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseInBattlePanel towerDefenseInBattlePanel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008a;
				}
				towerDefenseInBattlePanel.SeqPlayer?.LiteStop();
				if (towerDefenseInBattlePanel.SeqPlayer != null)
				{
					val = towerDefenseInBattlePanel.SeqPlayer.LitePlayAsync("Close").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeHideAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_008a;
				}
				goto end_IL_000e;
				IL_008a:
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

	private bool Created;

	private UiSequencePlayer? SeqPlayer;

	private GenericLayout<TowerDefenseInBattleInfoItem, ITowerDefensePhantomSkillItemInBattleData>? ContentLayout;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SeqPlayer = new UiSequencePlayer(RootItem);
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(4);
		Func<TowerDefenseInBattleInfoItem> gridProxyCreateFunction = TowerDefenseController.Instance.BuildPhantomSkillInBattleItem;
		AActor owner = ((UActorComponent)GetItem(5)).GetOwner();
		ContentLayout = new GenericLayout<TowerDefenseInBattleInfoItem, ITowerDefensePhantomSkillItemInBattleData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	protected override void OnAfterShow()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		SeqPlayer?.LiteStop();
		SeqPlayer?.LitePlayAsync("Start");
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__6))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		SeqPlayer?.LiteExit();
		SeqPlayer = null;
	}

	[AsyncStateMachine(typeof(_003CGetOrCreateAsync_003Ed__8))]
	public UniTask GetOrCreateAsync(UUIItem parent, string resourceId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CGetOrCreateAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parent = parent;
		obj.resourceId = resourceId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetOrCreateAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh()
	{
		int currentPhantomItemIdInBattle = TowerDefenseController.Instance.GetCurrentPhantomItemIdInBattle();
		SetItemIcon(GetTexture(0), currentPhantomItemIdInBattle);
		string currentPhantomQualitySpritePathInBattle = TowerDefenseController.Instance.GetCurrentPhantomQualitySpritePathInBattle();
		TrySetSpriteByPath((currentPhantomQualitySpritePathInBattle == "") ? null : currentPhantomQualitySpritePathInBattle, GetSprite(1), setSize: false);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), TowerDefenseController.Instance.BuildCurrentPhantomNameTextIdInBattle());
		UUIText text = GetText(3);
		bool flag = TowerDefenseController.Instance.CheckInBossRushInstance();
		((UUIItem)text).SetUIActive(flag);
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(text, TowerDefenseController.Instance.GetNextLevelUnlockDescriptionInBattle() ?? "");
		}
		List<ITowerDefensePhantomSkillItemInBattleData> data = TowerDefenseController.Instance.BuildPhantomSkillInBattleLayoutData();
		ContentLayout?.RefreshByData(data);
	}
}

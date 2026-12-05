using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleTowerTokenButtonItem : UiPanelBase
{
	private static class EChildType
	{
		public const int Btn = 0;

		public const int TexIcon = 1;

		public const int TxtCount = 2;

		public const int PnlCdMask = 3;

		public const int SprBgFill = 4;

		public const int TxtCd = 5;

		public const int PnlCount = 6;

		public const int PnlEmpty = 7;

		public const int TouchMax = 8;
	}

	private static class EDesktopChildType
	{
		public const int KeyItemLeft = 8;

		public const int KeyItemRight = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerTokenButtonItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerTokenButtonItem roleTowerTokenButtonItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b1;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013b;
				}
				UniTask val3;
				if (!Info.Instance.IsInTouch())
				{
					UUIItem? item = roleTowerTokenButtonItem.GetItem(8);
					AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
					if (val2 != null)
					{
						roleTowerTokenButtonItem.KeyItemLeft = new CombineKeyItem();
						val3 = roleTowerTokenButtonItem.KeyItemLeft.CreateByActorAsync(val2);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_00b1;
					}
					goto IL_00b8;
				}
				goto end_IL_000e;
				IL_013b:
				val.GetResult();
				goto end_IL_000e;
				IL_00b8:
				UUIItem? item2 = roleTowerTokenButtonItem.GetItem(9);
				AActor val4 = ((item2 != null) ? ((UActorComponent)item2).GetOwner() : null);
				if (val4 != null)
				{
					roleTowerTokenButtonItem.KeyItemRight = new CombineKeyItem();
					val3 = roleTowerTokenButtonItem.KeyItemRight.CreateByActorAsync(val4);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_013b;
				}
				goto end_IL_000e;
				IL_00b1:
				val.GetResult();
				goto IL_00b8;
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

	public const int TokenSlotPosition = 3;

	public const string TokenButtonResourceId = "BtnToken";

	private const string TokenActionName = "切换角色4";

	private const float CdTickIntervalMs = 100f;

	private TimerHandle? CdTickHandle;

	private const float CdIconAlpha = 0.3f;

	private const string CdFinishSequenceName = "Get";

	private bool WasInCd;

	private UiSequencePlayer? SequencePlayer;

	private CombineKeyItem? KeyItemLeft;

	private CombineKeyItem? KeyItemRight;

	private const string DisableTokenTagName = "系统.功能.角色爬塔.输入限制.禁用遗物";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem))
		};
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((8, typeof(UUIItem)));
			ComponentRegisterInfos.Add((9, typeof(UUIItem)));
		}
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickToken)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		UUIItem rootItem = GetRootItem();
		if (rootItem != null)
		{
			SequencePlayer = new UiSequencePlayer(rootItem);
		}
		Refresh();
		if (CdTickHandle == null)
		{
			CdTickHandle = TimerSystem.RealTimeInstance.Forever((TTimerAction)((float _) =>
			{
				RefreshCdDisplay();
			}), 100f, 1f, (Stat)null, (string)null, true);
		}
		EventSystem.Instance.Add<int>(EEventName.RoleTowerLevelUpdate, OnEquipTokenMaybeChanged);
		EventSystem.Instance.Add(EEventName.RoleTowerItemUpdate, (Action)OnItemCountUpdated);
	}

	protected override void OnBeforeShow()
	{
		Refresh();
	}

	protected override void OnAfterShow()
	{
		Refresh();
	}

	protected override void OnBeforeDestroy()
	{
		if (CdTickHandle != null)
		{
			TimerSystem.RealTimeInstance.Remove(CdTickHandle);
			CdTickHandle = null;
		}
		SequencePlayer?.Clear();
		SequencePlayer = null;
		KeyItemLeft?.Destroy();
		KeyItemLeft = null;
		KeyItemRight?.Destroy();
		KeyItemRight = null;
		EventSystem.Instance.Remove(EEventName.RoleTowerLevelUpdate, (Delegate)new Action<int>(OnEquipTokenMaybeChanged));
		EventSystem.Instance.Remove(EEventName.RoleTowerItemUpdate, (Action)OnItemCountUpdated);
	}

	private void OnEquipTokenMaybeChanged(int stageId)
	{
		Refresh();
	}

	private void OnItemCountUpdated()
	{
		Refresh();
	}

	public void Refresh()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		int equipTokenId = RoleTowerModel.Instance.GetEquipTokenId();
		Nullable val = ((equipTokenId > 0) ? RoleTowerModel.Instance.GetTokenCfg(equipTokenId) : ((Nullable)null));
		int num;
		RoleTowerToken value;
		if (!val.HasValue)
		{
			num = 0;
		}
		else
		{
			RoleTowerModel instance = RoleTowerModel.Instance;
			value = val.Value;
			num = instance.GetItemCount(value.ItemId);
		}
		int num2 = num;
		bool flag = equipTokenId > 0 && val.HasValue;
		UUIItem? rootItem = GetRootItem();
		if (rootItem != null)
		{
			rootItem.SetUIActive(flag);
		}
		if (flag)
		{
			UUITexture texture = GetTexture(1);
			InventoryConfig instance2 = InventoryConfig.Instance;
			value = val.Value;
			ItemConfig itemConfigData = instance2.GetItemConfigData(value.ItemId);
			if (texture != null && itemConfigData != null)
			{
				SetTextureByPath(itemConfigData.IconMiddle ?? string.Empty, texture);
			}
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText(num2.ToString(), true);
			}
			RefreshKeyItem();
			RefreshCdDisplay();
		}
	}

	private void RefreshKeyItem()
	{
		if (KeyItemLeft != null || KeyItemRight != null)
		{
			bool flag = Info.Instance.IsInGamepad();
			KeyItemLeft?.SetActive(!flag);
			KeyItemRight?.SetActive(flag);
			if (flag)
			{
				KeyItemRight?.RefreshAction("切换角色4");
			}
			else
			{
				KeyItemLeft?.RefreshAction("切换角色4");
			}
		}
	}

	private double GetCurTokenCdMs()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		int equipTokenId = RoleTowerModel.Instance.GetEquipTokenId();
		Nullable val = ((equipTokenId > 0) ? RoleTowerModel.Instance.GetTokenCfg(equipTokenId) : ((Nullable)null));
		if (!val.HasValue)
		{
			return 0.0;
		}
		RoleTowerToken value = val.Value;
		return (double)value.UseCd * 1000.0;
	}

	private void RefreshCdDisplay()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		double serverCombatStopTime = Time.Instance.ServerCombatStopTime;
		bool flag = RoleTowerModel.Instance.GetTokenCdEndTime() > serverCombatStopTime;
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUISprite sprite = GetSprite(4);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(flag);
		}
		int equipTokenId = RoleTowerModel.Instance.GetEquipTokenId();
		Nullable val = ((equipTokenId > 0) ? RoleTowerModel.Instance.GetTokenCfg(equipTokenId) : ((Nullable)null));
		int num;
		if (val.HasValue)
		{
			RoleTowerModel instance = RoleTowerModel.Instance;
			RoleTowerToken value = val.Value;
			num = ((instance.GetItemCount(value.ItemId) <= 0) ? 1 : 0);
		}
		else
		{
			num = 1;
		}
		bool flag2 = (byte)num != 0;
		UUITexture? texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetAlpha((flag | flag2) ? 0.3f : 1f);
		}
		if (WasInCd && !flag && !flag2)
		{
			SequencePlayer?.PlayOrReplaySequenceByName("Get");
		}
		WasInCd = flag;
		if (flag)
		{
			double num2 = RoleTowerModel.Instance.GetTokenCdEndTime() - serverCombatStopTime;
			UUIText? text = GetText(5);
			if (text != null)
			{
				text.SetText(((int)Math.Ceiling(num2 / 1000.0)).ToString(), true);
			}
			double curTokenCdMs = GetCurTokenCdMs();
			float value2 = ((curTokenCdMs > 0.0) ? ((float)(num2 / curTokenCdMs)) : 0f);
			if (sprite != null)
			{
				sprite.SetFillAmount(Math.Clamp(value2, 0f, 1f));
			}
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		UUIButtonComponent? button = GetButton(0);
		UUIItem val = ((button != null) ? ((ULGUIBehaviour)button).GetRootComponent() : null);
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}

	public void TriggerByKey()
	{
		OnClickToken();
	}

	private void OnClickToken()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		int equipTokenId = RoleTowerModel.Instance.GetEquipTokenId();
		if (equipTokenId <= 0)
		{
			return;
		}
		WorldEntity? worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		if (worldEntity != null && ((Entity)worldEntity).GetComponent<BaseTagComponent>()?.HasTag(GameplayTagDefine.EGameplayTagId["系统.功能.角色爬塔.输入限制.禁用遗物"]) == true)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("RoleTowerToken_Disabled");
			return;
		}
		Nullable tokenCfg = RoleTowerModel.Instance.GetTokenCfg(equipTokenId);
		if (tokenCfg.HasValue)
		{
			RoleTowerModel instance = RoleTowerModel.Instance;
			RoleTowerToken value = tokenCfg.Value;
			if (instance.GetItemCount(value.ItemId) <= 0)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("RoleTowerToken_UseCountEmpty");
			}
			else if (!(RoleTowerModel.Instance.GetTokenCdEndTime() > Time.Instance.ServerCombatStopTime))
			{
				RoleTowerModel.Instance.SetTokenCdEndTime(Time.Instance.ServerCombatStopTime + GetCurTokenCdMs());
				RefreshCdDisplay();
				RoleTowerController instance2 = RoleTowerController.Instance;
				value = tokenCfg.Value;
				UniTaskExtensions.Forget(instance2.ConsumeItemRequest(value.ItemId));
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("tokenId", equipTokenId);
				ref(string, object) reference = ref buffer[1];
				value = tokenCfg.Value;
				reference = ("itemId", value.ItemId);
				instance3.Info((ELogModule)4, (ELogAuthor)5, "RoleTower.TokenButton 释放信物(四号位)", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}
}

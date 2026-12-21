using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.Controller;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleBossPopupView : UiViewBase
{
	private enum EComponents
	{
		TxtTitle,
		TexBoss,
		SprMapIcon,
		PnlLock,
		TxtName,
		TxtLocation,
		TxtDescribe,
		PnlReward,
		BtnConfirm
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChronicleBossPopupView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChronicleBossPopupView chronicleBossPopupView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					chronicleBossPopupView.BossData = chronicleBossPopupView.OpenParam as ChronicleBossData;
					chronicleBossPopupView.RewardItem = new ChroniclePopupRewardItem();
					UniTask val = chronicleBossPopupView.RewardItem.CreateThenShowByActorAsync(((UActorComponent)chronicleBossPopupView.GetItem(7)).GetOwner());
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

	private ChronicleBossData? BossData;

	private ChroniclePopupRewardItem? RewardItem;

	public ChronicleBossPopupView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnClickBtnConfirm));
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

	protected override void OnStart()
	{
		GetText(6).OnSelfLanguageChange.Bind((Action)RefreshDescription);
	}

	protected override void OnBeforeShow()
	{
		Refresh();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.OnLevelPlayFirstNotify, OnLevelPlayFirstNotify);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnLevelPlayFirstNotify, OnLevelPlayFirstNotify);
	}

	private void OnLevelPlayFirstNotify(int levelPlayId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		ChronicleBossData? bossData = BossData;
		if (bossData != null)
		{
			Nullable mapMarkConfig = bossData.GetMapMarkConfig();
			int? num;
			if (!mapMarkConfig.HasValue)
			{
				num = null;
			}
			else
			{
				MapMark valueOrDefault = mapMarkConfig.GetValueOrDefault();
				num = valueOrDefault.RelativeId;
			}
			if (num == levelPlayId)
			{
				Refresh();
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)GetText(6).OnSelfLanguageChange).Unbind();
	}

	private void RefreshDescription()
	{
		string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(BossData?.GetDescriptionKey() ?? string.Empty);
		GetText(6).SetText(ChronicleConfig.Instance.ConvertDescriptionColors(configTextByKey), true);
	}

	private void Refresh()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		if (BossData == null)
		{
			return;
		}
		Nullable enemyConfig = BossData.GetEnemyConfig();
		if (enemyConfig.HasValue)
		{
			Nullable mapMarkConfig = BossData.GetMapMarkConfig();
			bool isLocated = BossData.IsLocated;
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(4);
			object obj;
			if (!mapMarkConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				MapMark valueOrDefault = mapMarkConfig.GetValueOrDefault();
				obj = valueOrDefault.MarkTitle;
			}
			if (obj == null)
			{
				obj = "";
			}
			instance.SetLocalTextNew(text, (string?)obj);
			RefreshDescription();
			UUIText? text2 = GetText(5);
			if (text2 != null)
			{
				text2.SetText(BossData.LocationName, true);
			}
			UUITexture texture = GetTexture(1);
			if (texture != null)
			{
				WanderingTrailsEnemy value = enemyConfig.Value;
				SetTextureShowUntilLoaded(value.Image, texture);
				((UUIBatchGeometryRenderable)texture).SetIsGray(!isLocated);
			}
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(!isLocated);
			}
			ChronicleZoneData zoneData = ChronicleModel.Instance.GetZoneData(BossData.ZoneId);
			if (zoneData != null)
			{
				WanderingTrailsZone zoneConfig = zoneData.ZoneConfig;
				SetSpriteByPath(zoneConfig.ZoneSmallIcon, GetSprite(2), setSize: false);
			}
			RewardItem?.Refresh(BossData.GetRewardPreviewData());
		}
	}

	private void OnClickBtnConfirm()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (BossData == null || ChronicleController.CheckMultiDisabled())
		{
			return;
		}
		if (!ChronicleModel.Instance.IsZoneUnlocked(BossData.ZoneId))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("WanderingTrails_Module4_1003");
			return;
		}
		Nullable mapMarkConfig = BossData.GetMapMarkConfig();
		if (mapMarkConfig.HasValue)
		{
			MapController instance = MapController.Instance;
			MapMark value = mapMarkConfig.Value;
			instance.OpenMapViewAndFocusMark((EMarkType)value.ObjectType, BossData.MapMarkId);
			CloseMe();
		}
	}
}

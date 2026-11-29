using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerBossItem : GridProxyAbstract<IBossItemData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerBossItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerBossItem wheelTowerBossItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					wheelTowerBossItem.TagItem = new BossTagItem();
					UniTask val = wheelTowerBossItem.TagItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerBossItem.GetItem(13)).GetOwner());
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

	private const int MS_PER_SEC = 1000;

	private const float HP_BAR_ANIMATION_SPEED_MULTIPLE = 1.5f;

	[StaticVariableRuleIgnore]
	private static readonly string[] RoundBgDefine = new string[3] { "/Game/Aki/UI/UIResources/UiActivity/Atlas/ActivityMowingTower/MowingTower30/SP_RoundNumBg.SP_RoundNumBg", "/Game/Aki/UI/UIResources/UiActivity/Atlas/ActivityMowingTower/MowingTower30/SP_RoundNumBgYellow.SP_RoundNumBgYellow", "/Game/Aki/UI/UIResources/UiActivity/Atlas/ActivityMowingTower/MowingTower30/SP_RoundNumBgRed.SP_RoundNumBgRed" };

	private int BossId;

	private Action<int, int>? ToggleCallback;

	private BossTagItem? TagItem;

	private TimerHandle? HpBarAnimationTimerHandle;

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(ButtonClick));
		BtnBindInfo = list2;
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

	protected override void OnStart()
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		CancelHpBarAnimationTimer();
	}

	public override void Refresh(IBossItemData data, bool isSelected, int gridIndex)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected Obj, but got Unknown
		RefreshInfo(data, gridIndex);
		if (!data.StartPercent.HasValue)
		{
			return;
		}
		UUISprite subBar = GetSprite(9);
		if (subBar == null)
		{
			return;
		}
		((UUIItem)subBar).SetUIActive(true);
		float start = data.StartPercent.Value / 100f;
		float end = (float)data.BossInfo.HpPercentage / 100f;
		subBar.SetFillAmount(start);
		float alpha = 0f;
		CancelHpBarAnimationTimer();
		HpBarAnimationTimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float delta) =>
		{
			alpha = MathUtils.Instance.Clamp(alpha + delta * 1.5f / 1000f, 0f, 1f);
			subBar.SetFillAmount(MathUtils.Instance.Lerp(start, end, alpha));
			if (alpha >= 1f)
			{
				CancelHpBarAnimationTimer();
			}
		}), 20f, 1f, (Stat)null, (string)null, true);
	}

	private void CancelHpBarAnimationTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(HpBarAnimationTimerHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(HpBarAnimationTimerHandle);
		}
	}

	public void SetCurrentChallenge(bool isCurrent)
	{
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(isCurrent);
		}
	}

	public void SetTagVisible(bool isVisible)
	{
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetUIActive(isVisible);
		}
	}

	public void SetClickCallback(Action<int, int> callback)
	{
		ToggleCallback = callback;
	}

	private void RefreshInfo(IBossItemData data, int gridIndex)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		IBossInfo bossInfo = data.BossInfo;
		BossId = bossInfo.WaveConfigId;
		Nullable waveConfigById = WheelTowerConfig.Instance.GetWaveConfigById(bossInfo.WaveConfigId);
		if (!waveConfigById.HasValue)
		{
			return;
		}
		UUIText? text = GetText(2);
		NewTowerWave value;
		if (text != null)
		{
			value = waveConfigById.Value;
			text.ShowTextNew(value.Name);
		}
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText((gridIndex + 1).ToString(), true);
		}
		value = waveConfigById.Value;
		SetTextureByPath(value.Icon, GetTexture(7));
		float num = (float)bossInfo.HpPercentage;
		UUIText? text3 = GetText(5);
		if (text3 != null)
		{
			text3.SetText(num + "%", true);
		}
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			sprite.SetFillAmount(num / 100f);
		}
		SetFinished(bossInfo.HpPercentage <= 0.0);
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		value = waveConfigById.Value;
		if (value.TagIdListLength > 0)
		{
			BossTagItem? tagItem = TagItem;
			if (tagItem != null)
			{
				value = waveConfigById.Value;
				tagItem.RefreshByData(value.GetTagIdListArray()[0]);
			}
		}
		bool endlessMode = WheelTowerModel.Instance.EndlessMode;
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(endlessMode);
		}
		if (endlessMode)
		{
			UUIText? text4 = GetText(12);
			if (text4 != null)
			{
				text4.SetText("R" + bossInfo.Round, true);
			}
			RefreshRoundColor(bossInfo.Round);
		}
	}

	private void RefreshRoundColor(int round)
	{
		int num = round - 1;
		string path = ((num < RoundBgDefine.Length) ? RoundBgDefine[num] : RoundBgDefine[^1]);
		SetSpriteByPath(path, GetSprite(11), setSize: false);
	}

	private void SetFinished(bool isFinished)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(isFinished);
		}
		UUITexture texture = GetTexture(7);
		if (texture != null)
		{
			bool flag = isFinished;
			Nullable val = ((UUIItem)texture).changeColor;
			((UUIItem)texture).SetChangeColor(flag, ref val);
		}
	}

	private void ButtonClick()
	{
		ToggleCallback?.Invoke(GridIndex, BossId);
	}
}

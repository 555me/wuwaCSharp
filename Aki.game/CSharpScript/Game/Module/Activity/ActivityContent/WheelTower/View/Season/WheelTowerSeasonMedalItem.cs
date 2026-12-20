using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower.View.Season;

public class WheelTowerSeasonMedalItem : GridProxyAbstract<IWheelTowerMedalItemData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayProgressTweenAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerSeasonMedalItem _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerSeasonMedalItem wheelTowerSeasonMedalItem = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fc;
				}
				wheelTowerSeasonMedalItem.ProgressTween.KillTween();
				wheelTowerSeasonMedalItem.TweenPromise?.SetResult(true);
				float currentProgressRatio = wheelTowerSeasonMedalItem.CurrentProgressRatio;
				if (!(currentProgressRatio <= 0f))
				{
					UUISprite? sprite = wheelTowerSeasonMedalItem.GetSprite(8);
					if (sprite != null)
					{
						sprite.SetFillAmount(0f);
					}
					wheelTowerSeasonMedalItem.TweenPromise = new CustomPromise<bool>();
					wheelTowerSeasonMedalItem.ProgressTween.PlayTween(0f, currentProgressRatio, 0.7f);
					wheelTowerSeasonMedalItem.ProgressTween.SetCurrentEase((LTweenEase)11);
					val = wheelTowerSeasonMedalItem.TweenPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayProgressTweenAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_00fc;
				}
				UUISprite? sprite2 = wheelTowerSeasonMedalItem.GetSprite(8);
				if (sprite2 != null)
				{
					sprite2.SetFillAmount(0f);
				}
				goto end_IL_000e;
				IL_00fc:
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
	private struct _003CPlayUnlockAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerSeasonMedalItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerSeasonMedalItem wheelTowerSeasonMedalItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c4;
				}
				if (wheelTowerSeasonMedalItem.PreviewMedalId != 0 && wheelTowerSeasonMedalItem.PreviewMedalId != wheelTowerSeasonMedalItem.CurrentMedalId)
				{
					wheelTowerSeasonMedalItem.PreviewMedalId = 0;
					IWheelTowerMedalGroupData groupData = wheelTowerSeasonMedalItem.GetGroupData();
					if (groupData != null)
					{
						wheelTowerSeasonMedalItem.RefreshAppearance(groupData);
					}
					if (wheelTowerSeasonMedalItem.SeqPlayer != null)
					{
						UniTask val2 = wheelTowerSeasonMedalItem.SeqPlayer.PlaySequenceAsync("Unlock", new CustomPromise<bool>());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayUnlockAsync_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_00c4;
					}
				}
				goto end_IL_000e;
				IL_00c4:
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

	private const float ProgressTweenDuration = 0.7f;

	private IWheelTowerMedalItemData? ItemData;

	private float CurrentProgressRatio;

	private int CurrentMedalId;

	private int PreviewMedalId;

	private readonly LguiFloatTween ProgressTween = new LguiFloatTween();

	private CustomPromise<bool>? TweenPromise;

	private UiSequencePlayer? SeqPlayer;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnMedalBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		ProgressTween.SetCurrentEase((LTweenEase)11);
		ProgressTween.BindUpdateTween(OnProgressTweenUpdate);
		ProgressTween.BindCompleteTween(OnProgressTweenComplete);
		SeqPlayer = new UiSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		TweenPromise?.SetResult(true);
		TweenPromise = null;
		ProgressTween.Destroy();
	}

	public void SetPreviewMedalId(int medalId)
	{
		PreviewMedalId = medalId;
		IWheelTowerMedalGroupData groupData = GetGroupData();
		if (groupData != null)
		{
			RefreshAppearance(groupData);
		}
	}

	public override void Refresh(IWheelTowerMedalItemData data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		ApplyFlags(data);
		IWheelTowerMedalGroupData medalGroupData = WheelTowerModel.Instance.GetMedalGroupData(data.GroupId);
		if (medalGroupData != null)
		{
			bool flag = medalGroupData.CurrentMedalId == 0;
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(flag);
			}
			UUIItem? item2 = GetItem(2);
			if (item2 != null)
			{
				item2.SetUIActive(!(data.HideMedalPnl & flag));
			}
			RefreshProgress(medalGroupData);
			RefreshAppearance(medalGroupData);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayProgressTweenAsync_003Ed__13))]
	public UniTask PlayProgressTweenAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayProgressTweenAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayProgressTweenAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayUnlockAsync_003Ed__14))]
	public UniTask PlayUnlockAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayUnlockAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayUnlockAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private IWheelTowerMedalGroupData? GetGroupData()
	{
		if (ItemData == null)
		{
			return null;
		}
		return WheelTowerModel.Instance.GetMedalGroupData(ItemData.GroupId);
	}

	private void ApplyFlags(IWheelTowerMedalItemData data)
	{
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(data.DisableInteract != true);
		}
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(data.HideDetails != true);
		}
		UUIItem? item2 = GetItem(9);
		if (item2 != null)
		{
			item2.SetUIActive(data.IsLast != true);
		}
	}

	private void RefreshProgress(IWheelTowerMedalGroupData groupData)
	{
		int currentTarget = groupData.CurrentTarget;
		int num = ((currentTarget > 0) ? Math.Min(groupData.Progress, currentTarget) : groupData.Progress);
		UUIText? text = GetText(7);
		if (text != null)
		{
			text.SetText($"<color=#ffffff>{num}</color>/<color=#b3b3b3>{currentTarget}</color>", true);
		}
		float fillAmount = (CurrentProgressRatio = ((currentTarget > 0) ? ((float)num / (float)currentTarget) : 0f));
		UUISprite? sprite = GetSprite(8);
		if (sprite != null)
		{
			sprite.SetFillAmount(fillAmount);
		}
	}

	private void RefreshAppearance(IWheelTowerMedalGroupData groupData)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		CurrentMedalId = groupData.CurrentMedalId;
		int num = ((groupData.CurrentMedalId != 0) ? groupData.CurrentMedalId : groupData.NextMedalId);
		int num2 = ((PreviewMedalId != 0) ? PreviewMedalId : num);
		bool flag = WheelTowerDefine.IsXinyuehuMedal(num2);
		UUITexture? texture = GetTexture(10);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(!flag);
		}
		UUITexture? texture2 = GetTexture(11);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(flag);
		}
		Nullable medalConfigById = WheelTowerConfig.Instance.GetMedalConfigById(num2);
		if (medalConfigById.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(6);
			NewTowerMedal value = medalConfigById.Value;
			instance.SetLocalTextNew(text, value.Name, new _003C_003Ez__ReadOnlySingleElementList<object>($"S{groupData.SeasonId}"));
			value = medalConfigById.Value;
			SetTextureByPath(value.Icon, GetTexture(4));
			value = medalConfigById.Value;
			SetTextureByPath(value.Background, GetTexture(3));
		}
	}

	private void OnProgressTweenUpdate(float value)
	{
		UUISprite? sprite = GetSprite(8);
		if (sprite != null)
		{
			sprite.SetFillAmount(value);
		}
	}

	private void OnProgressTweenComplete()
	{
		CustomPromise<bool>? tweenPromise = TweenPromise;
		TweenPromise = null;
		tweenPromise?.SetResult(true);
	}

	private void OnMedalBtnClick()
	{
		if (ItemData != null)
		{
			WheelTowerMedalDetailViewData param = new WheelTowerMedalDetailViewData
			{
				GroupId = ItemData.GroupId,
				Index = GridIndex + 1
			};
			UiManager.Instance.OpenView(EUiViewName.WheelTowerMedalDetailView, param);
		}
	}
}

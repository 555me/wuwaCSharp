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

public class WheelTowerStageMedalItem : GridProxyAbstract<IWheelTowerMedalItemData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayScoreTweenAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerStageMedalItem _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerStageMedalItem wheelTowerStageMedalItem = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f6;
				}
				wheelTowerStageMedalItem.ScoreTween.KillTween();
				wheelTowerStageMedalItem.TweenPromise?.SetResult(true);
				int currentScore = wheelTowerStageMedalItem.CurrentScore;
				if (currentScore > 0)
				{
					UUIText? text = wheelTowerStageMedalItem.GetText(6);
					if (text != null)
					{
						text.SetText("0", true);
					}
					wheelTowerStageMedalItem.TweenPromise = new CustomPromise<bool>();
					wheelTowerStageMedalItem.ScoreTween.PlayTween(0, currentScore, 0.7f);
					wheelTowerStageMedalItem.ScoreTween.SetCurrentEase((LTweenEase)11);
					val = wheelTowerStageMedalItem.TweenPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayScoreTweenAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_00f6;
				}
				UUIText? text2 = wheelTowerStageMedalItem.GetText(6);
				if (text2 != null)
				{
					text2.SetText("0", true);
				}
				goto end_IL_000e;
				IL_00f6:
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
	private struct _003CPlayUnlockAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerStageMedalItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerStageMedalItem wheelTowerStageMedalItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ce;
				}
				if (wheelTowerStageMedalItem.IsPreviewing)
				{
					bool flag = wheelTowerStageMedalItem.PreviewMedalId == wheelTowerStageMedalItem.CurrentMedalId;
					wheelTowerStageMedalItem.IsPreviewing = false;
					IWheelTowerMedalGroupData groupData = wheelTowerStageMedalItem.GetGroupData();
					if (groupData != null)
					{
						wheelTowerStageMedalItem.RefreshDisplay(groupData);
					}
					if (!flag && wheelTowerStageMedalItem.CurrentMedalId != 0 && wheelTowerStageMedalItem.SeqPlayer != null)
					{
						UniTask val2 = wheelTowerStageMedalItem.SeqPlayer.PlaySequenceAsync("Unlock", new CustomPromise<bool>());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayUnlockAsync_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_00ce;
					}
				}
				goto end_IL_000e;
				IL_00ce:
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

	private const float ScoreTweenDuration = 0.7f;

	private IWheelTowerMedalItemData? ItemData;

	private int CurrentScore;

	private int CurrentMedalId;

	private bool IsPreviewing;

	private int PreviewMedalId;

	private readonly LguiIntTween ScoreTween = new LguiIntTween();

	private CustomPromise<bool>? TweenPromise;

	private UiSequencePlayer? SeqPlayer;

	protected override void OnRegisterComponent()
	{
		int num = 8;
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
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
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
		ScoreTween.SetCurrentEase((LTweenEase)11);
		ScoreTween.BindUpdateTween(OnScoreTweenUpdate);
		ScoreTween.BindCompleteTween(OnScoreTweenComplete);
		SeqPlayer = new UiSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		TweenPromise?.SetResult(true);
		TweenPromise = null;
		ScoreTween.Destroy();
	}

	public void SetPreviewMedalId(int oldMedalId)
	{
		IsPreviewing = true;
		PreviewMedalId = oldMedalId;
		IWheelTowerMedalGroupData groupData = GetGroupData();
		if (groupData != null)
		{
			RefreshDisplay(groupData);
		}
	}

	public override void Refresh(IWheelTowerMedalItemData data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		ApplyFlags(data);
		IWheelTowerMedalGroupData medalGroupData = WheelTowerModel.Instance.GetMedalGroupData(data.GroupId);
		if (medalGroupData != null)
		{
			RefreshScore(medalGroupData, gridIndex);
			RefreshDisplay(medalGroupData);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayScoreTweenAsync_003Ed__14))]
	public UniTask PlayScoreTweenAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayScoreTweenAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayScoreTweenAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayUnlockAsync_003Ed__15))]
	public UniTask PlayUnlockAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayUnlockAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayUnlockAsync_003Ed__15>(ref obj);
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
		bool valueOrDefault = data.HideDetails == true;
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(data.DisableInteract != true);
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(!valueOrDefault);
		}
	}

	private void RefreshScore(IWheelTowerMedalGroupData groupData, int gridIndex)
	{
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText((gridIndex + 1).ToString("D2"), true);
		}
		CurrentScore = groupData.Progress;
		UUIText? text2 = GetText(6);
		if (text2 != null)
		{
			text2.SetText(groupData.Progress.ToString(), true);
		}
	}

	private void RefreshDisplay(IWheelTowerMedalGroupData groupData)
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		CurrentMedalId = groupData.CurrentMedalId;
		bool flag = groupData.CurrentMedalId == 0;
		int num = (IsPreviewing ? PreviewMedalId : groupData.CurrentMedalId);
		bool flag2 = num == 0;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(flag2);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		UUIItem? item3 = GetItem(7);
		if (item3 != null)
		{
			item3.SetUIActive(!flag);
		}
		UUITexture? texture = GetTexture(5);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(!flag2);
		}
		UUITexture? texture2 = GetTexture(3);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(!flag2);
		}
		if (!flag2)
		{
			Nullable medalConfigById = WheelTowerConfig.Instance.GetMedalConfigById(num);
			if (medalConfigById.HasValue)
			{
				NewTowerMedal value = medalConfigById.Value;
				SetTextureByPath(value.Icon, GetTexture(5));
				value = medalConfigById.Value;
				SetTextureByPath(value.Background, GetTexture(3));
			}
		}
	}

	private void OnScoreTweenUpdate(int value)
	{
		UUIText? text = GetText(6);
		if (text != null)
		{
			text.SetText(value.ToString(), true);
		}
	}

	private void OnScoreTweenComplete()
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

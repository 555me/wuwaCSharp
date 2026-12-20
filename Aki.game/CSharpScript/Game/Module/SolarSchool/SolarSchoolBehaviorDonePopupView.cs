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

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolBehaviorDonePopupView : UiTickViewBase
{
	private class EComponents
	{
		public const int TxtTitle = 0;

		public const int TxtName = 1;

		public const int PnlStarLayout = 2;

		public const int SprStarItem = 3;

		public const int TexBottomBg = 4;

		public const int PnlAttrList = 5;

		public const int AttrItem = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolBehaviorDonePopupView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolBehaviorDonePopupView solarSchoolBehaviorDonePopupView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0115;
				}
				if (solarSchoolBehaviorDonePopupView.OpenParam is SolarSchoolBehaviorDonePopupParam solarSchoolBehaviorDonePopupParam)
				{
					solarSchoolBehaviorDonePopupView.CreateAttrLayout();
					if (!solarSchoolBehaviorDonePopupParam.ShowAttrList)
					{
						solarSchoolBehaviorDonePopupView.AttrLayout?.SetActive(bActive: false);
					}
					else
					{
						Nullable currentLevelRow = SolarSchoolGamePlayModel.Instance.PlayerData.GetCurrentLevelRow(solarSchoolBehaviorDonePopupParam.BehaviorId);
						if (currentLevelRow.HasValue)
						{
							SolarSchoolBehavior value = currentLevelRow.Value;
							List<SolarSchoolBehaviorDoneAttrData> list = BuildAttrItems(value.RewardFinish);
							solarSchoolBehaviorDonePopupView.AttrLayout?.SetActive(list.Count > 0);
							if (solarSchoolBehaviorDonePopupView.AttrLayout != null)
							{
								UniTask val2 = solarSchoolBehaviorDonePopupView.AttrLayout.RefreshByDataAsync(list);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
									return;
								}
								goto IL_0115;
							}
						}
					}
				}
				goto end_IL_000e;
				IL_0115:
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

	private const float AutoCloseMilliseconds = 2000f;

	private GenericLayout<SolarSchoolStarItem, bool>? StarLayout;

	private int StarAnimationVersion;

	private GenericLayout<SolarSchoolBehaviorDonePopupItem, SolarSchoolBehaviorDoneAttrData>? AttrLayout;

	private float Elapsed;

	private bool Closing;

	public SolarSchoolBehaviorDonePopupView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		CreateStarLayout();
	}

	protected override void OnBeforeShow()
	{
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		Elapsed = 0f;
		Closing = false;
		if (!(OpenParam is SolarSchoolBehaviorDonePopupParam solarSchoolBehaviorDonePopupParam))
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 行为完成弹窗打开参数缺失或类型错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		SolarSchoolPlayerData playerData = SolarSchoolGamePlayModel.Instance.PlayerData;
		Nullable currentLevelRow = playerData.GetCurrentLevelRow(solarSchoolBehaviorDonePopupParam.BehaviorId);
		if (!currentLevelRow.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 行为完成弹窗取不到行为配置", new ReadOnlySpan<(string, object)>(("behaviorId", (object)solarSchoolBehaviorDonePopupParam.BehaviorId)));
			return;
		}
		string text = ConfigMultiTextLang.GetLocalTextNew(string.IsNullOrEmpty(solarSchoolBehaviorDonePopupParam.TextKey) ? "SolarSchool_BehaviorDone_DefaultTitle" : solarSchoolBehaviorDonePopupParam.TextKey, (string)null) ?? ConfigMultiTextLang.GetLocalTextNew("SolarSchool_BehaviorDone_DefaultTitle", (string)null) ?? string.Empty;
		UUIText? text2 = GetText(0);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
		UUIText? text3 = GetText(1);
		if (text3 != null)
		{
			text3.SetText(playerData.GetBehaviorNameWithLevel(solarSchoolBehaviorDonePopupParam.BehaviorId), true);
		}
		SolarSchoolBehavior value = currentLevelRow.Value;
		RefreshStars(value.StarLevel);
	}

	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		AttrLayout?.PlayGridAnim();
		return UniTask.CompletedTask;
	}

	protected override void OnTick(float delta)
	{
		if (!Closing)
		{
			Elapsed += delta;
			if (!(Elapsed < 2000f))
			{
				Closing = true;
				CloseSelf();
			}
		}
	}

	protected override void OnBeforeHide()
	{
		StopStarAnimation();
	}

	protected override void OnBeforeDestroy()
	{
		StopStarAnimation();
		(OpenParam as SolarSchoolBehaviorDonePopupParam)?.CloseCallback?.Invoke();
	}

	private void CreateStarLayout()
	{
		UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(2);
		UUISprite? sprite = GetSprite(3);
		AActor obj = ((sprite != null) ? ((UActorComponent)sprite).GetOwner() : null);
		AUIBaseActor val = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		if (horizontalLayout != null && val != null)
		{
			StarLayout = new GenericLayout<SolarSchoolStarItem, bool>((UUILayoutBase)(object)horizontalLayout, () => new SolarSchoolStarItem(), val);
		}
	}

	private void RefreshStars(int starLevel)
	{
		bool[] array = new bool[Math.Max(0, starLevel)];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = true;
		}
		int version = ++StarAnimationVersion;
		StarLayout?.RefreshByData(array, () =>
		{
			PlayStarAnimation(version);
		});
	}

	private void PlayStarAnimation(int version)
	{
		if (version != StarAnimationVersion || !IsShowOrShowing || StarLayout == null)
		{
			return;
		}
		TArray<UUIItem> val = new TArray<UUIItem>();
		foreach (SolarSchoolStarItem layoutItem in StarLayout.GetLayoutItemList())
		{
			UUIItem rootItem = layoutItem.GetRootItem();
			if (rootItem != null)
			{
				val.Add(rootItem);
			}
		}
		if (val.Num() > 0)
		{
			UUIInturnAnimController? uiAnimController = StarLayout.GetUiAnimController();
			if (uiAnimController != null)
			{
				uiAnimController.PlayWithItems(ref val, "Start");
			}
		}
	}

	private void StopStarAnimation()
	{
		StarAnimationVersion++;
		UUIInturnAnimController val = StarLayout?.GetUiAnimController();
		if (val != null && val.IsPlaying())
		{
			val.Stop();
		}
	}

	private void CreateAttrLayout()
	{
		UUIVerticalLayout verticalLayout = GetVerticalLayout(5);
		UUIItem? item = GetItem(6);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		AUIBaseActor val = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		if (verticalLayout != null && val != null)
		{
			AttrLayout = new GenericLayout<SolarSchoolBehaviorDonePopupItem, SolarSchoolBehaviorDoneAttrData>((UUILayoutBase)(object)verticalLayout, () => new SolarSchoolBehaviorDonePopupItem(), val);
		}
	}

	private static List<SolarSchoolBehaviorDoneAttrData> BuildAttrItems(int rewardGroupId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		List<SolarSchoolBehaviorDoneAttrData> list = new List<SolarSchoolBehaviorDoneAttrData>();
		if (rewardGroupId == 0)
		{
			return list;
		}
		Dictionary<ESolarSchoolSecondAttr, int> dictionary = new Dictionary<ESolarSchoolSecondAttr, int>();
		SolarSchoolAttr value;
		foreach (SolarSchoolReward item in SolarSchoolRewardCenter.Instance.GetRewardPreview(rewardGroupId))
		{
			SolarSchoolReward current = item;
			if (current.RewardType == 0)
			{
				Nullable attr = SolarSchoolConfig.Instance.GetAttr(current.TargetId);
				if (attr.HasValue)
				{
					value = attr.Value;
					ESolarSchoolSecondAttr attrType = (ESolarSchoolSecondAttr)value.AttrType;
					dictionary.TryGetValue(attrType, out var value2);
					dictionary[attrType] = value2 + current.Value;
				}
			}
		}
		SolarSchoolPlayerData playerData = SolarSchoolGamePlayModel.Instance.PlayerData;
		foreach (var (attr2, num2) in dictionary)
		{
			Nullable attrConfig = SolarSchoolGamePlayModel.Instance.GetAttrConfig(attr2);
			if (attrConfig.HasValue)
			{
				int attr3 = playerData.GetAttr(attr2);
				long value3 = (long)playerData.GetBaseAttr(attr2) + (long)num2;
				value = attrConfig.Value;
				long min = value.MinValue;
				value = attrConfig.Value;
				long value4 = (long)(int)Math.Clamp(value3, min, value.MaxValue) + (long)playerData.GetAttrBonus(attr2);
				value = attrConfig.Value;
				long min2 = value.MinValue;
				value = attrConfig.Value;
				int newValue = (int)Math.Clamp(value4, min2, value.MaxValue);
				list.Add(new SolarSchoolBehaviorDoneAttrData(attr2, attr3, newValue));
			}
		}
		return list;
	}
}

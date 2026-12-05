using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBdBuffSelectBdItem : GridProxyAbstract<TrapDefenseBdData>
{
	private class EChildType
	{
		public const int ToggleSelf = 0;

		public const int ItemBgGold = 1;

		public const int ItemBgPurple = 2;

		public const int TextureIcon = 3;

		public const int TextName = 4;

		public const int TextProgress = 5;

		public const int TextSumProgress = 6;

		public const int SpriteProgressAddPurple = 7;

		public const int SpriteProgressPurple = 8;

		public const int SpriteProgressAddGold = 9;

		public const int SpriteProgressGold = 10;

		public const int ItemProgressBgPurple = 11;

		public const int ItemProgressBgGold = 12;

		public const int ItemUpStageEffectGold = 13;

		public const int ItemUpStageEffectPurple = 14;

		public const int ItemTagTip = 15;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckPlayUpStageEffect_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseBdBuffSelectBdItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseBdBuffSelectBdItem trapDefenseBdBuffSelectBdItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ef;
				}
				if (trapDefenseBdBuffSelectBdItem.IsUpStage)
				{
					trapDefenseBdBuffSelectBdItem.ItemData.SetPreAddedBuff();
					trapDefenseBdBuffSelectBdItem.RefreshItem(trapDefenseBdBuffSelectBdItem.ItemData);
					bool flag = trapDefenseBdBuffSelectBdItem.Quality == ETrapDefenseBdBuffQuality.Purple;
					bool uIActive = !flag && trapDefenseBdBuffSelectBdItem.Quality == ETrapDefenseBdBuffQuality.Gold;
					UUIItem? item = trapDefenseBdBuffSelectBdItem.GetItem(13);
					if (item != null)
					{
						item.SetUIActive(uIActive);
					}
					UUIItem? item2 = trapDefenseBdBuffSelectBdItem.GetItem(14);
					if (item2 != null)
					{
						item2.SetUIActive(flag);
					}
					UniTask val2 = trapDefenseBdBuffSelectBdItem.SequenceItem.PlaySequenceAsync("Select", new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckPlayUpStageEffect_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_00ef;
				}
				goto end_IL_000e;
				IL_00ef:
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
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseBdBuffSelectBdItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseBdBuffSelectBdItem trapDefenseBdBuffSelectBdItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00e6;
					}
					val2 = ((UiPanelBase)trapDefenseBdBuffSelectBdItem).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				UUIItem item = trapDefenseBdBuffSelectBdItem.GetItem(15);
				trapDefenseBdBuffSelectBdItem.BtnTagTips = new TrapDefenseBtnTagTips();
				val2 = trapDefenseBdBuffSelectBdItem.BtnTagTips.Init(item);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_00e6;
				IL_00e6:
				val.GetResult();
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

	public TrapDefenseBdData ItemData;

	public Action<TrapDefenseBdData> ClickCallBack;

	public LevelSequencePlayer SequenceItem;

	public bool IsUpStage;

	public ETrapDefenseBdBuffQuality Quality = ETrapDefenseBdBuffQuality.Purple;

	public TrapDefenseBtnTagTips BtnTagTips;

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggleSelf));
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
		SequenceItem = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
	}

	public void UpdateDataBase(TrapDefenseBdData data)
	{
		ItemData = data;
		UUITexture texture = GetTexture(3);
		SetTextureByPath(data.Config.IconSmall, texture);
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.ShowTextNew(data.Config.Name);
		}
	}

	public override void Refresh(TrapDefenseBdData data, bool isSelected, int gridIndex)
	{
		UpdateDataBase(data);
		UpdateProgressValue();
		UpdateQualityShow();
		CheckBdActiveNewQuality(isCheckPre: true);
	}

	public void RefreshItem(TrapDefenseBdData data)
	{
		UpdateDataBase(data);
		UpdateProgressValue();
		UpdateQualityShow();
		CheckBdActiveNewQuality();
	}

	public void RefreshCheckProgress(TrapDefenseBdData data)
	{
		UpdateDataBase(data);
		CheckBdActiveNewQuality();
		if (ItemData.PreAddedBuffIsActiveNewQuality(0).Item1)
		{
			int value = ItemData.GetCurrentActiveProgressNum() - 1;
			UpdateProgressValue(value, 1, -1);
		}
		else
		{
			UpdateProgressValue();
		}
		UpdateQualityShow();
	}

	public void UpdateProgressValue(int? curNum = null, int? addNum = null, int? addSum = null)
	{
		UUIText? text = GetText(5);
		int num = curNum ?? ItemData.GetCurrentActiveProgressNum();
		int num2 = addNum ?? ((ItemData.PreAddedBdBuffData != null) ? 1 : 0);
		string text2 = ((num2 > 0) ? $"{num}+{num2}" : $"{num}");
		text.SetText(text2, true);
		int sumProgressForStageMode = ItemData.GetSumProgressForStageMode(addSum.GetValueOrDefault());
		UUIText? text3 = GetText(6);
		if (text3 != null)
		{
			text3.SetText($"/{sumProgressForStageMode}", true);
		}
		float fillAmount = ((sumProgressForStageMode == 0) ? 0f : ((float)num / (float)sumProgressForStageMode));
		UUISprite? sprite = GetSprite(8);
		if (sprite != null)
		{
			sprite.SetFillAmount(fillAmount);
		}
		UUISprite? sprite2 = GetSprite(10);
		if (sprite2 != null)
		{
			sprite2.SetFillAmount(fillAmount);
		}
		float num3 = ((sumProgressForStageMode == 0) ? 0f : ((float)(num + num2) / (float)sumProgressForStageMode));
		UUISprite? sprite3 = GetSprite(7);
		if (sprite3 != null)
		{
			sprite3.SetFillAmount(num3);
		}
		UUISprite? sprite4 = GetSprite(9);
		if (sprite4 != null)
		{
			sprite4.SetFillAmount(num3);
		}
		IsUpStage = num3 == 1f && num2 > 0;
		if (IsUpStage)
		{
			SequenceItem?.PlaySequencePurely("Loop");
		}
		else
		{
			SequenceItem?.StopSequenceByKey("Loop");
		}
	}

	private void UpdateQualityShow()
	{
		(bool, ETrapDefenseBdBuffQuality) tuple = ItemData.PreAddedBuffIsActiveNewQuality();
		bool item = tuple.Item1;
		ETrapDefenseBdBuffQuality item2 = tuple.Item2;
		bool flag = item && IsUpStage;
		Quality = item2;
		switch (item2)
		{
		case ETrapDefenseBdBuffQuality.Gold:
			SetProgressShowStatePurple(show: false);
			SetProgressShowStateGold(show: true, showBg: true);
			break;
		case ETrapDefenseBdBuffQuality.Purple:
			SetProgressShowStateGold(!flag, showBg: false, useColor: true);
			SetProgressShowStatePurple(flag, showBg: true);
			break;
		default:
			SetProgressShowStateGold(show: false);
			SetProgressShowStatePurple(show: true, showBg: false, useColor: true);
			break;
		}
	}

	public void SetProgressShowStatePurple(bool show, bool showBg = false, bool useColor = false)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(8);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(show);
		}
		if (sprite != null)
		{
			bool flag = useColor;
			Nullable val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(flag, ref val);
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(showBg);
		}
		UUISprite? sprite2 = GetSprite(7);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(show);
		}
		UUIItem? item2 = GetItem(11);
		if (item2 != null)
		{
			item2.SetUIActive(show);
		}
	}

	public void SetProgressShowStateGold(bool show, bool showBg = false, bool useColor = false)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(10);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(show);
		}
		if (sprite != null)
		{
			bool flag = useColor;
			Nullable val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(flag, ref val);
		}
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(showBg);
		}
		UUISprite? sprite2 = GetSprite(9);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(show);
		}
		UUIItem? item2 = GetItem(12);
		if (item2 != null)
		{
			item2.SetUIActive(show);
		}
	}

	public UUIExtendToggle GetSelfToggle()
	{
		return GetExtendToggle(0);
	}

	private void OnClickToggleSelf(EToggleState state)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		ClickCallBack?.Invoke(ItemData);
		GetSelfToggle().SetToggleState((EToggleState)0, false, false, false);
	}

	[AsyncStateMachine(typeof(_003CCheckPlayUpStageEffect_003Ed__21))]
	public UniTask CheckPlayUpStageEffect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckPlayUpStageEffect_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckPlayUpStageEffect_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CheckBdActiveNewQuality(bool isCheckPre = false)
	{
		if (isCheckPre && ItemData.PreAddedBdBuffData == null)
		{
			BtnTagTips.SetActive(visibility: false);
			return;
		}
		var (flag, quality) = ItemData.PreAddedBuffIsActiveNewQuality();
		BtnTagTips.SetActive(flag);
		if (flag)
		{
			BtnTagTips.UpdateQuality(quality);
			BtnTagTips.UpdateDescForBuffSelect(quality);
		}
	}
}

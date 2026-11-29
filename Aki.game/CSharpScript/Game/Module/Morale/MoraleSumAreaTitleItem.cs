using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Morale;

public class MoraleSumAreaTitleItem : UiPanelBase
{
	private class EChildType
	{
		public const int ItemSelf = 0;

		public const int SpriteFinish = 1;

		public const int SpriteAreaIndex = 2;

		public const int TextAreaProgress = 3;

		public const int TextAreaName = 4;

		public const int SpriteActive = 5;

		public const int ItemBoxProgressRoot = 6;

		public const int SpritePlayerPos = 7;

		public const int TextBoxProgress = 8;

		public const int ItemBoxCanGetTips = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckPlayHighMonsterKillEffect_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleSumAreaTitleItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleSumAreaTitleItem moraleSumAreaTitleItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00be;
				}
				if (moraleSumAreaTitleItem.AreaData.HighDifficultyFlagSomeNewActive() && moraleSumAreaTitleItem.AreaData.IsAllUiFlagActive())
				{
					moraleSumAreaTitleItem.SetAreaActiveState(active: true);
					moraleSumAreaTitleItem.SetBoxProgressActive(active: true);
					if (moraleSumAreaTitleItem.Sequence != null)
					{
						UniTask val2 = moraleSumAreaTitleItem.Sequence.PlaySequenceAsync("Finish", new CustomPromise<bool>());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckPlayHighMonsterKillEffect_003Ed__9>(ref val, ref this);
							return;
						}
						goto IL_00be;
					}
				}
				goto end_IL_000e;
				IL_00be:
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
	private struct _003CInit_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleSumAreaTitleItem _003C_003E4__this;

		public MoraleAreaData areaData;

		public UUIItem item;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleSumAreaTitleItem moraleSumAreaTitleItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					moraleSumAreaTitleItem.AreaData = areaData;
					UniTask val = moraleSumAreaTitleItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__3>(ref val2, ref this);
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
				moraleSumAreaTitleItem.Sequence = new LevelSequencePlayer(moraleSumAreaTitleItem.RootItem);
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

	public MoraleAreaData AreaData;

	public LevelSequencePlayer? Sequence;

	[AsyncStateMachine(typeof(_003CInit_003Ed__3))]
	public UniTask Init(UUIItem item, MoraleAreaData areaData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj.areaData = areaData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIItem)),
			(7, typeof(UUISprite)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
	}

	protected override void OnBeforeShow()
	{
	}

	public void UpdateData()
	{
		UUIText text = GetText(4);
		LguiUtil.Instance.SetLocalTextNew(text, "Morale_title_4");
		string textStringId = "Morale_title_16";
		int uiActiveFlagNum = AreaData.GetUiActiveFlagNum();
		int uiTotalFlagNum = AreaData.GetUiTotalFlagNum();
		UUIText text2 = GetText(3);
		LguiUtil.Instance.SetLocalTextNew(text2, textStringId, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { uiActiveFlagNum, uiTotalFlagNum }));
		bool areaActiveState = AreaData.IsAllUiFlagActive();
		SetAreaActiveState(areaActiveState);
		bool flag = IsShowBoxProgress();
		SetBoxProgressActive(flag);
		if (flag)
		{
			int allBoxReceivedCount = AreaData.GetAllBoxReceivedCount();
			int allBoxTotalCount = AreaData.GetAllBoxTotalCount();
			string text3 = $"{allBoxReceivedCount}/{allBoxTotalCount}";
			UUIText? text4 = GetText(8);
			if (text4 != null)
			{
				text4.SetText(text3, true);
			}
		}
		bool uIActive = AreaData.IsExistFlagRewardCanGet();
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		bool uIActive2 = AreaData.IsPlayerInArea();
		UUISprite? sprite = GetSprite(7);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(uIActive2);
		}
		CheckHighFlagNewActiveBefore();
	}

	public bool IsShowBoxProgress()
	{
		if (!AreaData.IsExistBox())
		{
			return false;
		}
		return AreaData.HighDifficultyFlagSomeActive();
	}

	[AsyncStateMachine(typeof(_003CCheckPlayHighMonsterKillEffect_003Ed__9))]
	public UniTask CheckPlayHighMonsterKillEffect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckPlayHighMonsterKillEffect_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckPlayHighMonsterKillEffect_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetAreaActiveState(bool active)
	{
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(active);
		}
		UUISprite? sprite2 = GetSprite(5);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(active);
		}
	}

	public void SetBoxProgressActive(bool active)
	{
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(active);
		}
	}

	public void CheckHighFlagNewActiveBefore()
	{
		if (AreaData.HighDifficultyFlagSomeNewActive())
		{
			SetAreaActiveState(active: false);
			SetBoxProgressActive(active: false);
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[]? configParams)
	{
		if (configParams == null || configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "FirstFinishedAreaBox")
		{
			UUIItem item = GetItem(6);
			if (item == null)
			{
				return null;
			}
			return new UUIItem[2] { item, item };
		}
		return null;
	}
}

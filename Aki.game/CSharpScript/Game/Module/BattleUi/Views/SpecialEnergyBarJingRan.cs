using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarJingRan : SpecialEnergyBarBase
{
	private enum EChildType
	{
		PnlStateA,
		BarSlotA,
		PnlStateB,
		BarSlotB,
		PnlFish1,
		PnlFish2,
		PnlFish3,
		AniNsLoop,
		AniNsSingle,
		AniNsFull,
		PnlRot,
		FishBgYin,
		FishBgYang,
		AniNsLoopYang,
		AniNsFullYang,
		AniNsSingleYang,
		PnlDarkYang,
		PnlLightYang,
		PnlDarkYin,
		PnlLightYin,
		AniNsFireYang,
		AniNsFireYin,
		AnimWarning
	}

	public enum EState
	{
		Yin,
		Yang,
		Max
	}

	public enum EFishState
	{
		Empty,
		Half,
		Full
	}

	private class SpecialEnergyBarJingRanFishPanel : UiPanelBase
	{
		private enum EFishChildType
		{
			EmptyYellow,
			EmptyBlue,
			FishHalfYin,
			FishFullYin,
			FishFullYang,
			FishHalfYang
		}

		protected override void OnRegisterComponent()
		{
			int num = 6;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIItem));
			num2++;
			span[num2] = (1, typeof(UUIItem));
			num2++;
			span[num2] = (2, typeof(UUIItem));
			num2++;
			span[num2] = (3, typeof(UUIItem));
			num2++;
			span[num2] = (4, typeof(UUIItem));
			num2++;
			span[num2] = (5, typeof(UUIItem));
			ComponentRegisterInfos = list;
		}

		public void SetFishState(EState roleState, EFishState fishState)
		{
			UUIItem? item = GetItem(0);
			if (item != null)
			{
				item.SetUIActive(roleState == EState.Yang);
			}
			UUIItem? item2 = GetItem(1);
			if (item2 != null)
			{
				item2.SetUIActive(roleState == EState.Yin);
			}
			UUIItem? item3 = GetItem(2);
			if (item3 != null)
			{
				item3.SetUIActive(fishState != EFishState.Empty && roleState == EState.Yin);
			}
			UUIItem? item4 = GetItem(5);
			if (item4 != null)
			{
				item4.SetUIActive(fishState != EFishState.Empty && roleState == EState.Yang);
			}
			UUIItem? item5 = GetItem(3);
			if (item5 != null)
			{
				item5.SetUIActive(fishState == EFishState.Full && roleState == EState.Yin);
			}
			UUIItem? item6 = GetItem(4);
			if (item6 != null)
			{
				item6.SetUIActive(fishState == EFishState.Full && roleState == EState.Yang);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarJingRan _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarJingRan specialEnergyBarJingRan = _003C_003E4__this;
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
						goto IL_014d;
					}
					specialEnergyBarJingRan.BarItemA = new SpecialEnergyBarJingRanSlot();
					specialEnergyBarJingRan.BarItemA.InitData(specialEnergyBarJingRan.RoleData, specialEnergyBarJingRan.YangConfig);
					specialEnergyBarJingRan.BarItemA.ForceHideBottomLine = true;
					val2 = specialEnergyBarJingRan.BarItemA.InitByActorAsync(((UActorComponent)specialEnergyBarJingRan.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__34>(ref val, ref this);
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
				specialEnergyBarJingRan.BarItemB = new SpecialEnergyBarJingRanSlot();
				specialEnergyBarJingRan.BarItemB.InitData(specialEnergyBarJingRan.RoleData, specialEnergyBarJingRan.YinConfig);
				specialEnergyBarJingRan.BarItemB.ForceHideBottomLine = true;
				val2 = specialEnergyBarJingRan.BarItemB.InitByActorAsync(((UActorComponent)specialEnergyBarJingRan.GetItem(3)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__34>(ref val, ref this);
					return;
				}
				goto IL_014d;
				IL_014d:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitFishItem_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarJingRan _003C_003E4__this;

		public int index;

		public UUIItem slotItem;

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
			SpecialEnergyBarJingRan specialEnergyBarJingRan = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = specialEnergyBarJingRan.FishPanelList[index].CreateThenShowByActorAsync(((UActorComponent)slotItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitFishItem_003Ed__35>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarJingRan _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarJingRan specialEnergyBarJingRan = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask> { specialEnergyBarJingRan.InitBarItem() };
					for (int i = 0; i < MAX_FISH_NUM; i++)
					{
						SpecialEnergyBarJingRanFishPanel item = new SpecialEnergyBarJingRanFishPanel();
						specialEnergyBarJingRan.FishPanelList.Add(item);
					}
					list.Add(specialEnergyBarJingRan.InitFishItem(0, specialEnergyBarJingRan.GetItem(4)));
					list.Add(specialEnergyBarJingRan.InitFishItem(1, specialEnergyBarJingRan.GetItem(6)));
					list.Add(specialEnergyBarJingRan.InitFishItem(2, specialEnergyBarJingRan.GetItem(5)));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__33>(ref val2, ref this);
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

	[StaticVariableRuleIgnore]
	private static readonly int YANG_CONFIG_ID = 121201;

	private static readonly int YIN_CONFIG_ID = 121202;

	private static readonly int StateYinTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1JingranMd1001.形态标识.阴"];

	private static readonly int StateYangTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1JingranMd1001.形态标识.阳"];

	private static readonly int StateStrengthTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1JingranMd10011.标识.大招状态"];

	private static readonly EAttributeType FishEnergyAttrId = (EAttributeType)62;

	private static readonly EAttributeType FishEnergyMaxAttrId = (EAttributeType)61;

	private static readonly int MAX_FISH_NUM = 3;

	private static readonly int FISH_ROT_SPEED = 360;

	private SpecialEnergyBarInfo? YangConfig;

	private SpecialEnergyBarInfo? YinConfig;

	private EState CurState = EState.Max;

	private SpecialEnergyBarJingRanSlot? BarItemA;

	private SpecialEnergyBarJingRanSlot? BarItemB;

	private List<SpecialEnergyBarJingRanFishPanel> FishPanelList = new List<SpecialEnergyBarJingRanFishPanel>(MAX_FISH_NUM);

	private FRotator TmpRotation;

	private float CurFishNum;

	private float RemainingRotDegree;

	private bool IsLightState;

	private bool IsFireState;

	private bool IsWaitingSlotAnim;

	private bool IsStateDirty;

	private IActiveBuff? Buff;

	private int BuffHandle;

	private bool IsPlayWarnAnim;

	private bool IsInStrengthState;

	protected override void OnRegisterComponent()
	{
		int num = 23;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUINiagara));
		num2++;
		span[num2] = (8, typeof(UUINiagara));
		num2++;
		span[num2] = (9, typeof(UUINiagara));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUINiagara));
		num2++;
		span[num2] = (14, typeof(UUINiagara));
		num2++;
		span[num2] = (15, typeof(UUINiagara));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnInitData()
	{
		YangConfig = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(YANG_CONFIG_ID);
		YinConfig = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(YIN_CONFIG_ID);
	}

	protected override void AddEvents()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(StateYinTagId, OnStateTagChange);
		ListenForTagAddOrRemoveChanged(StateYangTagId, OnStateTagChange);
		ListenForAttributeChanged(FishEnergyAttrId, OnFishEnergyChanged);
		ListenForAttributeChanged(FishEnergyMaxAttrId, OnFishEnergyChanged);
		ListenForTagAddOrRemoveChanged(StateStrengthTagId, OnStrengthTagChange);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__33))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBarItem_003Ed__34))]
	protected UniTask InitBarItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitFishItem_003Ed__35))]
	protected UniTask InitFishItem(int index, UUIItem slotItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitFishItem_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj.slotItem = slotItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitFishItem_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitTweenAnim(22);
		RefreshState();
		OnBarPercentChanged();
		UUIItem? item = GetItem(16);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(18);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		UpdateBarBgStyle();
		RefreshFireState(isStart: true);
		bool tagExist = TagComponent?.HasTag(StateStrengthTagId) ?? false;
		OnStrengthTagChange(StateStrengthTagId, tagExist);
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		if (IsWaitingSlotAnim || IsStateDirty)
		{
			RefreshState();
		}
		BarItemA?.Tick(delta);
		BarItemB?.Tick(delta);
		TryRotFishPanel(delta);
		if (IsInStrengthState)
		{
			RefreshBuff();
			if (Buff != null)
			{
				PlayWarnAnim(Buff.GetRemainDuration() < Config.ExtraFloatParams[2]);
			}
			else
			{
				PlayWarnAnim(bPlay: false);
			}
		}
		else
		{
			PlayWarnAnim(bPlay: false);
		}
	}

	private void OnStateTagChange(int tagId, bool tagExist)
	{
		IsStateDirty = true;
		BarItemA?.MarkStateChange();
		BarItemB?.MarkStateChange();
	}

	private void OnStrengthTagChange(int tagId, bool tagExist)
	{
		IsInStrengthState = tagExist;
		BarItemA?.SetStrengthState(tagExist);
		BarItemB?.SetStrengthState(tagExist);
	}

	private void OnFishEnergyChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		UpdateFishEnergy();
	}

	protected override void OnAttributeChanged()
	{
		UpdateBarBgStyle();
	}

	protected override void OnMaxAttributeChanged()
	{
		UpdateBarBgStyle();
	}

	private void UpdateBarBgStyle()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		bool flag = AttributeComponent.GetCurrentValue(AttributeId) > 0f;
		if (flag != IsLightState)
		{
			IsLightState = flag;
			UUIItem? item = GetItem(19);
			if (item != null)
			{
				item.SetUIActive(flag);
			}
			UUIItem? item2 = GetItem(17);
			if (item2 != null)
			{
				item2.SetUIActive(flag);
			}
			RefreshFireState();
		}
	}

	private bool IsCurItemPlayingAnim()
	{
		return CurState switch
		{
			EState.Yang => BarItemA?.IsPlayingConsumeAnim() ?? false, 
			EState.Yin => BarItemB?.IsPlayingConsumeAnim() ?? false, 
			_ => false, 
		};
	}

	private void RefreshState()
	{
		if (IsCurItemPlayingAnim())
		{
			IsWaitingSlotAnim = true;
			return;
		}
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(StateYangTagId))
		{
			SetState(EState.Yang);
		}
		else
		{
			SetState(EState.Yin);
		}
		IsStateDirty = false;
		IsWaitingSlotAnim = false;
	}

	private void SetState(EState state)
	{
		if (state != CurState)
		{
			CurState = state;
			UUIItem? item = GetItem(0);
			if (item != null)
			{
				item.SetUIActive(state == EState.Yang);
			}
			UUIItem? item2 = GetItem(2);
			if (item2 != null)
			{
				item2.SetUIActive(state == EState.Yin);
			}
			UUIItem? item3 = GetItem(12);
			if (item3 != null)
			{
				item3.SetUIActive(state == EState.Yang);
			}
			UUIItem? item4 = GetItem(11);
			if (item4 != null)
			{
				item4.SetUIActive(state == EState.Yin);
			}
			UUINiagara? uiNiagara = GetUiNiagara(13);
			if (uiNiagara != null)
			{
				((UUIItem)uiNiagara).SetUIActive(state == EState.Yang);
			}
			UUINiagara? uiNiagara2 = GetUiNiagara(7);
			if (uiNiagara2 != null)
			{
				((UUIItem)uiNiagara2).SetUIActive(state == EState.Yin);
			}
			UpdateFishEnergy();
		}
	}

	private void UpdateFishEnergy()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		float num = AttributeComponent?.GetCurrentValue(FishEnergyAttrId) ?? 0f;
		float num2 = AttributeComponent?.GetCurrentValue(FishEnergyMaxAttrId) ?? 0f;
		if (MathUtils.Instance.IsNearlyEqual((double)num2, 0.0, (double?)null))
		{
			return;
		}
		float num3 = num2 / (float)MAX_FISH_NUM / 2f;
		float num4 = num2 / (float)MAX_FISH_NUM;
		float num5 = num / num4;
		float curFishNum = CurFishNum;
		CurFishNum = num5;
		bool isZeroEnergy = MathUtils.Instance.IsNearlyEqual((double)num, 0.0, (double?)null) || MathUtils.Instance.IsNearlyEqual((double)num2, 0.0, (double?)null);
		bool flag = num2 > 0f && MathUtils.Instance.IsNearlyEqual((double)num2, (double)num, (double?)null);
		bool isNewFish = Math.Floor(num5) > Math.Floor(curFishNum);
		PlayFillFishAnim(isNewFish, isZeroEnergy, flag);
		for (int i = 0; i < MAX_FISH_NUM; i++)
		{
			EFishState fishState = EFishState.Empty;
			if (MathUtils.Instance.IsNearlyEqual((double)num2, 0.0, (double?)null))
			{
				fishState = EFishState.Empty;
			}
			else if (MathUtils.Instance.IsNearlyEqual((double)num, (double)((float)(i * 2 + 1) * num3), (double?)null))
			{
				fishState = EFishState.Half;
			}
			else if (num >= (float)((i + 1) * 2) * num3)
			{
				fishState = EFishState.Full;
			}
			SetFishState(i, fishState);
		}
		UpdateTargetRot(num5, curFishNum);
		BarItemA?.SetKeyEnable(flag);
		BarItemB?.SetKeyEnable(flag);
		RefreshFireState();
	}

	private void RefreshFireState(bool isStart = false)
	{
		bool isLightState = IsLightState;
		if (isLightState != IsFireState || isStart)
		{
			UUIItem? item = GetItem(21);
			if (item != null)
			{
				item.SetUIActive(isLightState);
			}
			UUIItem? item2 = GetItem(20);
			if (item2 != null)
			{
				item2.SetUIActive(isLightState);
			}
			IsFireState = isLightState;
		}
	}

	private void PlayFillFishAnim(bool isNewFish, bool isZeroEnergy, bool isFullEnergy)
	{
		UUINiagara? uiNiagara = GetUiNiagara(8);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive((CurState == EState.Yin) & isNewFish);
		}
		UUINiagara? uiNiagara2 = GetUiNiagara(9);
		if (uiNiagara2 != null)
		{
			((UUIItem)uiNiagara2).SetUIActive((CurState == EState.Yin && !isZeroEnergy) & isFullEnergy);
		}
		UUINiagara? uiNiagara3 = GetUiNiagara(15);
		if (uiNiagara3 != null)
		{
			((UUIItem)uiNiagara3).SetUIActive((CurState == EState.Yang) & isNewFish);
		}
		UUINiagara? uiNiagara4 = GetUiNiagara(14);
		if (uiNiagara4 != null)
		{
			((UUIItem)uiNiagara4).SetUIActive((CurState == EState.Yang && !isZeroEnergy) & isFullEnergy);
		}
	}

	private void UpdateTargetRot(float newFishNum, float oldFishNum)
	{
		if (newFishNum > oldFishNum)
		{
			RemainingRotDegree += (float)((Math.Floor(newFishNum) - Math.Floor(oldFishNum)) * 360.0 / (double)MAX_FISH_NUM);
		}
		else if (MathUtils.Instance.IsNearlyEqual((double)newFishNum, 0.0, (double?)null))
		{
			RemainingRotDegree = 0f;
			TmpRotation.Yaw = 0f;
			GetItem(10).SetUIRelativeRotation(ref TmpRotation);
		}
	}

	private void SetFishState(int fishIndex, EFishState fishState)
	{
		if (fishIndex >= 0 && fishIndex < MAX_FISH_NUM)
		{
			FishPanelList[fishIndex].SetFishState(CurState, fishState);
		}
	}

	private void TryRotFishPanel(float delta)
	{
		if (!(RemainingRotDegree <= 0f))
		{
			float num = delta / (float)TimeUtil.Instance.InverseMillisecond * (float)FISH_ROT_SPEED;
			if (num > RemainingRotDegree)
			{
				num = RemainingRotDegree;
			}
			TmpRotation.Yaw = (TmpRotation.Yaw - num) % 360f;
			RemainingRotDegree -= num;
			GetItem(10).SetUIRelativeRotation(ref TmpRotation);
		}
	}

	private void RefreshBuff()
	{
		if (Buff != null && BuffComponent?.GetBuffByHandle(BuffHandle) != null)
		{
			return;
		}
		SpecialEnergyBarInfo? config = Config;
		if (config != null)
		{
			_ = config.BuffId;
			if (true && Config.BuffId != 0L)
			{
				Buff = BuffComponent?.GetBuffById(Config.BuffId);
				BuffHandle = Buff?.Handle ?? 0;
				return;
			}
		}
		Buff = null;
		BuffHandle = 0;
	}

	private void PlayWarnAnim(bool bPlay)
	{
		if (IsPlayWarnAnim != bPlay)
		{
			IsPlayWarnAnim = bPlay;
			if (bPlay)
			{
				PlayTweenAnim(22);
				return;
			}
			StopTweenAnim(22);
			GetItem(0).SetAlpha(1f);
			GetItem(2).SetAlpha(1f);
			GetItem(1).SetAlpha(1f);
			GetItem(3).SetAlpha(1f);
		}
	}

	protected override void ClearAllTweenAnim()
	{
		StopTweenAnim(22);
		base.ClearAllTweenAnim();
	}

	static SpecialEnergyBarJingRan()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
	}
}

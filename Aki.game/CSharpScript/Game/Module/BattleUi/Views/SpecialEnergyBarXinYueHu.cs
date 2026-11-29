using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarXinYueHu : SpecialEnergyBarBase
{
	private enum EChildType
	{
		SlotNodeItem,
		SlotBarItemNormal,
		DecorItem1,
		DecorItem2,
		DecorItem3,
		DecorItem4,
		SubNodeItem,
		PillarItem,
		SubBarSprite,
		KeyContainerItem,
		SlotBarItemMorph,
		AniStateAToB,
		AniStateBToA,
		FireItem,
		FullEffectItem1,
		FullEffectItem2,
		StarLeftItem,
		StarRightItem,
		AniWarning,
		NiaFullEffect
	}

	private enum EState
	{
		Normal,
		Morph,
		Sub
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarXinYueHu _003C_003E4__this;

		private SpecialEnergyBarXinYueHuStar _003CstarLeft_003E5__2;

		private SpecialEnergyBarXinYueHuStar _003CstarRight_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0340: Unknown result type (might be due to invalid IL or missing references)
			//IL_0345: Unknown result type (might be due to invalid IL or missing references)
			//IL_034c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			//IL_030d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0310: Unknown result type (might be due to invalid IL or missing references)
			//IL_0315: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0329: Unknown result type (might be due to invalid IL or missing references)
			//IL_032a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarXinYueHu specialEnergyBarXinYueHu = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					specialEnergyBarXinYueHu.BarItemNormal = new SpecialEnergyBarXinYueHuSlot();
					specialEnergyBarXinYueHu.BarItemNormal.InitData(specialEnergyBarXinYueHu.RoleData, specialEnergyBarXinYueHu.NormalConfig);
					specialEnergyBarXinYueHu.BarItemNormal.ForceHideBottomLine = true;
					specialEnergyBarXinYueHu.BarItemNormal.ForceEffectBasePercent = 0.3902439f;
					specialEnergyBarXinYueHu.BarItemNormal.PercentCallback = specialEnergyBarXinYueHu.OnPercentCallback;
					specialEnergyBarXinYueHu.BarItemNormal.Index = 0;
					val2 = specialEnergyBarXinYueHu.BarItemNormal.InitByActorAsync(((UActorComponent)specialEnergyBarXinYueHu.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__33>(ref val, ref this);
						return;
					}
					goto IL_00f2;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f2;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c4;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0241;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02cf;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_02cf:
					val.GetResult();
					specialEnergyBarXinYueHu.StarList.Add(_003CstarRight_003E5__3);
					specialEnergyBarXinYueHu.Pillar = new SpecialEnergyBarXinYueHuPillar();
					val2 = specialEnergyBarXinYueHu.Pillar.InitAsync(8, specialEnergyBarXinYueHu.GetItem(7), specialEnergyBarXinYueHu.GetUiNiagara(19));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__33>(ref val, ref this);
						return;
					}
					break;
					IL_00f2:
					val.GetResult();
					specialEnergyBarXinYueHu.BarItemMorph = new SpecialEnergyBarXinYueHuSlot();
					specialEnergyBarXinYueHu.BarItemMorph.InitData(specialEnergyBarXinYueHu.RoleData, specialEnergyBarXinYueHu.MorphConfig);
					specialEnergyBarXinYueHu.BarItemMorph.ForceHideBottomLine = true;
					specialEnergyBarXinYueHu.BarItemMorph.ForceEffectBasePercent = 0.3902439f;
					specialEnergyBarXinYueHu.BarItemMorph.PercentCallback = specialEnergyBarXinYueHu.OnPercentCallback;
					specialEnergyBarXinYueHu.BarItemMorph.Index = 1;
					val2 = specialEnergyBarXinYueHu.BarItemMorph.InitByActorAsync(((UActorComponent)specialEnergyBarXinYueHu.GetItem(10)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__33>(ref val, ref this);
						return;
					}
					goto IL_01c4;
					IL_0241:
					val.GetResult();
					specialEnergyBarXinYueHu.StarList.Add(_003CstarLeft_003E5__2);
					_003CstarRight_003E5__3 = new SpecialEnergyBarXinYueHuStar();
					val2 = _003CstarRight_003E5__3.CreateThenShowByActorAsync(((UActorComponent)specialEnergyBarXinYueHu.GetItem(17)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__33>(ref val, ref this);
						return;
					}
					goto IL_02cf;
					IL_01c4:
					val.GetResult();
					_003CstarLeft_003E5__2 = new SpecialEnergyBarXinYueHuStar();
					val2 = _003CstarLeft_003E5__2.CreateThenShowByActorAsync(((UActorComponent)specialEnergyBarXinYueHu.GetItem(16)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__33>(ref val, ref this);
						return;
					}
					goto IL_0241;
				}
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CstarLeft_003E5__2 = null;
				_003CstarRight_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CstarLeft_003E5__2 = null;
			_003CstarRight_003E5__3 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarXinYueHu _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarXinYueHu specialEnergyBarXinYueHu = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						specialEnergyBarXinYueHu.InitBarItem(),
						specialEnergyBarXinYueHu.InitKeyItem(specialEnergyBarXinYueHu.GetItem(9))
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__32>(ref val2, ref this);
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

	private const int NORMAL_CONFIG_ID = 131101;

	private const int MORPH_CONFIG_ID = 131102;

	private static readonly int MorphUnlockId = GameplayTagDefine.EGameplayTagId["角色.R2T1XinMd10011.状态标记.一阶段大招可用"];

	private static readonly int MorphTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1XinMd10011.状态标记.岁主形态"];

	private static readonly int SecondMorphUnlockId = GameplayTagDefine.EGameplayTagId["角色.R2T1XinMd10011.状态标记.二阶段大招可用"];

	private static readonly int SubTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1XinMd10011.状态标记.岁主强化状态"];

	private static readonly int StarTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1XinMd10011.状态标记.大招期间"];

	private SpecialEnergyBarInfo? MorphConfig;

	private SpecialEnergyBarInfo? NormalConfig;

	private SpecialEnergyBarXinYueHuSlot? BarItemNormal;

	private SpecialEnergyBarXinYueHuSlot? BarItemMorph;

	private EState CurState;

	private IActiveBuff? SubBuff;

	private int SubBuffHandle;

	private IActiveBuff? StarBuff;

	private int StarBuffHandle;

	private bool HasMorphUnlockTag;

	private bool HasMorphTag;

	private bool HasSecondMorphUnlockTag;

	private bool HasSubTag;

	private bool HasStarTag;

	private float SubBuffPercent = -1f;

	private readonly bool[] FullStateList = new bool[2];

	private List<UUIItem> DecorItemList = new List<UUIItem>();

	private bool IsPlayWarnAnim;

	private int CurDecorIndex = -1;

	private readonly List<SpecialEnergyBarXinYueHuStar> StarList = new List<SpecialEnergyBarXinYueHuStar>();

	private SpecialEnergyBarXinYueHuPillar? Pillar;

	protected override void OnRegisterComponent()
	{
		int num = 20;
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
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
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
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUINiagara));
		ComponentRegisterInfos = list;
	}

	protected override void OnInitData()
	{
		MorphConfig = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(131102);
		NormalConfig = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(131101);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__32))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBarItem_003Ed__33))]
	protected UniTask InitBarItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitTweenAnim(11);
		InitTweenAnim(12);
		InitTweenAnim(18);
		for (int i = 2; i <= 5; i++)
		{
			DecorItemList.Add(GetItem(i));
		}
		foreach (UUIItem decorItem in DecorItemList)
		{
			decorItem.SetUIActive(false);
		}
		HasMorphUnlockTag = TagComponent?.HasTag(MorphUnlockId) ?? false;
		HasMorphTag = TagComponent?.HasTag(MorphTagId) ?? false;
		HasSecondMorphUnlockTag = TagComponent?.HasTag(SecondMorphUnlockId) ?? false;
		HasSubTag = TagComponent?.HasTag(SubTagId) ?? false;
		HasStarTag = TagComponent?.HasTag(StarTagId) ?? false;
		RefreshState(isStart: true);
		OnBarPercentChanged();
		RefreshSubBarPercent(isStart: true);
		InitEffectItem();
		RefreshKeyEnable(isStart: true);
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(MorphUnlockId, OnMorphUnlockTagChange);
		ListenForTagAddOrRemoveChanged(MorphTagId, OnMorphTagChange);
		ListenForTagAddOrRemoveChanged(SecondMorphUnlockId, OnSecondMorphUnlockTagChange);
		ListenForTagAddOrRemoveChanged(SubTagId, OnSubTagChange);
		ListenForTagAddOrRemoveChanged(StarTagId, OnStarTagChange);
	}

	protected override void ClearAllTweenAnim()
	{
		StopTweenAnim(18);
		base.ClearAllTweenAnim();
	}

	protected override void OnBeforeDestroy()
	{
		Pillar?.Destroy();
		Pillar = null;
		base.OnBeforeDestroy();
	}

	private void InitEffectItem()
	{
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(HasMorphUnlockTag);
		}
		UUIItem? item2 = GetItem(15);
		if (item2 != null)
		{
			item2.SetUIActive(FullStateList[1]);
		}
	}

	protected override void OnKeyEnableChanged()
	{
		RefreshKeyEnable();
	}

	private void RefreshKeyEnable(bool isStart = false)
	{
		bool keyEnable = GetKeyEnable();
		KeyItem?.RefreshKeyEnable(keyEnable, isStart);
	}

	protected override void OnBarPercentChanged()
	{
		if (CurState == EState.Sub)
		{
			Pillar?.OnBarPercentChanged(PercentMachine.GetTargetPercent());
		}
	}

	private void OnMorphUnlockTagChange(int tagId, bool tagExist)
	{
		HasMorphUnlockTag = tagExist;
		RefreshDecorItem();
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(HasMorphUnlockTag);
		}
	}

	private void OnMorphTagChange(int tagId, bool tagExist)
	{
		HasMorphTag = tagExist;
		RefreshState();
	}

	private void OnSecondMorphUnlockTagChange(int tagId, bool tagExist)
	{
		HasSecondMorphUnlockTag = tagExist;
		RefreshState();
	}

	private void OnSubTagChange(int tagId, bool tagExist)
	{
		HasSubTag = tagExist;
		RefreshState();
	}

	private void OnStarTagChange(int tagId, bool tagExist)
	{
		HasStarTag = tagExist;
	}

	private void RefreshSubBarPercent(bool isStart = false)
	{
		float num = 0f;
		if (CurState == EState.Sub)
		{
			if (SubBuff == null || BuffComponent?.GetBuffByHandle(SubBuffHandle) == null)
			{
				RefreshSubBuff();
			}
			if (SubBuff != null)
			{
				num = SubBuff.GetRemainDuration() / SubBuff.Duration;
			}
		}
		if (num != SubBuffPercent || isStart)
		{
			SubBuffPercent = num;
			UUISprite? sprite = GetSprite(8);
			if (sprite != null)
			{
				sprite.SetFillAmount(num);
			}
		}
	}

	private void TickStarBar(float delta)
	{
		if (!HasStarTag)
		{
			foreach (SpecialEnergyBarXinYueHuStar star in StarList)
			{
				star.SetStarNum(0);
			}
		}
		else
		{
			if (StarBuff == null || BuffComponent?.GetBuffByHandle(StarBuffHandle) == null)
			{
				RefreshStarBuff();
			}
			if (StarBuff != null)
			{
				float num = MathF.Ceiling(StarBuff.GetRemainDuration() / StarBuff.Duration * 6f);
				foreach (SpecialEnergyBarXinYueHuStar star2 in StarList)
				{
					star2.SetStarNum((int)num);
				}
			}
			else
			{
				foreach (SpecialEnergyBarXinYueHuStar star3 in StarList)
				{
					star3.SetStarNum(0);
				}
			}
		}
		foreach (SpecialEnergyBarXinYueHuStar star4 in StarList)
		{
			star4.Tick(delta);
		}
	}

	private void RefreshDecorItem(bool isStart = false)
	{
		if (DecorItemList.Count <= 0)
		{
			return;
		}
		if (CurState == EState.Normal)
		{
			if (HasMorphUnlockTag || FullStateList[0])
			{
				SetDecorItemType(1, isStart);
			}
			else
			{
				SetDecorItemType(0, isStart);
			}
		}
		else if (CurState == EState.Morph)
		{
			if (HasSecondMorphUnlockTag)
			{
				SetDecorItemType(3, isStart);
			}
			else
			{
				SetDecorItemType(2, isStart);
			}
		}
	}

	private void SetDecorItemType(int index, bool isStart = false)
	{
		if (CurDecorIndex != index || isStart)
		{
			if (CurDecorIndex >= 0)
			{
				DecorItemList[CurDecorIndex].SetUIActive(false);
			}
			CurDecorIndex = index;
			DecorItemList[CurDecorIndex].SetUIActive(true);
		}
	}

	private void RefreshState(bool isStart = false)
	{
		if (HasSubTag)
		{
			SetState(EState.Sub, isStart);
		}
		else if (HasMorphTag)
		{
			SetState(EState.Morph, isStart);
		}
		else
		{
			SetState(EState.Normal, isStart);
		}
	}

	private void SetState(EState state, bool isStart = false)
	{
		if (state == CurState && !isStart)
		{
			return;
		}
		EState curState = CurState;
		CurState = state;
		GetItem(0).SetUIActive(CurState == EState.Normal || CurState == EState.Morph);
		GetItem(6).SetUIActive(CurState == EState.Sub);
		BarItemNormal.SetVisible(CurState == EState.Normal, 2);
		BarItemMorph.SetVisible(CurState == EState.Morph, 2);
		if (!isStart)
		{
			if (CurState == EState.Sub && curState != EState.Sub)
			{
				StopTweenAnim(12);
				PlayTweenAnim(11);
			}
			else if (CurState != EState.Sub && curState == EState.Sub)
			{
				StopTweenAnim(11);
				PlayTweenAnim(12);
			}
		}
		if (CurState == EState.Sub)
		{
			Pillar?.InitByBarPercent(PercentMachine.GetTargetPercent());
		}
		RefreshDecorItem(isStart);
	}

	private void OnPercentCallback(int index, float percent)
	{
		FullStateList[index] = percent >= 1f;
		RefreshDecorItem();
		if (index == 1)
		{
			UUIItem? item = GetItem(15);
			if (item != null)
			{
				item.SetUIActive(FullStateList[1]);
			}
		}
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarItemNormal?.Tick(delta);
		BarItemMorph?.Tick(delta);
		RefreshSubBarPercent();
		TickStarBar(delta);
		RefreshWarnAnim();
	}

	private void RefreshSubBuff()
	{
		if (Config.BuffId != 0L)
		{
			SubBuff = BuffComponent?.GetBuffById(Config.BuffId);
			SubBuffHandle = SubBuff?.Handle ?? 0;
		}
		else
		{
			SubBuff = null;
			SubBuffHandle = 0;
		}
	}

	private void RefreshStarBuff()
	{
		if (MorphConfig.BuffId != 0L)
		{
			StarBuff = BuffComponent?.GetBuffById(MorphConfig.BuffId);
			StarBuffHandle = StarBuff?.Handle ?? 0;
		}
		else
		{
			StarBuff = null;
			StarBuffHandle = 0;
		}
	}

	private void RefreshWarnAnim()
	{
		if (CurState == EState.Normal)
		{
			PlayWarnAnim(bPlay: false);
		}
		else if (CurState == EState.Morph)
		{
			float num = StarBuff?.GetRemainDuration() ?? 0f;
			float num2 = 0f;
			if (num > 0f)
			{
				num2 = MathF.Ceiling(num / StarBuff.Duration * 6f);
			}
			PlayWarnAnim(num > 0f && num < MorphConfig.ExtraFloatParams[0] && num2 <= 1f);
		}
		else if (CurState == EState.Sub)
		{
			float num3 = SubBuff?.GetRemainDuration() ?? 0f;
			PlayWarnAnim(num3 > 0f && num3 < Config.ExtraFloatParams[0]);
		}
	}

	private void PlayWarnAnim(bool bPlay)
	{
		if (IsPlayWarnAnim == bPlay)
		{
			return;
		}
		IsPlayWarnAnim = bPlay;
		if (bPlay)
		{
			PlayTweenAnim(18);
			return;
		}
		StopTweenAnim(18);
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetAlpha(1f);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetAlpha(1f);
		}
	}
}

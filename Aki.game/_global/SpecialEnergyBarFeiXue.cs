using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SpecialEnergyBarFeiXue : SpecialEnergyBarBase
{
	private enum EChildType
	{
		NormalItem,
		NormalBgItem,
		NormalFullBgItem,
		NormalSlotBarItem,
		MorphItem,
		MorphDotItem,
		MorphBgItemEmpty,
		MorphBgItemStack1,
		MorphBgItemStack2,
		MorphBgItemStack3,
		MorphBarSprite,
		MorphPetalItem,
		MorphStampItemContainer,
		MorphStampItem1,
		MorphStampItem2,
		MorphStampItem3,
		MorphPingItem,
		MorphRotaItem,
		KeyItem,
		KeyItemExtra,
		TexPattern,
		AnimArrowGlow,
		AnimArrowRes,
		AnimSwordA,
		AnimSwordB,
		AnimSwordC,
		AnimSwordN,
		AnimPdGlow,
		AnimPdNum
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarFeiXue _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarFeiXue specialEnergyBarFeiXue = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarFeiXue.BarItemNormal = new SpecialEnergyBarFeiXueSlot();
					specialEnergyBarFeiXue.BarItemNormal.InitData(specialEnergyBarFeiXue.RoleData, specialEnergyBarFeiXue.NormalConfig);
					specialEnergyBarFeiXue.BarItemNormal.FullStateChangedCallback = specialEnergyBarFeiXue.OnNormalFullStateChanged;
					specialEnergyBarFeiXue.BarItemNormal.ForceHideBottomLine = true;
					specialEnergyBarFeiXue.BarItemNormal.ForceEffectBasePercent = 0.27f;
					UniTask val = specialEnergyBarFeiXue.BarItemNormal.InitByActorAsync(((UActorComponent)specialEnergyBarFeiXue.GetItem(3)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__24>(ref val2, ref this);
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
	private struct _003CInitKeyItemExtra_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarFeiXue _003C_003E4__this;

		public UUIItem keyItemContainer;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarFeiXue specialEnergyBarFeiXue = _003C_003E4__this;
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
				if (!Info.Instance.IsInTouch() && specialEnergyBarFeiXue.MorphConfig.KeyInfoList.Count > 0)
				{
					specialEnergyBarFeiXue.ExtraKeyItem = new SpecialEnergyBarKeyItem();
					specialEnergyBarFeiXue.ExtraKeyItem.SetConfig(specialEnergyBarFeiXue.MorphConfig);
					UniTask val2 = specialEnergyBarFeiXue.ExtraKeyItem.CreateThenShowByResourceIdAsync("UiItem_EnergyBarHotKey", keyItemContainer);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitKeyItemExtra_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_00be;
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
	private struct _003COnBeforeStartAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarFeiXue _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarFeiXue specialEnergyBarFeiXue = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>
					{
						specialEnergyBarFeiXue.InitBarItem(),
						specialEnergyBarFeiXue.InitKeyItem(specialEnergyBarFeiXue.GetItem(18)),
						specialEnergyBarFeiXue.InitKeyItemExtra(specialEnergyBarFeiXue.GetItem(19))
					};
					for (int i = 0; i < 3; i++)
					{
						SpecialEnergyBarFeiXueStampItem specialEnergyBarFeiXueStampItem = new SpecialEnergyBarFeiXueStampItem();
						specialEnergyBarFeiXue.StampItemList.Add(specialEnergyBarFeiXueStampItem);
						list.Add(specialEnergyBarFeiXueStampItem.CreateThenShowByActorAsync(((UActorComponent)specialEnergyBarFeiXue.GetItem(13 + i)).GetOwner()));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__23>(ref val2, ref this);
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

	private const int NormalConfigId = 110802;

	private const int MorphConfigId = 110803;

	private static readonly int MorphTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.状态标识.神刀解放"];

	[StaticVariableRuleIgnore]
	private static readonly int[] SwordTagIds = new int[3]
	{
		GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.特殊机制.1层印记"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.特殊机制.2层印记"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.特殊机制.3层印记"]
	};

	private static readonly int StampTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.特殊机制.居合叠层"];

	[StaticVariableRuleIgnore]
	private static readonly EChildType[] SwordAnimList = new EChildType[4]
	{
		EChildType.AnimSwordN,
		EChildType.AnimSwordA,
		EChildType.AnimSwordB,
		EChildType.AnimSwordC
	};

	private SpecialEnergyBarInfo? NormalConfig;

	private SpecialEnergyBarInfo? MorphConfig;

	private SpecialEnergyBarFeiXueSlot? BarItemNormal;

	private SpecialEnergyBarKeyItem? ExtraKeyItem;

	private bool IsMorph;

	private int SwordTagLevel;

	private bool IsMaxSwordTagLevel;

	private int LastSwordTagAnim = -1;

	private int NormalStampTagCount;

	private int LastNormalStampCount;

	private int TotalStampTagCount;

	private readonly List<SpecialEnergyBarFeiXueStampItem> StampItemList = new List<SpecialEnergyBarFeiXueStampItem>();

	private readonly FName NameFlntensity = FNameUtil.GetDynamicFName("Flntensity").Value;

	private bool StampStateDirty;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUISprite)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIItem)),
			(20, typeof(UUITexture)),
			(21, typeof(UUIItem)),
			(22, typeof(UUIItem)),
			(23, typeof(UUIItem)),
			(24, typeof(UUIItem)),
			(25, typeof(UUIItem)),
			(26, typeof(UUIItem)),
			(27, typeof(UUIItem)),
			(28, typeof(UUIItem))
		};
	}

	protected override void OnInitData()
	{
		NormalConfig = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(110802);
		MorphConfig = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(110803);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__23))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBarItem_003Ed__24))]
	protected UniTask InitBarItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitKeyItemExtra_003Ed__25))]
	protected UniTask InitKeyItemExtra(UUIItem keyItemContainer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitKeyItemExtra_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.keyItemContainer = keyItemContainer;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitKeyItemExtra_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitTweenAnim(21);
		InitTweenAnim(22);
		InitTweenAnim(23);
		InitTweenAnim(24);
		InitTweenAnim(25);
		InitTweenAnim(26);
		InitTweenAnim(27);
		InitTweenAnim(28);
		if (TagComponent != null)
		{
			IsMorph = TagComponent.HasTag(MorphTagId);
			SwordTagLevel = 0;
			for (int num = SwordTagIds.Length - 1; num >= 0; num--)
			{
				if (TagComponent.HasTag(SwordTagIds[num]))
				{
					SwordTagLevel = num + 1;
					break;
				}
			}
			NormalStampTagCount = TagComponent.GetTagCount(StampTagId);
		}
		else
		{
			IsMorph = false;
			SwordTagLevel = 0;
			NormalStampTagCount = 0;
		}
		RefreshMorphState(isStart: true);
		RefreshSwordState(-1, isStart: true);
		RefreshBarPercent(isStart: true);
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(MorphTagId, OnMorphTagChange);
		int[] swordTagIds = SwordTagIds;
		foreach (int tagId in swordTagIds)
		{
			ListenForTagAddOrRemoveChanged(tagId, OnSwordTagChange);
		}
		ListenForTagCountChanged(StampTagId, OnStampTagCountChange);
	}

	private void OnNormalFullStateChanged(bool isFull)
	{
		if (isFull)
		{
			StopTweenAnim(22);
			PlayTweenAnim(21);
		}
		else
		{
			StopTweenAnim(21);
			PlayTweenAnim(22);
		}
	}

	private void OnMorphTagChange(int tagId, bool tagExist)
	{
		if (IsMorph != tagExist)
		{
			IsMorph = tagExist;
			RefreshMorphState();
		}
	}

	private void OnSwordTagChange(int tagId, bool tagExist)
	{
		int num = 0;
		for (int num2 = SwordTagIds.Length - 1; num2 >= 0; num2--)
		{
			if (TagComponent.HasTag(SwordTagIds[num2]))
			{
				num = num2 + 1;
				break;
			}
		}
		if (num != SwordTagLevel)
		{
			int swordTagLevel = SwordTagLevel;
			SwordTagLevel = num;
			RefreshSwordState(swordTagLevel);
		}
	}

	private void OnStampTagCountChange(int count, int tagId, int exactTagId, int oldCount)
	{
		if (NormalStampTagCount != count)
		{
			NormalStampTagCount = count;
			StampStateDirty = true;
		}
	}

	protected override void OnBarPercentChanged()
	{
		RefreshBarPercent();
	}

	private void RefreshBarPercent(bool isStart = false)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		float curPercent = PercentMachine.GetCurPercent();
		GetSprite(10).SetFillAmount(curPercent);
		float num = -8.85f + 17.7f * curPercent;
		UUIItem? item = GetItem(17);
		FRotator val = new FRotator(0f, num, 0f);
		item.SetUIRelativeRotation(ref val);
		item.SetUIActive(curPercent > 0f && curPercent < 1f);
		int num2 = (int)Math.Floor(curPercent * 3f);
		if ((TotalStampTagCount != num2) | isStart)
		{
			TotalStampTagCount = num2;
			StampStateDirty = true;
		}
		RefreshKeyEnable(isStart);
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

	private void RefreshMorphState(bool isStart = false)
	{
		GetItem(0).SetUIActive(!IsMorph);
		GetItem(4).SetUIActive(IsMorph);
	}

	private void RefreshSwordState(int lastSwordTagLevel, bool isStart = false)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		bool flag = SwordTagLevel >= 3;
		if ((IsMaxSwordTagLevel != flag) | isStart)
		{
			IsMaxSwordTagLevel = flag;
			GetItem(18).SetUIActive(!flag);
			GetItem(19).SetUIActive(flag);
			if (flag)
			{
				((UUIBatchGeometryRenderable)GetTexture(20)).SetCustomMaterialScalarParameter(NameFlntensity, 0.3f);
				GetItem(5).SetUIActive(true);
				StopTweenAnim(28);
				PlayTweenAnim(27);
			}
			else
			{
				((UUIBatchGeometryRenderable)GetTexture(20)).SetCustomMaterialScalarParameter(NameFlntensity, 0f);
				if (isStart)
				{
					GetItem(5).SetUIActive(false);
				}
				StopTweenAnim(27);
				PlayTweenAnim(28);
			}
		}
		if (LastSwordTagAnim >= 0)
		{
			StopTweenAnim(LastSwordTagAnim);
		}
		if (isStart)
		{
			GetItem(7).SetUIActive(SwordTagLevel == 1);
			GetItem(8).SetUIActive(SwordTagLevel == 2);
			GetItem(9).SetUIActive(SwordTagLevel == 3);
			GetItem(11).SetUIActive(SwordTagLevel == 3);
		}
		else
		{
			GetItem(7).SetUIActive(SwordTagLevel == 1 || SwordTagLevel == 2);
			GetItem(8).SetUIActive(SwordTagLevel == 2 || SwordTagLevel == 3);
			GetItem(9).SetUIActive(SwordTagLevel == 3 || SwordTagLevel == 0);
			GetItem(11).SetUIActive(SwordTagLevel == 3 || SwordTagLevel == 0);
		}
		LastSwordTagAnim = (int)SwordAnimList[SwordTagLevel];
		if (LastSwordTagAnim >= 0)
		{
			PlayTweenAnim(LastSwordTagAnim);
		}
	}

	private void RefreshStampState()
	{
		int num = Math.Max(0, TotalStampTagCount - NormalStampTagCount);
		int num2 = TotalStampTagCount - num;
		for (int i = 0; i < num; i++)
		{
			StampItemList[i].SetState(1, isMoveIn: false);
		}
		for (int j = num; j < TotalStampTagCount; j++)
		{
			StampItemList[j].SetState(2, LastNormalStampCount == num2);
		}
		for (int k = TotalStampTagCount; k < StampItemList.Count; k++)
		{
			StampItemList[k].SetState(0, isMoveIn: false);
		}
		LastNormalStampCount = num2;
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarItemNormal?.Tick(delta);
		if (StampStateDirty)
		{
			RefreshStampState();
			StampStateDirty = false;
		}
	}

	public SpecialEnergyBarFeiXue()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
	}
}

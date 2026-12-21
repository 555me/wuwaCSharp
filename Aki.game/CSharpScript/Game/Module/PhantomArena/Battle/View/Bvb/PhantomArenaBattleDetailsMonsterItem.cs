using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Bvb;

public class PhantomArenaBattleDetailsMonsterItem : GridProxyAbstract<long>
{
	private class EMonsterItem
	{
		public const int Button = 0;

		public const int Icon = 1;

		public const int CostNum = 2;

		public const int OwnBar = 3;

		public const int OpponentBar = 4;

		public const int AttackTexBg = 5;

		public const int NormalTexBg = 6;

		public const int TxtSkill = 7;

		public const int NiagaraPoint = 8;

		public const int PanelHit = 9;

		public const int TxtHitNum = 10;

		public const int DamageBar = 11;
	}

	private const int FACTOR_INTERVAL = 600;

	protected PhantomArenaBattleDetailsViewProxy Proxy;

	protected BaseAttributeComponent AttributeComp;

	protected long EntityId;

	protected bool HasTickInit;

	protected List<int> BeforeBattleFactor = new List<int>();

	protected HashSet<int> HadPlayFactor = new HashSet<int>();

	protected double CurShowTime;

	protected int CurPlayingIndex = -1;

	protected LevelSequencePlayer SequencePlayer;

	public bool IsOwn;

	protected ULTweener TweenerX;

	protected ULTweener TweenerZ;

	protected FLTweenFloatSetterDynamic DelegateX;

	protected FLTweenFloatSetterDynamic DelegateZ;

	protected int DamageCount;

	protected HpBufferStateMachine HpMachine = new HpBufferStateMachine();

	protected int OldLife;

	protected int MaxLife;

	protected int LastLife;

	protected bool AnimPlayed;

	public Action<long> OnClickCb;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUINiagara)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIText)),
			(11, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClick)) };
	}

	protected override void OnStart()
	{
		RefreshBarActive();
		DelegateX = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(TweenCallX));
		DelegateZ = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(TweenerCallZ));
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIText? text = GetText(10);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUINiagara? uiNiagara = GetUiNiagara(8);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(false);
		}
		SequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		ClearAttributeComp();
		if (TweenerX != null)
		{
			TweenerX = null;
		}
		if (TweenerZ != null)
		{
			TweenerZ = null;
		}
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(TweenCallX));
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(TweenerCallZ));
	}

	private void OnClick()
	{
		OnClickCb?.Invoke(EntityId);
	}

	private void AttributeRefreshLifeBar(EAttributeType type, float cur, float max)
	{
		RefreshLifeBar();
	}

	private void RefreshLifeBar()
	{
		int num = ((AttributeComp != null) ? ((int)AttributeComp.GetCurrentValue((EAttributeType)3)) : 0);
		int num2 = ((AttributeComp != null) ? ((int)AttributeComp.GetCurrentValue((EAttributeType)2)) : MaxLife);
		if (num2 != 0)
		{
			MaxLife = num2;
		}
		float num3 = (float)num / (float)num2;
		if (OldLife <= num)
		{
			GetSprite(11).SetFillAmount(num3);
			HpMachine.Reset();
		}
		else
		{
			HpMachine.GetHit(num3, (float)OldLife / (float)num2);
		}
		OldLife = num;
		GetSprite(4).SetFillAmount(num3);
		GetSprite(3).SetFillAmount(num3);
		if (OldLife == 0)
		{
			UUIItem? item = GetItem(9);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			SequencePlayer?.PlayLevelSequenceByName(EPhantomBattleHeadAnim.Kill.ToString());
		}
	}

	private void RefreshCostNum(int settlePoint)
	{
		DamageCount = settlePoint;
		GetText(2).SetText(settlePoint.ToString(), true);
	}

	private void RefreshIcon(long entityId)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		PhantomCardData cardDataByEntityId = PhantomArenaBattleModel.Instance.BattleData.GetCardDataByEntityId(entityId);
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(cardDataByEntityId.ConfigId);
		SetTextureByPath(phantomBattleCardConfig.BvbIcon, GetTexture(1));
	}

	private void RefreshBarActive()
	{
		((UUIItem)GetSprite(3)).SetUIActive(IsOwn);
		((UUIItem)GetSprite(4)).SetUIActive(!IsOwn);
	}

	private void RefreshFactor(int cardId, List<int> extraFactors)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		EPhantomBattleHeadAnim ePhantomBattleHeadAnim = (IsOwn ? EPhantomBattleHeadAnim.FactorMeShow : EPhantomBattleHeadAnim.FactorOtherShow);
		if (HasTickInit)
		{
			CurPlayingIndex = -1;
			BeforeBattleFactor.Clear();
			HadPlayFactor.Clear();
			LevelSequencePlayer sequencePlayer = SequencePlayer;
			if (sequencePlayer != null && sequencePlayer.IsPlayingSequence(ePhantomBattleHeadAnim.ToString()))
			{
				SequencePlayer?.StopPlayingSequence();
			}
			return;
		}
		BeforeBattleFactor.Clear();
		foreach (int extraFactor in extraFactors)
		{
			PhantomBattleFactor phantomBattleFactorConfig = PhantomArenaConfig.Instance.GetPhantomBattleFactorConfig(extraFactor);
			if (phantomBattleFactorConfig.IsBeforeBattle)
			{
				BeforeBattleFactor.Add(extraFactor);
			}
		}
		BeforeBattleFactor.Sort((int a, int b) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			PhantomBattleFactor phantomBattleFactorConfig2 = PhantomArenaConfig.Instance.GetPhantomBattleFactorConfig(a);
			PhantomBattleFactor phantomBattleFactorConfig3 = PhantomArenaConfig.Instance.GetPhantomBattleFactorConfig(b);
			return phantomBattleFactorConfig3.Sort - phantomBattleFactorConfig2.Sort;
		});
		if (BeforeBattleFactor.Count > 0)
		{
			CurPlayingIndex = 0;
		}
		HasTickInit = true;
	}

	private void RefreshFactorShow(int factorId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleFactor phantomBattleFactorConfig = PhantomArenaConfig.Instance.GetPhantomBattleFactorConfig(factorId);
		bool isBeforeBattle = phantomBattleFactorConfig.IsBeforeBattle;
		string name = phantomBattleFactorConfig.Name;
		UUIText text = GetText(7);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(!isBeforeBattle);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(isBeforeBattle);
		}
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
		LguiUtil.Instance.SetLocalTextNew(text, name);
	}

	public void Tick(float deltaTime)
	{
		if (!HasTickInit)
		{
			return;
		}
		float num = HpMachine.UpdatePercent(deltaTime);
		if (num >= 0f)
		{
			UUISprite? sprite = GetSprite(11);
			if (sprite != null)
			{
				sprite.SetFillAmount(num);
			}
		}
		EntityHandle? entity = CreatureModel.Instance.GetEntity(EntityId);
		if (entity == null || !entity.Valid)
		{
			ClearAttributeComp();
			if (OldLife != 0 && !AnimPlayed)
			{
				RefreshLifeBar();
			}
		}
		RefreshAnim();
	}

	private void RefreshAnim()
	{
		int? num = CheckTagCurrent();
		EPhantomBattleHeadAnim ePhantomBattleHeadAnim = (IsOwn ? EPhantomBattleHeadAnim.FactorMeShow : EPhantomBattleHeadAnim.FactorOtherShow);
		if (!num.HasValue)
		{
			if (CurPlayingIndex >= 0 && CurPlayingIndex < BeforeBattleFactor.Count)
			{
				LevelSequencePlayer sequencePlayer = SequencePlayer;
				if (sequencePlayer == null || !sequencePlayer.IsPlayingSequence(ePhantomBattleHeadAnim.ToString()))
				{
					RefreshFactorShow(BeforeBattleFactor[CurPlayingIndex]);
					SequencePlayer?.PlayLevelSequenceByName(ePhantomBattleHeadAnim.ToString());
					CurPlayingIndex++;
				}
			}
			return;
		}
		if (BeforeBattleFactor.Count > 0)
		{
			BeforeBattleFactor.Clear();
			CurPlayingIndex = -1;
		}
		LevelSequencePlayer sequencePlayer2 = SequencePlayer;
		if (sequencePlayer2 == null || !sequencePlayer2.IsPlayingSequence(ePhantomBattleHeadAnim.ToString()))
		{
			SequencePlayer?.PlayLevelSequenceByName(ePhantomBattleHeadAnim.ToString());
		}
		else
		{
			SequencePlayer?.ReplaySequenceByKey(ePhantomBattleHeadAnim.ToString());
		}
		RefreshFactorShow(num.Value);
	}

	private void AttributeRefreshSettlePoint(EAttributeType type, float cur, float max)
	{
		RefreshSettlePoint();
	}

	private void RefreshSettlePoint()
	{
		int settlePoint = ((AttributeComp != null) ? ((int)AttributeComp.GetCurrentValue((EAttributeType)68)) : 0);
		if (IsOwn)
		{
			Proxy.SetOwnAllSettlePoint(EntityId, settlePoint);
		}
		else
		{
			Proxy.SetOpponentSettlePoint(EntityId, settlePoint);
		}
	}

	private void AddAttributeListener()
	{
		if (AttributeComp != null)
		{
			AttributeComp?.AddListeners(new EAttributeType[2]
			{
				(EAttributeType)3,
				(EAttributeType)2
			}, AttributeRefreshLifeBar);
			AttributeComp?.AddListener((EAttributeType)68, AttributeRefreshSettlePoint);
		}
	}

	private void ClearAttributeComp()
	{
		if (AttributeComp != null)
		{
			AttributeComp.RemoveListeners(new EAttributeType[2]
			{
				(EAttributeType)3,
				(EAttributeType)2
			}, AttributeRefreshLifeBar);
			AttributeComp.RemoveListener((EAttributeType)68, AttributeRefreshSettlePoint);
			AttributeComp = null;
		}
	}

	private int GetCurrentLife()
	{
		if (AttributeComp == null)
		{
			return 0;
		}
		EntityHandle entity = CreatureModel.Instance.GetEntity(EntityId);
		if (entity == null || !entity.Valid || !((EntityComponent)AttributeComp).Valid || (object)((EntityComponent)AttributeComp).Entity != entity.Entity)
		{
			ClearAttributeComp();
			return 0;
		}
		return (int)AttributeComp.GetCurrentValue((EAttributeType)3);
	}

	public void RegisterProxy(PhantomArenaBattleDetailsViewProxy proxy)
	{
		Proxy = proxy;
	}

	public override void Refresh(long entityId, bool isSelected, int gridIndex)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		EntityId = entityId;
		ClearAttributeComp();
		EntityHandle entity = CreatureModel.Instance.GetEntity(entityId);
		object attributeComp;
		if (entity == null)
		{
			attributeComp = null;
		}
		else
		{
			WorldEntity? entity2 = entity.Entity;
			attributeComp = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseAttributeComponent>() : null);
		}
		AttributeComp = (BaseAttributeComponent)attributeComp;
		AddAttributeListener();
		PhantomCardData cardData = PhantomArenaBattleModel.Instance.BattleData.GetCardDataByEntityId(entityId);
		int fightValueByAttr = cardData.GetFightValueByAttr((PhantomBattleCardAttr)2);
		RefreshCostNum(fightValueByAttr);
		RefreshIcon(entityId);
		RefreshLifeBar();
		TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			RefreshFactor(cardData.ConfigId, cardData.ExtraFactors);
		}), 600f, (Stat)null, (string)null, true, 1f);
	}

	private int? CheckTagCurrent()
	{
		if (CurShowTime + 600.0 > Time.Instance.Now)
		{
			return null;
		}
		EntityHandle? entity = CreatureModel.Instance.GetEntity(EntityId);
		object obj;
		if (entity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity2 = entity.Entity;
			obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseTagComponent>() : null);
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
		if (baseTagComponent == null)
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, int> item in PhantomArenaBattleModel.Instance.GetPhantomTagMap())
		{
			if (baseTagComponent.HasTag(item.Key) && !HadPlayFactor.Contains(item.Value))
			{
				list.Add(item.Value);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		list.Sort((int a, int b) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			PhantomBattleFactor phantomBattleFactorConfig = PhantomArenaConfig.Instance.GetPhantomBattleFactorConfig(a);
			PhantomBattleFactor phantomBattleFactorConfig2 = PhantomArenaConfig.Instance.GetPhantomBattleFactorConfig(b);
			return phantomBattleFactorConfig2.Sort - phantomBattleFactorConfig.Sort;
		});
		HadPlayFactor.Add(list[0]);
		CurShowTime = Time.Instance.Now;
		return list[0];
	}

	public int GetDamage()
	{
		LastLife = GetCurrentLife();
		if (LastLife == 0)
		{
			return 0;
		}
		return DamageCount;
	}

	public int ShowWinAnim()
	{
		EPhantomBattleHeadAnim ePhantomBattleHeadAnim = (IsOwn ? EPhantomBattleHeadAnim.FactorMeShow : EPhantomBattleHeadAnim.FactorOtherShow);
		LevelSequencePlayer sequencePlayer = SequencePlayer;
		if (sequencePlayer != null && sequencePlayer.IsPlayingSequence(ePhantomBattleHeadAnim.ToString()))
		{
			SequencePlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
		}
		LastLife = GetCurrentLife();
		if (LastLife == 0)
		{
			return 0;
		}
		SequencePlayer?.PlayLevelSequenceByName(EPhantomBattleHeadAnim.DamageAccumulate.ToString());
		AnimPlayed = true;
		return DamageCount;
	}

	public void OnAccumulateEvent(float endX, float endZ, UCurveFloat curveX, UCurveFloat curveZ)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (LastLife != 0)
		{
			((UUIItem)GetUiNiagara(8)).SetUIActive(true);
			float num = 0.3f;
			FVectorDouble val = ((USceneComponent)((ULGUIBehaviour)GetButton(0)).RootUIComp.Get()).D_K2_GetComponentLocation();
			TweenerX = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, DelegateX, (float)val.X, endX, num, 0f, (LTweenEase)5);
			TweenerZ = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, DelegateZ, (float)val.Z, endZ, num, 0f, (LTweenEase)5);
			if (TweenerX != null)
			{
				TweenerX.OnCompleteCallBack.Bind((Action)OnTweenerXEnd);
				TweenerX.SetEase((LTweenEase)28);
				TweenerX.SetCurveFloat(curveX);
			}
			if (TweenerZ != null)
			{
				TweenerZ.OnCompleteCallBack.Bind((Action)OnTweenerZEnd);
				TweenerZ.SetEase((LTweenEase)28);
				TweenerZ.SetCurveFloat(curveZ);
			}
		}
	}

	private void TweenCallX(float value)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = ((USceneComponent)GetUiNiagara(8)).D_K2_GetComponentLocation();
		FVectorDouble val2 = Vector.Create((double)value, val.Y, val.Z).ToUeVector(false);
		((USceneComponent)GetUiNiagara(8)).D_K2_SetWorldLocation(val2, false, ref WorldGlobal.SweepHitResult, false);
	}

	private void TweenerCallZ(float value)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = ((USceneComponent)GetUiNiagara(8)).D_K2_GetComponentLocation();
		FVectorDouble val2 = Vector.Create(val.X, val.Y, (double)value).ToUeVector(false);
		((USceneComponent)GetUiNiagara(8)).D_K2_SetWorldLocation(val2, false, ref WorldGlobal.SweepHitResult, false);
	}

	private void OnTweenerXEnd()
	{
		if (TweenerX != null)
		{
			TweenerX = null;
		}
		((UUIItem)GetUiNiagara(8)).SetUIActive(false);
	}

	private void OnTweenerZEnd()
	{
		if (TweenerZ != null)
		{
			TweenerZ = null;
		}
	}
}

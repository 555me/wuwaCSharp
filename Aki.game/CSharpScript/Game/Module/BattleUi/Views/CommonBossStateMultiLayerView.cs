using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class CommonBossStateMultiLayerView : CommonBossStateView
{
	private enum EChildType
	{
		BarHp = 40,
		PnlMultiNum,
		TextNum,
		AniNumDown,
		AniNumUp
	}

	private enum ESegmentState
	{
		Single,
		Multi
	}

	private ESegmentState SegmentState;

	private double HpPerSegment = 1.0;

	private float MaxFadeDuration = 500f;

	private float MinDurationPerSegment = 100f;

	private float SingleFadeDuration = 100f;

	private double HpLimit;

	private bool IsColorMode = true;

	private int NumColor;

	private readonly List<FColor> BarColors = new List<FColor>();

	private readonly List<ULGUISpriteData_BaseObject?> BarSprites = new List<ULGUISpriteData_BaseObject>();

	private readonly List<int> LoadHandles = new List<int>();

	private int LoadWhiteBarHd;

	private int CurrentSegmentNum;

	private int TargetSegmentNum;

	private readonly ProgressPercentMachine PercentSegment = new ProgressPercentMachine();

	private int SegmentDelta = 1;

	private int ColorIndex = -1;

	private bool ColorInit;

	private UUISprite? BgBar;

	private UUIText? TextNum;

	private bool IsDeactivate;

	private bool IsInvalid;

	private float MultiRemainingTime;

	private int LastDir;

	private int NextNumFx;

	private double NextNumTime;

	protected override string GetResourceId()
	{
		return "UiItem_BossStateMultiLayer_Prefab";
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.AddRange(new _003C_003Ez__ReadOnlyArray<(int, Type)>(new (int, Type)[5]
		{
			(40, typeof(UUISprite)),
			(41, typeof(UUIItem)),
			(42, typeof(UUIText)),
			(43, typeof(UUIItem)),
			(44, typeof(UUIItem))
		}));
	}

	protected override void OnStart()
	{
		base.OnStart();
		BgBar = GetSprite(40);
		TextNum = GetText(42);
		SingleFadeDuration = ConfigCommonParamById.GetFloatConfig("BossHpBarMultiLayer_SingleFadeDuration").Value;
		MinDurationPerSegment = ConfigCommonParamById.GetFloatConfig("BossHpBarMultiLayer_MinDurationPerSegment").Value;
		MaxFadeDuration = ConfigCommonParamById.GetFloatConfig("BossHpBarMultiLayer_MaxFadeDuration").Value;
	}

	private IReadOnlyList<string> GetHpBarColorConfig()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		Entity? entity = GetEntity();
		MonsterComponent val = ((entity != null) ? entity.GetComponent<CreatureDataComponent>() : null)?.GetMonsterComponent();
		if (val == null)
		{
			return ConfigCommonParamById.GetStringArrayConfig("BossHpBarMultiLayer_Colors");
		}
		if (!val.LifeMaxCustomizationId.HasValue || val.LifeMaxCustomizationId.Value == 0)
		{
			return ConfigCommonParamById.GetStringArrayConfig("BossHpBarMultiLayer_Colors");
		}
		Nullable config = ConfigLifeMaxCustomizationById.GetConfig(val.LifeMaxCustomizationId.Value, true);
		if (config.HasValue)
		{
			LifeMaxCustomization value = config.Value;
			if (value.CustomColorSetLength > 0)
			{
				value = config.Value;
				string[] array = new string[value.CustomColorSetLength];
				int num = 0;
				while (true)
				{
					int num2 = num;
					value = config.Value;
					if (num2 >= value.CustomColorSetLength)
					{
						break;
					}
					int num3 = num;
					value = config.Value;
					array[num3] = value.CustomColorSet(num);
					num++;
				}
				return array;
			}
		}
		return ConfigCommonParamById.GetStringArrayConfig("BossHpBarMultiLayer_Colors");
	}

	private void InitBarColor()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<string> hpBarColorConfig = GetHpBarColorConfig();
		string stringConfig = ConfigCommonParamById.GetStringConfig("BossHpBarMultiLayer_WhiteBar");
		NumColor = hpBarColorConfig.Count;
		IsColorMode = hpBarColorConfig.Count > 0 && !hpBarColorConfig[0].StartsWith("/Game/");
		FColor val = FColor.FromHex("ffffffff");
		for (int i = 0; i < hpBarColorConfig.Count; i++)
		{
			if (IsColorMode)
			{
				BarColors.Add(FColor.FromHex(hpBarColorConfig[i]));
				continue;
			}
			((UUIItem)BgBar).SetColor(val);
			SetHpBarColor(val);
			int localI = i;
			BarSprites.Add(null);
			LoadHandles.Add(-1);
			LoadHandles[localI] = ResourceSystem.Instance.LoadAsync<ULGUISpriteData_BaseObject>(hpBarColorConfig[localI], (Action<ULGUISpriteData_BaseObject, string>)((ULGUISpriteData_BaseObject? sprite, string _) =>
			{
				LoadHandles[localI] = -1;
				if (sprite != null && ((UnrealObject)sprite).IsValid() && !IsInvalid)
				{
					BarSprites[localI] = sprite;
					if (LoadHandles.Count == 0 && CurrentSegmentNum != 0)
					{
						BarSprites.Reverse();
						ResetCurrentSegment();
					}
				}
			}), 100, "js_undefined");
		}
		if (!IsColorMode)
		{
			return;
		}
		BarColors.Reverse();
		LoadWhiteBarHd = ResourceSystem.Instance.LoadAsync<ULGUISpriteData_BaseObject>(stringConfig, (Action<ULGUISpriteData_BaseObject, string>)((ULGUISpriteData_BaseObject? sprite, string _) =>
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			LoadWhiteBarHd = 0;
			if (sprite != null && ((UnrealObject)sprite).IsValid() && !IsInvalid)
			{
				((UUISpriteBase)BgBar).SetSprite(sprite, true);
				((UUIItem)BgBar).SetHorizontalStretch(new FVector2D(0f, 0f));
				SetHpBarSprite(sprite);
				ResetCurrentSegment();
			}
		}), 100, "js_undefined");
	}

	protected override void OnActivate()
	{
		base.OnActivate();
		InitBarColor();
		InitState();
	}

	protected override void OnDeactivate()
	{
		IsDeactivate = true;
		WeaknessItem?.DisableRecycleItem();
		base.OnDeactivate();
	}

	protected override void OnAfterHide()
	{
		if (IsDeactivate)
		{
			Destroy();
		}
	}

	protected override void OnBeforeDestroy()
	{
		IsInvalid = true;
		foreach (int loadHandle in LoadHandles)
		{
			if (loadHandle != -1)
			{
				ResourceSystem.Instance.CancelAsyncLoad(loadHandle);
			}
		}
		LoadHandles.Clear();
		if (LoadWhiteBarHd > 0)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadWhiteBarHd);
		}
		base.OnBeforeDestroy();
	}

	protected override bool DestroyOverride()
	{
		return false;
	}

	protected override void InitAllTweenAnim()
	{
		base.InitAllTweenAnim();
		InitTweenAnim(43);
		InitTweenAnim(44);
	}

	private void InitState()
	{
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		Entity? entity = GetEntity();
		CreatureDataComponent creatureDataComponent = ((entity != null) ? entity.GetComponent<CreatureDataComponent>() : null);
		MonsterComponent val = creatureDataComponent?.GetMonsterComponent();
		if (val == null)
		{
			return;
		}
		if (!val.LifeMaxCustomizationId.HasValue || val.LifeMaxCustomizationId.Value == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("pbDataId", creatureDataComponent?.GetPbDataId());
			buffer[1] = ("serverId", creatureDataComponent?.GetCreatureDataId());
			instance.Error((ELogModule)35, (ELogAuthor)97, "Boss多管血条:缺少配表id", (ReadOnlySpan<(string, object)>)buffer);
		}
		Nullable config = ConfigLifeMaxCustomizationById.GetConfig(val.LifeMaxCustomizationId.Value, true);
		if (!config.HasValue)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("pbDataId", creatureDataComponent?.GetPbDataId());
			buffer2[1] = ("serverId", creatureDataComponent?.GetCreatureDataId());
			buffer2[2] = ("LifeMaxCustomizationId", val.LifeMaxCustomizationId);
			instance2.Error((ELogModule)35, (ELogAuthor)114, "Boss多管血条:id没有对应配置", (ReadOnlySpan<(string, object)>)buffer2);
			return;
		}
		LifeMaxCustomization value = config.Value;
		if (value.LifeCustomType == 0)
		{
			value = config.Value;
			HpPerSegment = value.SingleTubeLife;
			value = config.Value;
			int singleTubeLife = value.SingleTubeLife;
			value = config.Value;
			HpLimit = singleTubeLife * value.LifeCount;
			goto IL_042b;
		}
		value = config.Value;
		if (value.LifeCustomType == 1)
		{
			int num = WorldLevelModel.Instance.CurWorldLevel - 1;
			value = config.Value;
			if (value.LifeCountAttrLength > num)
			{
				value = config.Value;
				if (value.SingleTubeLifeArrLength > num)
				{
					value = config.Value;
					HpPerSegment = value.SingleTubeLifeArr(num);
					value = config.Value;
					int num2 = value.SingleTubeLifeArr(num);
					value = config.Value;
					HpLimit = num2 * value.LifeCountAttr(num);
					goto IL_042b;
				}
			}
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("pbDataId", creatureDataComponent?.GetPbDataId());
			buffer3[1] = ("serverId", creatureDataComponent?.GetCreatureDataId());
			buffer3[2] = ("LifeMaxCustomizationId", val.LifeMaxCustomizationId);
			instance3.Error((ELogModule)35, (ELogAuthor)114, "Boss多管血条:血量定制类型 1, 血量信息数组长度不合法", (ReadOnlySpan<(string, object)>)buffer3);
		}
		else
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer4 = default;
			buffer4[0] = ("pbDataId", creatureDataComponent?.GetPbDataId());
			buffer4[1] = ("serverId", creatureDataComponent?.GetCreatureDataId());
			buffer4[2] = ("LifeMaxCustomizationId", val.LifeMaxCustomizationId);
			ref(string, object) reference = ref buffer4[3];
			value = config.Value;
			reference = ("LifeCustomType", value.LifeCustomType);
			instance4.Error((ELogModule)35, (ELogAuthor)97, "Boss多管血条:非法的血量定制类型", (ReadOnlySpan<(string, object)>)buffer4);
		}
		return;
		IL_042b:
		Log instance5 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer5 = default;
		buffer5[0] = ("LifeMaxCustomizationId", val.LifeMaxCustomizationId);
		buffer5[1] = ("每管hp", HpPerSegment);
		instance5.Info((ELogModule)35, (ELogAuthor)97, "Boss多管血条", (ReadOnlySpan<(string, object)>)buffer5);
		double hpAttributeValue = GetHpAttributeValue((EAttributeType)3);
		double hpAttributeValue2 = GetHpAttributeValue((EAttributeType)2);
		if (hpAttributeValue2 < HpPerSegment)
		{
			Log instance6 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer6 = default;
			buffer6[0] = ("", HpPerSegment);
			buffer6[1] = ("", hpAttributeValue2);
			instance6.Warn((ELogModule)35, (ELogAuthor)97, "Boss多管血条:分段值大于了最大血值:", (ReadOnlySpan<(string, object)>)buffer6);
			HpPerSegment = hpAttributeValue2;
		}
		CurrentSegmentNum = (int)Math.Ceiling(hpAttributeValue / HpPerSegment);
		TargetSegmentNum = CurrentSegmentNum;
		ResetCurrentSegment();
		RefreshHpAndShield();
	}

	protected override void OnBossHeathChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		CheckSegment((int)Math.Ceiling((double)newValue / HpPerSegment));
		RefreshHpAndShield(bPlayBarAnimation: true);
	}

	private double GetHpAttributeValue(EAttributeType attributeId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		float currentAttributeValueById = GetCurrentAttributeValueById(attributeId);
		if (HpLimit > 0.0 && (double)currentAttributeValueById > HpLimit)
		{
			return HpLimit;
		}
		return currentAttributeValueById;
	}

	private float GetHpPercent()
	{
		return (float)(GetHpAttributeValue((EAttributeType)3) % (HpPerSegment + 0.0010000000474974513) / HpPerSegment);
	}

	protected override (float hpPercent, float shieldPercent) GetHpAndShieldPercent()
	{
		if (!IsValid())
		{
			return (hpPercent: 0f, shieldPercent: 0f);
		}
		float hpPercent = GetHpPercent();
		float item = 1f;
		float bossShield = GetBossShield();
		double hpAttributeValue = GetHpAttributeValue((EAttributeType)2);
		if ((double)bossShield <= hpAttributeValue)
		{
			item = (float)((double)bossShield / hpAttributeValue);
		}
		return (hpPercent: hpPercent, shieldPercent: item);
	}

	protected override void PlayBarAnimation(float hpPercent)
	{
		if (SegmentState == ESegmentState.Multi)
		{
			int num = ((TargetSegmentNum >= CurrentSegmentNum) ? 1 : (-1));
			base.PlayBarAnimation((num != -1) ? 1 : 0);
		}
		else
		{
			base.PlayBarAnimation(hpPercent);
		}
	}

	protected override void SetBarBufferPercent(float pctBuffer, float pctReal)
	{
		if (SegmentState == ESegmentState.Multi)
		{
			float num = ((((TargetSegmentNum >= CurrentSegmentNum) ? 1 : (-1)) != -1) ? 1 : 0);
			base.SetBarBufferPercent(Math.Max(pctBuffer, num), num);
		}
		else
		{
			base.SetBarBufferPercent(pctBuffer, pctReal);
		}
	}

	protected override void SetHpBarPercent(float percent)
	{
		if (SegmentState != ESegmentState.Multi)
		{
			if (percent > CurrentBarPercent || TargetSegmentNum < CurrentSegmentNum)
			{
				NextSegment();
			}
			base.SetHpBarPercent(percent);
		}
	}

	private void CheckSegment(int newTarget)
	{
		if (newTarget == TargetSegmentNum)
		{
			return;
		}
		TargetSegmentNum = newTarget;
		int num = Math.Abs(CurrentSegmentNum - TargetSegmentNum);
		if (SegmentState == ESegmentState.Multi)
		{
			float num2 = Math.Max(MultiRemainingTime, 0f);
			int num3 = Math.Max((int)Math.Floor((float)num / (num2 / MinDurationPerSegment)), 1);
			if (SegmentDelta < num3)
			{
				SegmentDelta = num3;
			}
		}
		else if (num > 1)
		{
			SegmentState = ESegmentState.Multi;
			MultiRemainingTime = MaxFadeDuration;
			float num4 = 0f;
			if ((float)num * SingleFadeDuration > MaxFadeDuration)
			{
				SegmentDelta = Math.Max((int)Math.Floor((float)num / (MaxFadeDuration / MinDurationPerSegment)), 1);
				num4 = MinDurationPerSegment;
			}
			else
			{
				num4 = SingleFadeDuration;
				SegmentDelta = 1;
			}
			int num5 = ((TargetSegmentNum >= CurrentSegmentNum) ? 1 : (-1));
			float currentBarPercent = CurrentBarPercent;
			PercentSegment.SetTargetPercent((num5 != -1) ? 1 : 0);
			PercentSegment.SetCurrentPercent(currentBarPercent);
			PercentSegment.SetDuration(num4 * ((num5 == -1) ? currentBarPercent : (1f - currentBarPercent)));
			PercentSegment.UpdateSpeed(check: true);
		}
		_ = SegmentState;
		_ = 1;
	}

	private void ResetCurrentSegment()
	{
		UpdateBarColor(CurrentSegmentNum);
	}

	private void UpdateBarColor(int num)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		int num2 = ((TargetSegmentNum >= CurrentSegmentNum) ? 1 : (-1));
		if (!ColorInit)
		{
			ColorInit = true;
			ColorIndex = NumColor - 2;
		}
		else if (LastDir == num2 && CurrentSegmentNum != num)
		{
			ColorIndex += num2;
			if (ColorIndex < 0)
			{
				ColorIndex = NumColor - 1;
			}
		}
		LastDir = num2;
		int num3 = ColorIndex % NumColor;
		int num4 = ((num3 + num2 < 0) ? (NumColor - 1) : ((num3 + num2) % NumColor));
		if (IsColorMode)
		{
			((UUIItem)BgBar).SetColor(BarColors[(num2 == -1) ? num4 : num3]);
			SetHpBarColor(BarColors[(num2 == -1) ? num3 : num4]);
		}
		else
		{
			ULGUISpriteData_BaseObject? val = BarSprites[num4];
			if (val != null && ((UnrealObject)val).IsValid())
			{
				((UUISpriteBase)BgBar).SetSprite(BarSprites[num4], true);
				((UUIItem)BgBar).SetHorizontalStretch(new FVector2D(0f, 0f));
			}
			SetHpBarSprite(BarSprites[num3]);
		}
		((UUIItem)BgBar).SetUIActive(num > 1);
		BgBar.SetFillAmount(1f);
		if (SegmentState == ESegmentState.Multi)
		{
			base.SetHpBarPercent((num2 == -1) ? 1 : 0);
		}
		else
		{
			base.SetHpBarPercent(CurrentBarPercent);
		}
		LguiUtil.Instance.SetLocalTextNew(TextNum, "BossPilingActivity_BossHpVesselNum", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
	}

	private void UpdateNumFx(int num, int dir)
	{
		if (NextNumFx != num && Time.Instance.Now - NextNumTime > 300.0)
		{
			NextNumFx = num;
			NextNumTime = Time.Instance.Now;
			PlayTweenAnim((dir == -1) ? 43 : 44);
		}
	}

	private void NextSegment()
	{
		int num = 1;
		if (SegmentState == ESegmentState.Multi)
		{
			num = SegmentDelta;
		}
		int num2 = ((TargetSegmentNum >= CurrentSegmentNum) ? 1 : (-1));
		int num3 = CurrentSegmentNum + num * num2;
		if (num2 == -1)
		{
			if (num3 < TargetSegmentNum)
			{
				num3 = TargetSegmentNum;
			}
		}
		else if (num3 > TargetSegmentNum)
		{
			num3 = TargetSegmentNum;
		}
		if (num3 != CurrentSegmentNum)
		{
			UpdateBarColor(num3);
			UpdateNumFx(num3, num2);
			CurrentSegmentNum = num3;
		}
	}

	private void TickSegmentBar(float delta)
	{
		if (PercentSegment.Update(delta))
		{
			MultiRemainingTime -= delta;
			float curPercent = PercentSegment.GetCurPercent();
			base.SetHpBarPercent(curPercent);
			int num = ((TargetSegmentNum >= CurrentSegmentNum) ? 1 : (-1));
			if ((num == -1 && curPercent <= 0f) || (num == 1 && curPercent >= 1f))
			{
				NextSegment();
				if (CurrentSegmentNum != TargetSegmentNum)
				{
					PercentSegment.SetTargetPercent((num != -1) ? 1 : 0);
					PercentSegment.SetCurrentPercent((num == -1) ? 1 : 0);
					PercentSegment.SetDuration(MinDurationPerSegment);
					PercentSegment.UpdateSpeed(check: true);
				}
				else
				{
					float hpPercent = GetHpPercent();
					PercentSegment.SetTargetPercent(hpPercent);
					PercentSegment.SetCurrentPercent((num == -1) ? 1 : 0);
					PercentSegment.SetDuration(MinDurationPerSegment * ((num == -1) ? (1f - hpPercent) : hpPercent));
					PercentSegment.UpdateSpeed(check: true);
				}
			}
		}
		else if (SegmentState == ESegmentState.Multi)
		{
			SegmentState = ESegmentState.Single;
			RefreshHpAndShield();
		}
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		TickSegmentBar(delta);
	}
}

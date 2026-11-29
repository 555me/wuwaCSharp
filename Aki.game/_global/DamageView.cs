using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class DamageView : UiPanelBase
{
	private enum EChildComponentType
	{
		DamageNum,
		DamageBox,
		DamageText,
		CriticalNiagara,
		CriticalItem,
		AnimOwnDamage,
		AnimOwnCriticalDamage,
		AnimMonsterDamage,
		AnimMonsterCriticalDamage,
		AnimBuff,
		AnimSpecialDamage,
		AnimSpecialCriticalDamage,
		TrueDamageNum,
		AnimTrueDamage
	}

	private const float ANIM_TIME = 1200f;

	private const float ANIM_SCALE_TIME = 700f;

	private const float MOBLIE_FONT_SIZE_SCALE = 1.5f;

	private const float CRITICAL_OFFSET_SCALE = 1f;

	private const int MERGE_NUM = 10;

	private const float MERGE_PER_TEXT_TIME = 100f;

	private readonly Dictionary<string, int> DamageAnimMap = new Dictionary<string, int>
	{
		{ "Ani_OwnDamageSequence", 5 },
		{ "Ani_OwnCriticalDamageSequence", 6 },
		{ "Ani_MonsterDamageSequence", 7 },
		{ "Ani_MonsterCriticalDamageSequence", 8 },
		{ "Ani_BuffSequence", 9 },
		{ "Ani_SpecialDamage", 10 },
		{ "Ani_SpecialCriticalDamage", 11 },
		{ "Ani_TrueDamage", 13 }
	};

	private readonly Vector DamageLocation = Vector.Create();

	private readonly Vector BaseLocation = Vector.Create();

	private FVectorDouble DamageLocationUe = FVectorDouble.ZeroVector;

	private readonly Vector2D RandomUiPosition = Vector2D.Create();

	private readonly UUIText?[] DamageNumList = new UUIText[2];

	private UUIText? DamageText;

	private string? CriticalNiagaraPath;

	private UNiagaraSystem? CriticalNiagara;

	private DamageViewData? DamageViewData;

	private readonly Stat StatInitializeDamageView = Stat.Create("[DamageView]InitializeDamageView", "", "");

	private float AnimEndTime;

	private List<ULGUIPlayTweenComponent>? Animations;

	private float FontSize;

	private float TimeScale = 1f;

	private float CurTimeScale = 1f;

	private readonly List<string> TextList = new List<string>();

	private int TextIndex = -1;

	private bool IsFollowPlayer;

	public void Init()
	{
		AActor damageView = BattleUiControl.Instance.Pool.GetDamageView();
		CreateByActor(damageView);
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUINiagara)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIText)),
			(13, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		DamageNumList[0] = GetText(0);
		DamageNumList[1] = GetText(12);
		DamageText = GetText(2);
		FontSize = DamageNumList[0].GetSize();
		TimeScale = 1f;
		CurTimeScale = 1f;
		if (Info.Instance.IsMobilePlatform())
		{
			RefreshFontSize();
		}
	}

	private UUIText? GetCurrentDamageNum()
	{
		int num = DamageViewData?.TextUiType ?? 0;
		if (num < 0 || num >= DamageNumList.Length)
		{
			num = 0;
		}
		return DamageNumList[num];
	}

	public void RefreshFontSize()
	{
		UUIText[] damageNumList;
		if (Info.Instance.IsMobilePlatform())
		{
			int num = (int)Math.Floor(FontSize * 1.5f);
			damageNumList = DamageNumList;
			foreach (UUIText obj in damageNumList)
			{
				if (obj != null)
				{
					obj.SetFontSize((float)num);
				}
			}
			DamageText.SetFontSize((float)num);
			return;
		}
		damageNumList = DamageNumList;
		foreach (UUIText obj2 in damageNumList)
		{
			if (obj2 != null)
			{
				obj2.SetFontSize(FontSize);
			}
		}
		DamageText.SetFontSize(FontSize);
	}

	protected override bool DestroyOverride()
	{
		BattleUiControl.Instance.Pool.RecycleDamageView((AActor)(object)RootActor);
		return true;
	}

	public void InitializeData(float damage, Vector damageLocation, Vector baseLocation, DamageViewData damageViewData, bool bCritical = false, bool bCure = false, bool bOwnPlayerDamage = false, string damageText = "", int damageTextAreaId = 0, List<DamageInfo>? mergeDamageInfoList = null)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		if (damageViewData == null)
		{
			return;
		}
		IsFollowPlayer = bOwnPlayerDamage;
		DamageViewData = damageViewData;
		DamageLocation.FromUeVector(damageLocation);
		BaseLocation.FromUeVector(baseLocation);
		DamageLocationUe = DamageLocation.ToUeVector(false);
		Nullable damageTextAreaById = DamageUiManager.Instance.GetDamageTextAreaById(damageTextAreaId);
		TsCharacterController? characterController = Global.CharacterController;
		FVectorDouble val = DamageLocation.ToUeVector(false);
		FVector2D val2 = ULGUIBPLibrary.ConvertWorldPosToLGUIPos((APlayerController)(object)characterController, ref val);
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		if (damageTextAreaById.HasValue)
		{
			DamageTextArea value = damageTextAreaById.Value;
			num = value.MinDeviationX;
			value = damageTextAreaById.Value;
			num2 = value.MaxDeviationX;
			value = damageTextAreaById.Value;
			num3 = value.MinDeviationY;
			value = damageTextAreaById.Value;
			num4 = value.MaxDeviationY;
		}
		else
		{
			num = damageViewData.MinRandomOffsetX;
			num2 = damageViewData.MaxRandomOffsetX;
			num3 = damageViewData.MinRandomOffsetY;
			num4 = damageViewData.MaxRandomOffsetY;
		}
		if (bCritical)
		{
			num *= 1f;
			num3 *= 1f;
			num2 *= 1f;
			num4 *= 1f;
		}
		RandomUiPosition.X = MathUtils.Instance.GetRandomFloatNumber(num, num2);
		RandomUiPosition.Y = MathUtils.Instance.GetRandomFloatNumber(num3, num4);
		SetDamageLocation(val2.X + (float)RandomUiPosition.X, val2.Y + (float)RandomUiPosition.Y);
		TextList.Clear();
		if (mergeDamageInfoList != null)
		{
			if (StringUtils.IsEmpty(damageText))
			{
				string item = (bCure ? $"+{damage}" : damage.ToString());
				TextList.Add(item);
			}
			float num5 = 0f;
			int num6 = 1;
			foreach (DamageInfo mergeDamageInfo in mergeDamageInfoList)
			{
				if (StringUtils.IsEmpty(damageText))
				{
					mergeDamageInfo.Damage = (float)Math.Floor(Math.Abs(mergeDamageInfo.Damage));
					num6++;
					if (num6 < 10)
					{
						TextList.Add(mergeDamageInfo.IsCure ? $"+{mergeDamageInfo.Damage}" : mergeDamageInfo.Damage.ToString());
					}
					else
					{
						num5 = ((!bCure) ? (num5 - mergeDamageInfo.Damage) : (num5 + mergeDamageInfo.Damage));
					}
				}
			}
			if (num5 > 0f)
			{
				TextList.Add($"+{num5}");
			}
			else if (num5 < 0f)
			{
				TextList.Add($"{Math.Abs(num5)}");
			}
		}
		if (TextList.Count > 0)
		{
			TextIndex = 0;
			PlayDamageViewAnim(bOwnPlayerDamage, bCritical: false, bCustomText: false);
			RefreshCriticalNiagara(bCritical: false);
			RefreshTextDisplay(TextList[0], bCritical: false, bCustomText: false);
		}
		else
		{
			TextIndex = -1;
			bool flag = !StringUtils.IsEmpty(damageText);
			string text = FormatNumber(damage);
			string damageTextString;
			if (flag)
			{
				damageTextString = damageText;
			}
			else
			{
				damageTextString = (bCure ? ("+" + text) : text.ToString());
			}
			PlayDamageViewAnim(bOwnPlayerDamage, bCritical, flag);
			RefreshCriticalNiagara(bCritical);
			RefreshTextDisplay(damageTextString, bCritical, flag);
		}
		RefreshDepth();
		SetActive(visibility: true);
		((UUIItem)GetCurrentDamageNum()).SetAlpha(0f);
	}

	private string FormatNumber(float num)
	{
		return DamageUiManager.Instance.FormatDamageNumber(num);
	}

	public void ClearData()
	{
		DamageViewData = null;
		StopDamageViewAnim();
		SetActive(visibility: false);
		SetCriticalNiagaraVisible(bVisible: false);
	}

	private void PlayDamageViewAnim(bool bOwnPlayerDamage, bool bCritical, bool bCustomText)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		AnimEndTime = 1200f;
		string sequencePath = DamageViewData.GetSequencePath(bOwnPlayerDamage, bCritical, bCustomText);
		if (!DamageAnimMap.TryGetValue(sequencePath, out var value))
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)17, "缺少伤害数字动画", new ReadOnlySpan<(string, object)>(("sequencePath", (object)sequencePath)));
			return;
		}
		TArray<UActorComponent> val = ((UActorComponent)GetItem(value)).GetOwner().K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		Animations = new List<ULGUIPlayTweenComponent>();
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			UActorComponent val2 = val.Get(i);
			ULGUIPlayTweenComponent val3 = (ULGUIPlayTweenComponent)(object)((val2 is ULGUIPlayTweenComponent) ? val2 : null);
			Animations.Add(val3);
			val3.Play();
		}
	}

	private void StopDamageViewAnim()
	{
		if (Animations == null)
		{
			return;
		}
		SetTimeScale(1f);
		foreach (ULGUIPlayTweenComponent animation in Animations)
		{
			if (animation != null && ((UnrealObject)animation).IsValid())
			{
				animation.Stop();
			}
		}
		Animations = null;
	}

	public void Tick(float delta)
	{
		if (RootItem == null)
		{
			return;
		}
		if (CriticalNiagara != null)
		{
			UUINiagara? uiNiagara = GetUiNiagara(3);
			uiNiagara.SetNiagaraSystem(CriticalNiagara);
			uiNiagara.ActivateSystem(true);
			CriticalNiagara = null;
		}
		if (TimeScale == 1f)
		{
			AnimEndTime -= delta;
		}
		else if (AnimEndTime > 700f)
		{
			AnimEndTime -= delta;
		}
		else
		{
			AnimEndTime -= delta * TimeScale;
			UpdateCurTimeScale(TimeScale);
		}
		if (AnimEndTime <= 0f)
		{
			DamageUiManager.Instance.RemoveDamageView(this);
			return;
		}
		if (TextIndex != -1)
		{
			int num = (int)Math.Floor((1200f - AnimEndTime) / 100f);
			if (TextIndex != num)
			{
				TextIndex = num;
				if (TextList.Count > num)
				{
					GetCurrentDamageNum().SetText(TextList[num], true);
				}
			}
		}
		if (!IsFollowPlayer)
		{
			RefreshDamageLocation();
		}
		else
		{
			RefreshPlayerDamageLocation();
		}
	}

	private void UpdateCurTimeScale(float timeScale)
	{
		if (CurTimeScale == timeScale)
		{
			return;
		}
		CurTimeScale = timeScale;
		if (Animations == null)
		{
			return;
		}
		foreach (ULGUIPlayTweenComponent animation in Animations)
		{
			if (animation != null && ((UnrealObject)animation).IsValid())
			{
				ULGUIPlayTween playTween = animation.GetPlayTween();
				ULTweener val = ((playTween != null) ? playTween.GetTweener() : null);
				if (val != null)
				{
					val.SetSpeed(CurTimeScale);
				}
			}
		}
		UUINiagara? uiNiagara = GetUiNiagara(3);
		AActor val2 = ((uiNiagara != null) ? ((UActorComponent)uiNiagara).GetOwner() : null);
		if (val2 != null)
		{
			val2.CustomTimeDilation = CurTimeScale;
		}
	}

	private void RefreshDamageLocation()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		FVector2D val = ULGUIBPLibrary.ConvertWorldPosToLGUIPos((APlayerController)(object)Global.CharacterController, ref DamageLocationUe);
		float x = val.X + (float)RandomUiPosition.X;
		float y = val.Y + (float)RandomUiPosition.Y;
		SetDamageLocation(x, y);
	}

	private void RefreshPlayerDamageLocation()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		FVector2D val = ULGUIBPLibrary.ConvertWorldPosToLGUIPos((APlayerController)(object)Global.CharacterController, ref DamageLocationUe);
		float x = val.X + (float)RandomUiPosition.X;
		float y = val.Y + (float)RandomUiPosition.Y;
		SetDamageLocation(x, y);
	}

	private void RefreshDepth()
	{
		int hierarchyIndex = DamageUiManager.Instance.TotalDamageViewNum - 1;
		RootItem.SetHierarchyIndex(hierarchyIndex);
	}

	private void SetCriticalNiagara(string niagaraPath)
	{
		if (CriticalNiagaraPath == niagaraPath)
		{
			return;
		}
		UUINiagara criticalNiagara = GetUiNiagara(3);
		if (StringUtils.IsEmpty(niagaraPath))
		{
			CriticalNiagaraPath = null;
			criticalNiagara.DeactivateSystem();
			criticalNiagara.SetNiagaraSystem((UNiagaraSystem)null);
			return;
		}
		CriticalNiagaraPath = niagaraPath;
		ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(niagaraPath, (Action<UNiagaraSystem, string>)((UNiagaraSystem? niagaraSystem, string _) =>
		{
			if (niagaraSystem != null && ((UnrealObject)niagaraSystem).IsValid() && criticalNiagara != null)
			{
				CriticalNiagara = niagaraSystem;
			}
		}), 100, "js_undefined");
	}

	private void SetCriticalItemVisible(bool bVisible)
	{
		UUIItem item = GetItem(4);
		if (item.IsUIActiveSelf() != bVisible)
		{
			item.SetUIActive(bVisible);
		}
	}

	public void SetCriticalNiagaraVisible(bool bVisible)
	{
		UUINiagara uiNiagara = GetUiNiagara(3);
		if (((UUIItem)uiNiagara).IsUIActiveSelf() != bVisible)
		{
			((UUIItem)uiNiagara).SetUIActive(bVisible);
		}
	}

	private void RefreshTextDisplay(string damageTextString, bool bCritical, bool bCustomText)
	{
		UUIText currentDamageNum = GetCurrentDamageNum();
		UUIText[] damageNumList = DamageNumList;
		foreach (UUIText val in damageNumList)
		{
			if (val != null && val != currentDamageNum && ((UUIItem)val).IsUIActiveSelf())
			{
				((UUIItem)val).SetUIActive(false);
			}
		}
		if (bCustomText)
		{
			SetDamageTextStyle(currentDamageNum, bCritical);
			if (DamageText.GetText() != damageTextString)
			{
				LguiUtil.Instance.SetLocalText(DamageText, damageTextString);
			}
			if (((UUIItem)currentDamageNum).IsUIActiveSelf())
			{
				((UUIItem)currentDamageNum).SetUIActive(false);
			}
			if (!((UUIItem)DamageText).IsUIActiveSelf())
			{
				((UUIItem)DamageText).SetUIActive(true);
			}
		}
		else
		{
			SetDamageTextStyle(currentDamageNum, bCritical);
			if (currentDamageNum.GetText() != damageTextString)
			{
				currentDamageNum.SetText(damageTextString, true);
			}
			if (!((UUIItem)currentDamageNum).IsUIActiveSelf())
			{
				((UUIItem)currentDamageNum).SetUIActive(true);
			}
			if (((UUIItem)DamageText).IsUIActiveSelf())
			{
				((UUIItem)DamageText).SetUIActive(false);
			}
		}
	}

	private void RefreshCriticalNiagara(bool bCritical)
	{
		if (bCritical)
		{
			SetCriticalItemVisible(bVisible: true);
			SetCriticalNiagara(DamageViewData.GetCriticalNiagaraPath());
		}
		else
		{
			SetCriticalItemVisible(bVisible: false);
		}
	}

	private void SetDamageTextStyle(UUIText damageText, bool bCritical)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((UActorComponent)damageText).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIEffectOutline.StaticClass()));
		UUIEffectOutline val = (UUIEffectOutline)(object)((componentByClass is UUIEffectOutline) ? componentByClass : null);
		Nullable val2 = DamageViewData.GetTextColor();
		Nullable val3 = DamageViewData.GetStrokeColor();
		if (bCritical)
		{
			val2 = DamageViewData.GetCriticalTextColor();
			val3 = DamageViewData.GetCriticalStrokeColor();
		}
		if (!(((UUIItem)damageText).GetColor() == val2.Value))
		{
			((UUIItem)damageText).SetColor(val2.Value);
		}
		if (!(val.GetOutlineColor() == val3.Value))
		{
			val.SetOutlineColor(val3.Value);
		}
	}

	private void SetDamageLocation(float x, float y)
	{
		RootItem.SetAnchorOffsetX(x);
		RootItem.SetAnchorOffsetY(y);
	}

	public void SetTimeScale(float timeScale)
	{
		TimeScale = timeScale;
		if (timeScale == 1f)
		{
			UpdateCurTimeScale(1f);
		}
	}

	public DamageView()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
	}
}

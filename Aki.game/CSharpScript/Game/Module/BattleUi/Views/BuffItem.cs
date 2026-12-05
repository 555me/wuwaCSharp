using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BuffItem : BuffItemBase
{
	private enum EChildType
	{
		BuffCtrlItem,
		BuffTexture,
		BarSprite,
		NumText,
		DownSprite,
		AnimStart,
		AnimClose,
		AnimFade,
		UpSprite,
		BgSprite,
		LargeBuffTexture,
		BgRoundSprite,
		BarRoundSprite,
		AnimAddBuff,
		ColorfulFrame
	}

	private const double CLOSE_ANIM_TIME = 200.0;

	private const float FADE_ANIM_PERCENT = 0.2f;

	private const string BUFF = "1";

	private const string DEBUFF = "2";

	private readonly Dictionary<int, List<ULGUIPlayTweenComponent>> TweenAnimMap = new Dictionary<int, List<ULGUIPlayTweenComponent>>();

	private UUITexture? BuffTexture;

	private UUITexture? LargeBuffTexture;

	private UUIText? NumText;

	private UUISprite? BarSprite;

	private UUISprite? BgSprite;

	private UUISprite? BarRoundSprite;

	private UUISprite? BgRoundSprite;

	private UUISprite? CurBarSprite;

	private UUIItem? ColorfulFrame;

	private bool AlwaysFullPercent;

	private string IconPath = string.Empty;

	private int IconType;

	private bool MergeBuffItem;

	private int Num;

	private float Percent;

	private IActiveBuff? Buff;

	private Nullable DefaultBarColor;

	private string? IconColorStr;

	private double AnimCloseEndTime;

	private bool IsPlayingFadeAnim;

	public BuffItem(USceneComponent parentItem)
	{
		AActor buffItem = BattleUiControl.Instance.Pool.GetBuffItem(parentItem);
		CreateThenShowByActor(buffItem);
	}

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (12, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		BuffTexture = GetTexture(1);
		LargeBuffTexture = GetTexture(10);
		NumText = GetText(3);
		BarSprite = GetSprite(2);
		BgSprite = GetSprite(9);
		BarRoundSprite = GetSprite(12);
		BgRoundSprite = GetSprite(11);
		ColorfulFrame = GetItem(14);
		InitTweenAnim(EChildType.AnimStart);
		InitTweenAnim(EChildType.AnimClose);
		InitTweenAnim(EChildType.AnimFade);
		InitTweenAnim(EChildType.AnimAddBuff);
	}

	public override void Activate(GameplayCue buffCueConfig, IActiveBuff? buff, bool playAnim = false, int buffNum = 0)
	{
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		Buff = buff;
		int parametersLength = buffCueConfig.ParametersLength;
		int iconType = 0;
		if (parametersLength > 3 && buffCueConfig.Parameters(3).Length != 0)
		{
			iconType = int.Parse(buffCueConfig.Parameters(3));
		}
		SetIcon(buffCueConfig.Path, iconType, buff == null);
		if (buff != null)
		{
			SetNum(buff.StackCount);
			if (buff.Duration <= 0f || AlwaysFullPercent)
			{
				SetPercent(1f);
			}
			else
			{
				SetPercent(buff.GetRemainDuration() / buff.Duration);
			}
		}
		else if (buffNum > 1)
		{
			SetNum(buffNum);
			SetPercent(1f);
		}
		else
		{
			SetNum(1);
			SetPercent(1f);
		}
		string text = null;
		if (parametersLength > 0)
		{
			text = buffCueConfig.Parameters(0);
		}
		UUISprite? sprite = GetSprite(8);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(text == "1");
		}
		UUISprite? sprite2 = GetSprite(4);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(text == "2");
		}
		if (parametersLength > 1 && buffCueConfig.Parameters(1).Length != 0)
		{
			SetBarColor(buffCueConfig.Parameters(1));
		}
		else
		{
			SetBarColor();
		}
		if (parametersLength > 2 && buffCueConfig.Parameters(2).Length != 0)
		{
			SetIconColor(buffCueConfig.Parameters(2));
		}
		else
		{
			SetIconColor();
		}
		SetUiActive(visibility: true);
		StopTweenAnim(EChildType.AnimClose);
		if (playAnim)
		{
			PlayTweenAnim(EChildType.AnimStart);
			return;
		}
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAlpha(1f);
		}
		UUIItem? rootItem2 = RootItem;
		if (rootItem2 != null)
		{
			rootItem2.SetUIItemScale(Vector.OneVector);
		}
	}

	public void ActivateExceedTip()
	{
		((UUIItem)BuffTexture).SetUIActive(false);
		((UUIItem)LargeBuffTexture).SetUIActive(false);
		NumText.SetText(string.Empty, true);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_IconpropertyEllipses_UI");
		SetIcon(resourcePath, -1, bMergeBuffItem: false);
		UUISprite? curBarSprite = CurBarSprite;
		if (curBarSprite != null)
		{
			curBarSprite.SetFillAmount(0f);
		}
	}

	private void SetIcon(string iconPath, int iconType, bool bMergeBuffItem)
	{
		if (IconPath == iconPath && IconType == iconType && MergeBuffItem == bMergeBuffItem)
		{
			return;
		}
		IconPath = iconPath;
		IconType = iconType;
		MergeBuffItem = bMergeBuffItem;
		bool flag = iconType == 3 || iconType == 4;
		AlwaysFullPercent = iconType == 2 || iconType == 4;
		ColorfulFrame.SetUIActive(flag);
		((UUIItem)BuffTexture).SetUIActive(false);
		((UUIItem)LargeBuffTexture).SetUIActive(false);
		if (iconType == 1)
		{
			((UUIItem)BgSprite).SetUIActive(false);
			((UUIItem)BarSprite).SetUIActive(false);
			((UUIItem)BgRoundSprite).SetUIActive(false);
			((UUIItem)BarRoundSprite).SetUIActive(false);
			SetTextureByPath(iconPath, LargeBuffTexture, null, (bool result) =>
			{
				if (result)
				{
					UUITexture? largeBuffTexture = LargeBuffTexture;
					if (largeBuffTexture != null)
					{
						((UUIItem)largeBuffTexture).SetUIActive(true);
					}
				}
			});
			return;
		}
		bool flag2 = flag;
		((UUIItem)BgSprite).SetUIActive(!bMergeBuffItem && !flag2);
		((UUIItem)BarSprite).SetUIActive(!bMergeBuffItem);
		((UUIItem)BgRoundSprite).SetUIActive(bMergeBuffItem && !flag2);
		((UUIItem)BarRoundSprite).SetUIActive(bMergeBuffItem);
		SetTextureByPath(iconPath, BuffTexture, null, (bool result) =>
		{
			if (result)
			{
				UUITexture? buffTexture = BuffTexture;
				if (buffTexture != null)
				{
					((UUIItem)buffTexture).SetUIActive(true);
				}
			}
		});
		CurBarSprite = (bMergeBuffItem ? BarRoundSprite : BarSprite);
		Percent = -1f;
	}

	public override void SetNum(int num)
	{
		if (num != Num)
		{
			if (num > Num && Num > 0)
			{
				PlayTweenAnim(EChildType.AnimStart);
			}
			Num = num;
			NumText.SetText((num <= 1) ? string.Empty : num.ToString(), true);
		}
	}

	private void SetPercent(float percent)
	{
		if (percent != Percent)
		{
			Percent = percent;
			UUISprite? curBarSprite = CurBarSprite;
			if (curBarSprite != null)
			{
				curBarSprite.SetFillAmount(percent);
			}
			PlayFadeAnim(percent <= 0.2f);
		}
	}

	private void PlayFadeAnim(bool bPlay)
	{
		if (IsPlayingFadeAnim == bPlay)
		{
			return;
		}
		IsPlayingFadeAnim = bPlay;
		if (bPlay)
		{
			PlayTweenAnim(EChildType.AnimFade);
			return;
		}
		StopTweenAnim(EChildType.AnimFade);
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetAlpha(1f);
		}
	}

	private void SetBarColor(string? colorStr = null)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(colorStr))
		{
			UUISprite? curBarSprite = CurBarSprite;
			if (curBarSprite != null)
			{
				((UUIItem)curBarSprite).SetColor(FColor.FromHex(colorStr));
			}
			return;
		}
		FColor valueOrDefault = DefaultBarColor.GetValueOrDefault();
		if (!DefaultBarColor.HasValue)
		{
			valueOrDefault = FColor.FromHex("FFFFFF7F");
			DefaultBarColor = valueOrDefault;
		}
		UUISprite? curBarSprite2 = CurBarSprite;
		if (curBarSprite2 != null)
		{
			((UUIItem)curBarSprite2).SetColor(DefaultBarColor.Value);
		}
	}

	private void SetIconColor(string? colorStr = null)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (!(colorStr == IconColorStr))
		{
			IconColorStr = colorStr;
			((UUIItem)BuffTexture).SetColor((!string.IsNullOrEmpty(colorStr)) ? FColor.FromHex(colorStr) : ColorUtils.ColorWhile);
		}
	}

	public override void Tick(float delta)
	{
		if (Buff != null)
		{
			if (Buff.Duration > 0f && !AlwaysFullPercent)
			{
				SetPercent(Buff.GetRemainDuration() / Buff.Duration);
			}
			SetNum(Buff.StackCount);
		}
	}

	public override bool TickHiding(float delta)
	{
		if (AnimCloseEndTime > Time.Instance.Now)
		{
			return true;
		}
		StopTweenAnim(EChildType.AnimClose);
		SetUiActive(visibility: false);
		return false;
	}

	public override void Deactivate()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		StopTweenAnim(EChildType.AnimStart);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIItemScale(Vector.OneVector);
		}
		StopTweenAnim(EChildType.AnimClose);
		PlayFadeAnim(bPlay: false);
		SetUiActive(visibility: false);
	}

	public override void DeactivateWithCloseAnim()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		StopTweenAnim(EChildType.AnimStart);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIItemScale(Vector.OneVector);
		}
		PlayFadeAnim(bPlay: false);
		PlayTweenAnim(EChildType.AnimClose);
		AnimCloseEndTime = Time.Instance.Now + 200.0;
	}

	public override void PlayAddBuffAnim()
	{
		PlayTweenAnim(EChildType.AnimAddBuff);
	}

	protected override void OnBeforeHide()
	{
		PlayFadeAnim(bPlay: false);
	}

	protected override bool DestroyOverride()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (RootActor != null)
		{
			if (!string.IsNullOrEmpty(IconColorStr) && BuffTexture != null)
			{
				((UUIItem)BuffTexture).SetColor(ColorUtils.ColorWhile);
				IconColorStr = null;
			}
			BattleUiControl.Instance.Pool.RecycleBuffItem((AActor)(object)RootActor);
		}
		return true;
	}

	private void InitTweenAnim(EChildType componentType)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		List<ULGUIPlayTweenComponent> list = new List<ULGUIPlayTweenComponent>();
		TArray<UActorComponent> val = ((UActorComponent)GetItem((int)componentType)).GetOwner().K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			list.Add((ULGUIPlayTweenComponent)val.Get(i));
		}
		TweenAnimMap[(int)componentType] = list;
	}

	private void PlayTweenAnim(EChildType componentType)
	{
		if (!TweenAnimMap.TryGetValue((int)componentType, out List<ULGUIPlayTweenComponent> value))
		{
			return;
		}
		foreach (ULGUIPlayTweenComponent item in value)
		{
			item.Play();
		}
	}

	private void StopTweenAnim(EChildType componentType)
	{
		if (!TweenAnimMap.TryGetValue((int)componentType, out List<ULGUIPlayTweenComponent> value))
		{
			return;
		}
		foreach (ULGUIPlayTweenComponent item in value)
		{
			item.Stop();
		}
	}
}

using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Bvb;

public class PhantomArenaBattleDetailsSkillItem : UiPanelBase
{
	private class ESkillItem
	{
		public const int Icon = 0;

		public const int SettlePointText = 1;

		public const int PanelSkill = 2;

		public const int SpriteSkillCost = 3;

		public const int Content = 4;

		public const int NiagaraPoint = 5;
	}

	protected ULTweener TweenerX;

	protected ULTweener TweenerZ;

	protected FLTweenFloatSetterDynamic DelegateX;

	protected FLTweenFloatSetterDynamic DelegateZ;

	protected int SettlePoint;

	protected LevelSequencePlayer SequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUINiagara))
		};
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
		DelegateX = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(TweenCallX));
		DelegateZ = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(TweenerCallZ));
		((UUIItem)GetUiNiagara(5)).SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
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

	public void RefreshIcon(string icon)
	{
		SetTextureByPath(icon, GetTexture(0));
	}

	public void RefreshSettlePointText(int settlePoint)
	{
		SettlePoint = settlePoint;
		GetText(1).SetText(settlePoint.ToString(), true);
	}

	public int ShowWinAnim()
	{
		if (SettlePoint == 0)
		{
			return 0;
		}
		SequencePlayer?.PlayLevelSequenceByName(EPhantomBattleHeadAnim.DamageAccumulate.ToString());
		return SettlePoint;
	}

	public int GetDamage()
	{
		return SettlePoint;
	}

	public void OnAccumulateEvent(float endX, float endZ, UCurveFloat curveCommon)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (SettlePoint != 0)
		{
			((UUIItem)GetUiNiagara(5)).SetUIActive(true);
			FVectorDouble val = ((USceneComponent)GetTexture(0)).D_K2_GetComponentLocation();
			TweenerX = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, DelegateX, (float)val.X, endX, 0.3f, 0f, (LTweenEase)5);
			TweenerZ = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, DelegateZ, (float)val.Z, endZ, 0.3f, 0f, (LTweenEase)5);
			if (TweenerX != null)
			{
				TweenerX.SetEase((LTweenEase)28);
				TweenerX.SetCurveFloat(curveCommon);
				TweenerX.OnCompleteCallBack.Bind((Action)OnTweenerXEnd);
			}
			if (TweenerZ != null)
			{
				TweenerZ.SetEase((LTweenEase)28);
				TweenerZ.SetCurveFloat(curveCommon);
				TweenerZ.OnCompleteCallBack.Bind((Action)OnTweenerZEnd);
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
		FVectorDouble val = ((USceneComponent)GetUiNiagara(5)).D_K2_GetComponentLocation();
		FVectorDouble val2 = Vector.Create((double)value, val.Y, val.Z).ToUeVector(false);
		((USceneComponent)GetUiNiagara(5)).D_K2_SetWorldLocation(val2, false, ref WorldGlobal.SweepHitResult, false);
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
		FVectorDouble val = ((USceneComponent)GetUiNiagara(5)).D_K2_GetComponentLocation();
		FVectorDouble val2 = Vector.Create(val.X, val.Y, (double)value).ToUeVector(false);
		((USceneComponent)GetUiNiagara(5)).D_K2_SetWorldLocation(val2, false, ref WorldGlobal.SweepHitResult, false);
	}

	private void OnTweenerXEnd()
	{
		if (TweenerX != null)
		{
			TweenerX = null;
		}
		((UUIItem)GetUiNiagara(5)).SetUIActive(false);
	}

	private void OnTweenerZEnd()
	{
		if (TweenerZ != null)
		{
			TweenerZ = null;
		}
	}
}

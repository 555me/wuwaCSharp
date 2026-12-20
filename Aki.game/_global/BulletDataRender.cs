using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;

public class BulletDataRender
{
	private readonly SReBulletDataPerformance? Data;

	private Nullable VictimCameraShakeOnHitInternal;

	private Nullable AttackerCameraShakeOnHitInternal;

	private Dictionary<EBulletHitEffect, FName>? EffectOnHitInternal;

	private string? AudioOnHitInternal;

	private Dictionary<EBulletEffectOnHitType, BulletHitEffectConf>? EffectOnHitConfInternal;

	private Nullable EffectBulletInternal;

	private Dictionary<int, string>? EffectBulletParamsInternal;

	private bool? EffectStopInsteadDestroyInternal;

	private bool? HandOverParentEffectInternal;

	private int? CameraShakeCountMaxInternal;

	private Dictionary<EBulletSpecificEffect, FName>? SpecialEffectInternal;

	private Nullable AttackerCameraShakeOnStartInternal;

	private bool? CameraShakeToSummonOwnerInternal;

	private Nullable AttackerCameraShakeOnHitWeakPointInternal;

	private bool? AiControlEffectiveInternal;

	private Nullable OnHitMaterialEffectInternal;

	public FName VictimCameraShakeOnHit
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (!VictimCameraShakeOnHitInternal.HasValue)
			{
				VictimCameraShakeOnHitInternal = ((FSoftObjectPtr)Data.命中时受击者震屏).GetAssetPathName();
			}
			return VictimCameraShakeOnHitInternal.Value;
		}
	}

	public FName AttackerCameraShakeOnHit
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (!AttackerCameraShakeOnHitInternal.HasValue)
			{
				AttackerCameraShakeOnHitInternal = ((FSoftObjectPtr)Data.命中时攻击者震屏).GetAssetPathName();
			}
			return AttackerCameraShakeOnHitInternal.Value;
		}
	}

	public Dictionary<EBulletHitEffect, FName> EffectOnHit
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			if (EffectOnHitInternal == null)
			{
				EffectOnHitInternal = new Dictionary<EBulletHitEffect, FName>();
				Enumerator<TEnumAsByte<EBulletHitEffect>, TSoftObjectPtr<UObject>> enumerator = Data.命中特效DA.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						var (val3, val4) = enumerator.Current;
						EffectOnHitInternal.Add(TEnumAsByte<EBulletHitEffect>.op_Implicit(val3), ((FSoftObjectPtr)val4).GetAssetPathName());
					}
				}
				finally
				{
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
				}
			}
			return EffectOnHitInternal;
		}
	}

	public string AudioOnHit
	{
		get
		{
			if (AudioOnHitInternal == null)
			{
				AudioOnHitInternal = Data.命中音效;
			}
			return AudioOnHitInternal;
		}
	}

	public Dictionary<EBulletEffectOnHitType, BulletHitEffectConf> EffectOnHitConf
	{
		get
		{
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			if (EffectOnHitConfInternal == null)
			{
				EffectOnHitConfInternal = new Dictionary<EBulletEffectOnHitType, BulletHitEffectConf>();
				TArray<SBulletEffectOnHitConf> 命中特效配置 = Data.命中特效配置;
				int num = 命中特效配置.Num();
				for (int i = 0; i < num; i++)
				{
					SBulletEffectOnHitConf sBulletEffectOnHitConf = 命中特效配置.Get(i);
					BulletHitEffectConf value = new BulletHitEffectConf(sBulletEffectOnHitConf);
					EffectOnHitConfInternal.Add((EBulletEffectOnHitType)TEnumAsByte<AkiClient.Game.Aki.Core.Fight.EBulletEffectOnHitType>.op_Implicit(sBulletEffectOnHitConf.类型), value);
				}
			}
			return EffectOnHitConfInternal;
		}
	}

	public FName EffectBullet
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (!EffectBulletInternal.HasValue)
			{
				EffectBulletInternal = ((FSoftObjectPtr)Data.子弹特效DA).GetAssetPathName();
			}
			return EffectBulletInternal.Value;
		}
	}

	public Dictionary<int, string> EffectBulletParams
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			if (EffectBulletParamsInternal == null)
			{
				EffectBulletParamsInternal = new Dictionary<int, string>();
				Enumerator<TEnumAsByte<AkiClient.Game.Aki.Core.Fight.EBulletEffectParam>, string> enumerator = Data.子弹特效DA参数.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						var (val2, value) = enumerator.Current;
						EffectBulletParamsInternal.Add(TEnumAsByte<AkiClient.Game.Aki.Core.Fight.EBulletEffectParam>.op_Implicit(val2), value);
					}
				}
				finally
				{
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
				}
			}
			return EffectBulletParamsInternal;
		}
	}

	public bool EffectStopInsteadDestroy
	{
		get
		{
			if (!EffectStopInsteadDestroyInternal.HasValue)
			{
				EffectStopInsteadDestroyInternal = Data.子弹销毁调用子弹停止特效;
			}
			return EffectStopInsteadDestroyInternal.Value;
		}
	}

	public bool HandOverParentEffect
	{
		get
		{
			if (!HandOverParentEffectInternal.HasValue)
			{
				HandOverParentEffectInternal = Data.接手父子弹的特效;
			}
			return HandOverParentEffectInternal.Value;
		}
	}

	public int CameraShakeCountMax
	{
		get
		{
			if (!CameraShakeCountMaxInternal.HasValue)
			{
				CameraShakeCountMaxInternal = Data.最大震动次数;
			}
			return CameraShakeCountMaxInternal.Value;
		}
	}

	public Dictionary<EBulletSpecificEffect, FName> SpecialEffect
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			if (SpecialEffectInternal == null)
			{
				SpecialEffectInternal = new Dictionary<EBulletSpecificEffect, FName>();
				Enumerator<TEnumAsByte<EBulletSpecificEffect>, TSoftObjectPtr<UObject>> enumerator = Data.特殊特效DA.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						var (val3, val4) = enumerator.Current;
						SpecialEffectInternal.Add(TEnumAsByte<EBulletSpecificEffect>.op_Implicit(val3), ((FSoftObjectPtr)val4).GetAssetPathName());
					}
				}
				finally
				{
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
				}
			}
			return SpecialEffectInternal;
		}
	}

	public FName AttackerCameraShakeOnStart
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (!AttackerCameraShakeOnStartInternal.HasValue)
			{
				AttackerCameraShakeOnStartInternal = ((FSoftObjectPtr)Data.生成时攻击者震屏).GetAssetPathName();
			}
			return AttackerCameraShakeOnStartInternal.Value;
		}
	}

	public bool CameraShakeToSummonOwner
	{
		get
		{
			if (!CameraShakeToSummonOwnerInternal.HasValue)
			{
				CameraShakeToSummonOwnerInternal = Data.震屏关联到召唤兽主人;
			}
			return CameraShakeToSummonOwnerInternal.Value;
		}
	}

	public FName AttackerCameraShakeOnHitWeakPoint
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (!AttackerCameraShakeOnHitWeakPointInternal.HasValue)
			{
				AttackerCameraShakeOnHitWeakPointInternal = ((FSoftObjectPtr)Data.命中弱点时攻击者震屏).GetAssetPathName();
			}
			return AttackerCameraShakeOnHitWeakPointInternal.Value;
		}
	}

	public bool AiControlEffective
	{
		get
		{
			if (!AiControlEffectiveInternal.HasValue)
			{
				AiControlEffectiveInternal = Data.AI控制时生效;
			}
			return AiControlEffectiveInternal.Value;
		}
	}

	public FName OnHitMaterialEffect
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (!OnHitMaterialEffectInternal.HasValue)
			{
				OnHitMaterialEffectInternal = ((FSoftObjectPtr)Data.受击闪白).GetAssetPathName();
			}
			return OnHitMaterialEffectInternal.Value;
		}
	}

	public BulletDataRender(SReBulletDataPerformance data)
	{
		Data = data;
	}

	public bool Preload()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		_ = EffectBullet;
		_ = HandOverParentEffect;
		_ = CameraShakeCountMax;
		_ = SpecialEffect;
		_ = AttackerCameraShakeOnStart;
		_ = AudioOnHit;
		_ = EffectBulletParams;
		_ = EffectOnHit;
		_ = EffectOnHitConf;
		_ = VictimCameraShakeOnHit;
		_ = AttackerCameraShakeOnHit;
		_ = EffectStopInsteadDestroy;
		_ = CameraShakeToSummonOwner;
		_ = AttackerCameraShakeOnHitWeakPoint;
		_ = AiControlEffective;
		_ = OnHitMaterialEffect;
		return true;
	}
}

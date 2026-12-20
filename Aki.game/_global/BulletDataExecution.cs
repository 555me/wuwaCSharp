using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;

public class BulletDataExecution
{
	private readonly SReBulletDataExe? Data;

	private bool GbGroupInternalInit;

	private List<LogicDataBase>? GbDataListInternal;

	public bool MovementReplaced;

	public int ReboundBitMask;

	public List<ECamp>? SupportCamp;

	private bool HasReboundInternal;

	private bool HasCollisionInternal;

	private UKuroBpDataAssetGroup? ActionGroup;

	private bool TagIdOnVictimEnterInit;

	private int[]? TagIdOnVictimEnterInternal;

	private long[]? GeIdApplyToVictimInternal;

	private bool? WaitEnterGeReplyInternal;

	private Nullable SendGameplayEventTagToVictimInternal;

	private long[]? SendGeIdToVictimInternal;

	private long[]? SendGeIdToRoleInGameInternal;

	private Nullable SendGameplayEventTagToAttackerInternal;

	private long[]? SendGeIdToAttackerInternal;

	private Nullable SendGameplayEventTagToAttackerOnEndInternal;

	private long[]? EnergyRecoverGeIdsInternal;

	private Nullable SendGameplayEventTagToAttackerOnStartInternal;

	public List<LogicDataBase>? GbDataList
	{
		get
		{
			InitGbGroup();
			return GbDataListInternal;
		}
	}

	public bool HasRebound => HasReboundInternal;

	public bool HasCollision => HasCollisionInternal;

	public int[]? TagIdOnVictimEnter
	{
		get
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			if (!TagIdOnVictimEnterInit)
			{
				TagIdOnVictimEnterInit = true;
				SReBulletDataExe? data = Data;
				TArray<FGameplayTag> val = ((data != null) ? data.受击对象进入添加Tag.GameplayTags : null);
				int num = val?.Num() ?? 0;
				if (num > 0)
				{
					TagIdOnVictimEnterInternal = new int[num];
					for (int i = 0; i < num; i++)
					{
						FGameplayTag val2 = val.Get(i);
						TagIdOnVictimEnterInternal[i] = GameplayTagExtensions.TagId(val2);
					}
				}
			}
			return TagIdOnVictimEnterInternal;
		}
	}

	public long[] GeIdApplyToVictim
	{
		get
		{
			if (GeIdApplyToVictimInternal == null)
			{
				TArray<long> 受击对象进入应用的GE的Id = Data.受击对象进入应用的GE的Id;
				GeIdApplyToVictimInternal = new long[受击对象进入应用的GE的Id.Count];
				TArrayExtensions.AsSpan<long>(受击对象进入应用的GE的Id).CopyTo(GeIdApplyToVictimInternal);
			}
			return GeIdApplyToVictimInternal;
		}
	}

	public bool WaitEnterGeReply
	{
		get
		{
			if (!WaitEnterGeReplyInternal.HasValue)
			{
				WaitEnterGeReplyInternal = Data.等待回包过程中不重复触发进入GE;
			}
			return WaitEnterGeReplyInternal.Value;
		}
	}

	public FGameplayTag SendGameplayEventTagToVictim
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (!SendGameplayEventTagToVictimInternal.HasValue)
			{
				SendGameplayEventTagToVictimInternal = Data.命中后对受击者发射GameplayEvent标签;
			}
			return SendGameplayEventTagToVictimInternal.Value;
		}
	}

	public long[] SendGeIdToVictim
	{
		get
		{
			if (SendGeIdToVictimInternal == null)
			{
				TArray<long> 命中后对受击者应用GE的Id = Data.命中后对受击者应用GE的Id;
				SendGeIdToVictimInternal = new long[命中后对受击者应用GE的Id.Num()];
				TArrayExtensions.AsSpan<long>(命中后对受击者应用GE的Id).CopyTo(SendGeIdToVictimInternal);
			}
			return SendGeIdToVictimInternal;
		}
	}

	public long[] SendGeIdToRoleInGame
	{
		get
		{
			if (SendGeIdToRoleInGameInternal == null)
			{
				TArray<long> 命中后对在场上角色应用的GE的Id = Data.命中后对在场上角色应用的GE的Id;
				SendGeIdToRoleInGameInternal = new long[命中后对在场上角色应用的GE的Id.Num()];
				TArrayExtensions.AsSpan<long>(命中后对在场上角色应用的GE的Id).CopyTo(SendGeIdToRoleInGameInternal);
			}
			return SendGeIdToRoleInGameInternal;
		}
	}

	public FGameplayTag SendGameplayEventTagToAttacker
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (!SendGameplayEventTagToAttackerInternal.HasValue)
			{
				SendGameplayEventTagToAttackerInternal = Data.命中后对攻击者发射GameplayEvent标签;
			}
			return SendGameplayEventTagToAttackerInternal.Value;
		}
	}

	public long[] SendGeIdToAttacker
	{
		get
		{
			if (SendGeIdToAttackerInternal == null)
			{
				TArray<long> 命中后对攻击者应用GE的Id = Data.命中后对攻击者应用GE的Id;
				SendGeIdToAttackerInternal = new long[命中后对攻击者应用GE的Id.Num()];
				TArrayExtensions.AsSpan<long>(命中后对攻击者应用GE的Id).CopyTo(SendGeIdToAttackerInternal);
			}
			return SendGeIdToAttackerInternal;
		}
	}

	public FGameplayTag SendGameplayEventTagToAttackerOnEnd
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (!SendGameplayEventTagToAttackerOnEndInternal.HasValue)
			{
				SendGameplayEventTagToAttackerOnEndInternal = Data.结束时对攻击者发射GameplayEvent标签;
			}
			return SendGameplayEventTagToAttackerOnEndInternal.Value;
		}
	}

	public long[] EnergyRecoverGeIds
	{
		get
		{
			if (EnergyRecoverGeIdsInternal == null)
			{
				TArray<long> 能量恢复类GE数组的Id = Data.能量恢复类GE数组的Id;
				EnergyRecoverGeIdsInternal = new long[能量恢复类GE数组的Id.Num()];
				TArrayExtensions.AsSpan<long>(能量恢复类GE数组的Id).CopyTo(EnergyRecoverGeIdsInternal);
			}
			return EnergyRecoverGeIdsInternal;
		}
	}

	public FGameplayTag SendGameplayEventTagToAttackerOnStart
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (!SendGameplayEventTagToAttackerOnStartInternal.HasValue)
			{
				SendGameplayEventTagToAttackerOnStartInternal = Data.生成时对攻击者发射GameplayEvent标签;
			}
			return SendGameplayEventTagToAttackerOnStartInternal.Value;
		}
	}

	public void InitGbGroup()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (GbGroupInternalInit)
		{
			return;
		}
		GbGroupInternalInit = true;
		FName assetPathName = ((FSoftObjectPtr)Data.GB组).GetAssetPathName();
		if (!(assetPathName != FName.NAME_None))
		{
			return;
		}
		ActionGroup = ResourceSystem.Instance.Load<UKuroBpDataAssetGroup>(((object)assetPathName/*cast due to constrained. prefix*/).ToString(), "js_undefined");
		UKuroBpDataAssetGroup? actionGroup = ActionGroup;
		TArray<UKuroBpDataAsset> val = ((actionGroup != null) ? actionGroup.Data : null);
		int num = val?.Num() ?? 0;
		if (num <= 0)
		{
			return;
		}
		GbDataListInternal = new List<LogicDataBase>();
		SupportCamp = new List<ECamp>();
		ReboundBitMask = 0;
		for (int i = 0; i < num; i++)
		{
			LogicDataBase logicDataBase = val.Get(i) as LogicDataBase;
			GbDataListInternal.Add(logicDataBase);
			if (!HasReboundInternal && logicDataBase is LogicDataRebound)
			{
				HasReboundInternal = true;
			}
			if (!HasCollisionInternal && logicDataBase is LogicDataBulletCollision)
			{
				HasCollisionInternal = true;
			}
		}
	}

	public BulletDataExecution(SReBulletDataExe data)
	{
		Data = data;
	}

	public void PreloadGbGroup()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (GbGroupInternalInit)
		{
			return;
		}
		FName assetPathName = ((FSoftObjectPtr)Data.GB组).GetAssetPathName();
		if (assetPathName != FName.NAME_None)
		{
			ResourceSystem.Instance.LoadAsync<UKuroBpDataAssetGroup>(((object)assetPathName/*cast due to constrained. prefix*/).ToString(), (Action<UKuroBpDataAssetGroup, string>)((UKuroBpDataAssetGroup? asset, string _) =>
			{
				InitGbGroup();
			}), 100, "js_undefined");
		}
	}

	public bool Preload()
	{
		PreloadGbGroup();
		return true;
	}
}

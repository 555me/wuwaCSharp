using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickHack;

public abstract class QuickHackBaseOnScreenTargetSelector : QuickHackTargetSelector
{
	protected EEntityTypeQuery EntityTypeQuery = (EEntityTypeQuery)192;

	protected EQuickHackTargetType TargetHackType;

	private readonly List<EntityHandle> EntitiesInRange = new List<EntityHandle>();

	private readonly HashSet<EntityHandle> TargetSet = new HashSet<EntityHandle>();

	private IQuickHackOnScreenTargetInfo? OnScreenTargetInfo;

	private IQuickHackLockTargetInfo? LockTargetInfo;

	private bool LockIgnoreCheckOnScreen;

	private readonly Vector StartLocation = Vector.Create();

	private readonly Vector2D ScreenPos = Vector2D.Create();

	private readonly Vector TempVector = Vector.Create();

	public override void Init(int selectRange, int selectScreenRadius)
	{
		base.Init(selectRange, selectScreenRadius);
		OnInit();
	}

	public override void Clear()
	{
		EntitiesInRange.Clear();
		TargetSet.Clear();
		LockTargetInfo = null;
		OnScreenTargetInfo = null;
		LockIgnoreCheckOnScreen = false;
	}

	public override bool UpdateTargetInfo(float delta)
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		if (LockTargetInfo == null)
		{
			LockTargetInfo = new QuickHackLockTargetInfo
			{
				HackType = null,
				Targets = TargetSet
			};
		}
		if (OnScreenTargetInfo == null)
		{
			OnScreenTargetInfo = new QuickHackOnScreenTargetInfo
			{
				TargetIdToIndexMap = new Dictionary<int, int>(),
				Targets = new List<EntityHandle>(),
				SignedScreenDistSquaredList = new List<double>(),
				DistSquaredList = new List<double>()
			};
		}
		Dictionary<int, int> targetIdToIndexMap = OnScreenTargetInfo.TargetIdToIndexMap;
		List<EntityHandle> targets = OnScreenTargetInfo.Targets;
		List<double> signedScreenDistSquaredList = OnScreenTargetInfo.SignedScreenDistSquaredList;
		List<double> distSquaredList = OnScreenTargetInfo.DistSquaredList;
		targetIdToIndexMap.Clear();
		targets.Clear();
		signedScreenDistSquaredList.Clear();
		distSquaredList.Clear();
		FVectorDouble val = Global.CharacterCameraManager.D_GetCameraLocation();
		bool result = false;
		foreach (EntityHandle item2 in new HashSet<EntityHandle>(TargetSet))
		{
			if (!CheckEntityValid(item2))
			{
				TargetSet.Remove(item2);
				result = true;
			}
		}
		StartLocation.FromUeVector(ref val);
		CreatureModel.Instance.GetEntitiesInRangeWithLocation(StartLocation, SelectRange, EntityTypeQuery, EntitiesInRange);
		bool lockIgnoreCheckOnScreen = LockIgnoreCheckOnScreen;
		foreach (EntityHandle item3 in EntitiesInRange)
		{
			if (CheckEntityValid(item3))
			{
				FVectorDouble entityLocation = GetEntityLocation(item3);
				bool flag = ProjectWorldToScreen(entityLocation, ScreenPos);
				double num = ScreenPos.SizeSquared();
				bool flag2 = CheckEntityRendered(item3);
				if ((lockIgnoreCheckOnScreen || ((flag2 && num < (double)ScreenRadiusSquared) & flag)) && !TargetSet.Contains(item3))
				{
					TargetSet.Add(item3);
					result = true;
				}
				if (flag2 && flag)
				{
					bool flag3 = ScreenPos.X <= 0.0;
					TempVector.FromUeVector(ref entityLocation);
					TempVector.SubtractionEqual(StartLocation);
					double item = TempVector.SizeSquared();
					int count = targets.Count;
					targetIdToIndexMap[item3.Id] = count;
					targets.Add(item3);
					signedScreenDistSquaredList.Add(flag3 ? (0.0 - num) : num);
					distSquaredList.Add(item);
				}
			}
		}
		LockTargetInfo.HackType = ((TargetSet.Count > 0) ? new EQuickHackTargetType?(TargetHackType) : ((EQuickHackTargetType?)null));
		return result;
	}

	public override IQuickHackLockTargetInfo GetLockTargetInfo()
	{
		if (LockTargetInfo == null)
		{
			LockTargetInfo = new QuickHackLockTargetInfo
			{
				HackType = null,
				Targets = TargetSet
			};
		}
		return LockTargetInfo;
	}

	public override IQuickHackOnScreenTargetInfo GetOnScreenTargetInfo()
	{
		if (OnScreenTargetInfo == null)
		{
			OnScreenTargetInfo = new QuickHackOnScreenTargetInfo
			{
				TargetIdToIndexMap = new Dictionary<int, int>(),
				Targets = new List<EntityHandle>(),
				SignedScreenDistSquaredList = new List<double>(),
				DistSquaredList = new List<double>()
			};
		}
		return OnScreenTargetInfo;
	}

	public override void OnExecuteExtraEffect(EQuickHackSkillExtraEffect type)
	{
		if (type == EQuickHackSkillExtraEffect.SelectTargetIgnoreCheckOnScreen)
		{
			LockIgnoreCheckOnScreen = true;
		}
	}

	protected abstract void OnInit();

	protected abstract bool CheckEntityValid(EntityHandle entityHandle);

	protected abstract bool CheckEntityRendered(EntityHandle entityHandle);

	protected abstract FVectorDouble GetEntityLocation(EntityHandle entityHandle);

	protected QuickHackBaseOnScreenTargetSelector()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
	}
}

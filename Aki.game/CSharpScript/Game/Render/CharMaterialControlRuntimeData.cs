using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialContainer;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class CharMaterialControlRuntimeData
{
	public int Id;

	public CharMaterialControlDataCache? DataCache;

	public UObject? UserData;

	public double CurrentTimeCounter;

	public double WholeLoopTimeCounter;

	public InterpolateFactor? InterpolateFactor;

	public double LoopTimeCounter;

	public Dictionary<string, List<int>>? SpecifiedMaterialIndexMap;

	public bool SelectedAllParts;

	public bool ReadyToDie;

	public bool IsDead;

	public EMaterialControllerEffectState EffectState;

	public bool HasReverted;

	private bool HasUpdated;

	public UMaterialInstanceDynamic? ReplaceMaterial;

	public Nullable MotionStartLocation;

	public USkeletalMeshComponent? TargetSkeletalMesh;

	public List<double>? MotionEndLocation;

	private Stat? DestroyCallbackStat;

	public double LastUpdateTime;

	private HashSet<Action<int>>? DestroyCallbackSet;

	public void Init(int id, PD_CharacterControllerData_C data, UObject? userData)
	{
		Id = id;
		DataCache = CharMaterialControlDataCacheMgr.Instance.GetOrCreateDataCache(data);
		CurrentTimeCounter = 0.0;
		WholeLoopTimeCounter = 0.0;
		LoopTimeCounter = 0.0;
		UserData = userData;
		InterpolateFactor = new InterpolateFactor();
		InterpolateFactor.Type = EInterpolateRangeType.Start;
		InterpolateFactor.Factor = 0f;
		HasReverted = false;
		IsDead = false;
		ReadyToDie = false;
		HasUpdated = !data.UpdateAtLeastOneFrame;
		SelectedAllParts = false;
		SpecifiedMaterialIndexMap = new Dictionary<string, List<int>>();
		ReplaceMaterial = null;
		DestroyCallbackSet = null;
		DestroyCallbackStat = Stat.CreateNoFlameGraph("[CharMaterialControlRuntimeData.Destroy] Path:" + DataCache.DataName, "", "");
		LastUpdateTime = Time.Instance.NowSeconds;
	}

	public void Destroy()
	{
		CharMaterialControlDataCacheMgr.Instance.RecycleDataCache(DataCache.DataName);
		DataCache = null;
		if (DestroyCallbackSet == null || DestroyCallbackSet == null)
		{
			return;
		}
		foreach (Action<int> item in DestroyCallbackSet)
		{
			item(Id);
		}
		ClearDestroyCallback();
	}

	public void ClearDestroyCallback()
	{
		DestroyCallbackSet = null;
	}

	public bool AddDestroyCallback(Action<int> callback)
	{
		if (callback == null)
		{
			return false;
		}
		if (DestroyCallbackSet == null)
		{
			DestroyCallbackSet = new HashSet<Action<int>>();
		}
		if (DestroyCallbackSet.Contains(callback))
		{
			return false;
		}
		DestroyCallbackSet.Add(callback);
		return true;
	}

	public bool RemoveDestroyCallback(Action<int> callback)
	{
		if (callback == null)
		{
			return false;
		}
		if (DestroyCallbackSet == null)
		{
			return false;
		}
		return DestroyCallbackSet.Remove(callback);
	}

	public void SetSpecifiedMaterialIndex(CharMaterialContainer materialContainer)
	{
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		SelectedAllParts = DataCache.SpecifiedSlotType == ECharacterSlotSpecifiedType.All && DataCache.SpecifiedParts == null && DataCache.CustomPartNames == null && DataCache.CustomExcludePartNames == null;
		List<string> list = null;
		if (DataCache.SpecifiedBodyType == ECharacterBodySpecifiedType.All)
		{
			list = new List<string>();
			foreach (string key in materialContainer.AllBodyInfoList.Keys)
			{
				list.Add(key);
			}
		}
		else if (DataCache.SpecifiedBodyType == ECharacterBodySpecifiedType.External)
		{
			list = new List<string>();
			PD_CharacterControllerData_C? data = DataCache.Data;
			TArray<FName> val = ((data != null) ? ((UKuroMaterialControllerDataAsset)data).ExtraBodyNames : null);
			if (val != null)
			{
				Enumerator<FName> enumerator2 = val.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						list.Add(((object)enumerator2.Current/*cast due to constrained. prefix*/).ToString());
					}
				}
				finally
				{
					((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
				}
			}
		}
		else
		{
			string[] bodyNamesByBodyType = RenderConfig.GetBodyNamesByBodyType(DataCache.SpecifiedBodyType.Value);
			list = ((bodyNamesByBodyType == null) ? null : new List<string>(bodyNamesByBodyType));
		}
		if (list == null || list.Count == 0)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			string text = list[i];
			if (!materialContainer.AllBodyInfoList.TryGetValue(text, out CharBodyInfo value))
			{
				continue;
			}
			ECharacterBodyType? bodyType = value.BodyType;
			if ((bodyType == ECharacterBodyType.Weapon && DataCache.WeaponCases != null && !DataCache.WeaponCases.Contains(text)) || (bodyType == ECharacterBodyType.Other && DataCache.OtherCases != null && !DataCache.OtherCases.Contains(text)))
			{
				continue;
			}
			int[] array = value.SpecifiedSlotList[(uint)DataCache.SpecifiedSlotType.Value];
			List<int> list2 = new List<int>();
			foreach (int num in array)
			{
				CharMaterialSlot charMaterialSlot = value.MaterialSlotList[num];
				bool flag = false;
				bool flag2 = true;
				ECharacterMeshPart[] specifiedParts = DataCache.SpecifiedParts;
				if (specifiedParts != null)
				{
					int num2 = specifiedParts.Length;
					if (num2 > 0)
					{
						flag2 = false;
						for (int k = 0; k < num2; k++)
						{
							if (charMaterialSlot.MaterialPartType == specifiedParts[k])
							{
								flag = true;
								break;
							}
						}
					}
				}
				string[] customPartNames = DataCache.CustomPartNames;
				if (customPartNames != null)
				{
					int num3 = customPartNames.Length;
					if (num3 > 0)
					{
						flag2 = false;
						for (int l = 0; l < num3; l++)
						{
							if (charMaterialSlot.SlotName.Contains(customPartNames[l]))
							{
								flag = true;
								break;
							}
						}
					}
				}
				if (!flag && !flag2)
				{
					continue;
				}
				flag = true;
				string[] customExcludePartNames = DataCache.CustomExcludePartNames;
				if (customExcludePartNames != null)
				{
					int num4 = customExcludePartNames.Length;
					if (num4 > 0)
					{
						for (int m = 0; m < num4; m++)
						{
							if (charMaterialSlot.SlotName.Contains(customExcludePartNames[m]))
							{
								flag = false;
								break;
							}
						}
					}
				}
				if (flag)
				{
					list2.Add(num);
				}
			}
			SpecifiedMaterialIndexMap[text] = list2;
		}
	}

	public void UpdateState(double delta, float timeDilation)
	{
		if (IsDead)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("id", Id);
			buffer[1] = ("updated", HasUpdated);
			buffer[2] = ("data", DataCache.DataName);
			instance.Error((ELogModule)77, (ELogAuthor)41, "RuntimeData UpdateState: 已经结束的效果，还在更新", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			if (DataCache.DataType == ECharacterControllerType.Manual)
			{
				return;
			}
			if (DataCache.WholeLoopTime <= 0f)
			{
				Log.Instance.Error((ELogModule)77, (ELogAuthor)41, "材质控制器的总时长需大于0", new ReadOnlySpan<(string, object)>(("data", (object)DataCache.DataName)));
				IsDead = true;
			}
			else if (DataCache.DataType == ECharacterControllerType.Runtime && DataCache.DataLoopTime <= 0f)
			{
				Log.Instance.Error((ELogModule)77, (ELogAuthor)41, "Runtime类型材质控制器的Loop时长需大于0", new ReadOnlySpan<(string, object)>(("data", (object)DataCache.DataName)));
				IsDead = true;
			}
			else if (DataCache.IgnoreTimeDilation || !RenderModuleController.Instance.IsGamePaused)
			{
				double num = delta;
				if (!DataCache.IgnoreTimeDilation)
				{
					num = delta * (double)timeDilation;
				}
				InitInterpolateType(num);
				CurrentTimeCounter += num;
				WholeLoopTimeCounter += num;
				LoopTimeCounter += num;
				float specifiedLoopTime = GetSpecifiedLoopTime(InterpolateFactor.Type);
				LoopTimeCounter %= specifiedLoopTime;
				InterpolateFactor.Factor = (float)RenderUtil.Clamp(LoopTimeCounter / (double)specifiedLoopTime, 0.0, 1.0);
				if (DataCache.DataType == ECharacterControllerType.Timeline && CurrentTimeCounter >= (double)DataCache.WholeLoopTime - num && HasUpdated)
				{
					IsDead = true;
				}
				HasUpdated = true;
				if (ReadyToDie && CurrentTimeCounter >= (double)DataCache.DataLoopEnd)
				{
					IsDead = true;
				}
			}
		}
	}

	public void RequestEffectStateEnter()
	{
		if (EffectState == EMaterialControllerEffectState.Reverted)
		{
			EffectState = EMaterialControllerEffectState.PendingEnter;
		}
		else if (EffectState == EMaterialControllerEffectState.PendingRevert)
		{
			EffectState = EMaterialControllerEffectState.Entered;
		}
	}

	public void RequestEffectStateRevert()
	{
		if (EffectState == EMaterialControllerEffectState.Entered)
		{
			EffectState = EMaterialControllerEffectState.PendingRevert;
		}
		else if (EffectState == EMaterialControllerEffectState.PendingEnter)
		{
			EffectState = EMaterialControllerEffectState.Reverted;
		}
	}

	public void UpdateEffect(CharMaterialContainer materialContainer)
	{
		if (IsDead)
		{
			RequestEffectStateRevert();
		}
		if (EffectState != EMaterialControllerEffectState.Reverted)
		{
			if (EffectState == EMaterialControllerEffectState.PendingEnter)
			{
				materialContainer.StateEnter(this);
				EffectState = EMaterialControllerEffectState.Entered;
				materialContainer.StateUpdate(this);
			}
			else if (EffectState == EMaterialControllerEffectState.PendingRevert)
			{
				materialContainer.StateRevert(this);
				EffectState = EMaterialControllerEffectState.Reverted;
			}
			else
			{
				materialContainer.StateUpdate(this);
			}
		}
	}

	private void InitInterpolateType(double delta)
	{
		float dataLoopStart = DataCache.DataLoopStart;
		float dataLoopTime = DataCache.DataLoopTime;
		if (!ReadyToDie && WholeLoopTimeCounter <= (double)dataLoopStart - delta)
		{
			if (InterpolateFactor.Type != EInterpolateRangeType.Start)
			{
				LoopTimeCounter = 0.0;
			}
			InterpolateFactor.Type = EInterpolateRangeType.Start;
		}
		else if (!ReadyToDie && WholeLoopTimeCounter <= (double)(dataLoopStart + dataLoopTime) - delta)
		{
			if (InterpolateFactor.Type != EInterpolateRangeType.Loop)
			{
				LoopTimeCounter = 0.0;
			}
			InterpolateFactor.Type = EInterpolateRangeType.Loop;
		}
		else if (WholeLoopTimeCounter <= (double)DataCache.WholeLoopTime)
		{
			if (InterpolateFactor.Type != EInterpolateRangeType.End)
			{
				LoopTimeCounter = 0.0;
			}
			if (!ReadyToDie && DataCache.DataType == ECharacterControllerType.Runtime)
			{
				InterpolateFactor.Type = EInterpolateRangeType.Loop;
				WholeLoopTimeCounter -= dataLoopTime;
			}
			else
			{
				InterpolateFactor.Type = EInterpolateRangeType.End;
			}
		}
	}

	public void SetReadyToDie()
	{
		ReadyToDie = true;
		if (InterpolateFactor.Type == EInterpolateRangeType.End)
		{
			double num = (double)DataCache.WholeLoopTime - WholeLoopTimeCounter;
			if (num < (double)DataCache.DataLoopEnd)
			{
				CurrentTimeCounter = (double)DataCache.DataLoopEnd - num;
				return;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("leftTime", num);
			buffer[1] = ("WholeLoopTimeCounter", WholeLoopTimeCounter);
			buffer[2] = ("WholeLoopTime", DataCache.WholeLoopTime);
			buffer[3] = ("DataLoopEnd", DataCache.DataLoopEnd);
			instance.Error((ELogModule)77, (ELogAuthor)41, "SetReadyToDie: End阶段的剩余时间小于End时间", (ReadOnlySpan<(string, object)>)buffer);
		}
		CurrentTimeCounter = 0.0;
	}

	public void SetProgress(float progress)
	{
		if (DataCache.DataType == ECharacterControllerType.Manual)
		{
			float num = MathUtils.Instance.Clamp(progress, 0f, 1f);
			float progress2 = DataCache.WholeLoopTime * num;
			InitInterpolateTypeManual(progress2);
		}
	}

	private void InitInterpolateTypeManual(float progress)
	{
		float dataLoopStart = DataCache.DataLoopStart;
		float dataLoopTime = DataCache.DataLoopTime;
		if (progress <= dataLoopStart)
		{
			InterpolateFactor.Type = EInterpolateRangeType.Start;
			InterpolateFactor.Factor = (float)MathUtils.Instance.SafeDivide((double)progress, (double)dataLoopStart);
		}
		else if (progress <= dataLoopStart + dataLoopTime)
		{
			InterpolateFactor.Type = EInterpolateRangeType.Loop;
			InterpolateFactor.Factor = (float)MathUtils.Instance.SafeDivide((double)(progress - dataLoopStart), (double)dataLoopTime);
		}
		else if (progress <= DataCache.WholeLoopTime)
		{
			InterpolateFactor.Type = EInterpolateRangeType.End;
			InterpolateFactor.Factor = (float)MathUtils.Instance.SafeDivide((double)(progress - dataLoopStart - dataLoopTime), (double)DataCache.DataLoopEnd);
		}
		InterpolateFactor.Factor = MathUtils.Instance.Clamp(InterpolateFactor.Factor, 0f, 1f);
	}

	public float GetSpecifiedLoopTime(EInterpolateRangeType interpolateType)
	{
		return interpolateType switch
		{
			EInterpolateRangeType.Start => DataCache.DataLoopStart, 
			EInterpolateRangeType.Loop => DataCache.DataLoopTime, 
			EInterpolateRangeType.End => DataCache.DataLoopEnd, 
			_ => 0f, 
		};
	}
}

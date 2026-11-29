using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class CharMaterialControlRuntimeDataGroup
{
	public CharRenderingComponent? CharRenderingComponent;

	public PD_CharacterControllerDataGroup_C? DataGroup;

	public USkeletalMeshComponent? AnimObject;

	public bool IsDead;

	public Dictionary<PD_CharacterControllerData_C, float>? DataMap;

	private List<PD_CharacterControllerData_C>? TempRemoveList;

	private List<int>? MaterialHandles;

	private List<int>? TempMaterialHandles;

	private float WholeSpawnTime;

	private bool HaveRuntimeData;

	private bool IgnoreTimeDilation;

	public void Init(CharRenderingComponent charRenderingComponent, PD_CharacterControllerDataGroup_C dataGroup, USkeletalMeshComponent? animObject = null)
	{
		CharRenderingComponent = charRenderingComponent;
		DataGroup = dataGroup;
		DataMap = new Dictionary<PD_CharacterControllerData_C, float>();
		TempRemoveList = new List<PD_CharacterControllerData_C>();
		MaterialHandles = new List<int>();
		TempMaterialHandles = new List<int>();
		IsDead = false;
		AnimObject = animObject;
		WholeSpawnTime = 0f;
		HaveRuntimeData = false;
		MapUtils.ForEach<PD_CharacterControllerData_C, float>(DataGroup.DataMap, (Action<PD_CharacterControllerData_C, float>)((PD_CharacterControllerData_C key, float value) =>
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			if (WholeSpawnTime < value)
			{
				WholeSpawnTime = value;
			}
			HaveRuntimeData = HaveRuntimeData || key.DataType == TEnumAsByte<ECharacterControllerType>.op_Implicit(ECharacterControllerType.Runtime);
			if (value > 0f)
			{
				DataMap.Add(key, value);
			}
			else
			{
				MaterialHandles.Add((int)charRenderingComponent.AddMaterialControllerDataWithAnimObject((UObject?)(object)key, AnimObject));
			}
		}));
	}

	public void BeforeUpdateState(float deltaTime, float timeDilation)
	{
		if (!IgnoreTimeDilation)
		{
			IgnoreTimeDilation = DataGroup.IgnoreTimeDilation;
		}
		float num = deltaTime;
		if (!IgnoreTimeDilation && RenderModuleController.Instance.IsGamePaused)
		{
			return;
		}
		if (!IgnoreTimeDilation)
		{
			num = deltaTime * timeDilation;
		}
		WholeSpawnTime -= num;
		List<PD_CharacterControllerData_C> list = new List<PD_CharacterControllerData_C>();
		foreach (KeyValuePair<PD_CharacterControllerData_C, float> item in DataMap)
		{
			PD_CharacterControllerData_C key = item.Key;
			float num2 = item.Value - num;
			if (num2 <= 0f)
			{
				MaterialHandles.Add((int)CharRenderingComponent.AddMaterialControllerDataWithAnimObject((UObject?)(object)key, AnimObject));
				list.Add(key);
			}
			else
			{
				DataMap[key] = num2;
			}
		}
		if (list.Count > 0)
		{
			foreach (PD_CharacterControllerData_C item2 in list)
			{
				DataMap.Remove(item2);
			}
		}
		TempRemoveList = new List<PD_CharacterControllerData_C>();
	}

	public void AfterUpdateState(float deltaTime)
	{
		if (HaveRuntimeData || !(WholeSpawnTime <= 0f))
		{
			return;
		}
		TempMaterialHandles = new List<int>();
		for (int i = 0; i < MaterialHandles.Count; i++)
		{
			if (CharRenderingComponent.IsMaterialControllerDataValid(MaterialHandles[i]))
			{
				TempMaterialHandles.Add(MaterialHandles[i]);
			}
		}
		MaterialHandles = TempMaterialHandles;
		IsDead = MaterialHandles.Count == 0 && DataMap.Count == 0;
	}

	public void EndState()
	{
		TempRemoveList = new List<PD_CharacterControllerData_C>();
		DataMap.Clear();
		foreach (int materialHandle in MaterialHandles)
		{
			CharRenderingComponent.RemoveMaterialControllerData(materialHandle);
		}
		IsDead = true;
	}

	public void EndStateWithEnding()
	{
		TempRemoveList = new List<PD_CharacterControllerData_C>();
		DataMap.Clear();
		foreach (int materialHandle in MaterialHandles)
		{
			CharRenderingComponent.RemoveMaterialControllerDataWithEnding(materialHandle);
		}
		IsDead = true;
	}

	public void SetEffectProgress(float progress)
	{
		foreach (int materialHandle in MaterialHandles)
		{
			CharRenderingComponent.SetEffectProgress(progress, materialHandle);
		}
	}
}

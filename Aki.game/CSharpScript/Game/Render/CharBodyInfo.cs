using System;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialContainer;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class CharBodyInfo
{
	public string ActorName = string.Empty;

	public string BodyName = string.Empty;

	public ECharacterBodyType? BodyType;

	public CharMaterialSlot[]? MaterialSlotList;

	public int[][]? SpecifiedSlotList;

	public USkeletalMeshComponent? SkeletalComp;

	public USkeletalMesh? SkeletalMesh;

	private int[]? SectionMainMatIndex;

	private bool AlphaTestDirty;

	private bool OutlineStencilDirty;

	private bool BattleDirty;

	private bool BattleMaskDirty;

	private int UseAlphaTestCount;

	private int UseOutlineStencilCount;

	private int UseBattleCount;

	private int UseBattleMaskCount;

	private int[]? UseAlphaTestMaskCount;

	private int[]? UseOutlineStencilMaskCount;

	private int[]? UseBattleBitCount;

	private int[]? UseBattleMaskBitCount;

	private Stat? StatUpdateMaterial;

	private Stat? StatUpdateAlphaTest;

	private Stat? StatUpdateBattle;

	private Stat? StatUpdateBattleMask;

	private Stat? StatUpdateOutlineStencil;

	private CharMaterialContainer? MaterialContainer;

	public int LastUpdateCounter;

	public void Init(string actorName, string skelName, USkeletalMeshComponent skeletalComp, CharMaterialContainer materialContainer, bool useEmptyMaterial = false)
	{
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		MaterialContainer = materialContainer;
		ActorName = actorName;
		BodyName = skelName;
		BodyType = RenderConfig.GetBodyTypeByName(skelName);
		SkeletalComp = skeletalComp;
		SkeletalMesh = ((USkinnedMeshComponent)skeletalComp).SkeletalMesh;
		SpecifiedSlotList = new int[4][];
		SpecifiedSlotList[0] = Array.Empty<int>();
		SpecifiedSlotList[2] = Array.Empty<int>();
		SpecifiedSlotList[1] = Array.Empty<int>();
		SpecifiedSlotList[3] = Array.Empty<int>();
		TArray<FName> materialSlotNames = ((UMeshComponent)skeletalComp).GetMaterialSlotNames();
		int num = materialSlotNames.Num();
		MaterialSlotList = new CharMaterialSlot[num];
		for (int i = 0; i < num; i++)
		{
			UMaterialInstanceDynamic val = null;
			if (!useEmptyMaterial)
			{
				UMaterialInterface skeletalMaterialInterface = UKuroRenderingRuntimeBPPluginBPLibrary.GetSkeletalMaterialInterface(((USkinnedMeshComponent)skeletalComp).SkeletalMesh, i);
				if (skeletalMaterialInterface == null || !((UnrealObject)skeletalMaterialInterface).IsValid())
				{
					Log.Instance.Warn((ELogModule)77, (ELogAuthor)41, "CharBodyInfo.Init: originalMat is not valid", default(ReadOnlySpan<(string, object)>));
					continue;
				}
				val = ((UPrimitiveComponent)skeletalComp).CreateDynamicMaterialInstance(i, skeletalMaterialInterface, default(FName));
				if (val == null || !((UnrealObject)val).IsValid())
				{
					Log.Instance.Warn((ELogModule)77, (ELogAuthor)41, "CharBodyInfo.Init: dynamicMaterial is not valid", default(ReadOnlySpan<(string, object)>));
					continue;
				}
			}
			MaterialSlotList[i] = new CharMaterialSlot();
			MaterialSlotList[i].Init(i, ((object)materialSlotNames.Get(i)/*cast due to constrained. prefix*/).ToString(), val);
			SpecifiedSlotList[0] = AppendIndex(SpecifiedSlotList[0], i);
			switch (MaterialSlotList[i].SlotType)
			{
			case ECharacterSlotType.Body:
			case ECharacterSlotType.HairEyeTransparent:
				SpecifiedSlotList[2] = AppendIndex(SpecifiedSlotList[2], i);
				SpecifiedSlotList[1] = AppendIndex(SpecifiedSlotList[1], i);
				break;
			case ECharacterSlotType.Outline:
				SpecifiedSlotList[3] = AppendIndex(SpecifiedSlotList[3], i);
				SpecifiedSlotList[1] = AppendIndex(SpecifiedSlotList[1], i);
				break;
			}
		}
		int characterSectionCount = UKuroRenderingRuntimeBPPluginBPLibrary.GetCharacterSectionCount(SkeletalMesh);
		SectionMainMatIndex = new int[characterSectionCount];
		UseAlphaTestMaskCount = new int[characterSectionCount];
		UseOutlineStencilMaskCount = new int[characterSectionCount];
		UseBattleBitCount = new int[characterSectionCount];
		UseBattleMaskBitCount = new int[characterSectionCount];
		for (int j = 0; j < characterSectionCount; j++)
		{
			int characterSectionMaterialIndex = UKuroRenderingRuntimeBPPluginBPLibrary.GetCharacterSectionMaterialIndex(SkeletalMesh, j);
			MaterialSlotList[characterSectionMaterialIndex].SectionIndex = j;
			SectionMainMatIndex[j] = characterSectionMaterialIndex;
			UseAlphaTestMaskCount[j] = 0;
			UseOutlineStencilMaskCount[j] = 0;
			UseBattleBitCount[j] = 0;
			UseBattleMaskBitCount[j] = 0;
		}
		AlphaTestDirty = true;
		OutlineStencilDirty = true;
		BattleDirty = true;
		BattleMaskDirty = true;
		UseAlphaTestCount = 0;
		UseOutlineStencilCount = 0;
		UseBattleCount = 0;
		UseBattleMaskCount = 0;
		string text = ActorName + "_" + BodyName;
		StatUpdateMaterial = Stat.CreateNoFlameGraph("Render_CharBodyInfo_UpdateMaterial_" + text, "", "");
		StatUpdateAlphaTest = Stat.CreateNoFlameGraph("Render_CharBodyInfo_UpdateAlphaTest_" + text, "", "");
		StatUpdateOutlineStencil = Stat.CreateNoFlameGraph("Render_CharBodyInfo_UpdateOutlineStencil_" + text, "", "");
		StatUpdateBattle = Stat.CreateNoFlameGraph("Render_CharBodyInfo_UpdateBattle_" + text, "", "");
		StatUpdateBattleMask = Stat.CreateNoFlameGraph("Render_CharBodyInfo_UpdateBattleMask_" + text, "", "");
	}

	private static int[] AppendIndex(int[] array, int index)
	{
		int[] array2 = new int[array.Length + 1];
		array.CopyTo(array2, 0);
		array2[array.Length] = index;
		return array2;
	}

	public void UseBattleMaskCommon()
	{
		UseBattleMaskCount++;
		BattleMaskDirty = true;
		if (UseBattleMaskCount >= 20)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Battle Mask Reference Count", UseBattleMaskCount);
			buffer[1] = ("Actor", ActorName);
			instance.Error((ELogModule)77, (ELogAuthor)13, "Battle类型引用异常，检查UseBattleMask调用情况", (ReadOnlySpan<(string, object)>)buffer);
			DebugPrint();
		}
	}

	public void UseBattleMask(int sectionIndex)
	{
		int num = UseBattleMaskBitCount.Length;
		if (sectionIndex < num)
		{
			UseBattleMaskBitCount[sectionIndex]++;
			BattleMaskDirty = true;
			if (UseBattleMaskBitCount[sectionIndex] >= 20)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Battle Mask Reference Count", UseBattleMaskBitCount[sectionIndex]);
				buffer[1] = ("Actor", ActorName);
				instance.Error((ELogModule)77, (ELogAuthor)13, "BattleMask类型引用异常，检查UseBattleMask调用情况", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("索引", sectionIndex);
			buffer2[1] = ("最大值", num - 1);
			buffer2[2] = ("Actor", ActorName);
			instance2.Error((ELogModule)77, (ELogAuthor)13, "UseBattleMask索引超过最大值", (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	public void RevertBattleMaskCommon()
	{
		if (UseBattleMaskCount > 0)
		{
			UseBattleMaskCount--;
			BattleMaskDirty = true;
		}
		UpdateBattleMask();
	}

	public void RevertBattleMask(int sectionIndex)
	{
		int num = UseBattleMaskBitCount.Length;
		if (sectionIndex < num)
		{
			if (UseBattleMaskBitCount[sectionIndex] > 0)
			{
				UseBattleMaskBitCount[sectionIndex]--;
				BattleMaskDirty = true;
			}
		}
		else
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("索引", sectionIndex);
			buffer[1] = ("最大值", num - 1);
			buffer[2] = ("Actor", ActorName);
			instance.Error((ELogModule)77, (ELogAuthor)13, "RevertBattleMask索引超过最大值", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void UseBattleCommon()
	{
		UseBattleCount++;
		BattleDirty = true;
		if (UseBattleCount >= 20)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Battle Reference Count", UseBattleCount);
			buffer[1] = ("Actor", ActorName);
			instance.Error((ELogModule)77, (ELogAuthor)13, "Battle类型引用异常，检查UseBattleCommon调用情况", (ReadOnlySpan<(string, object)>)buffer);
			DebugPrint();
		}
	}

	public void UseBattle(int sectionIndex)
	{
		int num = UseBattleBitCount.Length;
		if (sectionIndex < num)
		{
			UseBattleBitCount[sectionIndex]++;
			BattleDirty = true;
			if (UseBattleBitCount[sectionIndex] >= 20)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Battle Reference Count", UseBattleBitCount[sectionIndex]);
				buffer[1] = ("Actor", ActorName);
				instance.Error((ELogModule)77, (ELogAuthor)13, "Battle类型引用异常，检查UseBattle调用情况", (ReadOnlySpan<(string, object)>)buffer);
				DebugPrint();
			}
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("索引", sectionIndex);
			buffer2[1] = ("最大值", num - 1);
			buffer2[2] = ("Actor", ActorName);
			instance2.Error((ELogModule)77, (ELogAuthor)13, "UseBattle索引超过最大值", (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	public void RevertBattleCommon()
	{
		if (UseBattleCount > 0)
		{
			UseBattleCount--;
			BattleDirty = true;
		}
		UpdateBattle();
	}

	public void RevertBattle(int sectionIndex)
	{
		int num = UseBattleBitCount.Length;
		if (sectionIndex < num)
		{
			if (UseBattleBitCount[sectionIndex] > 0)
			{
				UseBattleBitCount[sectionIndex]--;
				BattleDirty = true;
			}
		}
		else
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("索引", sectionIndex);
			buffer[1] = ("最大值", num - 1);
			buffer[2] = ("Actor", ActorName);
			instance.Error((ELogModule)77, (ELogAuthor)13, "RevertBattle索引超过最大值", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void UseAlphaTestCommon()
	{
		UseAlphaTestCount++;
		AlphaTestDirty = true;
		if (UseAlphaTestCount >= 20)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("AlphaTest Reference Count", UseAlphaTestCount);
			buffer[1] = ("Actor", ActorName);
			instance.Error((ELogModule)77, (ELogAuthor)13, "AlphaTest类型引用异常，检查UseAlphaTest调用情况", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void UseAlphaTest(int sectionIndex)
	{
		int num = UseAlphaTestMaskCount.Length;
		if (sectionIndex < num)
		{
			UseAlphaTestMaskCount[sectionIndex]++;
			AlphaTestDirty = true;
			if (UseAlphaTestMaskCount[sectionIndex] >= 20)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("AlphaTest Reference Count", UseAlphaTestMaskCount[sectionIndex]);
				buffer[1] = ("Actor", ActorName);
				instance.Error((ELogModule)77, (ELogAuthor)13, "AlphaTestMask类型引用异常，检查UseAlphaTest调用情况", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("索引", sectionIndex);
			buffer2[1] = ("最大值", num - 1);
			buffer2[2] = ("Actor", ActorName);
			instance2.Error((ELogModule)77, (ELogAuthor)13, "UseAlphaTestMask索引超过最大值", (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	public void RevertAlphaTestCommon()
	{
		if (UseAlphaTestCount > 0)
		{
			UseAlphaTestCount--;
			AlphaTestDirty = true;
		}
		UpdateAlphaTest();
	}

	public void RevertAlphaTest(int sectionIndex)
	{
		int num = UseAlphaTestMaskCount.Length;
		if (sectionIndex < num)
		{
			if (UseAlphaTestMaskCount[sectionIndex] > 0)
			{
				UseAlphaTestMaskCount[sectionIndex]--;
				AlphaTestDirty = true;
			}
		}
		else
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("索引", sectionIndex);
			buffer[1] = ("最大值", num - 1);
			buffer[2] = ("Actor", ActorName);
			instance.Error((ELogModule)77, (ELogAuthor)13, "RevertAlphaTestMask索引超过最大值", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void UseOutlineStencilTestCommon()
	{
		UseOutlineStencilCount++;
		OutlineStencilDirty = true;
		if (UseOutlineStencilCount >= 20)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("StencilOutline Reference Count", UseAlphaTestCount);
			buffer[1] = ("Actor", ActorName);
			instance.Error((ELogModule)77, (ELogAuthor)13, "StencilOutline类型引用异常，检查UseAlphaTest调用情况", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void UseOutlineStencilTest(int sectionIndex)
	{
		int num = UseOutlineStencilMaskCount.Length;
		if (sectionIndex < num)
		{
			UseOutlineStencilMaskCount[sectionIndex]++;
			OutlineStencilDirty = true;
			if (UseOutlineStencilMaskCount[sectionIndex] >= 20)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("StencilOutline Reference Count", UseOutlineStencilMaskCount[sectionIndex]);
				buffer[1] = ("Actor", ActorName);
				instance.Error((ELogModule)77, (ELogAuthor)13, "StencilOutlineMask类型引用异常，检查UseStencilOutline调用情况", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("索引", sectionIndex);
			buffer2[1] = ("最大值", num - 1);
			buffer2[2] = ("Actor", ActorName);
			instance2.Error((ELogModule)77, (ELogAuthor)13, "UseStencilOutlineMask索引超过最大值", (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	public void RevertOutlineStencilTestCommon()
	{
		if (UseOutlineStencilCount > 0)
		{
			UseOutlineStencilCount--;
			OutlineStencilDirty = true;
		}
		UpdateStencilOutlineTest();
	}

	public void RevertOutlineStencilTest(int sectionIndex)
	{
		int num = UseOutlineStencilMaskCount.Length;
		if (sectionIndex < num)
		{
			if (UseOutlineStencilMaskCount[sectionIndex] > 0)
			{
				UseOutlineStencilMaskCount[sectionIndex]--;
				OutlineStencilDirty = true;
			}
		}
		else
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("索引", sectionIndex);
			buffer[1] = ("最大值", num - 1);
			buffer[2] = ("Actor", ActorName);
			instance.Error((ELogModule)77, (ELogAuthor)13, "RevertOutlineStencilMask索引超过最大值", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void SetColor(FName propertyName, FLinearColor color, ECharacterSlotSpecifiedType specifiedSlotType)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		int[] array = SpecifiedSlotList[(uint)specifiedSlotType];
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			MaterialSlotList[array[i]].SetColor(propertyName, color);
		}
	}

	public void RevertColor(FName propertyName, ECharacterSlotSpecifiedType specifiedSlotType)
	{
		int[] array = SpecifiedSlotList[(uint)specifiedSlotType];
		int num = array.Length;
		string propertyStr = ((object)propertyName/*cast due to constrained. prefix*/).ToString();
		for (int i = 0; i < num; i++)
		{
			MaterialSlotList[array[i]].RevertColor(propertyStr);
		}
	}

	public void SetFloat(FName propertyName, float value, ECharacterSlotSpecifiedType specifiedSlotType)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		int[] array = SpecifiedSlotList[(uint)specifiedSlotType];
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			MaterialSlotList[array[i]].SetFloat(propertyName, value);
		}
	}

	public void RevertFloat(FName propertyName, ECharacterSlotSpecifiedType specifiedSlotType)
	{
		int[] array = SpecifiedSlotList[(uint)specifiedSlotType];
		int num = array.Length;
		string propertyStr = ((object)propertyName/*cast due to constrained. prefix*/).ToString();
		for (int i = 0; i < num; i++)
		{
			MaterialSlotList[array[i]].RevertFloat(propertyStr);
		}
	}

	public void SetTexture(FName propertyName, UTexture texture, ECharacterSlotSpecifiedType specifiedSlotType)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		int[] array = SpecifiedSlotList[(uint)specifiedSlotType];
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			MaterialSlotList[array[i]].SetTexture(propertyName, texture);
		}
	}

	public void RevertTexture(FName propertyName, ECharacterSlotSpecifiedType specifiedSlotType)
	{
		int[] array = SpecifiedSlotList[(uint)specifiedSlotType];
		int num = array.Length;
		string propertyStr = ((object)propertyName/*cast due to constrained. prefix*/).ToString();
		for (int i = 0; i < num; i++)
		{
			MaterialSlotList[array[i]].RevertTexture(propertyStr);
		}
	}

	public void SetStarScarEnergy(float value)
	{
		int num = MaterialSlotList.Length;
		for (int i = 0; i < num; i++)
		{
			MaterialSlotList[i].SetStarScarEnergy(value);
		}
	}

	public void SetNoWater(bool value)
	{
		if (SkeletalComp != null && ((UnrealObject)SkeletalComp).IsValid())
		{
			SkeletalComp.SetDisableWaterForToon(value);
		}
	}

	public int Update(Nullable meshShadingRate = null)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (meshShadingRate.HasValue && SkeletalComp != null && ((UnrealObject)SkeletalComp).IsValid())
		{
			((UPrimitiveComponent)SkeletalComp).SetMeshShadingRate(meshShadingRate.Value);
		}
		int result = UpdateMaterial();
		UpdateAlphaTest();
		UpdateStencilOutlineTest();
		UpdateBattle();
		UpdateBattleMask();
		return result;
	}

	public void ResetAllState()
	{
		AlphaTestDirty = true;
		OutlineStencilDirty = true;
		UseAlphaTestCount = 0;
		UseOutlineStencilCount = 0;
		UseAlphaTestMaskCount.AsSpan().Fill(0);
		UseOutlineStencilMaskCount.AsSpan().Fill(0);
		UseBattleBitCount.AsSpan().Fill(0);
		UseBattleMaskBitCount.AsSpan().Fill(0);
		UseOutlineStencilMaskCount.AsSpan().Fill(0);
		UpdateAlphaTest();
		UpdateStencilOutlineTest();
		UpdateBattle();
		UpdateBattleMask();
	}

	private void DebugPrint()
	{
		if (MaterialContainer.GetRenderingComponent().GetComponent(2) is CharMaterialController charMaterialController)
		{
			charMaterialController.PrintCurrentInfo();
		}
	}

	private int UpdateMaterial()
	{
		if (SkeletalComp == null || !((UnrealObject)SkeletalComp).IsValid())
		{
			return 0;
		}
		int num = 0;
		int num2 = MaterialSlotList.Length;
		for (int i = 0; i < num2; i++)
		{
			CharMaterialSlot charMaterialSlot = MaterialSlotList[i];
			num += charMaterialSlot.UpdateMaterialParam();
			charMaterialSlot.SetSkeletalMeshMaterial(SkeletalComp);
		}
		return num;
	}

	public void UpdateBattleMask()
	{
		if (!BattleMaskDirty)
		{
			return;
		}
		BattleMaskDirty = false;
		bool flag = false;
		bool flag2 = false;
		TArray<int> val = new TArray<int>();
		if (UseBattleMaskCount > 0)
		{
			flag = true;
			flag2 = false;
		}
		else
		{
			int num = UseBattleMaskBitCount.Length;
			for (int i = 0; i < num; i++)
			{
				if (UseBattleMaskBitCount[i] > 0)
				{
					val.Add(i);
				}
			}
			flag = val.Num() > 0;
			flag2 = flag;
		}
		if (SkeletalComp != null && ((UnrealObject)SkeletalComp).IsValid())
		{
			((UPrimitiveComponent)SkeletalComp).SetUseEnableBattleMask(flag);
			((UPrimitiveComponent)SkeletalComp).SetUseEnableBattleMaskSectionMask(flag2, val);
		}
	}

	public void UpdateBattle()
	{
		if (!BattleDirty)
		{
			return;
		}
		BattleDirty = false;
		bool flag = false;
		bool flag2 = false;
		TArray<int> val = new TArray<int>();
		if (UseBattleCount > 0)
		{
			flag = true;
			flag2 = false;
		}
		else
		{
			int num = UseBattleBitCount.Length;
			for (int i = 0; i < num; i++)
			{
				if (UseBattleBitCount[i] > 0)
				{
					val.Add(i);
				}
			}
			flag = val.Num() > 0;
			flag2 = flag;
		}
		if (SkeletalComp != null && ((UnrealObject)SkeletalComp).IsValid())
		{
			((UPrimitiveComponent)SkeletalComp).SetUseEnableBattle(flag);
			((UPrimitiveComponent)SkeletalComp).SetUseEnableBattleSectionMask(flag2, val);
		}
	}

	public void UpdateAlphaTest()
	{
		if (!AlphaTestDirty)
		{
			return;
		}
		AlphaTestDirty = false;
		bool flag = false;
		bool flag2 = false;
		TArray<int> val = new TArray<int>();
		if (UseAlphaTestCount > 0)
		{
			flag = true;
			flag2 = false;
		}
		else
		{
			int num = UseAlphaTestMaskCount.Length;
			for (int i = 0; i < num; i++)
			{
				if (UseAlphaTestMaskCount[i] > 0)
				{
					val.Add(i);
				}
			}
			flag = val.Num() > 0;
			flag2 = flag;
		}
		if (SkeletalComp != null && ((UnrealObject)SkeletalComp).IsValid())
		{
			((UPrimitiveComponent)SkeletalComp).SetUseCustomAlphaTest(flag);
			((UPrimitiveComponent)SkeletalComp).SetUseCustomAlphaTestSectionMask(flag2, val);
		}
	}

	public void UpdateStencilOutlineTest()
	{
		if (!OutlineStencilDirty)
		{
			return;
		}
		OutlineStencilDirty = false;
		bool flag = false;
		bool flag2 = false;
		TArray<int> val = new TArray<int>();
		if (UseOutlineStencilCount > 0)
		{
			flag = true;
			flag2 = false;
		}
		else
		{
			int num = UseOutlineStencilMaskCount.Length;
			for (int i = 0; i < num; i++)
			{
				if (UseOutlineStencilMaskCount[i] > 0)
				{
					val.Add(i);
				}
			}
			flag = val.Num() > 0;
			flag2 = flag;
		}
		if (SkeletalComp != null && ((UnrealObject)SkeletalComp).IsValid())
		{
			((UPrimitiveComponent)SkeletalComp).SetUseOutlineStencilTest(flag);
			((UPrimitiveComponent)SkeletalComp).SetUseOutlineStencilTestSectionMask(flag2, val);
		}
	}
}

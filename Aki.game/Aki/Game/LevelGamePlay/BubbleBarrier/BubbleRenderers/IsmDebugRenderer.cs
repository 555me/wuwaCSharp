using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.GamePlay.Bubble;
using AkiClient.Game.Aki.GamePlay.Bubble.Enum;
using AkiClient.Game.Aki.GamePlay.Bubble.Structure;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier.BubbleRenderers;

internal sealed class IsmDebugRenderer(BubbleBarrierRenderContext data) : IBubbleRenderer
{
	private const int COLOR_COUNT = 6;

	private const int CORE_INDEX = 6;

	private const int RENDER_TYPE_COUNT = 7;

	private const int CUSTOM_DATA_COUNT = 5;

	private const int CD_TRANSPARENCY = 0;

	private const int CD_EMISSIVE = 1;

	private const int CD_CORE_OFFSET_X = 2;

	private const int CD_CORE_OFFSET_Y = 3;

	private const int CD_CORE_OFFSET_Z = 4;

	private readonly List<int>[] _freeStacks = CreateFreeStacks();

	private static List<int>[] CreateFreeStacks()
	{
		List<int>[] array = new List<int>[7];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new List<int>();
		}
		return array;
	}

	public bool Initialize(AActor barrierActor, USceneComponent rootComp, PDA_BubbleBarrierConfig_C config)
	{
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		Destroy();
		UStaticMesh coreMesh = config.CoreMesh;
		if (coreMesh == null)
		{
			Log.Instance.Error((ELogModule)109, (ELogAuthor)73, "[BubbleIsm] 配置未设置 CoreMesh", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		for (int i = 0; i < 7; i++)
		{
			bool flag = i == 6;
			BPE_BubbleColor color = (BPE_BubbleColor)i;
			SBubbleInfo sBubbleInfo = (flag ? null : config.GetBubbleInfo(color));
			UStaticMesh val = (UStaticMesh)(flag ? ((object)coreMesh) : ((object)sBubbleInfo?.BubbleMesh));
			if (val == null || (!flag && ((UnrealScriptStructProxy)(object)sBubbleInfo == (UnrealScriptStructProxy)null || !sBubbleInfo.HasValidMaterialSlots(color))))
			{
				Log.Instance.Error((ELogModule)109, (ELogAuthor)73, "[BubbleIsm] BubbleInfo 配置无效", new ReadOnlySpan<(string, object)>(("color", (object)i)));
				return false;
			}
			data.MeshRelativeTransforms[i] = (flag ? config.CoreMeshTransform : sBubbleInfo.BubbleMeshTransform);
			TSubclassOf<UActorComponent> val2 = TSubclassOf<UActorComponent>.op_Implicit(UInstancedStaticMeshComponent.StaticClass());
			FTransform val3 = new FTransform();
			FName key = default;
			UActorComponent val4 = barrierActor.AddComponentByClass(val2, false, ref val3, false, key);
			UInstancedStaticMeshComponent val5 = (UInstancedStaticMeshComponent)(object)((val4 is UInstancedStaticMeshComponent) ? val4 : null);
			if (val5 == null)
			{
				Log.Instance.Error((ELogModule)109, (ELogAuthor)73, "[BubbleIsm] ISM 创建失败", new ReadOnlySpan<(string, object)>(("color", (object)i)));
				return false;
			}
			((USceneComponent)val5).K2_AttachToComponent(rootComp, FName.NAME_None, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, false, true);
			((UStaticMeshComponent)val5).SetStaticMesh(val);
			FCollisionResponseContainer collision = config.Collision;
			((UPrimitiveComponent)val5).SetCollisionResponseToChannels(ref collision);
			((UPrimitiveComponent)val5).SetCollisionObjectType(TEnumAsByte<ECollisionChannel>.op_Implicit(config.CollisionObjectType));
			((UPrimitiveComponent)val5).SetCollisionEnabled(TEnumAsByte<ECollisionEnabled>.op_Implicit(config.CollisionEnabled));
			((UPrimitiveComponent)val5).SetGenerateOverlapEvents(true);
			if ((UnrealScriptStructProxy)(object)sBubbleInfo != (UnrealScriptStructProxy)null)
			{
				Enumerator<FName, UMaterialInterface> enumerator = sBubbleInfo.MaterialSlots.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						enumerator.Current.Deconstruct(out key, out var value);
						FName val6 = key;
						UMaterialInterface val7 = value;
						((UPrimitiveComponent)val5).SetMaterial(val.GetMaterialIndex(val6), val7);
					}
				}
				finally
				{
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
				}
			}
			val5.NumCustomDataFloats = 5;
			data.Isms[i] = val5;
			_freeStacks[i].Clear();
		}
		for (int j = 0; j < 6; j++)
		{
			UInstancedStaticMeshComponent? obj = data.Isms[j];
			if (obj != null)
			{
				((UMeshComponent)obj).SetScalarParameterValueOnMaterials(config.CenterMaskRadiusName, 0f);
			}
		}
		return true;
	}

	public void Destroy()
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 7; i++)
		{
			UInstancedStaticMeshComponent val = data.Isms[i];
			if (val != null && ((UnrealObject)val).IsValid())
			{
				val.ClearInstances();
				((UActorComponent)val).K2_DestroyComponent((UObject)(object)val);
			}
			data.Isms[i] = null;
			_freeStacks[i].Clear();
		}
		data.HandleIsm.Clear();
		data.HandleInstance.Clear();
		data.HandleX.Clear();
		data.HandleY.Clear();
		data.HandleZ.Clear();
		data.CoreRootPosition = default;
		data.HasCorePosition = false;
		data.Ghost = null;
		data.BlinkHandles.Clear();
	}

	public int CreateBubble(double x, double y, double z, BPE_BubbleColor color)
	{
		int num = (int)color;
		if (num >= 6)
		{
			num = 5;
		}
		return CreateRenderInstance(x, y, z, num);
	}

	public int CreateCore(double x, double y, double z)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		FTransform val = ComposeInstanceLocalTransform(6, x, y, z, 1.0);
		data.CoreRootPosition = val.GetLocation();
		data.HasCorePosition = true;
		RefreshCoreOffsets();
		return CreateRenderInstance(x, y, z, 6);
	}

	private int CreateRenderInstance(double x, double y, double z, int c)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		UInstancedStaticMeshComponent val = data.Isms[c];
		if (val == null)
		{
			return -1;
		}
		FTransform instanceRootTransform = ComposeInstanceLocalTransform(c, x, y, z, 1.0);
		List<int> list = _freeStacks[c];
		int num;
		if (list.Count > 0)
		{
			num = list[list.Count - 1];
			list.RemoveAt(list.Count - 1);
			val.UpdateInstanceTransform(num, ref instanceRootTransform, false, true, false);
		}
		else
		{
			num = val.AddInstance(ref instanceRootTransform);
		}
		int count = data.HandleIsm.Count;
		data.HandleIsm.Add(c);
		data.HandleInstance.Add(num);
		data.HandleX.Add(x);
		data.HandleY.Add(y);
		data.HandleZ.Add(z);
		SetCoreOffset(val, num, instanceRootTransform);
		return count;
	}

	public void ReleaseBubble(int handle)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		if (handle < 0 || handle >= data.HandleIsm.Count)
		{
			return;
		}
		int num = data.HandleIsm[handle];
		if (num >= 0)
		{
			data.BlinkHandles.Remove(handle);
			UInstancedStaticMeshComponent val = data.Isms[num];
			int num2 = data.HandleInstance[handle];
			if (val != null && num2 >= 0)
			{
				FTransform val2 = ComposeInstanceLocalTransform(num, data.HandleX[handle], data.HandleY[handle], data.HandleZ[handle], 0.0);
				val.UpdateInstanceTransform(num2, ref val2, false, true, false);
				val.SetCustomDataValue(num2, 0, 0f, false);
				val.SetCustomDataValue(num2, 1, 0f, false);
				val.SetCustomDataValue(num2, 2, 0f, false);
				val.SetCustomDataValue(num2, 3, 0f, false);
				val.SetCustomDataValue(num2, 4, 0f, true);
				_freeStacks[num].Add(num2);
			}
			data.HandleIsm[handle] = -1;
		}
	}

	private void SetCoreOffset(UInstancedStaticMeshComponent ism, int instIdx, FTransform instanceRootTransform)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		FVector val = (data.HasCorePosition ? instanceRootTransform.InverseTransformPosition(ref data.CoreRootPosition) : default(FVector));
		ism.SetCustomDataValue(instIdx, 2, val.X, false);
		ism.SetCustomDataValue(instIdx, 3, val.Y, false);
		ism.SetCustomDataValue(instIdx, 4, val.Z, true);
	}

	private void RefreshCoreOffsets()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < data.HandleIsm.Count; i++)
		{
			int num = data.HandleIsm[i];
			if (num >= 0)
			{
				UInstancedStaticMeshComponent val = data.Isms[num];
				int num2 = data.HandleInstance[i];
				if (val != null && num2 >= 0)
				{
					FTransform instanceRootTransform = ComposeInstanceLocalTransform(num, data.HandleX[i], data.HandleY[i], data.HandleZ[i], 1.0);
					SetCoreOffset(val, num2, instanceRootTransform);
				}
			}
		}
	}

	private FTransform ComposeInstanceLocalTransform(int c, double x, double y, double z, double scaleMultiplier)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		float num = (float)scaleMultiplier;
		FRotator val = new FRotator(0f, 0f, 0f);
		FVector val2 = new FVector((float)x, (float)y, (float)z);
		FVector val3 = new FVector(num, num, num);
		FTransform val4 = new FTransform(ref val, ref val2, ref val3);
		FTransform result = default;
		FTransform.Multiply(ref result, ref data.MeshRelativeTransforms[c], ref val4);
		return result;
	}
}

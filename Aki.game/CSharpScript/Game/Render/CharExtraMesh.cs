using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class CharExtraMesh : CharRenderBase
{
	protected Dictionary<string, ExtraMeshInfo> ExtraMeshes = new Dictionary<string, ExtraMeshInfo>();

	public override void Start()
	{
		OnInitSuccess();
	}

	public void EnsureExtraMesh(string sourceSkeletalName)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (!ExtraMeshes.ContainsKey(sourceSkeletalName))
		{
			USkeletalMeshComponent skeletalMeshComponent = RenderComponent.GetSkeletalMeshComponent(RenderConfig.MaterialControlBodyCaseArray[0]);
			if (skeletalMeshComponent == null)
			{
				Log.Instance.Error((ELogModule)75, (ELogAuthor)26, "EnsureExtraMesh未找到源骨骼网格体组件", new ReadOnlySpan<(string, object)>(("SourceSkeletalName", (object)sourceSkeletalName)));
				return;
			}
			string text = RenderConfig.GenerateExtraMeshName(sourceSkeletalName);
			AActor? cachedOwner = GetRenderingComponent().GetCachedOwner();
			TSubclassOf<UActorComponent> val = TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass());
			FTransform val2 = new FTransform();
			UActorComponent val3 = cachedOwner.AddComponentByClass(val, false, ref val2, false, new FName(text));
			USkeletalMeshComponent val4 = (USkeletalMeshComponent)(object)((val3 is USkeletalMeshComponent) ? val3 : null);
			ExtraMeshInfo extraMeshInfo = new ExtraMeshInfo(skeletalMeshComponent, val4, text);
			ExtraMeshes[sourceSkeletalName] = extraMeshInfo;
			RenderComponent?.AddComponentWithEmptyMaterial(extraMeshInfo.Name, (UMeshComponent)(object)val4);
		}
	}

	public void AddExtraSkeletalMeshUsage(string sourceSkeletalName)
	{
		if (!ExtraMeshes.ContainsKey(sourceSkeletalName))
		{
			Log.Instance.Error((ELogModule)75, (ELogAuthor)26, "找不到ExtraMesh", new ReadOnlySpan<(string, object)>(("SourceSkeletalName", (object)sourceSkeletalName)));
		}
		else
		{
			ExtraMeshes[sourceSkeletalName].AddUsage();
		}
	}

	public void RemoveExtraSkeletalMeshUsage(string sourceSkeletalName)
	{
		if (!ExtraMeshes.ContainsKey(sourceSkeletalName))
		{
			Log.Instance.Error((ELogModule)75, (ELogAuthor)26, "找不到ExtraMesh", new ReadOnlySpan<(string, object)>(("SourceSkeletalName", (object)sourceSkeletalName)));
		}
		else
		{
			ExtraMeshes[sourceSkeletalName].RemoveUsage();
		}
	}

	public override int GetComponentId()
	{
		return 12;
	}

	public override string GetStatName()
	{
		return "CharExtraMesh";
	}
}

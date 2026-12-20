using System;
using System.Collections.Generic;
using UnrealEngine;

public sealed class SceneInteractionMeshParameterBinding(SceneInteractionActor interactionActor, string referenceActorKey, FName parameterName)
{
	private interface IParameterState
	{
		void Restore(UMaterialInstanceDynamic material, FName parameterName);
	}

	private sealed class ParameterState<T>(T originalValue, Func<UMaterialInstanceDynamic, FName, T> readValue, Action<UMaterialInstanceDynamic, FName, T> writeValue) : IParameterState
	{
		private readonly T OriginalValue = originalValue;

		private readonly Func<UMaterialInstanceDynamic, FName, T> ReadValue = readValue;

		private readonly Action<UMaterialInstanceDynamic, FName, T> WriteValue = writeValue;

		private T LastAppliedValue = originalValue;

		public void SetValue(UMaterialInstanceDynamic material, FName parameterName, T value)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			WriteValue(material, parameterName, value);
			LastAppliedValue = value;
		}

		public void Restore(UMaterialInstanceDynamic material, FName parameterName)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			if (EqualityComparer<T>.Default.Equals(ReadValue(material, parameterName), LastAppliedValue))
			{
				WriteValue(material, parameterName, OriginalValue);
			}
		}
	}

	private readonly SceneInteractionActor InteractionActor = interactionActor;

	private readonly string ReferenceActorKey = referenceActorKey;

	private readonly FName ParameterName = parameterName;

	private readonly Dictionary<Type, IParameterState> ParameterStates = new Dictionary<Type, IParameterState>();

	private UMaterialInstanceDynamic? BoundMeshMaterial;

	public bool SetTextureParameter(UTexture texture)
	{
		if (!((UnrealObject)texture).IsValid())
		{
			return false;
		}
		return SetParameter(texture, (UMaterialInstanceDynamic material, FName name) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return material.K2_GetTextureParameterValue(name);
		}, (UMaterialInstanceDynamic material, FName name, UTexture? value) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			material.SetTextureParameterValue(name, value);
		});
	}

	public bool SetVectorParameter(FLinearColor vector)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return SetParameter(vector, (UMaterialInstanceDynamic material, FName name) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			return material.K2_GetVectorParameterValue(name);
		}, (UMaterialInstanceDynamic material, FName name, FLinearColor value) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			material.SetVectorParameterValue(name, value);
		});
	}

	private bool SetParameter<T>(T value, Func<UMaterialInstanceDynamic, FName, T> readValue, Action<UMaterialInstanceDynamic, FName, T> writeValue)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		UMaterialInstanceDynamic material = GetMaterial();
		if (material == null)
		{
			return false;
		}
		if (!ParameterStates.TryGetValue(typeof(T), out IParameterState value2))
		{
			value2 = new ParameterState<T>(readValue(material, ParameterName), readValue, writeValue);
			ParameterStates[typeof(T)] = value2;
		}
		((ParameterState<T>)value2).SetValue(material, ParameterName, value);
		return true;
	}

	public void ClearBinding()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		UMaterialInstanceDynamic? boundMeshMaterial = BoundMeshMaterial;
		if (boundMeshMaterial != null && ((UnrealObject)boundMeshMaterial).IsValid())
		{
			foreach (IParameterState value in ParameterStates.Values)
			{
				value.Restore(BoundMeshMaterial, ParameterName);
			}
		}
		ParameterStates.Clear();
		BoundMeshMaterial = null;
	}

	private UMaterialInstanceDynamic? GetMaterial()
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		AActor actorByKey = InteractionActor.GetActorByKey(ReferenceActorKey);
		if (BoundMeshMaterial != null)
		{
			if (((UnrealObject)BoundMeshMaterial).IsValid())
			{
				AStaticMeshActor val = (AStaticMeshActor)(object)((actorByKey is AStaticMeshActor) ? actorByKey : null);
				if (val != null && ((UnrealObject)val).IsValid())
				{
					UStaticMeshComponent staticMeshComponent = val.StaticMeshComponent;
					if (staticMeshComponent != null && ((UnrealObject)staticMeshComponent).IsValid() && (object)((UPrimitiveComponent)val.StaticMeshComponent).GetMaterial(0) == BoundMeshMaterial)
					{
						goto IL_006a;
					}
				}
			}
			ClearBinding();
		}
		goto IL_006a;
		IL_006a:
		AStaticMeshActor val2 = (AStaticMeshActor)(object)((actorByKey is AStaticMeshActor) ? actorByKey : null);
		if (val2 != null && ((UnrealObject)val2).IsValid())
		{
			UStaticMeshComponent staticMeshComponent2 = val2.StaticMeshComponent;
			if (staticMeshComponent2 != null && ((UnrealObject)staticMeshComponent2).IsValid())
			{
				if (BoundMeshMaterial != null)
				{
					return BoundMeshMaterial;
				}
				UStaticMeshComponent staticMeshComponent3 = val2.StaticMeshComponent;
				UMaterialInterface material = ((UPrimitiveComponent)staticMeshComponent3).GetMaterial(0);
				if (material == null || !((UnrealObject)material).IsValid())
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("PbDataId", InteractionActor.PbDataId);
					buffer[1] = ("ActorKey", ReferenceActorKey);
					buffer[2] = ("ParameterName", ParameterName);
					instance.Warn((ELogModule)76, (ELogAuthor)40, "mesh参数绑定目标没有材质槽0", (ReadOnlySpan<(string, object)>)buffer);
					return null;
				}
				UMaterialInstanceDynamic val3 = (UMaterialInstanceDynamic)(((object)((material is UMaterialInstanceDynamic) ? material : null)) ?? ((object)((UPrimitiveComponent)staticMeshComponent3).CreateDynamicMaterialInstance(0, material, default(FName))));
				if (val3 == null || !((UnrealObject)val3).IsValid())
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("PbDataId", InteractionActor.PbDataId);
					buffer2[1] = ("ActorKey", ReferenceActorKey);
					buffer2[2] = ("ParameterName", ParameterName);
					instance2.Warn((ELogModule)76, (ELogAuthor)40, "mesh参数绑定创建动态材质失败", (ReadOnlySpan<(string, object)>)buffer2);
					return null;
				}
				BoundMeshMaterial = val3;
				return val3;
			}
		}
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
		buffer3[0] = ("PbDataId", InteractionActor.PbDataId);
		buffer3[1] = ("ActorKey", ReferenceActorKey);
		buffer3[2] = ("ParameterName", ParameterName);
		instance3.Warn((ELogModule)76, (ELogAuthor)40, "mesh参数绑定找不到有效的StaticMeshActor", (ReadOnlySpan<(string, object)>)buffer3);
		return null;
	}
}

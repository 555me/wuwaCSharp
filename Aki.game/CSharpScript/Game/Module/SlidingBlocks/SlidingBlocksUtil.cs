using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Quest;
using Aki.TDConfigMgr.Quest.Fb;
using Aki.UniverseEditor.Interface.Fbs.Quest;
using CSharpScript.Game.Common;
using Google.FlatBuffers;
using UnrealEngine;

namespace CSharpScript.Game.Module.SlidingBlocks;

public class SlidingBlocksUtil : IStaticVariableResetter
{
	private static Vector? _tempVector;

	[StaticVariableRuleIgnore]
	private static readonly CacheLru<int, ITetrisBoard> TetrisBoardFbLru;

	static SlidingBlocksUtil()
	{
		TetrisBoardFbLru = new CacheLru<int, ITetrisBoard>(50, (Func<int, ITetrisBoard>)LoadTetrisBoardFromFb);
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	private static ITetrisBoard? LoadTetrisBoardFromFb(int id)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		ByteBuffer val = FbFileLoader.LoadBytes($"{UBlueprintPathsLibrary.ProjectContentDir()}Aki/Config/UniverseEditorConfig/TetrisBoards/{id}.bytes");
		if (val == null)
		{
			return null;
		}
		return QuestReadHelper.ReadTCsvTetrisBoardData_Data(TCsvTetrisBoardData.GetRootAsTCsvTetrisBoardData(val));
	}

	public static string GetCoordKey(double x, double y)
	{
		return $"{x},{y}";
	}

	public static void FillMinoMapByIndexGridConfig(Vector2D gridSize, IReadOnlyList<ITetrisSingleIndexGrid> gridsConfig, Action<string, double, double> callback)
	{
		foreach (ITetrisSingleIndexGrid item in gridsConfig)
		{
			double floatCoord = Math.Floor((double)item.Index / gridSize.X);
			double floatCoord2 = (double)item.Index % gridSize.X;
			ITetrisSingleBlock block = item.Value.Block;
			if (!StringUtils.IsBlank((block != null) ? block.StyleName : null))
			{
				double arg = ConvertConfigCoordToSmooth(floatCoord2);
				double arg2 = ConvertConfigCoordToSmooth(floatCoord);
				callback(item.Value.Block.StyleName, arg, arg2);
			}
		}
	}

	public static void FillMinoMapByGridConfig(IReadOnlyList<ITetrisSingleGrid> gridsConfig, float boardSizeX, Action<string, double, double> callback)
	{
		int num = 0;
		int num2 = 0;
		foreach (ITetrisSingleGrid item in gridsConfig)
		{
			ITetrisSingleBlock block = item.Block;
			if (!StringUtils.IsBlank((block != null) ? block.StyleName : null))
			{
				double arg = ConvertConfigCoordToSmooth(num2);
				double arg2 = ConvertConfigCoordToSmooth(num);
				callback(item.Block.StyleName, arg, arg2);
			}
			num2++;
			if ((float)num2 > boardSizeX - 1f)
			{
				num++;
				num2 = 0;
			}
		}
	}

	public static ITetrominoConfig? GetTetrominoConfigByShapeName(string shapeName)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTetrisShapeConfigByName.GetConfig(shapeName, true);
		if (!config.HasValue)
		{
			return null;
		}
		CacheLru<int, ITetrisBoard> tetrisBoardFbLru = TetrisBoardFbLru;
		TetrisShapeConfig value = config.Value;
		ITetrisBoard val = tetrisBoardFbLru.Get(value.Id);
		if (val == null)
		{
			return null;
		}
		TetrominoConfig tetrominoConfig = new TetrominoConfig();
		value = config.Value;
		tetrominoConfig.ShapeName = value.Name;
		value = config.Value;
		tetrominoConfig.Type = Enum.Parse<SlidingBlocksDefine.ETetrominoType>(value.LogicType);
		tetrominoConfig.Board = val;
		return tetrominoConfig;
	}

	public static SlidingBlocksDefine.ETetrominoRotateState ConvertToTetrisRotationState(ETetrisRotation config)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected I4, but got Unknown
		SlidingBlocksDefine.ETetrominoRotateState result = SlidingBlocksDefine.ETetrominoRotateState.角度0;
		switch ((int)config)
		{
		case 0:
			result = SlidingBlocksDefine.ETetrominoRotateState.角度0;
			break;
		case 1:
			result = SlidingBlocksDefine.ETetrominoRotateState.角度90;
			break;
		case 2:
			result = SlidingBlocksDefine.ETetrominoRotateState.角度180;
			break;
		case 3:
			result = SlidingBlocksDefine.ETetrominoRotateState.角度270;
			break;
		}
		return result;
	}

	public static AActor? CreateDynamicCube(string styleName, double smoothX, double smoothY, Transform originTransform, UStaticMesh? boxMesh)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		if (boxMesh == null || !((UnrealObject)boxMesh).IsValid())
		{
			return null;
		}
		Transform transformByCoord = GetTransformByCoord(smoothX, smoothY, originTransform);
		AActor cubeActor = ActorSystem.Instance.Get(AActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
		AActor val = cubeActor;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			ActorSystem.Instance.Put("SlidingBlocksController.CreateDynamicCube fail", cubeActor, (TClearFunction)null);
			return null;
		}
		cubeActor.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USceneComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
		AActor val2 = cubeActor;
		FTransformDouble val3 = transformByCoord.ToUeTransform();
		ActorExtensions.D_K2_SetActorTransform(val2, ref val3, false, (FHitResult)null, true);
		UActorComponent val4 = cubeActor.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
		UStaticMeshComponent staticMeshComp = (UStaticMeshComponent)(object)((val4 is UStaticMeshComponent) ? val4 : null);
		UStaticMeshComponent val5 = staticMeshComp;
		if (val5 != null && ((UnrealObject)val5).IsValid())
		{
			staticMeshComp.SetStaticMesh(boxMesh);
			Nullable config = ConfigTetrisStyleConfigByName.GetConfig(styleName, true);
			if (config.HasValue)
			{
				ResourceSystem instance = ResourceSystem.Instance;
				TetrisStyleConfig value = config.Value;
				if (instance.CheckAssetLoaded<UMaterialInterface>(value.MaterialPath))
				{
					ResourceSystem instance2 = ResourceSystem.Instance;
					value = config.Value;
					UMaterialInterface loadedAsset = instance2.GetLoadedAsset<UMaterialInterface>(value.MaterialPath);
					UMaterialInstanceDynamic val6 = UKismetMaterialLibrary.CreateDynamicMaterialInstance((UObject)(object)cubeActor, loadedAsset, default(FName), (EMIDCreationFlags)0);
					((UPrimitiveComponent)staticMeshComp).SetMaterial(0, (UMaterialInterface)(object)val6);
				}
				else
				{
					ResourceSystem instance3 = ResourceSystem.Instance;
					value = config.Value;
					instance3.LoadAsync<UMaterialInterface>(value.MaterialPath, (Action<UMaterialInterface, string>)((UMaterialInterface? ret, string _) =>
					{
						//IL_0009: Unknown result type (might be due to invalid IL or missing references)
						//IL_000f: Unknown result type (might be due to invalid IL or missing references)
						UMaterialInstanceDynamic val7 = UKismetMaterialLibrary.CreateDynamicMaterialInstance((UObject)(object)cubeActor, ret, default(FName), (EMIDCreationFlags)0);
						((UPrimitiveComponent)staticMeshComp).SetMaterial(0, (UMaterialInterface)(object)val7);
					}), 100, "js_undefined");
				}
			}
		}
		return cubeActor;
	}

	public static bool DestroyCube(AActor cubeActor)
	{
		return ActorSystem.Instance.Put("SlidingBlocksUtil.DestroyCube", cubeActor, (TClearFunction)null);
	}

	public static Vector GetWorldLocationByCoord(double smoothX, double smoothY, Transform originTransform, Vector? @out = null)
	{
		float num = (SlidingBlocksGlobal.Setting?.CubeSize ?? 1.8f) * 100f;
		Vector? tempVector = _tempVector;
		if (tempVector != null)
		{
			tempVector.Set(smoothX * (double)num, 0.0, (0.0 - smoothY) * (double)num);
		}
		Vector val = @out ?? Vector.Create();
		if (_tempVector != null)
		{
			originTransform.TransformPosition(_tempVector, val);
		}
		return val;
	}

	public static Transform GetTransformByCoord(double smoothX, double smoothY, Transform originTransform, Transform? @out = null)
	{
		Transform val = @out ?? Transform.Create();
		GetWorldLocationByCoord(smoothX, smoothY, originTransform, val.GetLocation());
		val.SetRotation((IQuat)(object)originTransform.GetRotation());
		float cubeSize = SlidingBlocksGlobal.Setting.CubeSize;
		val.SetScale3D((IVector)(object)Vector.Create((double)cubeSize, (double)cubeSize, (double)cubeSize));
		return val;
	}

	public static double ConvertConfigCoordToSmooth(double floatCoord)
	{
		return floatCoord + 0.5;
	}

	public static double StandardSmoothCoordToCellCenter(double floatCoord)
	{
		return Math.Floor(floatCoord) + 0.5;
	}

	public static double MapToHalfInteger(double x)
	{
		double num = x + 0.5;
		double num2 = Math.Floor(num);
		if (num2.Equals(num))
		{
			return x;
		}
		return num2 + 0.5;
	}

	public static void CreateStaticDefaultValue()
	{
		_tempVector = Vector.Create();
	}

	public static void ResetStaticDefaultValue()
	{
		_tempVector = null;
		TetrisBoardFbLru.Clear();
	}
}

using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.PathLine.Pathline_EdgeWall;
using UnrealEngine;

public class PointInPolygonTest
{
	private readonly string TestPath = "/Game/Aki/Data/PathLine/Pathline_EdgeWall/BP_BasePathLine_Edgewall.BP_BasePathLine_Edgewall_C";

	public bool IsSplineInit;

	private readonly BinSet BinSet = new BinSet();

	private readonly List<Vector2D> TestPoints = new List<Vector2D>();

	private readonly Vector2D VectorProxy = Vector2D.Create();

	public void InitSpline()
	{
		string testPath = TestPath;
		if (!IsSplineInit)
		{
			ResourceSystem.Instance.LoadAsync<UClass>(testPath, (Action<UClass, string>)((UClass? result, string assetPath) =>
			{
				InitSplineAsset(result);
				IsSplineInit = true;
				BinSetup(TestPoints, 30, BinSet);
			}), 100, "Ui.MapUi");
		}
	}

	private void InitSplineAsset(UClass splineClass)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected Obj, but got Unknown
		AActor val = ActorSystem.Instance.Get<AActor>(splineClass.ClassStackOnlyPtr, MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
		USplineComponent val2 = null;
		if (val is BP_BasePathLine_Edgewall_C bP_BasePathLine_Edgewall_C)
		{
			FVectorDouble val3 = UKismetMathLibrary.Conv_VectorToVectorDouble(new Nullable(bP_BasePathLine_Edgewall_C.OriginalLocation).Value);
			FHitResult val4 = null;
			((AActor)bP_BasePathLine_Edgewall_C).D_K2_SetActorLocationAndRotation(val3, Rotator.ZeroRotator, false, ref val4, false);
			val2 = bP_BasePathLine_Edgewall_C.Spline;
		}
		int numberOfSplinePoints = val2.GetNumberOfSplinePoints();
		TestPoints.Clear();
		for (int i = 0; i < numberOfSplinePoints; i++)
		{
			FVectorDouble val5 = val2.D_GetLocationAtSplinePoint(i, (ESplineCoordinateSpace)1);
			TestPoints.Add(new Vector2D(val5.X, val5.Y));
		}
		val.K2_DestroyActor();
	}

	private void TrapBound(int index, int count, double vertexX0, double vertexX1, BinSet binSet)
	{
		double num = vertexX0;
		double num2 = vertexX1;
		if (vertexX0 > vertexX1)
		{
			num = vertexX1;
			num2 = vertexX0;
		}
		if (binSet.Bins[index].MinX > num)
		{
			binSet.Bins[index].MinX = num;
		}
		if (binSet.Bins[index].MaxX < num2)
		{
			binSet.Bins[index].MaxX = num2;
		}
		binSet.Bins[index].EdgeSet[count].MinX = num;
		binSet.Bins[index].EdgeSet[count].MaxX = num2;
	}

	public bool BinTest(Vector inputP)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		return BinTest(new Vector2D(inputP.X, inputP.Y));
	}

	public bool BinTest(Vector2D inputP)
	{
		if (!IsSplineInit)
		{
			return true;
		}
		VectorProxy.Set(inputP.X, inputP.Y);
		Vector2D vectorProxy = VectorProxy;
		BinSet binSet = BinSet;
		List<Vector2D> testPoints = TestPoints;
		if (vectorProxy.Y < binSet.MinY || vectorProxy.Y >= binSet.MaxY || vectorProxy.X < binSet.MinX || vectorProxy.X >= binSet.MaxX)
		{
			return false;
		}
		int num = (int)Math.Floor((vectorProxy.Y - binSet.MinY) * binSet.InvDeltaY);
		Bin bin = binSet.Bins[num];
		if (vectorProxy.X < bin.MinX || vectorProxy.X > bin.MaxX)
		{
			return false;
		}
		Edge[] edgeSet = bin.EdgeSet;
		int count = bin.Count;
		int num2 = 0;
		bool flag = false;
		int num3 = 0;
		while (num3 < count)
		{
			if (vectorProxy.X < edgeSet[num2].MinX)
			{
				do
				{
					if (edgeSet[num2].FullCross)
					{
						flag = !flag;
					}
					else
					{
						int id = edgeSet[num2].Id;
						bool flag2 = vectorProxy.Y <= testPoints[id].Y;
						bool flag3 = vectorProxy.Y <= testPoints[(id + 1) % testPoints.Count].Y;
						if (flag2 != flag3)
						{
							flag = !flag;
						}
					}
					num2++;
				}
				while (++num3 < count);
				return flag;
			}
			if (vectorProxy.X < edgeSet[num2].MaxX)
			{
				int id2 = edgeSet[num2].Id;
				Vector2D val = testPoints[id2];
				Vector2D val2 = testPoints[(id2 + 1) % testPoints.Count];
				if ((edgeSet[num2].FullCross || vectorProxy.Y <= val.Y != vectorProxy.Y <= val2.Y) && val.X - (val.Y - vectorProxy.Y) * (val2.X - val.X) / (val2.Y - val.Y) >= vectorProxy.X)
				{
					flag = !flag;
				}
			}
			num3++;
			num2++;
		}
		return flag;
	}

	private void BinSetup(List<Vector2D> polygon, int binNum, BinSet binSet)
	{
		int[] array = new int[binNum];
		binSet.BinNum = binNum;
		binSet.Bins = new Bin[binNum];
		binSet.MinX = (binSet.MaxX = polygon[0].X);
		binSet.MinY = (binSet.MaxY = polygon[0].Y);
		for (int i = 1; i < polygon.Count; i++)
		{
			Vector2D val = polygon[i];
			if (binSet.MinX > val.X)
			{
				binSet.MinX = val.X;
			}
			else if (binSet.MaxX < val.X)
			{
				binSet.MaxX = val.X;
			}
			if (binSet.MinY > val.Y)
			{
				binSet.MinY = val.Y;
			}
			else if (binSet.MaxY < val.Y)
			{
				binSet.MaxY = val.Y;
			}
		}
		binSet.MinY -= 1E-08 * (binSet.MaxY - binSet.MinY);
		binSet.MaxY += 1E-08 * (binSet.MaxY - binSet.MinY);
		binSet.DeltaY = (binSet.MaxY - binSet.MinY) / (double)binNum;
		binSet.InvDeltaY = 1.0 / binSet.DeltaY;
		Vector2D val2 = polygon[polygon.Count - 1];
		for (int j = 0; j < polygon.Count; j++)
		{
			Vector2D val3 = polygon[j];
			if (val2.Y != val3.Y)
			{
				Vector2D val4;
				Vector2D val5;
				if (val2.Y < val3.Y)
				{
					val4 = val3;
					val5 = val2;
				}
				else
				{
					val4 = val2;
					val5 = val3;
				}
				int num = (int)Math.Floor((val5.Y - binSet.MinY) * binSet.InvDeltaY);
				double num2 = (val4.Y - binSet.MinY) * binSet.InvDeltaY;
				int num3 = (int)Math.Floor(num2);
				if (num2 - (double)num3 == 0.0)
				{
					num3--;
				}
				for (int k = num; k <= num3; k++)
				{
					array[k]++;
				}
			}
			val2 = val3;
		}
		for (int l = 0; l < binNum; l++)
		{
			binSet.Bins[l] = new Bin();
			Edge[] array2 = new Edge[array[l]];
			for (int m = 0; m < array[l]; m++)
			{
				array2[m] = new Edge();
			}
			binSet.Bins[l].EdgeSet = array2;
			binSet.Bins[l].MinX = binSet.MaxX;
			binSet.Bins[l].MaxX = binSet.MinX;
			binSet.Bins[l].Count = 0;
		}
		val2 = polygon[polygon.Count - 1];
		int id = polygon.Count - 1;
		for (int n = 0; n < polygon.Count; n++)
		{
			Vector2D val3 = polygon[n];
			if (val2.Y != val3.Y)
			{
				Vector2D val4;
				Vector2D val5;
				if (val2.Y < val3.Y)
				{
					val4 = val3;
					val5 = val2;
				}
				else
				{
					val4 = val2;
					val5 = val3;
				}
				double num4 = (val5.Y - binSet.MinY) * binSet.InvDeltaY;
				int num5 = (int)Math.Floor(num4);
				double num6 = (val4.Y - binSet.MinY) * binSet.InvDeltaY;
				int num7 = (int)Math.Floor(num6);
				if (num6 - (double)num7 == 0.0)
				{
					num7--;
				}
				double num8 = val5.X;
				double num9 = binSet.DeltaY * (val4.X - val5.X) / (val4.Y - val5.Y);
				double num10 = num8;
				bool fullCross = false;
				int num11 = num5;
				while (num11 < num7)
				{
					num10 = val5.X + ((double)(num11 + 1) - num4) * num9;
					int count = binSet.Bins[num11].Count;
					binSet.Bins[num11].Count++;
					binSet.Bins[num11].EdgeSet[count].Id = id;
					binSet.Bins[num11].EdgeSet[count].FullCross = fullCross;
					TrapBound(num11, count, num8, num10, binSet);
					fullCross = true;
					num11++;
					num8 = num10;
				}
				num8 = num10;
				num10 = val4.X;
				int count2 = binSet.Bins[num7].Count;
				binSet.Bins[num7].Count++;
				binSet.Bins[num7].EdgeSet[count2].Id = id;
				binSet.Bins[num7].EdgeSet[count2].FullCross = false;
				TrapBound(num7, count2, num8, num10, binSet);
			}
			val2 = val3;
			id = n;
		}
		for (int num12 = 0; num12 < binSet.BinNum; num12++)
		{
			Array.Sort(binSet.Bins[num12].EdgeSet, (Edge a, Edge b) =>
			{
				if (a.MinX == b.MinX)
				{
					return 0;
				}
				return (!(a.MinX < b.MinX)) ? 1 : (-1);
			});
		}
	}
}

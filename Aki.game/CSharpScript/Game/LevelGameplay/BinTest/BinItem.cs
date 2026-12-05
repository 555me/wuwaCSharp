using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.PathLine.Pathline_EdgeWall;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.BinTest;

public class BinItem
{
	private const int TEST_AREA_COUNT = 30;

	public int MapId = -1;

	public int DungeonId = -1;

	public BinSet BinSet = new BinSet();

	public List<Vector2D> TestPoints = new List<Vector2D>();

	public Action? InitCallback;

	public void Init(string path)
	{
		ResourceSystem.Instance.LoadAsync<UClass>(path, (Action<UClass, string>)((UClass? result, string _) =>
		{
			if (result != null && InitSplineAsset(result))
			{
				BinSetup(TestPoints, 30, BinSet);
				if (InitCallback != null)
				{
					InitCallback();
				}
			}
			else
			{
				Log.Instance.Error((ELogModule)57, (ELogAuthor)43, "样条Asset资源加载错误，或选中的目标样条非BP_BasePathLine_Edgewall类", new ReadOnlySpan<(string, object)>(("Path", (object)path)));
			}
		}), 100, "js_undefined");
	}

	private bool InitSplineAsset(UClass? splineClass)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		AActor val = ActorSystem.Instance.Get(splineClass.ClassStackOnlyPtr, MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
		if (val is BP_BasePathLine_Edgewall_C bP_BasePathLine_Edgewall_C)
		{
			FVectorDouble val2 = UKismetMathLibrary.Conv_VectorToVectorDouble(bP_BasePathLine_Edgewall_C.OriginalLocation);
			FHitResult val3 = null;
			((AActor)bP_BasePathLine_Edgewall_C).D_K2_SetActorLocationAndRotation(val2, Rotator.ZeroRotator, false, ref val3, false);
			USplineComponent spline = bP_BasePathLine_Edgewall_C.Spline;
			int numberOfSplinePoints = spline.GetNumberOfSplinePoints();
			TestPoints.Clear();
			int i = 0;
			for (int num = numberOfSplinePoints; i < num; i++)
			{
				FVectorDouble val4 = spline.D_GetLocationAtSplinePoint(i, (ESplineCoordinateSpace)1);
				TestPoints.Add(new Vector2D(val4.X, val4.Y));
			}
			val.K2_DestroyActor();
			return true;
		}
		return false;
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

	public bool BinTest(IVector2D inputP)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		Vector2D val = new Vector2D(inputP.X, inputP.Y);
		BinSet binSet = BinSet;
		List<Vector2D> testPoints = TestPoints;
		if (val.Y < binSet.MinY || val.Y >= binSet.MaxY || val.X < binSet.MinX || val.X >= binSet.MaxX)
		{
			return false;
		}
		int index = (int)Math.Floor((val.Y - binSet.MinY) * binSet.ReciprocalDeltaY);
		Bin bin = binSet.Bins[index];
		if (val.X < bin.MinX || val.X > bin.MaxX)
		{
			return false;
		}
		List<Edge> edgeSet = bin.EdgeSet;
		int count = bin.Count;
		int num = 0;
		bool flag = false;
		int num2 = 0;
		while (num2 < count)
		{
			if (val.X < edgeSet[num].MinX)
			{
				do
				{
					if (edgeSet[num].FullCross)
					{
						flag = !flag;
					}
					else
					{
						int id = edgeSet[num].Id;
						if (val.Y <= testPoints[id].Y != val.Y <= testPoints[(id + 1) % testPoints.Count].Y)
						{
							flag = !flag;
						}
					}
					num++;
				}
				while (++num2 < count);
				return flag;
			}
			if (val.X < edgeSet[num].MaxX)
			{
				int id2 = edgeSet[num].Id;
				Vector2D val2 = testPoints[id2];
				Vector2D val3 = testPoints[(id2 + 1) % testPoints.Count];
				if ((edgeSet[num].FullCross || val.Y <= val2.Y != val.Y <= val3.Y) && val2.X - (val2.Y - val.Y) * (val3.X - val2.X) / (val3.Y - val2.Y) >= val.X)
				{
					flag = !flag;
				}
			}
			num2++;
			num++;
		}
		return flag;
	}

	private void BinSetup(List<Vector2D> polygon, int binNum, BinSet binSet)
	{
		int[] array = new int[binNum];
		binSet.BinNum = binNum;
		binSet.Bins = new List<Bin>(binNum);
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
		binSet.ReciprocalDeltaY = 1.0 / binSet.DeltaY;
		Vector2D val2 = polygon[polygon.Count - 1];
		Vector2D val3 = null;
		Vector2D val4 = null;
		Vector2D val5 = null;
		foreach (Vector2D item in polygon)
		{
			if (val2.Y != item.Y)
			{
				if (val2.Y < item.Y)
				{
					val4 = item;
					val5 = val2;
				}
				else
				{
					val4 = val2;
					val5 = item;
				}
				int num = (int)Math.Floor((val5.Y - binSet.MinY) * binSet.ReciprocalDeltaY);
				double num2 = (val4.Y - binSet.MinY) * binSet.ReciprocalDeltaY;
				int num3 = (int)Math.Floor(num2);
				if (num2 - (double)num3 == 0.0)
				{
					num3--;
				}
				for (int j = num; j <= num3; j++)
				{
					array[j]++;
				}
			}
			val2 = item;
		}
		for (int k = 0; k < binNum; k++)
		{
			binSet.Bins.Add(new Bin());
			List<Edge> list = new List<Edge>(array[k]);
			for (int l = 0; l < array[k]; l++)
			{
				list.Add(new Edge());
			}
			binSet.Bins[k].EdgeSet = list;
			binSet.Bins[k].MinX = binSet.MaxX;
			binSet.Bins[k].MaxX = binSet.MinX;
			binSet.Bins[k].Count = 0;
		}
		val2 = polygon[polygon.Count - 1];
		int id = polygon.Count - 1;
		for (int m = 0; m < polygon.Count; m++)
		{
			val3 = polygon[m];
			if (val2.Y != val3.Y)
			{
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
				double num4 = (val5.Y - binSet.MinY) * binSet.ReciprocalDeltaY;
				int num5 = (int)Math.Floor(num4);
				double num6 = (val4.Y - binSet.MinY) * binSet.ReciprocalDeltaY;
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
				int num12 = binSet.Bins[num7].Count++;
				binSet.Bins[num7].EdgeSet[num12].Id = id;
				binSet.Bins[num7].EdgeSet[num12].FullCross = false;
				TrapBound(num7, num12, num8, num10, binSet);
			}
			val2 = val3;
			id = m;
		}
		for (int n = 0; n < binSet.BinNum; n++)
		{
			binSet.Bins[n].EdgeSet.Sort((Edge a, Edge b) =>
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

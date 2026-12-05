using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

public record ShapeConfig
{
	public int Id { get; init; }

	public byte[,] Matrix { get; init; }

	public int Weight { get; init; }

	public ETetrisRotation[] DistinctRotations { get; init; }

	public ShapeConfig(int id, byte[,] matrix, int weight)
	{
		Id = id;
		Matrix = matrix;
		Weight = weight;
		int length = Matrix.GetLength(1);
		int length2 = Matrix.GetLength(0);
		HashSet<(int, int)> hashSet = new HashSet<(int, int)>();
		for (int i = 0; i < length2; i++)
		{
			for (int j = 0; j < length; j++)
			{
				if (Matrix[i, j] == 1)
				{
					hashSet.Add((i, j));
				}
			}
		}
		int num = 1;
		List<ETetrisRotation> list = new List<ETetrisRotation>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<ETetrisRotation> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = ETetrisRotation.Origin;
		List<ETetrisRotation> list2 = list;
		index = 1;
		List<HashSet<(int, int)>> list3 = new List<HashSet<(int, int)>>(index);
		CollectionsMarshal.SetCount(list3, index);
		Span<HashSet<(int, int)>> span2 = CollectionsMarshal.AsSpan(list3);
		num = 0;
		span2[num] = hashSet;
		List<HashSet<(int, int)>> list4 = list3;
		ETetrisRotation[] array = new ETetrisRotation[3]
		{
			ETetrisRotation.Clockwise90,
			ETetrisRotation.Clockwise180,
			ETetrisRotation.Clockwise270
		};
		foreach (ETetrisRotation eTetrisRotation in array)
		{
			HashSet<(int, int)> hashSet2 = new HashSet<(int, int)>();
			foreach (var item in hashSet)
			{
				hashSet2.Add(TetrisUtils.GetRotatedOffset(item, length, length2, eTetrisRotation));
			}
			bool flag = true;
			foreach (HashSet<(int, int)> item2 in list4)
			{
				if (hashSet2.SetEquals(item2))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				list2.Add(eTetrisRotation);
				list4.Add(hashSet2);
			}
		}
		DistinctRotations = list2.ToArray();
	}
}

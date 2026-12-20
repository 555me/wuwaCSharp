using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.GamePlay.Bubble.Enum;

namespace Aki.Game.LevelGamePlay.BubbleBarrier;

public class BubbleWorld : IClear
{
	private readonly sbyte[] CoordX = new sbyte[1024];

	private readonly sbyte[] CoordY = new sbyte[1024];

	private readonly sbyte[] CoordZ = new sbyte[1024];

	private readonly double[] PosX = new double[1024];

	private readonly double[] PosY = new double[1024];

	private readonly double[] PosZ = new double[1024];

	private readonly byte[] Color = new byte[1024];

	public readonly int[] RenderHandle = new int[1024];

	private readonly Dictionary<int, int> KeyToSlot = new Dictionary<int, int>();

	private readonly int[] SlotToKey = new int[1024];

	private readonly int[] QueueBuf = new int[1024];

	private readonly int[] VisitedBuf = new int[1024];

	private int VisitedGen;

	public readonly int[] MatchResult = new int[1024];

	public int MatchResultCount;

	public readonly int[] MatchDepth = new int[1024];

	public readonly int[] DisconnectResult = new int[1024];

	public int DisconnectResultCount;

	public readonly int[] UniversalMatchResult = new int[1024];

	public readonly int[] UniversalMatchDepth = new int[1024];

	private readonly int[] UniversalUnionVisited = new int[1024];

	private readonly int[] UniversalUnionResultIndex = new int[1024];

	private int UniversalUnionGen;

	private float SweepRadiusSq;

	private int CoreKey = BubbleBarrierUtils.PackKey(0, 0, 0);

	private float BoundMinX;

	private float BoundMinY;

	private float BoundMinZ;

	private float BoundMaxX;

	private float BoundMaxY;

	private float BoundMaxZ;

	private float BoundSphereRadiusSq;

	private bool BoundsDirty = true;

	public int Count { get; private set; }

	public float GridScale { get; private set; } = 10f;

	public float BubbleRadius { get; private set; }

	public int MaxCoordinateX { get; private set; } = 31;

	public int MaxCoordinateY { get; private set; } = 31;

	public int MaxCoordinateZ { get; private set; } = 31;

	public BubbleBoundary Boundary { get; private set; } = BubbleBoundary.FromCoordinateLimit(31, 31, 31);

	public int RemainNonCoreCount
	{
		get
		{
			if (!KeyToSlot.ContainsKey(CoreKey))
			{
				return Count;
			}
			return Count - 1;
		}
	}

	public int CoreSlot => KeyToSlot.GetValueOrDefault(CoreKey, -1);

	public bool IsWithinBoundary(int x, int y, int z)
	{
		return Boundary.Contains(x, y, z);
	}

	public static bool IsWithinGridRange(int x, int y, int z)
	{
		if (x >= -64 && x < 64 && y >= -64 && y < 64 && z >= -64)
		{
			return z < 64;
		}
		return false;
	}

	public void CopyFrom(BubbleWorld source)
	{
		GridScale = source.GridScale;
		BubbleRadius = source.BubbleRadius;
		MaxCoordinateX = source.MaxCoordinateX;
		MaxCoordinateY = source.MaxCoordinateY;
		MaxCoordinateZ = source.MaxCoordinateZ;
		Boundary = source.Boundary;
		SweepRadiusSq = source.SweepRadiusSq;
		CoreKey = source.CoreKey;
		BoundMinX = source.BoundMinX;
		BoundMinY = source.BoundMinY;
		BoundMinZ = source.BoundMinZ;
		BoundMaxX = source.BoundMaxX;
		BoundMaxY = source.BoundMaxY;
		BoundMaxZ = source.BoundMaxZ;
		BoundSphereRadiusSq = source.BoundSphereRadiusSq;
		BoundsDirty = source.BoundsDirty;
		Count = source.Count;
		KeyToSlot.Clear();
		foreach (KeyValuePair<int, int> item in source.KeyToSlot)
		{
			KeyToSlot[item.Key] = item.Value;
		}
		Array.Copy(source.CoordX, CoordX, source.Count);
		Array.Copy(source.CoordY, CoordY, source.Count);
		Array.Copy(source.CoordZ, CoordZ, source.Count);
		Array.Copy(source.PosX, PosX, source.Count);
		Array.Copy(source.PosY, PosY, source.Count);
		Array.Copy(source.PosZ, PosZ, source.Count);
		Array.Copy(source.Color, Color, source.Count);
		Array.Copy(source.SlotToKey, SlotToKey, source.Count);
		Array.Fill(RenderHandle, -1);
		Array.Clear(VisitedBuf);
		Array.Clear(UniversalUnionVisited);
		VisitedGen = 0;
		UniversalUnionGen = 0;
	}

	public void CountColors(IReadOnlyCollection<BPE_BubbleColor> colors, IDictionary<BPE_BubbleColor, int> output)
	{
		output.Clear();
		foreach (BPE_BubbleColor color2 in colors)
		{
			output[color2] = 0;
		}
		for (int i = 0; i < Count; i++)
		{
			if (!IsCore(i))
			{
				BPE_BubbleColor color = GetColor(i);
				if (output.ContainsKey(color))
				{
					output[color]++;
				}
			}
		}
	}

	public void CollectColors(ISet<BPE_BubbleColor> output)
	{
		for (int i = 0; i < Count; i++)
		{
			if (!IsCore(i))
			{
				output.Add(GetColor(i));
			}
		}
	}

	public void Reset(float scale, int coreX, int coreY, int coreZ, int maxCoordinateX, int maxCoordinateY, int maxCoordinateZ, BubbleBoundary? boundary = null)
	{
		GridScale = scale;
		BubbleRadius = scale / (float)Math.Sqrt(2.0);
		MaxCoordinateX = maxCoordinateX;
		MaxCoordinateY = maxCoordinateY;
		MaxCoordinateZ = maxCoordinateZ;
		Boundary = boundary ?? BubbleBoundary.FromCoordinateLimit(maxCoordinateX, maxCoordinateY, maxCoordinateZ);
		float num = 2f * BubbleRadius;
		SweepRadiusSq = num * num;
		CoreKey = BubbleBarrierUtils.PackKey(coreX, coreY, coreZ);
		KeyToSlot.Clear();
		Count = 0;
		BoundsDirty = true;
	}

	public bool ClearObject()
	{
		KeyToSlot.Clear();
		Count = 0;
		MatchResultCount = 0;
		DisconnectResultCount = 0;
		BoundsDirty = true;
		return true;
	}

	public BPE_BubbleColor GetColor(int slot)
	{
		return (BPE_BubbleColor)Color[slot];
	}

	public bool IsCore(int slot)
	{
		return SlotToKey[slot] == CoreKey;
	}

	public int GetKey(int slot)
	{
		return SlotToKey[slot];
	}

	public int GetSlot(int key)
	{
		return KeyToSlot.GetValueOrDefault(key, -1);
	}

	public double GetLocalX(int slot)
	{
		return PosX[slot];
	}

	public double GetLocalY(int slot)
	{
		return PosY[slot];
	}

	public double GetLocalZ(int slot)
	{
		return PosZ[slot];
	}

	public int GetNeighborSlot(int slot, int k)
	{
		int num = k * 3;
		int key = BubbleBarrierUtils.PackKey(CoordX[slot] + BubbleBarrierDefine.NeighborOffsets[num], CoordY[slot] + BubbleBarrierDefine.NeighborOffsets[num + 1], CoordZ[slot] + BubbleBarrierDefine.NeighborOffsets[num + 2]);
		return KeyToSlot.GetValueOrDefault(key, -1);
	}

	public bool IsEnclosed(int slot)
	{
		sbyte b = CoordX[slot];
		sbyte b2 = CoordY[slot];
		sbyte b3 = CoordZ[slot];
		for (int i = 0; i < 12; i++)
		{
			int num = i * 3;
			int key = BubbleBarrierUtils.PackKey(b + BubbleBarrierDefine.NeighborOffsets[num], b2 + BubbleBarrierDefine.NeighborOffsets[num + 1], b3 + BubbleBarrierDefine.NeighborOffsets[num + 2]);
			if (!KeyToSlot.ContainsKey(key))
			{
				return false;
			}
		}
		return true;
	}

	public int Add(int x, int y, int z, BPE_BubbleColor color)
	{
		return AddInternal(x, y, z, color, allowOutsideBoundary: false);
	}

	public int AddShotBubble(int x, int y, int z, BPE_BubbleColor color)
	{
		return AddInternal(x, y, z, color, allowOutsideBoundary: true);
	}

	public int AddCore()
	{
		return AddInternal(BubbleBarrierUtils.UnpackX(CoreKey), BubbleBarrierUtils.UnpackY(CoreKey), BubbleBarrierUtils.UnpackZ(CoreKey), BPE_BubbleColor.Golden, allowOutsideBoundary: false);
	}

	private int AddInternal(int x, int y, int z, BPE_BubbleColor color, bool allowOutsideBoundary)
	{
		if (!IsWithinGridRange(x, y, z))
		{
			return -1;
		}
		if (!allowOutsideBoundary && !IsWithinBoundary(x, y, z))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("coord", new int[3] { x, y, z });
			buffer[1] = ("boundary", Boundary);
			instance.Error((ELogModule)109, (ELogAuthor)73, "[BubbleBarrier] 泡泡坐标超出配置限制", (ReadOnlySpan<(string, object)>)buffer);
			return -1;
		}
		if (!BubbleBarrierUtils.IsValidCoord(x, y, z) || Count >= 1024)
		{
			return -1;
		}
		int num = BubbleBarrierUtils.PackKey(x, y, z);
		if (KeyToSlot.ContainsKey(num))
		{
			return -1;
		}
		int num2 = Count++;
		CoordX[num2] = (sbyte)x;
		CoordY[num2] = (sbyte)y;
		CoordZ[num2] = (sbyte)z;
		float gridScale = GridScale;
		PosX[num2] = (float)x * gridScale;
		PosY[num2] = (float)y * gridScale;
		PosZ[num2] = (float)z * gridScale;
		Color[num2] = (byte)color;
		RenderHandle[num2] = -1;
		SlotToKey[num2] = num;
		KeyToSlot[num] = num2;
		ExpandBounds((float)x * gridScale, (float)y * gridScale, (float)z * gridScale);
		return num2;
	}

	public int RemoveAt(int slot)
	{
		int num = Count - 1;
		KeyToSlot.Remove(SlotToKey[slot]);
		Count = num;
		BoundsDirty = true;
		if (slot == num)
		{
			return -1;
		}
		CoordX[slot] = CoordX[num];
		CoordY[slot] = CoordY[num];
		CoordZ[slot] = CoordZ[num];
		PosX[slot] = PosX[num];
		PosY[slot] = PosY[num];
		PosZ[slot] = PosZ[num];
		Color[slot] = Color[num];
		RenderHandle[slot] = RenderHandle[num];
		int num2 = SlotToKey[num];
		SlotToKey[slot] = num2;
		KeyToSlot[num2] = slot;
		return num;
	}

	private void ExpandBounds(double px, double py, double pz)
	{
		if (BoundsDirty)
		{
			RecalculateBounds();
			return;
		}
		float num = 2f * BubbleRadius;
		if (px - (double)num < (double)BoundMinX)
		{
			BoundMinX = (float)(px - (double)num);
		}
		if (py - (double)num < (double)BoundMinY)
		{
			BoundMinY = (float)(py - (double)num);
		}
		if (pz - (double)num < (double)BoundMinZ)
		{
			BoundMinZ = (float)(pz - (double)num);
		}
		if (px + (double)num > (double)BoundMaxX)
		{
			BoundMaxX = (float)(px + (double)num);
		}
		if (py + (double)num > (double)BoundMaxY)
		{
			BoundMaxY = (float)(py + (double)num);
		}
		if (pz + (double)num > (double)BoundMaxZ)
		{
			BoundMaxZ = (float)(pz + (double)num);
		}
		float num2 = (float)BubbleBarrierUtils.UnpackX(CoreKey) * GridScale;
		float num3 = (float)BubbleBarrierUtils.UnpackY(CoreKey) * GridScale;
		float num4 = (float)BubbleBarrierUtils.UnpackZ(CoreKey) * GridScale;
		double num5 = px - (double)num2;
		double num6 = py - (double)num3;
		double num7 = pz - (double)num4;
		double num8 = Math.Sqrt(num5 * num5 + num6 * num6 + num7 * num7) + (double)num;
		if (num8 * num8 > (double)BoundSphereRadiusSq)
		{
			BoundSphereRadiusSq = (float)(num8 * num8);
		}
	}

	private void RecalculateBounds()
	{
		int count = Count;
		float num = 2f * BubbleRadius;
		if (count == 0)
		{
			BoundMinX = (BoundMinY = (BoundMinZ = 0f));
			BoundMaxX = (BoundMaxY = (BoundMaxZ = 0f));
			BoundSphereRadiusSq = 0f;
			BoundsDirty = false;
			return;
		}
		double num2 = double.PositiveInfinity;
		double num3 = double.PositiveInfinity;
		double num4 = double.PositiveInfinity;
		double num5 = double.NegativeInfinity;
		double num6 = double.NegativeInfinity;
		double num7 = double.NegativeInfinity;
		float num8 = (float)BubbleBarrierUtils.UnpackX(CoreKey) * GridScale;
		float num9 = (float)BubbleBarrierUtils.UnpackY(CoreKey) * GridScale;
		float num10 = (float)BubbleBarrierUtils.UnpackZ(CoreKey) * GridScale;
		double num11 = 0.0;
		double[] posX = PosX;
		double[] posY = PosY;
		double[] posZ = PosZ;
		for (int i = 0; i < count; i++)
		{
			double num12 = posX[i];
			double num13 = posY[i];
			double num14 = posZ[i];
			num2 = ((num12 < num2) ? num12 : num2);
			num3 = ((num13 < num3) ? num13 : num3);
			num4 = ((num14 < num4) ? num14 : num4);
			num5 = ((num12 > num5) ? num12 : num5);
			num6 = ((num13 > num6) ? num13 : num6);
			num7 = ((num14 > num7) ? num14 : num7);
			double num15 = num12 - (double)num8;
			double num16 = num13 - (double)num9;
			double num17 = num14 - (double)num10;
			double num18 = num15 * num15 + num16 * num16 + num17 * num17;
			num11 = ((num18 > num11) ? num18 : num11);
		}
		BoundMinX = (float)(num2 - (double)num);
		BoundMinY = (float)(num3 - (double)num);
		BoundMinZ = (float)(num4 - (double)num);
		BoundMaxX = (float)(num5 + (double)num);
		BoundMaxY = (float)(num6 + (double)num);
		BoundMaxZ = (float)(num7 + (double)num);
		double num19 = Math.Sqrt(num11) + (double)num;
		BoundSphereRadiusSq = (float)(num19 * num19);
		BoundsDirty = false;
	}

	private bool RaySphereBroadTest(double ox, double oy, double oz, double dx, double dy, double dz)
	{
		double num = (double)((float)BubbleBarrierUtils.UnpackX(CoreKey) * GridScale) - ox;
		double num2 = (double)((float)BubbleBarrierUtils.UnpackY(CoreKey) * GridScale) - oy;
		double num3 = (double)((float)BubbleBarrierUtils.UnpackZ(CoreKey) * GridScale) - oz;
		double num4 = num * num + num2 * num2 + num3 * num3;
		if (num4 <= (double)BoundSphereRadiusSq)
		{
			return true;
		}
		double num5 = num * dx + num2 * dy + num3 * dz;
		if (num5 < 0.0)
		{
			return false;
		}
		return num4 - num5 * num5 <= (double)BoundSphereRadiusSq;
	}

	private double ClipRayAabb(double ox, double oy, double oz, double dx, double dy, double dz)
	{
		double num = 0.0;
		double num2 = double.PositiveInfinity;
		for (int i = 0; i < 3; i++)
		{
			double num3 = i switch
			{
				1 => oy, 
				0 => ox, 
				_ => oz, 
			};
			double num4 = i switch
			{
				1 => dy, 
				0 => dx, 
				_ => dz, 
			};
			float num5 = i switch
			{
				1 => BoundMinY, 
				0 => BoundMinX, 
				_ => BoundMinZ, 
			};
			float num6 = i switch
			{
				1 => BoundMaxY, 
				0 => BoundMaxX, 
				_ => BoundMaxZ, 
			};
			if (num4 == 0.0)
			{
				if (num3 < (double)num5 || num3 > (double)num6)
				{
					return -1.0;
				}
				continue;
			}
			double num7 = 1.0 / num4;
			double num8 = ((double)num5 - num3) * num7;
			double num9 = ((double)num6 - num3) * num7;
			if (num8 > num9)
			{
				double num10 = num9;
				num9 = num8;
				num8 = num10;
			}
			num = ((num8 > num) ? num8 : num);
			num2 = ((num9 < num2) ? num9 : num2);
		}
		if (!(num2 < num))
		{
			return num2;
		}
		return -1.0;
	}

	public void Raycast(double ox, double oy, double oz, double dx, double dy, double dz, IBubbleRaycastResult outResult)
	{
		outResult.Hit = false;
		outResult.HitSlot = -1;
		outResult.AttachKey = -1;
		int count = Count;
		if (count == 0)
		{
			return;
		}
		if (BoundsDirty)
		{
			RecalculateBounds();
		}
		if (!RaySphereBroadTest(ox, oy, oz, dx, dy, dz))
		{
			return;
		}
		double num = ClipRayAabb(ox, oy, oz, dx, dy, dz);
		if (num < 0.0)
		{
			return;
		}
		float sweepRadiusSq = SweepRadiusSq;
		double[] posX = PosX;
		double[] posY = PosY;
		double[] posZ = PosZ;
		double num2 = num + (double)(2f * BubbleRadius);
		int num3 = -1;
		for (int i = 0; i < count; i++)
		{
			double num4 = posX[i] - ox;
			double num5 = posY[i] - oy;
			double num6 = posZ[i] - oz;
			double num7 = num4 * dx + num5 * dy + num6 * dz;
			double num8 = num4 * num4 + num5 * num5 + num6 * num6;
			if (num7 < 0.0 && num8 > (double)sweepRadiusSq)
			{
				continue;
			}
			double num9 = num7 * num7 - (num8 - (double)sweepRadiusSq);
			if (!(num9 < 0.0))
			{
				double num10 = num7 - Math.Sqrt(num9);
				if (num10 >= 0.0 && num10 < num2)
				{
					num2 = num10;
					num3 = i;
				}
			}
		}
		if (num3 != -1)
		{
			outResult.Hit = true;
			outResult.HitSlot = num3;
			outResult.HitT = (float)num2;
			double vx = ox + dx * num2 - posX[num3];
			double vy = oy + dy * num2 - posY[num3];
			double vz = oz + dz * num2 - posZ[num3];
			ResolveAttachSlot(num3, vx, vy, vz, outResult);
		}
	}

	private void ResolveAttachSlot(int hitSlot, double vx, double vy, double vz, IBubbleRaycastResult outResult)
	{
		sbyte b = CoordX[hitSlot];
		sbyte b2 = CoordY[hitSlot];
		sbyte b3 = CoordZ[hitSlot];
		double num = double.NegativeInfinity;
		int attachKey = -1;
		int attachX = 0;
		int attachY = 0;
		int attachZ = 0;
		for (int i = 0; i < 12; i++)
		{
			int num2 = i * 3;
			double num3 = vx * (double)BubbleBarrierDefine.NeighborDirs[num2] + vy * (double)BubbleBarrierDefine.NeighborDirs[num2 + 1] + vz * (double)BubbleBarrierDefine.NeighborDirs[num2 + 2];
			if (num3 <= num)
			{
				continue;
			}
			int num4 = b + BubbleBarrierDefine.NeighborOffsets[num2];
			int num5 = b2 + BubbleBarrierDefine.NeighborOffsets[num2 + 1];
			int num6 = b3 + BubbleBarrierDefine.NeighborOffsets[num2 + 2];
			if (IsWithinGridRange(num4, num5, num6))
			{
				int num7 = BubbleBarrierUtils.PackKey(num4, num5, num6);
				if (!KeyToSlot.ContainsKey(num7))
				{
					num = num3;
					attachKey = num7;
					attachX = num4;
					attachY = num5;
					attachZ = num6;
				}
			}
		}
		outResult.AttachKey = attachKey;
		outResult.AttachX = attachX;
		outResult.AttachY = attachY;
		outResult.AttachZ = attachZ;
	}

	public int FloodFillMatch(int startSlot, BPE_BubbleColor universalColor)
	{
		int num = ++VisitedGen;
		int[] visitedBuf = VisitedBuf;
		int[] queueBuf = QueueBuf;
		int[] matchResult = MatchResult;
		int[] matchDepth = MatchDepth;
		int[] disconnectResult = DisconnectResult;
		BPE_BubbleColor color = GetColor(startSlot);
		int num2 = 0;
		int num3 = 0;
		queueBuf[num3] = startSlot;
		disconnectResult[num3] = 0;
		num3++;
		visitedBuf[startSlot] = num;
		int num4 = 0;
		matchResult[num4] = startSlot;
		matchDepth[num4] = 0;
		num4++;
		while (num2 < num3)
		{
			int num5 = queueBuf[num2];
			int num6 = disconnectResult[num2];
			num2++;
			sbyte b = CoordX[num5];
			sbyte b2 = CoordY[num5];
			sbyte b3 = CoordZ[num5];
			for (int i = 0; i < 12; i++)
			{
				int num7 = i * 3;
				int key = BubbleBarrierUtils.PackKey(b + BubbleBarrierDefine.NeighborOffsets[num7], b2 + BubbleBarrierDefine.NeighborOffsets[num7 + 1], b3 + BubbleBarrierDefine.NeighborOffsets[num7 + 2]);
				if (KeyToSlot.TryGetValue(key, out var value) && visitedBuf[value] != num && !IsCore(value))
				{
					BPE_BubbleColor color2 = GetColor(value);
					if (color2 == color || color2 == universalColor)
					{
						visitedBuf[value] = num;
						queueBuf[num3] = value;
						disconnectResult[num3] = num6 + 1;
						num3++;
						matchResult[num4] = value;
						matchDepth[num4] = num6 + 1;
						num4++;
					}
				}
			}
		}
		MatchResultCount = num4;
		return num4;
	}

	public bool HasNeighborColor(int slot, BPE_BubbleColor color)
	{
		for (int i = 0; i < 12; i++)
		{
			int neighborSlot = GetNeighborSlot(slot, i);
			if (neighborSlot != -1 && !IsCore(neighborSlot) && GetColor(neighborSlot) == color)
			{
				return true;
			}
		}
		return false;
	}

	public int CollectColor(BPE_BubbleColor color)
	{
		int num = 0;
		for (int i = 0; i < Count; i++)
		{
			if (!IsCore(i) && GetColor(i) == color)
			{
				MatchResult[num] = i;
				MatchDepth[num] = 0;
				num++;
			}
		}
		MatchResultCount = num;
		return num;
	}

	public int CollectUniversalMatches(int universalSlot, BPE_BubbleColor universalColor)
	{
		int num = 0;
		for (int i = 0; i < Count; i++)
		{
			byte b = Color[i];
			if (!IsCore(i) && b < 6)
			{
				num |= 1 << (int)b;
			}
		}
		int num2 = 0;
		int num3 = ++UniversalUnionGen;
		for (int j = 0; j < 6; j++)
		{
			if ((num & (1 << j)) == 0)
			{
				continue;
			}
			BPE_BubbleColor targetColor = (BPE_BubbleColor)j;
			int num4 = FloodFillUniversalAsColor(universalSlot, targetColor, universalColor);
			if (num4 < 3)
			{
				continue;
			}
			for (int k = 0; k < num4; k++)
			{
				int num5 = MatchResult[k];
				if (UniversalUnionVisited[num5] == num3)
				{
					int num6 = UniversalUnionResultIndex[num5];
					if (MatchDepth[k] < UniversalMatchDepth[num6])
					{
						UniversalMatchDepth[num6] = MatchDepth[k];
					}
				}
				else
				{
					UniversalUnionVisited[num5] = num3;
					UniversalUnionResultIndex[num5] = num2;
					UniversalMatchResult[num2] = num5;
					UniversalMatchDepth[num2] = MatchDepth[k];
					num2++;
				}
			}
		}
		return num2;
	}

	private int FloodFillUniversalAsColor(int universalSlot, BPE_BubbleColor targetColor, BPE_BubbleColor universalColor)
	{
		int num = ++VisitedGen;
		int[] visitedBuf = VisitedBuf;
		int[] queueBuf = QueueBuf;
		int[] matchResult = MatchResult;
		int[] matchDepth = MatchDepth;
		int[] disconnectResult = DisconnectResult;
		int num2 = 0;
		int num3 = 0;
		queueBuf[num3] = universalSlot;
		disconnectResult[num3] = 0;
		num3++;
		visitedBuf[universalSlot] = num;
		int num4 = 0;
		while (num2 < num3)
		{
			int num5 = queueBuf[num2];
			int num6 = disconnectResult[num2];
			num2++;
			matchResult[num4] = num5;
			matchDepth[num4] = num6;
			num4++;
			for (int i = 0; i < 12; i++)
			{
				int neighborSlot = GetNeighborSlot(num5, i);
				if (neighborSlot != -1 && visitedBuf[neighborSlot] != num)
				{
					BPE_BubbleColor color = GetColor(neighborSlot);
					if (!IsCore(neighborSlot) && (color == targetColor || color == universalColor))
					{
						visitedBuf[neighborSlot] = num;
						queueBuf[num3] = neighborSlot;
						disconnectResult[num3] = num6 + 1;
						num3++;
					}
				}
			}
		}
		MatchResultCount = num4;
		return num4;
	}

	public int CollectDisconnected()
	{
		int coreSlot = CoreSlot;
		DisconnectResultCount = 0;
		if (coreSlot == -1)
		{
			return 0;
		}
		int num = ++VisitedGen;
		int[] visitedBuf = VisitedBuf;
		int[] queueBuf = QueueBuf;
		int num2 = 0;
		int num3 = 0;
		queueBuf[num3++] = coreSlot;
		visitedBuf[coreSlot] = num;
		while (num2 < num3)
		{
			int num4 = queueBuf[num2++];
			sbyte b = CoordX[num4];
			sbyte b2 = CoordY[num4];
			sbyte b3 = CoordZ[num4];
			for (int i = 0; i < 12; i++)
			{
				int num5 = i * 3;
				int key = BubbleBarrierUtils.PackKey(b + BubbleBarrierDefine.NeighborOffsets[num5], b2 + BubbleBarrierDefine.NeighborOffsets[num5 + 1], b3 + BubbleBarrierDefine.NeighborOffsets[num5 + 2]);
				if (KeyToSlot.TryGetValue(key, out var value) && visitedBuf[value] != num)
				{
					visitedBuf[value] = num;
					queueBuf[num3++] = value;
				}
			}
		}
		int count = Count;
		int num6 = 0;
		int[] disconnectResult = DisconnectResult;
		for (int j = 0; j < count; j++)
		{
			if (visitedBuf[j] != num)
			{
				disconnectResult[num6++] = j;
			}
		}
		DisconnectResultCount = num6;
		return num6;
	}

	public int SimulateMatch(int x, int y, int z, BPE_BubbleColor color, BPE_BubbleColor universalColor)
	{
		int num = AddShotBubble(x, y, z, color);
		if (num == -1)
		{
			MatchResultCount = 0;
			return 0;
		}
		int result = FloodFillMatch(num, universalColor);
		RemoveAt(num);
		return result;
	}

	public int SimulateUniversalMatches(int x, int y, int z, BPE_BubbleColor universalColor, BPE_BubbleColor blockColor)
	{
		int num = AddShotBubble(x, y, z, universalColor);
		if (num == -1)
		{
			return 0;
		}
		int result;
		if (HasNeighborColor(num, blockColor))
		{
			int num2 = CollectColor(blockColor);
			for (int i = 0; i < num2; i++)
			{
				UniversalMatchResult[i] = MatchResult[i];
				UniversalMatchDepth[i] = 0;
			}
			result = num2;
		}
		else
		{
			result = CollectUniversalMatches(num, universalColor);
		}
		RemoveAt(num);
		return result;
	}
}

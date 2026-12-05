using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Combat;

public struct IBulletsConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int BulletsLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBulletsConfig GetRootAsIBulletsConfig(ByteBuffer _bb)
	{
		return GetRootAsIBulletsConfig(_bb, default);
	}

	public static IBulletsConfig GetRootAsIBulletsConfig(ByteBuffer _bb, IBulletsConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBulletsConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IBulletConfig? Bullets(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IBulletConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IBulletsConfig> CreateIBulletsConfig(FlatBufferBuilder builder, VectorOffset BulletsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddBullets(builder, BulletsOffset);
		return EndIBulletsConfig(builder);
	}

	public static void StartIBulletsConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddBullets(FlatBufferBuilder builder, VectorOffset bulletsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, bulletsOffset.Value, 0);
	}

	public static VectorOffset CreateBulletsVector(FlatBufferBuilder builder, Offset<IBulletConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBulletsVectorBlock(FlatBufferBuilder builder, Offset<IBulletConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IBulletConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBulletsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IBulletConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IBulletConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBulletsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IBulletConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBulletsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IBulletsConfig> EndIBulletsConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBulletsConfig>(builder.EndTable());
	}

	public IBulletsConfigT UnPack()
	{
		IBulletsConfigT bulletsConfigT = new IBulletsConfigT();
		UnPackTo(bulletsConfigT);
		return bulletsConfigT;
	}

	public void UnPackTo(IBulletsConfigT _o)
	{
		_o.Bullets = new List<IBulletConfigT>();
		for (int i = 0; i < BulletsLength; i++)
		{
			_o.Bullets.Add(Bullets(i).HasValue ? Bullets(i).Value.UnPack() : null);
		}
	}

	public static Offset<IBulletsConfig> Pack(FlatBufferBuilder builder, IBulletsConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset bulletsOffset = default;
		if (_o.Bullets != null)
		{
			Offset<IBulletConfig>[] array = new Offset<IBulletConfig>[_o.Bullets.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IBulletConfig.Pack(builder, _o.Bullets[i]);
			}
			bulletsOffset = CreateBulletsVector(builder, array);
		}
		return CreateIBulletsConfig(builder, bulletsOffset);
	}
}

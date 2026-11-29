using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFollowShooterJellyFishConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFollowShooterType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFollowShooterType.JellyFish;
			}
			return (EFollowShooterType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float ResetRange
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float ShineRadius
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int ShineEffect
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ShineEffectsLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int MontageListLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFollowShooterJellyFishConfig GetRootAsIFollowShooterJellyFishConfig(ByteBuffer _bb)
	{
		return GetRootAsIFollowShooterJellyFishConfig(_bb, default);
	}

	public static IFollowShooterJellyFishConfig GetRootAsIFollowShooterJellyFishConfig(ByteBuffer _bb, IFollowShooterJellyFishConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFollowShooterJellyFishConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ShineEffects(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShineEffectsBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetShineEffectsArray()
	{
		return __p.__vector_as_array<int>(12);
	}

	public IFollowShooterMontage? MontageList(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IFollowShooterMontage).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IFollowShooterJellyFishConfig> CreateIFollowShooterJellyFishConfig(FlatBufferBuilder builder, EFollowShooterType Type = EFollowShooterType.JellyFish, float ResetRange = 0f, float ShineRadius = 0f, int ShineEffect = 0, VectorOffset ShineEffectsOffset = default(VectorOffset), VectorOffset MontageListOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddMontageList(builder, MontageListOffset);
		AddShineEffects(builder, ShineEffectsOffset);
		AddShineEffect(builder, ShineEffect);
		AddShineRadius(builder, ShineRadius);
		AddResetRange(builder, ResetRange);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIFollowShooterJellyFishConfig(builder);
	}

	public static void StartIFollowShooterJellyFishConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, EFollowShooterType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddResetRange(FlatBufferBuilder builder, float resetRange)
	{
		builder.AddFloat(1, resetRange, 0.0);
	}

	public static void AddShineRadius(FlatBufferBuilder builder, float shineRadius)
	{
		builder.AddFloat(2, shineRadius, 0.0);
	}

	public static void AddShineEffect(FlatBufferBuilder builder, int shineEffect)
	{
		builder.AddInt(3, shineEffect, 0);
	}

	public static void AddShineEffects(FlatBufferBuilder builder, VectorOffset shineEffectsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, shineEffectsOffset.Value, 0);
	}

	public static VectorOffset CreateShineEffectsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateShineEffectsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateShineEffectsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateShineEffectsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartShineEffectsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddMontageList(FlatBufferBuilder builder, VectorOffset montageListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, montageListOffset.Value, 0);
	}

	public static VectorOffset CreateMontageListVector(FlatBufferBuilder builder, Offset<IFollowShooterMontage>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMontageListVectorBlock(FlatBufferBuilder builder, Offset<IFollowShooterMontage>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IFollowShooterMontage>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMontageListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IFollowShooterMontage>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IFollowShooterMontage>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMontageListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IFollowShooterMontage>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMontageListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IFollowShooterJellyFishConfig> EndIFollowShooterJellyFishConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFollowShooterJellyFishConfig>(builder.EndTable());
	}

	public IFollowShooterJellyFishConfigT UnPack()
	{
		IFollowShooterJellyFishConfigT followShooterJellyFishConfigT = new IFollowShooterJellyFishConfigT();
		UnPackTo(followShooterJellyFishConfigT);
		return followShooterJellyFishConfigT;
	}

	public void UnPackTo(IFollowShooterJellyFishConfigT _o)
	{
		_o.Type = Type;
		_o.ResetRange = ResetRange;
		_o.ShineRadius = ShineRadius;
		_o.ShineEffect = ShineEffect;
		_o.ShineEffects = new List<int>();
		for (int i = 0; i < ShineEffectsLength; i++)
		{
			_o.ShineEffects.Add(ShineEffects(i));
		}
		_o.MontageList = new List<IFollowShooterMontageT>();
		for (int j = 0; j < MontageListLength; j++)
		{
			_o.MontageList.Add(MontageList(j).HasValue ? MontageList(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IFollowShooterJellyFishConfig> Pack(FlatBufferBuilder builder, IFollowShooterJellyFishConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset shineEffectsOffset = default;
		if (_o.ShineEffects != null)
		{
			int[] data = _o.ShineEffects.ToArray();
			shineEffectsOffset = CreateShineEffectsVector(builder, data);
		}
		VectorOffset montageListOffset = default;
		if (_o.MontageList != null)
		{
			Offset<IFollowShooterMontage>[] array = new Offset<IFollowShooterMontage>[_o.MontageList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IFollowShooterMontage.Pack(builder, _o.MontageList[i]);
			}
			montageListOffset = CreateMontageListVector(builder, array);
		}
		return CreateIFollowShooterJellyFishConfig(builder, _o.Type, _o.ResetRange, _o.ShineRadius, _o.ShineEffect, shineEffectsOffset, montageListOffset, _o.NullMask);
	}
}

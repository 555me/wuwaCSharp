using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFollowShooterComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string Config
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IFollowShooterJellyFishConfig? TypeConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IFollowShooterJellyFishConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int LockableCategoriesLength
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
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

	public static IFollowShooterComponent GetRootAsIFollowShooterComponent(ByteBuffer _bb)
	{
		return GetRootAsIFollowShooterComponent(_bb, default);
	}

	public static IFollowShooterComponent GetRootAsIFollowShooterComponent(ByteBuffer _bb, IFollowShooterComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFollowShooterComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetConfigBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetConfigArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public IEntityCategory? LockableCategories(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityCategory).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IFollowShooterComponent> CreateIFollowShooterComponent(FlatBufferBuilder builder, bool Disabled = false, StringOffset ConfigOffset = default(StringOffset), Offset<IFollowShooterJellyFishConfig> TypeConfigOffset = default(Offset<IFollowShooterJellyFishConfig>), VectorOffset LockableCategoriesOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddLockableCategories(builder, LockableCategoriesOffset);
		AddTypeConfig(builder, TypeConfigOffset);
		AddConfig(builder, ConfigOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIFollowShooterComponent(builder);
	}

	public static void StartIFollowShooterComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddConfig(FlatBufferBuilder builder, StringOffset configOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, configOffset.Value, 0);
	}

	public static void AddTypeConfig(FlatBufferBuilder builder, Offset<IFollowShooterJellyFishConfig> typeConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, typeConfigOffset.Value, 0);
	}

	public static void AddLockableCategories(FlatBufferBuilder builder, VectorOffset lockableCategoriesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, lockableCategoriesOffset.Value, 0);
	}

	public static VectorOffset CreateLockableCategoriesVector(FlatBufferBuilder builder, Offset<IEntityCategory>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLockableCategoriesVectorBlock(FlatBufferBuilder builder, Offset<IEntityCategory>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IEntityCategory>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLockableCategoriesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IEntityCategory>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IEntityCategory>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLockableCategoriesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IEntityCategory>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLockableCategoriesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IFollowShooterComponent> EndIFollowShooterComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFollowShooterComponent>(builder.EndTable());
	}

	public IFollowShooterComponentT UnPack()
	{
		IFollowShooterComponentT followShooterComponentT = new IFollowShooterComponentT();
		UnPackTo(followShooterComponentT);
		return followShooterComponentT;
	}

	public void UnPackTo(IFollowShooterComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Config = Config;
		_o.TypeConfig = (TypeConfig.HasValue ? TypeConfig.Value.UnPack() : null);
		_o.LockableCategories = new List<IEntityCategoryT>();
		for (int i = 0; i < LockableCategoriesLength; i++)
		{
			_o.LockableCategories.Add(LockableCategories(i).HasValue ? LockableCategories(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IFollowShooterComponent> Pack(FlatBufferBuilder builder, IFollowShooterComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset configOffset = ((_o.Config == null) ? default(StringOffset) : builder.CreateString(_o.Config));
		Offset<IFollowShooterJellyFishConfig> typeConfigOffset = ((_o.TypeConfig == null) ? default(Offset<IFollowShooterJellyFishConfig>) : IFollowShooterJellyFishConfig.Pack(builder, _o.TypeConfig));
		VectorOffset lockableCategoriesOffset = default;
		if (_o.LockableCategories != null)
		{
			Offset<IEntityCategory>[] array = new Offset<IEntityCategory>[_o.LockableCategories.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IEntityCategory.Pack(builder, _o.LockableCategories[i]);
			}
			lockableCategoriesOffset = CreateLockableCategoriesVector(builder, array);
		}
		return CreateIFollowShooterComponent(builder, _o.Disabled, configOffset, typeConfigOffset, lockableCategoriesOffset, _o.NullMask);
	}
}

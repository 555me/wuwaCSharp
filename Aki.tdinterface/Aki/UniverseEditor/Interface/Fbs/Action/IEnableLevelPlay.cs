using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableLevelPlay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ConfigsLength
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

	public EPlayerType TargetPlayer
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EPlayerType.P1;
			}
			return (EPlayerType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IEnableLevelPlay GetRootAsIEnableLevelPlay(ByteBuffer _bb)
	{
		return GetRootAsIEnableLevelPlay(_bb, default);
	}

	public static IEnableLevelPlay GetRootAsIEnableLevelPlay(ByteBuffer _bb, IEnableLevelPlay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableLevelPlay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IEnableLevelPlayConfig? Configs(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IEnableLevelPlayConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IEnableLevelPlay> CreateIEnableLevelPlay(FlatBufferBuilder builder, VectorOffset ConfigsOffset = default(VectorOffset), EPlayerType TargetPlayer = EPlayerType.P1, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddConfigs(builder, ConfigsOffset);
		AddNullMask(builder, NullMask);
		AddTargetPlayer(builder, TargetPlayer);
		return EndIEnableLevelPlay(builder);
	}

	public static void StartIEnableLevelPlay(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddConfigs(FlatBufferBuilder builder, VectorOffset configsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, configsOffset.Value, 0);
	}

	public static VectorOffset CreateConfigsVector(FlatBufferBuilder builder, Offset<IEnableLevelPlayConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigsVectorBlock(FlatBufferBuilder builder, Offset<IEnableLevelPlayConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IEnableLevelPlayConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IEnableLevelPlayConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IEnableLevelPlayConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IEnableLevelPlayConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTargetPlayer(FlatBufferBuilder builder, EPlayerType targetPlayer)
	{
		builder.AddByte(1, (byte)targetPlayer, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IEnableLevelPlay> EndIEnableLevelPlay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnableLevelPlay>(builder.EndTable());
	}

	public IEnableLevelPlayT UnPack()
	{
		IEnableLevelPlayT enableLevelPlayT = new IEnableLevelPlayT();
		UnPackTo(enableLevelPlayT);
		return enableLevelPlayT;
	}

	public void UnPackTo(IEnableLevelPlayT _o)
	{
		_o.Configs = new List<IEnableLevelPlayConfigT>();
		for (int i = 0; i < ConfigsLength; i++)
		{
			_o.Configs.Add(Configs(i).HasValue ? Configs(i).Value.UnPack() : null);
		}
		_o.TargetPlayer = TargetPlayer;
		_o.NullMask = NullMask;
	}

	public static Offset<IEnableLevelPlay> Pack(FlatBufferBuilder builder, IEnableLevelPlayT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset configsOffset = default;
		if (_o.Configs != null)
		{
			Offset<IEnableLevelPlayConfig>[] array = new Offset<IEnableLevelPlayConfig>[_o.Configs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IEnableLevelPlayConfig.Pack(builder, _o.Configs[i]);
			}
			configsOffset = CreateConfigsVector(builder, array);
		}
		return CreateIEnableLevelPlay(builder, configsOffset, _o.TargetPlayer, _o.NullMask);
	}
}

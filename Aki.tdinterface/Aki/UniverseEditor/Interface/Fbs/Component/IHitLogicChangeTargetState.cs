using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHitLogicChangeTargetState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHitLogicType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHitLogicType.ChangeNextState;
			}
			return (EHitLogicType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TargetBulletHitConfigsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int OtherBulletsHitConfigLength
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IHitLogicChangeTargetState GetRootAsIHitLogicChangeTargetState(ByteBuffer _bb)
	{
		return GetRootAsIHitLogicChangeTargetState(_bb, default);
	}

	public static IHitLogicChangeTargetState GetRootAsIHitLogicChangeTargetState(ByteBuffer _bb, IHitLogicChangeTargetState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHitLogicChangeTargetState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IConditionHitConfigWithBullet? TargetBulletHitConfigs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IConditionHitConfigWithBullet).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IConditionHitConfig? OtherBulletsHitConfig(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IConditionHitConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IHitLogicChangeTargetState> CreateIHitLogicChangeTargetState(FlatBufferBuilder builder, EHitLogicType Type = EHitLogicType.ChangeNextState, VectorOffset TargetBulletHitConfigsOffset = default(VectorOffset), VectorOffset OtherBulletsHitConfigOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddOtherBulletsHitConfig(builder, OtherBulletsHitConfigOffset);
		AddTargetBulletHitConfigs(builder, TargetBulletHitConfigsOffset);
		AddType(builder, Type);
		return EndIHitLogicChangeTargetState(builder);
	}

	public static void StartIHitLogicChangeTargetState(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EHitLogicType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetBulletHitConfigs(FlatBufferBuilder builder, VectorOffset targetBulletHitConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, targetBulletHitConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateTargetBulletHitConfigsVector(FlatBufferBuilder builder, Offset<IConditionHitConfigWithBullet>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetBulletHitConfigsVectorBlock(FlatBufferBuilder builder, Offset<IConditionHitConfigWithBullet>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IConditionHitConfigWithBullet>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetBulletHitConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IConditionHitConfigWithBullet>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IConditionHitConfigWithBullet>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetBulletHitConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IConditionHitConfigWithBullet>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTargetBulletHitConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddOtherBulletsHitConfig(FlatBufferBuilder builder, VectorOffset otherBulletsHitConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, otherBulletsHitConfigOffset.Value, 0);
	}

	public static VectorOffset CreateOtherBulletsHitConfigVector(FlatBufferBuilder builder, Offset<IConditionHitConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOtherBulletsHitConfigVectorBlock(FlatBufferBuilder builder, Offset<IConditionHitConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IConditionHitConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOtherBulletsHitConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IConditionHitConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IConditionHitConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOtherBulletsHitConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IConditionHitConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOtherBulletsHitConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IHitLogicChangeTargetState> EndIHitLogicChangeTargetState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHitLogicChangeTargetState>(builder.EndTable());
	}

	public IHitLogicChangeTargetStateT UnPack()
	{
		IHitLogicChangeTargetStateT hitLogicChangeTargetStateT = new IHitLogicChangeTargetStateT();
		UnPackTo(hitLogicChangeTargetStateT);
		return hitLogicChangeTargetStateT;
	}

	public void UnPackTo(IHitLogicChangeTargetStateT _o)
	{
		_o.Type = Type;
		_o.TargetBulletHitConfigs = new List<IConditionHitConfigWithBulletT>();
		for (int i = 0; i < TargetBulletHitConfigsLength; i++)
		{
			_o.TargetBulletHitConfigs.Add(TargetBulletHitConfigs(i).HasValue ? TargetBulletHitConfigs(i).Value.UnPack() : null);
		}
		_o.OtherBulletsHitConfig = new List<IConditionHitConfigT>();
		for (int j = 0; j < OtherBulletsHitConfigLength; j++)
		{
			_o.OtherBulletsHitConfig.Add(OtherBulletsHitConfig(j).HasValue ? OtherBulletsHitConfig(j).Value.UnPack() : null);
		}
	}

	public static Offset<IHitLogicChangeTargetState> Pack(FlatBufferBuilder builder, IHitLogicChangeTargetStateT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset targetBulletHitConfigsOffset = default;
		if (_o.TargetBulletHitConfigs != null)
		{
			Offset<IConditionHitConfigWithBullet>[] array = new Offset<IConditionHitConfigWithBullet>[_o.TargetBulletHitConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IConditionHitConfigWithBullet.Pack(builder, _o.TargetBulletHitConfigs[i]);
			}
			targetBulletHitConfigsOffset = CreateTargetBulletHitConfigsVector(builder, array);
		}
		VectorOffset otherBulletsHitConfigOffset = default;
		if (_o.OtherBulletsHitConfig != null)
		{
			Offset<IConditionHitConfig>[] array2 = new Offset<IConditionHitConfig>[_o.OtherBulletsHitConfig.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IConditionHitConfig.Pack(builder, _o.OtherBulletsHitConfig[j]);
			}
			otherBulletsHitConfigOffset = CreateOtherBulletsHitConfigVector(builder, array2);
		}
		return CreateIHitLogicChangeTargetState(builder, _o.Type, targetBulletHitConfigsOffset, otherBulletsHitConfigOffset);
	}
}

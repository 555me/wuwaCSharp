using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISearchlightRotate : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EProceduralVisualType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EProceduralVisualType.LookAt;
			}
			return (EProceduralVisualType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string RotateNode
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float MaxAngleSpeed
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public ESearchlightRotateAxis Axis
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return ESearchlightRotateAxis.Yaw;
			}
			return (ESearchlightRotateAxis)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SnapConfigsLength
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

	public static ISearchlightRotate GetRootAsISearchlightRotate(ByteBuffer _bb)
	{
		return GetRootAsISearchlightRotate(_bb, default);
	}

	public static ISearchlightRotate GetRootAsISearchlightRotate(ByteBuffer _bb, ISearchlightRotate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISearchlightRotate __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetRotateNodeBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetRotateNodeArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public ISnapAngleConfig? SnapConfigs(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(ISnapAngleConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ISearchlightRotate> CreateISearchlightRotate(FlatBufferBuilder builder, EProceduralVisualType Type = EProceduralVisualType.LookAt, Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>), StringOffset RotateNodeOffset = default(StringOffset), float MaxAngleSpeed = 0f, ESearchlightRotateAxis Axis = ESearchlightRotateAxis.Yaw, VectorOffset SnapConfigsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddSnapConfigs(builder, SnapConfigsOffset);
		AddMaxAngleSpeed(builder, MaxAngleSpeed);
		AddRotateNode(builder, RotateNodeOffset);
		AddCondition(builder, ConditionOffset);
		AddNullMask(builder, NullMask);
		AddAxis(builder, Axis);
		AddType(builder, Type);
		return EndISearchlightRotate(builder);
	}

	public static void StartISearchlightRotate(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, EProceduralVisualType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, conditionOffset.Value, 0);
	}

	public static void AddRotateNode(FlatBufferBuilder builder, StringOffset rotateNodeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, rotateNodeOffset.Value, 0);
	}

	public static void AddMaxAngleSpeed(FlatBufferBuilder builder, float maxAngleSpeed)
	{
		builder.AddFloat(3, maxAngleSpeed, 0.0);
	}

	public static void AddAxis(FlatBufferBuilder builder, ESearchlightRotateAxis axis)
	{
		builder.AddByte(4, (byte)axis, (byte)0);
	}

	public static void AddSnapConfigs(FlatBufferBuilder builder, VectorOffset snapConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, snapConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateSnapConfigsVector(FlatBufferBuilder builder, Offset<ISnapAngleConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSnapConfigsVectorBlock(FlatBufferBuilder builder, Offset<ISnapAngleConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ISnapAngleConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSnapConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ISnapAngleConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ISnapAngleConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSnapConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ISnapAngleConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSnapConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<ISearchlightRotate> EndISearchlightRotate(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISearchlightRotate>(builder.EndTable());
	}

	public ISearchlightRotateT UnPack()
	{
		ISearchlightRotateT searchlightRotateT = new ISearchlightRotateT();
		UnPackTo(searchlightRotateT);
		return searchlightRotateT;
	}

	public void UnPackTo(ISearchlightRotateT _o)
	{
		_o.Type = Type;
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.RotateNode = RotateNode;
		_o.MaxAngleSpeed = MaxAngleSpeed;
		_o.Axis = Axis;
		_o.SnapConfigs = new List<ISnapAngleConfigT>();
		for (int i = 0; i < SnapConfigsLength; i++)
		{
			_o.SnapConfigs.Add(SnapConfigs(i).HasValue ? SnapConfigs(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ISearchlightRotate> Pack(FlatBufferBuilder builder, ISearchlightRotateT _o)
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
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		StringOffset rotateNodeOffset = ((_o.RotateNode == null) ? default(StringOffset) : builder.CreateString(_o.RotateNode));
		VectorOffset snapConfigsOffset = default;
		if (_o.SnapConfigs != null)
		{
			Offset<ISnapAngleConfig>[] array = new Offset<ISnapAngleConfig>[_o.SnapConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ISnapAngleConfig.Pack(builder, _o.SnapConfigs[i]);
			}
			snapConfigsOffset = CreateSnapConfigsVector(builder, array);
		}
		return CreateISearchlightRotate(builder, _o.Type, conditionOffset, rotateNodeOffset, _o.MaxAngleSpeed, _o.Axis, snapConfigsOffset, _o.NullMask);
	}
}

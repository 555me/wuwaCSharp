using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public struct ITriggerShape : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETriggerShape Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETriggerShape.Box;
			}
			return (ETriggerShape)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITriggerShape GetRootAsITriggerShape(ByteBuffer _bb)
	{
		return GetRootAsITriggerShape(_bb, default);
	}

	public static ITriggerShape GetRootAsITriggerShape(ByteBuffer _bb, ITriggerShape obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITriggerShape __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITriggerShape> CreateITriggerShape(FlatBufferBuilder builder, ETriggerShape Type = ETriggerShape.Box)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITriggerShape(builder);
	}

	public static void StartITriggerShape(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETriggerShape type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITriggerShape> EndITriggerShape(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITriggerShape>(builder.EndTable());
	}

	public ITriggerShapeT UnPack()
	{
		ITriggerShapeT triggerShapeT = new ITriggerShapeT();
		UnPackTo(triggerShapeT);
		return triggerShapeT;
	}

	public void UnPackTo(ITriggerShapeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITriggerShape> Pack(FlatBufferBuilder builder, ITriggerShapeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITriggerShape(builder, _o.Type);
	}
}

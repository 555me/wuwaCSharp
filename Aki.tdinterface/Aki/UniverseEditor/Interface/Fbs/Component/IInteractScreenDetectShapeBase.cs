using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInteractScreenDetectShapeBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInteractScreenDetectShape Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInteractScreenDetectShape.Circle;
			}
			return (EInteractScreenDetectShape)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInteractScreenDetectShapeBase GetRootAsIInteractScreenDetectShapeBase(ByteBuffer _bb)
	{
		return GetRootAsIInteractScreenDetectShapeBase(_bb, default);
	}

	public static IInteractScreenDetectShapeBase GetRootAsIInteractScreenDetectShapeBase(ByteBuffer _bb, IInteractScreenDetectShapeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractScreenDetectShapeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInteractScreenDetectShapeBase> CreateIInteractScreenDetectShapeBase(FlatBufferBuilder builder, EInteractScreenDetectShape Type = EInteractScreenDetectShape.Circle)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIInteractScreenDetectShapeBase(builder);
	}

	public static void StartIInteractScreenDetectShapeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EInteractScreenDetectShape type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IInteractScreenDetectShapeBase> EndIInteractScreenDetectShapeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractScreenDetectShapeBase>(builder.EndTable());
	}

	public IInteractScreenDetectShapeBaseT UnPack()
	{
		IInteractScreenDetectShapeBaseT interactScreenDetectShapeBaseT = new IInteractScreenDetectShapeBaseT();
		UnPackTo(interactScreenDetectShapeBaseT);
		return interactScreenDetectShapeBaseT;
	}

	public void UnPackTo(IInteractScreenDetectShapeBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IInteractScreenDetectShapeBase> Pack(FlatBufferBuilder builder, IInteractScreenDetectShapeBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIInteractScreenDetectShapeBase(builder, _o.Type);
	}
}

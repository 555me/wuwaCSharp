using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGraph3dEffectBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGraph3dEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGraph3dEffectType.FireBoxFish;
			}
			return (EGraph3dEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGraph3dEffectBase GetRootAsIGraph3dEffectBase(ByteBuffer _bb)
	{
		return GetRootAsIGraph3dEffectBase(_bb, default);
	}

	public static IGraph3dEffectBase GetRootAsIGraph3dEffectBase(ByteBuffer _bb, IGraph3dEffectBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGraph3dEffectBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGraph3dEffectBase> CreateIGraph3dEffectBase(FlatBufferBuilder builder, EGraph3dEffectType Type = EGraph3dEffectType.FireBoxFish)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIGraph3dEffectBase(builder);
	}

	public static void StartIGraph3dEffectBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EGraph3dEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IGraph3dEffectBase> EndIGraph3dEffectBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGraph3dEffectBase>(builder.EndTable());
	}

	public IGraph3dEffectBaseT UnPack()
	{
		IGraph3dEffectBaseT graph3dEffectBaseT = new IGraph3dEffectBaseT();
		UnPackTo(graph3dEffectBaseT);
		return graph3dEffectBaseT;
	}

	public void UnPackTo(IGraph3dEffectBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IGraph3dEffectBase> Pack(FlatBufferBuilder builder, IGraph3dEffectBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGraph3dEffectBase(builder, _o.Type);
	}
}

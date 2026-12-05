using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGraph3dEffectComponent : IFlatbufferObject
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

	public int Graph3dEntityId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IFireBoxFishEffect? EffectType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IFireBoxFishEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IGraph3dEffectComponent GetRootAsIGraph3dEffectComponent(ByteBuffer _bb)
	{
		return GetRootAsIGraph3dEffectComponent(_bb, default);
	}

	public static IGraph3dEffectComponent GetRootAsIGraph3dEffectComponent(ByteBuffer _bb, IGraph3dEffectComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGraph3dEffectComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGraph3dEffectComponent> CreateIGraph3dEffectComponent(FlatBufferBuilder builder, bool Disabled = false, int Graph3dEntityId = 0, Offset<IFireBoxFishEffect> EffectTypeOffset = default(Offset<IFireBoxFishEffect>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddEffectType(builder, EffectTypeOffset);
		AddGraph3dEntityId(builder, Graph3dEntityId);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIGraph3dEffectComponent(builder);
	}

	public static void StartIGraph3dEffectComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddGraph3dEntityId(FlatBufferBuilder builder, int graph3dEntityId)
	{
		builder.AddInt(1, graph3dEntityId, 0);
	}

	public static void AddEffectType(FlatBufferBuilder builder, Offset<IFireBoxFishEffect> effectTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, effectTypeOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IGraph3dEffectComponent> EndIGraph3dEffectComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGraph3dEffectComponent>(builder.EndTable());
	}

	public IGraph3dEffectComponentT UnPack()
	{
		IGraph3dEffectComponentT graph3dEffectComponentT = new IGraph3dEffectComponentT();
		UnPackTo(graph3dEffectComponentT);
		return graph3dEffectComponentT;
	}

	public void UnPackTo(IGraph3dEffectComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Graph3dEntityId = Graph3dEntityId;
		_o.EffectType = (EffectType.HasValue ? EffectType.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IGraph3dEffectComponent> Pack(FlatBufferBuilder builder, IGraph3dEffectComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IFireBoxFishEffect> effectTypeOffset = ((_o.EffectType == null) ? default(Offset<IFireBoxFishEffect>) : IFireBoxFishEffect.Pack(builder, _o.EffectType));
		return CreateIGraph3dEffectComponent(builder, _o.Disabled, _o.Graph3dEntityId, effectTypeOffset, _o.NullMask);
	}
}

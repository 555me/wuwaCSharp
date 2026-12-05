using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInteractPointIconConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float MaxShowDistance
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Offset
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInteractPointIconConfig GetRootAsIInteractPointIconConfig(ByteBuffer _bb)
	{
		return GetRootAsIInteractPointIconConfig(_bb, default);
	}

	public static IInteractPointIconConfig GetRootAsIInteractPointIconConfig(ByteBuffer _bb, IInteractPointIconConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractPointIconConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInteractPointIconConfig> CreateIInteractPointIconConfig(FlatBufferBuilder builder, float MaxShowDistance = 0f, Offset<IVectorInfo> OffsetOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddOffset(builder, OffsetOffset);
		AddMaxShowDistance(builder, MaxShowDistance);
		return EndIInteractPointIconConfig(builder);
	}

	public static void StartIInteractPointIconConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMaxShowDistance(FlatBufferBuilder builder, float maxShowDistance)
	{
		builder.AddFloat(0, maxShowDistance, 0.0);
	}

	public static void AddOffset(FlatBufferBuilder builder, Offset<IVectorInfo> offsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, offsetOffset.Value, 0);
	}

	public static Offset<IInteractPointIconConfig> EndIInteractPointIconConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractPointIconConfig>(builder.EndTable());
	}

	public IInteractPointIconConfigT UnPack()
	{
		IInteractPointIconConfigT interactPointIconConfigT = new IInteractPointIconConfigT();
		UnPackTo(interactPointIconConfigT);
		return interactPointIconConfigT;
	}

	public void UnPackTo(IInteractPointIconConfigT _o)
	{
		_o.MaxShowDistance = MaxShowDistance;
		_o.Offset = (Offset.HasValue ? Offset.Value.UnPack() : null);
	}

	public static Offset<IInteractPointIconConfig> Pack(FlatBufferBuilder builder, IInteractPointIconConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> offsetOffset = ((_o.Offset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Offset));
		return CreateIInteractPointIconConfig(builder, _o.MaxShowDistance, offsetOffset);
	}
}

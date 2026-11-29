using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityScanFunction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ScanId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsConcealed
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IScanTraceEffect? TraceEffect
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IScanTraceEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ESpecificScanType SpecificScanType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return ESpecificScanType.None;
			}
			return (ESpecificScanType)__p.bb.Get(num + __p.bb_pos);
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

	public static IEntityScanFunction GetRootAsIEntityScanFunction(ByteBuffer _bb)
	{
		return GetRootAsIEntityScanFunction(_bb, default);
	}

	public static IEntityScanFunction GetRootAsIEntityScanFunction(ByteBuffer _bb, IEntityScanFunction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityScanFunction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEntityScanFunction> CreateIEntityScanFunction(FlatBufferBuilder builder, int ScanId = 0, bool IsConcealed = false, Offset<IScanTraceEffect> TraceEffectOffset = default(Offset<IScanTraceEffect>), ESpecificScanType SpecificScanType = ESpecificScanType.None, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddTraceEffect(builder, TraceEffectOffset);
		AddScanId(builder, ScanId);
		AddNullMask(builder, NullMask);
		AddSpecificScanType(builder, SpecificScanType);
		AddIsConcealed(builder, IsConcealed);
		return EndIEntityScanFunction(builder);
	}

	public static void StartIEntityScanFunction(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddScanId(FlatBufferBuilder builder, int scanId)
	{
		builder.AddInt(0, scanId, 0);
	}

	public static void AddIsConcealed(FlatBufferBuilder builder, bool isConcealed)
	{
		builder.AddBool(1, isConcealed, false);
	}

	public static void AddTraceEffect(FlatBufferBuilder builder, Offset<IScanTraceEffect> traceEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, traceEffectOffset.Value, 0);
	}

	public static void AddSpecificScanType(FlatBufferBuilder builder, ESpecificScanType specificScanType)
	{
		builder.AddByte(3, (byte)specificScanType, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IEntityScanFunction> EndIEntityScanFunction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityScanFunction>(builder.EndTable());
	}

	public IEntityScanFunctionT UnPack()
	{
		IEntityScanFunctionT entityScanFunctionT = new IEntityScanFunctionT();
		UnPackTo(entityScanFunctionT);
		return entityScanFunctionT;
	}

	public void UnPackTo(IEntityScanFunctionT _o)
	{
		_o.ScanId = ScanId;
		_o.IsConcealed = IsConcealed;
		_o.TraceEffect = (TraceEffect.HasValue ? TraceEffect.Value.UnPack() : null);
		_o.SpecificScanType = SpecificScanType;
		_o.NullMask = NullMask;
	}

	public static Offset<IEntityScanFunction> Pack(FlatBufferBuilder builder, IEntityScanFunctionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IScanTraceEffect> traceEffectOffset = ((_o.TraceEffect == null) ? default(Offset<IScanTraceEffect>) : IScanTraceEffect.Pack(builder, _o.TraceEffect));
		return CreateIEntityScanFunction(builder, _o.ScanId, _o.IsConcealed, traceEffectOffset, _o.SpecificScanType, _o.NullMask);
	}
}

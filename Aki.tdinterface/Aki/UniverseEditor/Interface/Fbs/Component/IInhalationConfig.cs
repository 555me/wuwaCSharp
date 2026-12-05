using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInhalationConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IInhalationMatching? InhalationMatching
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IInhalationMatching).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TInhalationPerformance InhalationPerformanceType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TInhalationPerformance.NONE;
			}
			return (TInhalationPerformance)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInhalationConfig GetRootAsIInhalationConfig(ByteBuffer _bb)
	{
		return GetRootAsIInhalationConfig(_bb, default);
	}

	public static IInhalationConfig GetRootAsIInhalationConfig(ByteBuffer _bb, IInhalationConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInhalationConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? InhalationPerformance<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IRoleInhalation InhalationPerformanceAsIRoleInhalation()
	{
		return this.InhalationPerformance<IRoleInhalation>().Value;
	}

	public ISceneItemInhalation InhalationPerformanceAsISceneItemInhalation()
	{
		return this.InhalationPerformance<ISceneItemInhalation>().Value;
	}

	public static Offset<IInhalationConfig> CreateIInhalationConfig(FlatBufferBuilder builder, Offset<IInhalationMatching> InhalationMatchingOffset = default(Offset<IInhalationMatching>), TInhalationPerformance InhalationPerformance_type = TInhalationPerformance.NONE, int InhalationPerformanceOffset = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddInhalationPerformance(builder, InhalationPerformanceOffset);
		AddInhalationMatching(builder, InhalationMatchingOffset);
		AddInhalationPerformanceType(builder, InhalationPerformance_type);
		return EndIInhalationConfig(builder);
	}

	public static void StartIInhalationConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddInhalationMatching(FlatBufferBuilder builder, Offset<IInhalationMatching> inhalationMatchingOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, inhalationMatchingOffset.Value, 0);
	}

	public static void AddInhalationPerformanceType(FlatBufferBuilder builder, TInhalationPerformance inhalationPerformanceType)
	{
		builder.AddByte(1, (byte)inhalationPerformanceType, (byte)0);
	}

	public static void AddInhalationPerformance(FlatBufferBuilder builder, int inhalationPerformanceOffset)
	{
		builder.AddOffset(2, inhalationPerformanceOffset, 0);
	}

	public static Offset<IInhalationConfig> EndIInhalationConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInhalationConfig>(builder.EndTable());
	}

	public IInhalationConfigT UnPack()
	{
		IInhalationConfigT inhalationConfigT = new IInhalationConfigT();
		UnPackTo(inhalationConfigT);
		return inhalationConfigT;
	}

	public void UnPackTo(IInhalationConfigT _o)
	{
		_o.InhalationMatching = (InhalationMatching.HasValue ? InhalationMatching.Value.UnPack() : null);
		_o.InhalationPerformance = new TInhalationPerformanceUnion();
		_o.InhalationPerformance.Type = InhalationPerformanceType;
		switch (InhalationPerformanceType)
		{
		case TInhalationPerformance.IRoleInhalation:
			_o.InhalationPerformance.Value = (this.InhalationPerformance<IRoleInhalation>().HasValue ? this.InhalationPerformance<IRoleInhalation>().Value.UnPack() : null);
			break;
		case TInhalationPerformance.ISceneItemInhalation:
			_o.InhalationPerformance.Value = (this.InhalationPerformance<ISceneItemInhalation>().HasValue ? this.InhalationPerformance<ISceneItemInhalation>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IInhalationConfig> Pack(FlatBufferBuilder builder, IInhalationConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IInhalationMatching> inhalationMatchingOffset = ((_o.InhalationMatching == null) ? default(Offset<IInhalationMatching>) : IInhalationMatching.Pack(builder, _o.InhalationMatching));
		TInhalationPerformance inhalationPerformance_type = ((_o.InhalationPerformance != null) ? _o.InhalationPerformance.Type : TInhalationPerformance.NONE);
		int inhalationPerformanceOffset = ((_o.InhalationPerformance != null) ? TInhalationPerformanceUnion.Pack(builder, _o.InhalationPerformance) : 0);
		return CreateIInhalationConfig(builder, inhalationMatchingOffset, inhalationPerformance_type, inhalationPerformanceOffset);
	}
}

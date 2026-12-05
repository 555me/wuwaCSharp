using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBeamRangeConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Radius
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

	public float Length
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public IVectorInfo? PosOffset
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IBeamRangeConfig GetRootAsIBeamRangeConfig(ByteBuffer _bb)
	{
		return GetRootAsIBeamRangeConfig(_bb, default);
	}

	public static IBeamRangeConfig GetRootAsIBeamRangeConfig(ByteBuffer _bb, IBeamRangeConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBeamRangeConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBeamRangeConfig> CreateIBeamRangeConfig(FlatBufferBuilder builder, float Radius = 0f, float Length = 0f, Offset<IVectorInfo> PosOffsetOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPosOffset(builder, PosOffsetOffset);
		AddLength(builder, Length);
		AddRadius(builder, Radius);
		return EndIBeamRangeConfig(builder);
	}

	public static void StartIBeamRangeConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddRadius(FlatBufferBuilder builder, float radius)
	{
		builder.AddFloat(0, radius, 0.0);
	}

	public static void AddLength(FlatBufferBuilder builder, float length)
	{
		builder.AddFloat(1, length, 0.0);
	}

	public static void AddPosOffset(FlatBufferBuilder builder, Offset<IVectorInfo> posOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, posOffsetOffset.Value, 0);
	}

	public static Offset<IBeamRangeConfig> EndIBeamRangeConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBeamRangeConfig>(builder.EndTable());
	}

	public IBeamRangeConfigT UnPack()
	{
		IBeamRangeConfigT beamRangeConfigT = new IBeamRangeConfigT();
		UnPackTo(beamRangeConfigT);
		return beamRangeConfigT;
	}

	public void UnPackTo(IBeamRangeConfigT _o)
	{
		_o.Radius = Radius;
		_o.Length = Length;
		_o.PosOffset = (PosOffset.HasValue ? PosOffset.Value.UnPack() : null);
	}

	public static Offset<IBeamRangeConfig> Pack(FlatBufferBuilder builder, IBeamRangeConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> posOffsetOffset = ((_o.PosOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.PosOffset));
		return CreateIBeamRangeConfig(builder, _o.Radius, _o.Length, posOffsetOffset);
	}
}

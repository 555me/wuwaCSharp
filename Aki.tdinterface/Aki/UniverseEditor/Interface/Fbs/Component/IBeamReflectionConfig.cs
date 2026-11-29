using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBeamReflectionConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVectorInfo? NormalVector
	{
		get
		{
			int num = __p.__offset(4);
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

	public static IBeamReflectionConfig GetRootAsIBeamReflectionConfig(ByteBuffer _bb)
	{
		return GetRootAsIBeamReflectionConfig(_bb, default);
	}

	public static IBeamReflectionConfig GetRootAsIBeamReflectionConfig(ByteBuffer _bb, IBeamReflectionConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBeamReflectionConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBeamReflectionConfig> CreateIBeamReflectionConfig(FlatBufferBuilder builder, Offset<IVectorInfo> NormalVectorOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddNormalVector(builder, NormalVectorOffset);
		return EndIBeamReflectionConfig(builder);
	}

	public static void StartIBeamReflectionConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddNormalVector(FlatBufferBuilder builder, Offset<IVectorInfo> normalVectorOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, normalVectorOffset.Value, 0);
	}

	public static Offset<IBeamReflectionConfig> EndIBeamReflectionConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBeamReflectionConfig>(builder.EndTable());
	}

	public IBeamReflectionConfigT UnPack()
	{
		IBeamReflectionConfigT beamReflectionConfigT = new IBeamReflectionConfigT();
		UnPackTo(beamReflectionConfigT);
		return beamReflectionConfigT;
	}

	public void UnPackTo(IBeamReflectionConfigT _o)
	{
		_o.NormalVector = (NormalVector.HasValue ? NormalVector.Value.UnPack() : null);
	}

	public static Offset<IBeamReflectionConfig> Pack(FlatBufferBuilder builder, IBeamReflectionConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> normalVectorOffset = ((_o.NormalVector == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.NormalVector));
		return CreateIBeamReflectionConfig(builder, normalVectorOffset);
	}
}
